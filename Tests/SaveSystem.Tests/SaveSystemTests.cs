using System;
using System.IO;
using NUnit.Framework;

public class SaveSystemTests
{
    string dir = null!;
    string FilePath => Path.Combine(dir, "chapter1.json");
    string BackupPath => FilePath + ".bak";

    [SetUp] public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "tulay-save-" + Guid.NewGuid());
    [TearDown] public void TearDown() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    SaveSystem System(Action<string>? warning = null) => new(dir, 3, warning ?? (_ => { }));
    void Write(string path, string json) { Directory.CreateDirectory(dir); File.WriteAllText(path, json); }
    const string Johann = "{\"schemaVersion\":1,\"checkpoint\":2,\"nightTrailStep\":0}";
    const string Home3 = "{\"schemaVersion\":1,\"checkpoint\":3,\"nightTrailStep\":3}";

    [Test] public void A_JohannRoundTrips() { Assert.That(System().TrySave(new(CheckpointId.Johann, 0))); Assert.That(System().Load(() => default).Checkpoint, Is.EqualTo(CheckpointId.Johann)); }
    [Test] public void B_HomeKeepsTrailStep() { Assert.That(System().TrySave(new(CheckpointId.Home, 3))); var p=System().Load(() => default); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(p.NightTrailStep,Is.EqualTo(3)); }
    [Test] public void C_NonHomeStepNormalizes() { var p=new Progress(CheckpointId.Johann, 2); Assert.That(p.NightTrailStep,Is.EqualTo(0)); }
    [Test] public void D_ClearedHasNoCheckpoint() { Assert.That(System().TrySave(new(CheckpointId.Cleared,0))); Assert.That(System().Load(() => new(CheckpointId.Arrival,0)).Checkpoint,Is.EqualTo(CheckpointId.Cleared)); }
    [Test] public void E_CorruptPrimaryUsesBackupAndWarns() { Write(BackupPath,Johann); Write(FilePath,"garbage"); var warnings=0; var p=System(_=>warnings++).Load(() => default); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Johann)); Assert.That(warnings,Is.GreaterThan(0)); }
    [Test] public void F_CorruptBothDefaultsAndSkipsLegacy() { Write(FilePath,"bad"); Write(BackupPath,"bad"); var called=false; var p=System(_=>{}).Load(() => {called=true;return new(CheckpointId.Arrival,0);}); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Cleared)); Assert.That(called,Is.False); }
    [Test] public void G_LegacyImportsAndWrites() { var p=System().Load(() => new(CheckpointId.Arrival,0)); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Arrival)); Assert.That(File.Exists(FilePath)); }
    [Test] public void H_NewSchemaIsReadOnlyAndPreservesFile() { var json="{\"schemaVersion\":99,\"checkpoint\":2,\"nightTrailStep\":0}"; Write(FilePath,json); var s=System(_=>{}); s.Load(() => default); Assert.That(s.TrySave(new(CheckpointId.Arrival,0)),Is.False); Assert.That(File.ReadAllText(FilePath),Is.EqualTo(json)); }
    [Test] public void I_InvalidValuesAreRejected() { Assert.That(System().TrySave(new((CheckpointId)99,0)),Is.False); Assert.That(System().TrySave(new(CheckpointId.Home,4)),Is.False); Write(FilePath,"{\"schemaVersion\":1,\"checkpoint\":2,\"nightTrailStep\":1}"); Assert.That(System(_=>{}).Load(() => default).Checkpoint,Is.EqualTo(CheckpointId.Cleared)); }
    [Test] public void J_RecoveryDoesNotRotateDamagedPrimary() { Write(BackupPath,Johann); Write(FilePath,"bad"); var s=System(_=>{}); Assert.That(s.Load(() => default).Checkpoint,Is.EqualTo(CheckpointId.Johann)); Assert.That(s.TrySave(new(CheckpointId.Home,1))); Assert.That(File.ReadAllText(BackupPath),Is.EqualTo(Johann)); }
    [Test] public void K_LockedFileReturnsFalse() { Directory.CreateDirectory(dir); using var lockFile=new FileStream(FilePath,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None); Assert.That(System(_=>{}).TrySave(new(CheckpointId.Arrival,0)),Is.False); }
}
