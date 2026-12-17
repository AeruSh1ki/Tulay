using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class TulayPhotoMark : MonoBehaviour
{
    [UnityEngine.Range(0,15)] public int id;
    internal static int ActiveCount { get; private set; }
    void OnEnable() => ActiveCount++;
    void OnDisable() => ActiveCount--;
    public const float Range = 3f;
    public const string Prompt = "Kunan ng larawan ang marka";
}

public partial class TulayGame
{
    // Pickup priority, after store and before loose items.
    TulayPhotoMark QueryPhotograph()
    {
        if (TulayPhotoMark.ActiveCount==0 || HidingActive || riding || paused || cinematic || talking || mapOpen || inventoryOpen) return null;
        foreach (var mark in FindObjectsByType<TulayPhotoMark>(FindObjectsSortMode.None))
            if (mark.isActiveAndEnabled && Photograph.Available(mark.id,photoMask)
                && LookingAt(mark.GetComponent<BoxCollider>(),TulayPhotoMark.Range)) return mark;
        return null;
    }

    void ExecutePhotograph(TulayPhotoMark mark)
    {
        if (!mark || !Photograph.Available(mark.id,photoMask)) return;
        photoMask |= 1 << mark.id;
        PersistState();
    }

    bool HandlePhotograph()
    {
        var mark=QueryPhotograph();
        if (!mark) return false;
        offerMeal=false;
        prompt=TulayPhotoMark.Prompt;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)) ExecutePhotograph(mark);
        return true;
    }
}
