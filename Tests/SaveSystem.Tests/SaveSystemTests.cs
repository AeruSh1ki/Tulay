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

    [Test] public void A_JohannRoundTrips() { Assert.That(System().TrySave(new Progress(CheckpointId.Johann, 0))); Assert.That(System().Load(() => default).Checkpoint, Is.EqualTo(CheckpointId.Johann)); }
    [Test] public void B_HomeKeepsTrailStep() { Assert.That(System().TrySave(new Progress(CheckpointId.Home, 3))); var p=System().Load(() => default); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(p.NightTrailStep,Is.EqualTo(3)); }
    [Test] public void C_NonHomeStepNormalizes() { var p=new Progress(CheckpointId.Johann, 2); Assert.That(p.NightTrailStep,Is.EqualTo(0)); }
    [Test] public void D_ClearedHasNoCheckpoint() { Assert.That(System().TrySave(new Progress(CheckpointId.Cleared,0))); Assert.That(System().Load(() => new(CheckpointId.Arrival,0)).Checkpoint,Is.EqualTo(CheckpointId.Cleared)); }
    [Test] public void E_CorruptPrimaryUsesBackupAndWarns() { Write(BackupPath,Johann); Write(FilePath,"garbage"); var warnings=0; var p=System(_=>warnings++).Load(() => default); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Johann)); Assert.That(warnings,Is.GreaterThan(0)); }
    [Test] public void F_CorruptBothDefaultsAndSkipsLegacy() { Write(FilePath,"bad"); Write(BackupPath,"bad"); var called=false; var p=System(_=>{}).Load(() => {called=true;return new(CheckpointId.Arrival,0);}); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Cleared)); Assert.That(called,Is.False); }
    [Test] public void G_LegacyImportsAndWrites() { var p=System().Load(() => new(CheckpointId.Arrival,0)); Assert.That(p.Checkpoint,Is.EqualTo(CheckpointId.Arrival)); Assert.That(File.Exists(FilePath)); }
    [Test] public void H_NewSchemaIsReadOnlyAndPreservesFile() { var json="{\"schemaVersion\":99,\"checkpoint\":2,\"nightTrailStep\":0}"; Write(FilePath,json); var s=System(_=>{}); s.Load(() => default); Assert.That(s.TrySave(new Progress(CheckpointId.Arrival,0)),Is.False); Assert.That(File.ReadAllText(FilePath),Is.EqualTo(json)); }
    [Test] public void I_InvalidValuesAreRejected() { Assert.That(System().TrySave(new Progress((CheckpointId)99,0)),Is.False); Assert.That(System().TrySave(new Progress(CheckpointId.Home,4)),Is.False); Write(FilePath,"{\"schemaVersion\":1,\"checkpoint\":2,\"nightTrailStep\":1}"); Assert.That(System(_=>{}).Load(() => default).Checkpoint,Is.EqualTo(CheckpointId.Cleared)); }
    [Test] public void J_RecoveryDoesNotRotateDamagedPrimary() { Write(BackupPath,Johann); Write(FilePath,"bad"); var s=System(_=>{}); Assert.That(s.Load(() => default).Checkpoint,Is.EqualTo(CheckpointId.Johann)); Assert.That(s.TrySave(new Progress(CheckpointId.Home,1))); Assert.That(File.ReadAllText(BackupPath),Is.EqualTo(Johann)); }
    [Test] public void K_LockedFileReturnsFalse() { if(!OperatingSystem.IsWindows()) Assert.Ignore("FileShare.None replacement semantics are Windows-specific; Linux permits the atomic replace."); Directory.CreateDirectory(dir); using var lockFile=new FileStream(FilePath,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None); Assert.That(System(_=>{}).TrySave(new Progress(CheckpointId.Arrival,0)),Is.False); }
    [Test] public void L_V1MigratesWithEmptyInventoryAndChapterTwoLocked() { Write(FilePath,Johann); var state=System().LoadState(() => default); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Johann)); Assert.That(state.InventoryMask,Is.EqualTo(0)); Assert.That(state.ChapterTwoUnlocked,Is.False); }
    [Test] public void M_V2CorruptPrimaryRecoversV2Backup() { var saved=new SaveState(new Progress(CheckpointId.Home,2),13,true); var s=System(); Assert.That(s.TrySave(saved)); Assert.That(s.TrySave(saved)); File.WriteAllText(FilePath,"garbage"); var state=System(_=>{}).LoadState(() => default); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(state.Progress.NightTrailStep,Is.EqualTo(2)); Assert.That(state.InventoryMask,Is.EqualTo(13)); Assert.That(state.ChapterTwoUnlocked,Is.True); }
    [Test] public void N_UnlockSurvivesLaterSaves() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Johann,0),7,true))); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Johann,0),15,true))); var state=System().LoadState(() => default); Assert.That(state.ChapterTwoUnlocked,Is.True); Assert.That(state.InventoryMask,Is.EqualTo(15)); }
    [Test] public void O_PersistingInventoryKeepsCheckpointAndTrail() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Home,3),7,false))); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Home,3),15,false))); var state=System().LoadState(() => default); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(state.Progress.NightTrailStep,Is.EqualTo(3)); }
    [Test] public void P_ClearedCheckpointCanKeepInventoryAndUnlock() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Cleared,0),31,true))); var state=System().LoadState(() => new(CheckpointId.Arrival,0)); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Cleared)); Assert.That(state.InventoryMask,Is.EqualTo(31)); Assert.That(state.ChapterTwoUnlocked,Is.True); }
    [Test] public void Q_ChapterTwoCompletedSurvivesLaterSavesAndReplayStateIsIndependent() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Cleared,0),7,true,true))); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Cleared,0),15,true,true))); var state=System().LoadState(() => default); Assert.That(state.ChapterTwoCompleted,Is.True); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Cleared)); }
    [Test] public void R_V2MigratesChapterTwoCompletedFalse() { Write(FilePath,"{\"schemaVersion\":2,\"checkpoint\":0,\"nightTrailStep\":0,\"inventoryMask\":7,\"chapterTwoUnlocked\":true}"); var state=System().LoadState(() => default); Assert.That(state.ChapterTwoCompleted,Is.False); }
    [Test] public void S_CheckpointSequencePreservesChapterTwoCompletion() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Johann,0),7,true,true))); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Home,2),7,true,true))); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Cleared,0),7,true,true))); var state=System().LoadState(() => default); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Cleared)); Assert.That(state.ChapterTwoCompleted,Is.True); }
    [Test] public void T_V3MigratesItemsAndFlagsWithoutChangingThem() { Write(FilePath,"{\"schemaVersion\":3,\"checkpoint\":3,\"nightTrailStep\":2,\"inventoryMask\":31,\"chapterTwoUnlocked\":true,\"chapterTwoCompleted\":true}"); var state=System().LoadState(() => default); Assert.That(state.InventoryMask,Is.EqualTo(31)); Assert.That(state.ChapterTwoUnlocked,Is.True); Assert.That(state.ChapterTwoCompleted,Is.True); }
    [Test] public void U_V4AcceptsTwelveItemMask() { var s=System(); Assert.That(s.TrySave(new SaveState(new Progress(CheckpointId.Home,1),1<<11,true,true))); var state=s.LoadState(() => default); Assert.That(state.InventoryMask,Is.EqualTo(1<<11)); }
    [Test] public void V_InventoryOnlyV4SavePreservesProgressAndFlags() { var s=System(); var before=new SaveState(new Progress(CheckpointId.Home,3),7,true,true); Assert.That(s.TrySave(before)); Assert.That(s.TrySave(new SaveState(before.Progress,1<<5,before.ChapterTwoUnlocked,before.ChapterTwoCompleted))); var state=s.LoadState(() => default); Assert.That(state.Progress.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(state.Progress.NightTrailStep,Is.EqualTo(3)); Assert.That(state.ChapterTwoUnlocked,Is.True); Assert.That(state.ChapterTwoCompleted,Is.True); }

    [TestCase(null), TestCase(-1), TestCase(16)]
    public void NoValidMark(int? id) => Assert.That(Photograph.Available(id,0),Is.False);

    [Test] public void PhotosRoundTrip()
    {
        Write(FilePath,Home3.Replace("Version\":1","Version\":4"));
        var save=System();
        var old=save.LoadState(()=>default);
        Assert.That(old.PhotoMask,Is.Zero);
        Assert.That(Photograph.Available(15,0));
        Assert.That(save.TrySave(new SaveState(old.Progress,39,true,true,65536)),Is.False);
        Assert.That(save.TrySave(new SaveState(old.Progress,39,true,true,32769)));
        Assert.That(save.TrySave(old.Progress));
        var state=System().LoadState(()=>default);
        Assert.That(state.Progress.NightTrailStep,Is.EqualTo(3));
        Assert.That(state.InventoryMask,Is.EqualTo(39));
        Assert.That(state.ChapterTwoUnlocked && state.ChapterTwoCompleted);
        Assert.That(state.PhotoMask,Is.EqualTo(32769));
        Assert.That(Photograph.Available(15,state.PhotoMask),Is.False);
    }
}

