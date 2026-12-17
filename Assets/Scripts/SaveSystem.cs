using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Xml;

// Values are part of the legacy PlayerPrefs format and the on-disk schema.
public enum CheckpointId
{
    Cleared = 0, LegacyDinner = 1, Johann = 2, Home = 3, Arrival = 4, Invited = 5
}

public readonly struct Progress
{
    public CheckpointId Checkpoint { get; }
    public int NightTrailStep { get; }

    public Progress(CheckpointId checkpoint, int nightTrailStep)
    {
        Checkpoint = checkpoint;
        NightTrailStep = checkpoint == CheckpointId.Home ? nightTrailStep : 0;
    }
}

public readonly struct SaveState
{
    public Progress Progress { get; }
    public int InventoryMask { get; }
    public bool ChapterTwoUnlocked { get; }
    public bool ChapterTwoCompleted { get; }
    public SaveState(Progress progress, int inventoryMask, bool chapterTwoUnlocked, bool chapterTwoCompleted=false)
    {
        Progress = progress;
        InventoryMask = inventoryMask;
        ChapterTwoUnlocked = chapterTwoUnlocked;
        ChapterTwoCompleted = chapterTwoCompleted;
    }
}

public sealed class SaveSystem
{
    const int SchemaVersion = 4;
    const int InventoryMaskLimit = (1 << 12) - 1;
    const string FileName = "chapter1.json";
    readonly string path;
    readonly int trailLength;
    readonly Action<string> warn;
    bool primaryValid;
    bool readOnly;

    [DataContract]
    sealed class Header
    {
        [DataMember(IsRequired=true)] public int schemaVersion = 0;
    }

    [DataContract]
    sealed class Snapshot
    {
        [DataMember(IsRequired=true)] public int schemaVersion;
        [DataMember(IsRequired=true)] public int checkpoint;
        [DataMember(IsRequired=true)] public int nightTrailStep;
        [DataMember] public int inventoryMask;
        [DataMember] public bool chapterTwoUnlocked;
        [DataMember] public bool chapterTwoCompleted;
    }

    public SaveSystem(string directory, int trailLength, Action<string> warn)
    {
        path = Path.Combine(directory, FileName);
        this.trailLength = trailLength;
        this.warn = warn;
    }

    bool Valid(int checkpoint, int step) =>
        Enum.IsDefined(typeof(CheckpointId), checkpoint) && step >= 0 && step <= trailLength &&
        (checkpoint == (int)CheckpointId.Home || step == 0);

    static T Decode<T>(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        var serializer = new DataContractJsonSerializer(typeof(T));
        return serializer.ReadObject(stream) is T value
            ? value : throw new SerializationException("Empty checkpoint");
    }

    SaveState Migrate(byte[] bytes)
    {
        int version = Decode<Header>(bytes).schemaVersion;
        if (version > SchemaVersion)
        {
            readOnly = true;
            throw new SerializationException("Newer save format. Saving disabled.");
        }
        switch (version)
        {
            case 1:
                var data = Decode<Snapshot>(bytes);
                if (!Valid(data.checkpoint, data.nightTrailStep))
                    throw new SerializationException("Invalid checkpoint or clue index");
                return new SaveState(new Progress((CheckpointId)data.checkpoint, data.nightTrailStep), 0, false);
            case 2:
                var current = Decode<Snapshot>(bytes);
                if (!Valid(current.checkpoint, current.nightTrailStep) || current.inventoryMask < 0 || (current.inventoryMask & ~31) != 0)
                    throw new SerializationException("Invalid checkpoint, clue index, or inventory mask");
                return new SaveState(new Progress((CheckpointId)current.checkpoint, current.nightTrailStep), current.inventoryMask, current.chapterTwoUnlocked);
            case 3:
                var latest = Decode<Snapshot>(bytes);
                if (!Valid(latest.checkpoint, latest.nightTrailStep) || latest.inventoryMask < 0 || (latest.inventoryMask & ~31) != 0)
                    throw new SerializationException("Invalid checkpoint or inventory mask");
                return new SaveState(new Progress((CheckpointId)latest.checkpoint, latest.nightTrailStep), latest.inventoryMask, latest.chapterTwoUnlocked, latest.chapterTwoCompleted);
            case 4:
                var v4 = Decode<Snapshot>(bytes);
                if (!Valid(v4.checkpoint, v4.nightTrailStep) || v4.inventoryMask < 0 || (v4.inventoryMask & ~InventoryMaskLimit) != 0)
                    throw new SerializationException("Invalid checkpoint or inventory mask");
                return new SaveState(new Progress((CheckpointId)v4.checkpoint, v4.nightTrailStep), v4.inventoryMask, v4.chapterTwoUnlocked, v4.chapterTwoCompleted);
            default:
                throw new SerializationException("Unknown checkpoint schema");
        }
    }

    public SaveState LoadState(Func<Progress> legacy)
        => LoadState(legacy, 0, false);

    public SaveState LoadState(Func<Progress> legacy, Func<(int inventoryMask, bool chapterTwoUnlocked)> legacyExtras)
    {
        return LoadState(legacy, legacyExtras());
    }

    SaveState LoadState(Func<Progress> legacy, (int inventoryMask, bool chapterTwoUnlocked) extras)
        => LoadState(legacy, extras.inventoryMask, extras.chapterTwoUnlocked);

    public SaveState LoadState(Func<Progress> legacy, int legacyInventoryMask, bool legacyChapterTwoUnlocked)
    {
        primaryValid = false;
        bool found = false;
        foreach (string file in new[] { path, path + ".bak" })
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(file);
                found = true;
                var progress = Migrate(bytes);
                primaryValid = file == path;
                return progress;
            }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
            catch (Exception e) when (e is SerializationException || e is XmlException ||
                                      e is FormatException || e is OverflowException)
            {
                warn($"Cannot decode {file}. {e.Message}");
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                found = true;
                readOnly = true;
                warn($"Cannot read {file}. Saving disabled. {e.Message}");
            }
        }
        if (found) return default;
        var imported = legacy();
        if (imported.Checkpoint != CheckpointId.Cleared) TrySave(imported);
        return new SaveState(imported, legacyInventoryMask & InventoryMaskLimit, legacyChapterTwoUnlocked);
    }

    public Progress Load(Func<Progress> legacy) => LoadState(legacy).Progress;

    public bool TrySave(Progress progress)
        => TrySave(new SaveState(progress, 0, false, false));

    public bool TrySave(SaveState state)
    {
        var progress = state.Progress;
        if (readOnly || !Valid((int)progress.Checkpoint, progress.NightTrailStep) || state.InventoryMask < 0 || (state.InventoryMask & ~InventoryMaskLimit) != 0) return false;
        string temp = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var data = new Snapshot {
                schemaVersion = SchemaVersion,
                checkpoint = (int)progress.Checkpoint,
                nightTrailStep = progress.NightTrailStep,
                inventoryMask = state.InventoryMask,
                chapterTwoUnlocked = state.ChapterTwoUnlocked,
                chapterTwoCompleted = state.ChapterTwoCompleted
            };
            using (var stream = File.Create(temp))
            {
                new DataContractJsonSerializer(typeof(Snapshot)).WriteObject(stream, data);
                stream.Flush(true);
            }
            // Never rotate a damaged primary over a recovered backup.
            if (File.Exists(path)) File.Replace(temp, path, primaryValid ? path + ".bak" : null);
            else File.Move(temp, path);
            primaryValid = true;
            return true;
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException ||
                                  e is SerializationException || e is NotSupportedException)
        {
            warn($"Could not save Chapter 1. {e.Message}");
            return false;
        }
    }
}
