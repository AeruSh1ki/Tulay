using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class Chapter1SmokeTests
{
    [UnityTest]
    public IEnumerator Chapter1ReachesInteractiveStateWithoutExceptions()
    {
        LogAssert.ignoreFailingMessages = false;
        yield return SceneManager.LoadSceneAsync("Chapter1", LoadSceneMode.Single);
        yield return null;
        yield return new WaitForSeconds(1f);
        Assert.That(Object.FindObjectOfType<TulayGame>(), Is.Not.Null);
        LogAssert.NoUnexpectedReceived();
    }
}
