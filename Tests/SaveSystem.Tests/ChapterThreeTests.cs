using System;
using System.IO;
using NUnit.Framework;

public class ChapterThreeTests
{
    [TestCase(0), TestCase(3), TestCase(5), TestCase(7)]
    public void MigrationMilestonesAndReplay(int point)
    {
        var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
        try
        {
            File.WriteAllText(Path.Combine(dir,"chapter1.json"),
                "{\"schemaVersion\":5,\"checkpoint\":3,\"nightTrailStep\":3,\"inventoryMask\":31,\"chapterTwoUnlocked\":true,\"chapterTwoCompleted\":true,\"photoMask\":32769}");
            SaveSystem Open()=>new SaveSystem(dir,3,_=>{});
            var save=Open();
            var old=save.LoadState(()=>default);
            Assert.That(old.PhotoMask,Is.EqualTo(32769));
            Assert.That(old.ThirdCheckpoint,Is.Zero);
            Assert.That(old.ChapterThreeCompleted,Is.False);
            Assert.That(save.TrySave(new SaveState(old.Progress,63,true,true,old.PhotoMask,4)),Is.False);
            Assert.That(save.TrySave(new SaveState(old.Progress,63,true,true,old.PhotoMask,point,true)));
            Assert.That(save.TrySave(old.Progress));
            var loaded=Open().LoadState(()=>default);
            Assert.That(loaded.ThirdCheckpoint,Is.EqualTo(point));
            Assert.That(loaded.PhotoMask,Is.EqualTo(32769));
            Assert.That(save.TrySave(loaded.RestartThird()));
            var replay=Open().LoadState(()=>default);
            Assert.That(replay.PhotoMask,Is.Zero);
            Assert.That(replay.ThirdCheckpoint,Is.Zero);
            Assert.That(replay.InventoryMask,Is.EqualTo(63));
            Assert.That(replay.Progress.Checkpoint,Is.EqualTo(CheckpointId.Home));
            Assert.That(replay.Progress.NightTrailStep,Is.EqualTo(3));
            Assert.That(replay.ChapterTwoUnlocked && replay.ChapterTwoCompleted && replay.ChapterThreeCompleted);
        }
        finally { Directory.Delete(dir,true); }
    }

    [Test] public void OrderAndGates()
    {
        for(int i=0;i<7;i++)
        {
            Assert.That(ChapterThree.CanAdvance(i,i,3,63,1,true,true,true));
            Assert.That(ChapterThree.CanAdvance(i,i+1,3,63,1,true,true,true),Is.False);
        }
        Assert.That(ChapterThree.CanAdvance(2,2,2,63,1,true,true,true),Is.False);
        Assert.That(ChapterThree.CanAdvance(3,3,3,63,0,true,true,true),Is.False);
        Assert.That(ChapterThree.CanAdvance(4,4,3,63,1,false,true,true),Is.False);
        foreach(int missing in new[]{8,16,32})
            Assert.That(ChapterThree.CanAdvance(5,5,3,63^missing,1,true,true,true),Is.False);
        Assert.That(ChapterThree.CanAdvance(5,5,3,63,1,true,false,true),Is.False);
        Assert.That(ChapterThree.CanAdvance(6,6,3,63,1,true,true,false),Is.False);
    }
}
