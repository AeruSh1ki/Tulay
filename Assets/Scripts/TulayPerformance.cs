using UnityEngine;

// Controls the inexpensive rendering options for the Built-in Render Pipeline.
public sealed class TulayPerformance : MonoBehaviour
{
    const string Preference = "Tulay.LowPower";
    public bool LowPower { get; private set; }
    Renderer[] details;
    float[] distances;
    GameObject rice;
    Transform observer;
    float nextUpdate;

    public void Initialize(GameObject environment, Transform cameraTransform)
    {
        observer = cameraTransform;
        var renderers = environment.GetComponentsInChildren<Renderer>(true);
        var list = new System.Collections.Generic.List<Renderer>();
        var limits = new System.Collections.Generic.List<float>();
        foreach (var renderer in renderers)
        {
            if (renderer.gameObject.name == "Rice plants")
            {
                rice = renderer.gameObject;
                continue;
            }
            // Preserve large structures and terrain at every distance.
            float size = renderer.bounds.size.magnitude;
            if (size < 3f)
            {
                list.Add(renderer);
                limits.Add(size < 1f ? 30f : 55f);
            }
        }
        details = list.ToArray();
        distances = limits.ToArray();
        Apply(PlayerPrefs.GetInt(Preference, 1) == 1);
    }

    public void Toggle()
    {
        Apply(!LowPower);
        PlayerPrefs.SetInt(Preference, LowPower ? 1 : 0);
        PlayerPrefs.Save();
    }

    void Apply(bool low)
    {
        LowPower = low;
        int index = System.Array.IndexOf(QualitySettings.names, low ? "Very Low" : "Medium");
        if (index >= 0) QualitySettings.SetQualityLevel(index, true);
        QualitySettings.shadows = low ? ShadowQuality.Disable : ShadowQuality.HardOnly;
        QualitySettings.pixelLightCount = low ? 0 : 2;
        QualitySettings.shadowDistance = low ? 0f : 30f;
        QualitySettings.shadowCascades = 0;
        QualitySettings.antiAliasing = 0;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = low ? 30 : 60;
        if (rice != null) rice.SetActive(!low);
        UpdateDetails();
    }

    void Update()
    {
        if (Time.unscaledTime >= nextUpdate)
        {
            nextUpdate = Time.unscaledTime + 0.75f;
            UpdateDetails();
        }
    }

    void UpdateDetails()
    {
        if (details == null || observer == null) return;
        Vector3 position = observer.position;
        for (int i = 0; i < details.Length; i++)
        {
            var r = details[i];
            if (r == null) continue;
            r.forceRenderingOff = LowPower &&
                (r.bounds.center - position).sqrMagnitude > distances[i] * distances[i];
        }
    }
}
