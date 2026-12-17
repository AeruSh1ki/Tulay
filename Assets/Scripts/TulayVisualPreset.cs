using UnityEngine;

public partial class TulayGame
{
    bool enhanced, graded;
    Color originalFog, originalAmbient;
    float originalDensity;
    Texture2D grainVignette;

    partial void DrawVisualOption()
    {
        if(ActionButton(375,"Graphics: "+(enhanced?"Pinahusay":"Orihinal")))
        {
            Remember("Visual",enhanced?0:1);
            ConfigureGrade();
        }
    }

    void ReleaseGrade()
    {
        Camera.onPreRender-=GradeCamera;
        Camera.onPostRender-=RestoreGrade;
        RestoreGrade(cam);
        if(grainVignette) Destroy(grainVignette);
        grainVignette=null;
    }

    void ConfigureGrade()
    {
        ReleaseGrade();
        enhanced=Option("Visual");
        if(!enhanced || performance.LowPower) return;
        Camera.onPreRender+=GradeCamera;
        Camera.onPostRender+=RestoreGrade;
        grainVignette=BuildVignette(true);
    }

    void GradeCamera(Camera current)
    {
        if(current!=cam || graded || stage==Stage.Dream || (stage==Stage.Title && !chapterTwo)) return;
        bool dawn=chapterTwo && !night && villageHour==6;
        if(!dawn && !night && (villageHour<=17 || villageHour>=19)) return;
        originalDensity=RenderSettings.fogDensity;
        originalFog=RenderSettings.fogColor;
        originalAmbient=RenderSettings.ambientLight;
        graded=true;
        float strength=dawn || night ? 1 : 1-Mathf.Abs(villageHour-18);
        Color tint=dawn?new Color(.51f,.49f,.52f):night?new Color(.08f,.15f,.21f):new Color(.79f,.51f,.33f);
        RenderSettings.fogColor=Color.Lerp(originalFog,tint,.18f*strength);
        RenderSettings.fogDensity=originalDensity*Mathf.Lerp(1,dawn?1.06f:night ? .94f:1.04f,strength);
        RenderSettings.ambientLight=originalAmbient*(night ? .95f:1f);
    }

    void RestoreGrade(Camera current)
    {
        if(!graded || current!=cam) return;
        RenderSettings.fogDensity=originalDensity;
        RenderSettings.fogColor=originalFog;
        RenderSettings.ambientLight=originalAmbient;
        graded=false;
    }
}
