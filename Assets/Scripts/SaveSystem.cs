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

public static class Photograph
{
    public const int Limit = 0xffff;
    public static bool Available(int? id, int mask) =>
        id.HasValue && id.Value >= 0 && id.Value < 16 && (mask & (1 << id.Value)) == 0;
}

public static class ChapterThree
{
    public static bool Valid(int point) => point==0 || point==3 || point==5 || point==7;
    public static bool CanAdvance(int step,int objective,int knocks,int items,int photos,bool rode,bool light,bool silent)
    {
        if(step!=objective || step<0 || step>=7) return false;
        if(step==2) return knocks==3 && silent;
        if(step==3 || step==5)
            return (photos&1)!=0 && (items&56)==56 && (step!=5 || light);
        if(step==4) return rode;
        return step!=6 || silent;
    }
}

public readonly struct SaveState
{
    public Progress Progress { get; }
    public int InventoryMask { get; }
    public bool ChapterTwoUnlocked { get; }
    public bool ChapterTwoCompleted { get; }
    public int ThirdCheckpoint { get; }
    public bool ChapterThreeCompleted { get; }
    public SaveState RestartThird() => new SaveState(Progress,InventoryMask,ChapterTwoUnlocked,ChapterTwoCompleted,0,0,ChapterThreeCompleted);
    public int PhotoMask { get; }
    public SaveState(Progress progress, int inventoryMask, bool chapterTwoUnlocked, bool chapterTwoCompleted=false, int photoMask=0, int thirdCheckpoint=0, bool chapterThreeCompleted=false)
    {
        Progress = progress;
        ThirdCheckpoint = thirdCheckpoint;
        ChapterThreeCompleted = chapterThreeCompleted;
        PhotoMask = photoMask;
        InventoryMask = inventoryMask;
        ChapterTwoUnlocked = chapterTwoUnlocked;
        ChapterTwoCompleted = chapterTwoCompleted;
    }
}

public sealed class SaveSystem
{
    const int SchemaVersion = 6;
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
        [DataMember] public int photoMask;
        [DataMember] public int thirdCheckpoint;
        [DataMember] public bool chapterThreeCompleted;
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
            case 6:
            case 5:
            case 4:
                var v4 = Decode<Snapshot>(bytes);
                if (version == 6 && !ChapterThree.Valid(v4.thirdCheckpoint)) throw new SerializationException("Invalid Chapter III checkpoint");
                if (version >= 5 && (v4.photoMask & ~Photograph.Limit) != 0) throw new SerializationException("Invalid photo flags");
                if (!Valid(v4.checkpoint, v4.nightTrailStep) || v4.inventoryMask < 0 || (v4.inventoryMask & ~InventoryMaskLimit) != 0)
                    throw new SerializationException("Invalid checkpoint or inventory mask");
                return new SaveState(new Progress((CheckpointId)v4.checkpoint, v4.nightTrailStep), v4.inventoryMask, v4.chapterTwoUnlocked, v4.chapterTwoCompleted, version >= 5 ? v4.photoMask : 0,
                    version == 6 ? v4.thirdCheckpoint : 0, version == 6 && v4.chapterThreeCompleted);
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
        var state = new SaveState(imported, legacyInventoryMask & InventoryMaskLimit, legacyChapterTwoUnlocked);
        if (imported.Checkpoint != CheckpointId.Cleared) TrySave(state);
        return state;
    }

    public Progress Load(Func<Progress> legacy) => LoadState(legacy).Progress;

    public bool TrySave(Progress progress)
    {
        var prior = LoadState(() => default);
        return TrySave(new SaveState(progress, prior.InventoryMask, prior.ChapterTwoUnlocked, prior.ChapterTwoCompleted, prior.PhotoMask, prior.ThirdCheckpoint, prior.ChapterThreeCompleted));
    }

    public bool TrySave(SaveState state)
    {
        var progress = state.Progress;
        if (!ChapterThree.Valid(state.ThirdCheckpoint) || (state.PhotoMask & ~Photograph.Limit) != 0 || readOnly || !Valid((int)progress.Checkpoint, progress.NightTrailStep) || state.InventoryMask < 0 || (state.InventoryMask & ~InventoryMaskLimit) != 0) return false;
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
                thirdCheckpoint = state.ThirdCheckpoint,
                chapterThreeCompleted = state.ChapterThreeCompleted,
                photoMask = state.PhotoMask,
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
