using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using UnityEngine.Profiling;

public partial class TulayGame
{
    bool metricsVisible;
    string metricsText="", metricsPath;
    int sampleFrames;
    float sampleSeconds;

    void UpdateMetrics()
    {
        if(Input.GetKeyDown(KeyCode.F3))
        {
            metricsVisible=!metricsVisible;
            metricsPath=null;
            sampleFrames=0;
            sampleSeconds=0;
            metricsText="";
        }
        if(!metricsVisible) return;
        if(Input.GetKeyDown(KeyCode.F4))
        {
            if(metricsPath!=null) metricsPath=null;
            else WriteMetrics("utc,fps,frame_ms,unity_allocated_mib,quality",true);
        }
        sampleFrames++;
        sampleSeconds+=Time.unscaledDeltaTime;
        if(sampleSeconds<1f) return;
        float fps=sampleFrames/sampleSeconds;
        float ms=1000f/fps;
        float memory=Profiler.GetTotalAllocatedMemoryLong()/1048576f;
        metricsText=$"{fps:F1} FPS   {ms:F2} ms   Unity {memory:F1} MiB   {ModeName}";
        if(metricsPath!=null)
            WriteMetrics(string.Format(CultureInfo.InvariantCulture,"{0:O},{1:F1},{2:F2},{3:F1},{4}",DateTime.UtcNow,fps,ms,memory,ModeName),false);
        sampleFrames=0;
        sampleSeconds=0;
    }

    void WriteMetrics(string row,bool start)
    {
        try
        {
            if(start) metricsPath=Path.Combine(Application.persistentDataPath,"Tulay-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff",CultureInfo.InvariantCulture)+".csv");
            File.AppendAllText(metricsPath,row+Environment.NewLine);
        }
        catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
        {
            metricsPath=null;
            Debug.LogWarning("CSV logging stopped: "+ex.Message);
        }
    }

    void DrawMetrics()
    {
        GUI.Box(new Rect(540,8,720,34),metricsText+(metricsPath==null?"   F4: Start CSV":"   F4: Stop CSV"));
    }
}
