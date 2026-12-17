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

public sealed class SaveSystem
{
    const int SchemaVersion = 1;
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

    Progress Migrate(byte[] bytes)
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
                return new Progress((CheckpointId)data.checkpoint, data.nightTrailStep);
            default:
                throw new SerializationException("Unknown checkpoint schema");
        }
    }

    public Progress Load(Func<Progress> legacy)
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
        return imported;
    }

    public bool TrySave(Progress progress)
    {
        if (readOnly || !Valid((int)progress.Checkpoint, progress.NightTrailStep)) return false;
        string temp = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var data = new Snapshot {
                schemaVersion = SchemaVersion,
                checkpoint = (int)progress.Checkpoint,
                nightTrailStep = progress.NightTrailStep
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
