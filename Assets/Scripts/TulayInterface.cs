using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public partial class TulayGame
{
    // Coordinates use a centred 1280 x 720 safe area. Full-screen layers extend
    // into the extra space on wider or taller displays without stretching the text.
    static readonly Color Ink = new(.033f,.055f,.06f,.91f);
    static readonly Color Brass = new(.90f,.71f,.435f);
    static readonly Color Paper = new(.957f,.92f,.829f);
    static readonly Color Muted = new(.754f,.761f,.696f);
    static readonly Color Rule = new(.76f,.64f,.43f,.49f);
    static readonly Color Overlay = new(.02f,.04f,.046f,.90f);
    GUIStyle titleStyle, itemStyle, bodyStyle, taskStyle, caption, tagStyle, keyCap;
    Font serif;
    Texture2D vignette;
    Rect canvas;

    void PrepareInterface()
    {
        serif=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},32);
        GUIStyle Face(int size,Color color,TextAnchor align,bool decorative=false,bool bold=false)
        {
            var style=new GUIStyle(GUI.skin.label) {
                alignment=align, fontSize=size, wordWrap=true, padding=new RectOffset(),
                fontStyle=bold ? FontStyle.Bold : FontStyle.Normal
            };
            if(decorative && serif!=null) style.font=serif;
            style.normal.textColor=color;
            return style;
        }
        titleStyle=Face(49,Paper,TextAnchor.MiddleCenter,true);
        itemStyle=Face(32,Paper,TextAnchor.MiddleCenter,true);
        taskStyle=Face(21,Paper,TextAnchor.MiddleLeft);
        bodyStyle=Face(24,Paper,TextAnchor.UpperLeft);
        caption=Face(16,Muted,TextAnchor.MiddleCenter);
        tagStyle=Face(15,Brass,TextAnchor.MiddleLeft,false,true);
        keyCap=Face(15,Paper,TextAnchor.MiddleCenter,false,true);

        vignette=BuildVignette(false);
    }

    static Texture2D BuildVignette(bool grain)
    {
        int n=grain?768:64;
        var noise=grain?new System.Random(331):null;
        var vignette=new Texture2D(n,n,TextureFormat.RGBA32,false) {wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[n*n];
        for(int y=0;y<n;y++) for(int x=0;x<n;x++)
        {
            float half=n*.5f;
            float dx=(x-(half-.5f))/half,dy=(y-(half-.5f))/half;
            float falloff=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,1.8f,dx*dx+dy*dy));
            pixels[y*n+x]=grain ? new Color(.006f,.014f,.024f,falloff*.74f+(float)noise.NextDouble()*.018f) : new Color(0,.012f,.015f,falloff*.71f);
        }
        vignette.SetPixels32(pixels);
        vignette.Apply(false,true);
        return vignette;
    }

    static void Panel(Rect r, Color c)
    {
        var old=GUI.color;
        GUI.color=c;
        GUI.DrawTexture(r,Texture2D.whiteTexture);
        GUI.color=old;
    }

    static void Diamond(float x,float y,float radius,Color c)
    {
        var previous=GUI.matrix;
        GUI.matrix=previous*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,45),Vector3.one);
        Panel(new Rect(-radius,-radius,radius*2,radius*2),c);
        GUI.matrix=previous;
    }

    void ChapterLabel(float y,string text)
    {
        Panel(new Rect(425,y+14,95,1),Rule);
        Panel(new Rect(760,y+14,95,1),Rule);
        Diamond(523,y+14,3,Brass);
        Diamond(757,y+14,3,Brass);
        GUI.Label(new Rect(530,y,220,28),text,keyCap);
    }

    bool ActionButton(float y,string label,bool primary=false,float x=480,float width=320)
    {
        var r=new Rect(x,y,width,45);
        bool hover=r.Contains(Event.current.mousePosition);
        var fillColor=primary?(hover?Paper:Brass):(hover?new Color(.23f,.22f,.17f,.97f):Ink);
        Panel(r,fillColor);
        Panel(new Rect(x,y+44,width,1),primary?Paper:Rule);
        var old=keyCap.normal.textColor;
        keyCap.normal.textColor=primary?new Color(.08f,.063f,.05f):hover?Brass:Paper;
        GUI.Label(r,label,keyCap);
        keyCap.normal.textColor=old;
        bool pressed=GUI.Button(r,GUIContent.none,GUIStyle.none);
        if(pressed) MenuClick();
        return pressed;
    }

    string ModeName => performance.LowPower ? "Grapika  /  Mababa" : "Grapika  /  Balanse";

    void DrawTitle()
    {
        Panel(canvas,Color.black);
        if(titleArt!=null)
        {
            // Keep the entire wordmark even on ultrawide screens.
            GUI.DrawTexture(new Rect(0,0,1280,720),titleArt,ScaleMode.ScaleToFit);
            GUI.DrawTexture(canvas,vignette);
        }
        else GUI.Label(new Rect(0,112,1280,112),"T U L A Y",titleStyle);
        ChapterLabel(317,"K A B A N A T A    I");
        GUI.Label(new Rect(0,342,1280,70),"Pag-uwi",titleStyle);
        if(confirmNew)
        {
            GUI.Label(new Rect(310,417,660,40),"Palitan ang naunang laro?",keyCap);
            if(ActionButton(472,"OO, SIMULAN",true)) BeginChapter(false);
            if(ActionButton(525,"Bumalik")) confirmNew=false;
        }
        else
        {
            bool resume=HasCheckpoint;
            if(ActionButton(436,resume?"ITULOY ANG LARO":"SIMULAN",true)) BeginChapter(resume);
            if(resume && ActionButton(490,"Bagong laro")) confirmNew=true;
            if(ActionButton(resume?544:490,ModeName)) TogglePerformance();
            if(chapterTwoUnlocked &&
                ActionButton(599,"KABANATA II",false,chapterTwoCompleted?310:480)) StartCoroutine(StartChapterTwo());
            if(chapterTwoCompleted && ActionButton(599,"KABANATA III",false,650)) StartCoroutine(StartThird());
        }
        Panel(new Rect(0,644,1280,76),new Color(.018f,.032f,.035f,.76f));
        GUI.Label(new Rect(0,651,1280,50),
            "WASD   Lakad      Space   Talon      Mouse   Tingin        E   Gamitin        Tab   Bag        M   Mapa        F   Ilaw        Esc   Pahinga",caption);
    }

    float SettingRow(float y,string label,float value,float min=0,float max=1)
    {
        GUI.Label(new Rect(377,y,202,30),label,tagStyle);
        float adjusted=GUI.HorizontalSlider(new Rect(584,y+10,248,20),value,min,max);
        GUI.Label(new Rect(835,y,79,30),Mathf.RoundToInt(adjusted*100)+"%",keyCap);
        return adjusted;
    }

    void DrawPause()
    {
        Panel(canvas,Overlay);
        ChapterLabel(72,stage==Stage.Third?"KABANATA   III":"KABANATA   I");
        GUI.Label(new Rect(0,105,1280,76),"Pahinga",titleStyle);
        if(ActionButton(213,"ITULOY",true)) SetPaused(false);
        if(ActionButton(269,ModeName)) TogglePerformance();
        if(ActionButton(325,showSettings?"Itago ang mga setting":"Mga setting"))
        {
            showSettings=!showSettings;
            if(!showSettings) PlayerPrefs.Save();
        }
        if(showSettings)
        {
            sensitivity=SettingRow(392,"Bilis ng paglingon",sensitivity,.3f,2f);
            volume=SettingRow(438,"Lahat ng tunog",volume);
            musicVolume=SettingRow(484,"Musika",musicVolume);
            effectsVolume=SettingRow(530,"Mga epekto at gulat",effectsVolume);
            if(GUI.changed)
            {
                ApplyMix();
                PlayerPrefs.SetFloat("Tulay.Sensitivity",sensitivity);
                PlayerPrefs.SetFloat("Tulay.Volume",volume);
                PlayerPrefs.SetFloat(MusicKey,musicVolume);
                PlayerPrefs.SetFloat(EffectsKey,effectsVolume);
            }
        }
        if(ActionButton(showSettings?593:381,"Bumalik sa pamagat"))
        {
            SetPaused(false); Lock(false); SceneManager.LoadScene("Chapter1");
        }
    }

    void DrawInventory()
    {
        Panel(canvas,Overlay);
        if(itemIcons==null) itemIcons=TulayInventoryIcons.Create();
        GUI.DrawTexture(new Rect(81,65,73,73),itemIcons[5],ScaleMode.ScaleToFit);
        GUI.Label(new Rect(155,60,270,80),"Bag ni Mark",titleStyle);
        Panel(new Rect(90,151,1100,1),Rule);
        Panel(new Rect(650,191,1,383),Rule);
        GUI.Label(new Rect(96,169,460,32),"MGA GAMIT",tagStyle);
        bool compact=false;
        for(int i=5;i<itemNames.Length;i++) compact|=Owns(i);
        GUI.Label(new Rect(96,compact?568:386,460,32),"MGA PAHIWATIG",tagStyle);
        var visibleIds=new List<int>();
        if(compact) for(int i=0;i<itemNames.Length;i++) visibleIds.Add(i);
        else for(int i=0;i<5;i++) visibleIds.Add(i);
        for(int slotIndex=0;slotIndex<visibleIds.Count;slotIndex++)
        {
            int i=visibleIds[slotIndex];
            bool owned=Owns(i), selected=selectedItem==i;
            float x=compact?96+slotIndex%4*136:96+i%3*178;
            float y=compact?208+slotIndex/4*118:(i<3?208:425);
            float w=compact?126:164, h=compact?108:154;
            var slot=new Rect(x,y,w,h);
            bool hover=owned && slot.Contains(Event.current.mousePosition);
            Panel(slot,selected?new Color(.245f,.20f,.14f):hover?new Color(.16f,.18f,.16f):Ink);
            Panel(new Rect(x,y+h-2,w,selected?3:1),selected?Brass:Rule);
            if(!owned)
            {
                Diamond(x+w/2,y+(compact?45:65),11,Rule);
                Diamond(x+w/2,y+(compact?45:65),8,Ink);
                GUI.Label(new Rect(x,y+(compact?68:106),w,36),"Hindi pa nakita",caption);
                continue;
            }
            int iconIndex=i==WetLedgerFragmentId?WetLedgerIconIndex:i;
            GUI.DrawTexture(new Rect(x+(w-100)/2,y+7,100,100),itemIcons[iconIndex],ScaleMode.ScaleToFit);
            GUI.Label(new Rect(x+2,y+h-48,w-4,36),itemNames[i],keyCap);
            if(GUI.Button(slot,GUIContent.none,GUIStyle.none)) { selectedItem=i; MenuClick(); }
        }
        GUI.Label(new Rect(678,174,512,48),itemNames[selectedItem],itemStyle);
        int selectedIcon=selectedItem==WetLedgerFragmentId?WetLedgerIconIndex:selectedItem;
        GUI.DrawTexture(new Rect(849,232,170,170),itemIcons[selectedIcon],ScaleMode.ScaleToFit);
        GUI.Label(new Rect(722,405,444,106),itemDescriptions[selectedItem],taskStyle);
        if(selectedItem==0)
        {
            if(!night) GUI.Label(new Rect(746,526,376,45),"Magagamit sa gabi.",caption);
            else if(ActionButton(527,flashlightOn?"Patayin ang ilaw":"Buksan ang ilaw",true,777,314))
            {
                flashlightOn=!flashlightOn; ApplyLightingProfile(); SetInventoryOpen(false); Cue();
            }
        }
        if(ActionButton(621,"Isara ang bag    /    Tab")) SetInventoryOpen(false);
    }

    void DrawDialogue()
    {
        Panel(new Rect(154,540,972,141),new Color(.025f,.032f,.03f,.79f));
        Panel(new Rect(154,540,972,1),Rule);
        Diamond(183,562,4,Brass);
        GUI.Label(new Rect(200,544,724,36),speaker.ToUpperInvariant(),tagStyle);
        int normal=bodyStyle.fontSize;
        bodyStyle.fontSize=subtitleSize==0?20:subtitleSize==2?28:normal;
        GUI.Label(new Rect(180,580,916,96),dialogue,bodyStyle);
        bodyStyle.fontSize=normal;
        if(stage!=Stage.Dream && fade<=0)
            GUI.Label(new Rect(911,544,199,36),"E    Magpatuloy",caption);
    }

    void DrawHud()
    {
        bool dinner=stage==Stage.Meal, cousin=stage==Stage.Johann;
        var delta=WalkingGoal-player.transform.position;
        delta.y=0;
        int metres=Mathf.RoundToInt(delta.magnitude);
        string goal=stage==Stage.Visit?"Puntahan sina Lolo at Lola":dinner?"Makisalo sa pamilya":cousin?"Kausapin si Johann":NightTrailGoal;
        if(LeaveRoom) goal="Lumabas ng bahay";
        string place=dinner?"BAHAY NI TITA BEBE":cousin?"SA BAKURAN":"BAHAY NINA LOLO";
        Panel(new Rect(26,26,460,80),Ink);
        Diamond(64,66,18,Rule);
        Diamond(64,66,16,Ink);
        DrawDirection(Vector3.SignedAngle(player.transform.forward,delta,Vector3.up));
        GUI.Label(new Rect(107,36,300,24),place+"     /     "+metres+" m",tagStyle);
        GUI.Label(new Rect(107,61,370,32),goal,taskStyle);
        if(Time.unscaledTime<itemNoticeUntil)
        {
            Panel(new Rect(26,115,475,43),Ink);
            GUI.Label(new Rect(44,115,445,43),itemNotice,taskStyle);
        }
        if(Time.unscaledTime<checkpointNoticeUntil)
        {
            Panel(new Rect(1032,26,222,38),Ink);
            GUI.Label(new Rect(1032,26,222,38),"Na-save ang laro",caption);
        }
        Panel(new Rect(26,647,112,43),Ink);
        GUI.Label(new Rect(26,647,112,43),"Tab    Bag",keyCap);
        Panel(new Rect(1142,647,112,43),Ink);
        GUI.Label(new Rect(1142,647,112,43),"M    Mapa",keyCap);
        if(offerMeal && stage==Stage.Meal)
        {
            Panel(new Rect(147,647,193,43),Ink);
            GUI.Label(new Rect(147,647,193,43),"Space    Makisalo",keyCap);
        }
        if(night)
        {
            Panel(new Rect(147,647,184,43),Ink);
            GUI.Label(new Rect(147,647,184,43),flashlightOn?"F    Patayin ang ilaw":"F    Buksan ang ilaw",keyCap);
        }
        if(riding)
        {
            Panel(new Rect(344,647,676,43),Ink);
            GUI.Label(new Rect(344,647,676,43),
                (ridingMotorcycle?"W  Gas":"W  Padyak")+"     A/D  Liko     Shift  Bilis     S / Space  Preno     E  Baba     " +
                Mathf.RoundToInt(bicycleSpeed*3.6f)+" km/h",keyCap);
            return;
        }
        Diamond(640,360,prompt!=""?4:3,Ink);
        Diamond(640,360,prompt!=""?3:2,prompt!=""?Brass:Paper);
        if(prompt!="")
        {
            float width=Mathf.Max(188,taskStyle.CalcSize(new GUIContent(prompt)).x+84);
            float x=640-width*.5f;
            Panel(new Rect(x,406,width,54),Ink);
            Panel(new Rect(x+13,418,30,30),Rule);
            GUI.Label(new Rect(x+13,418,30,30),"E",keyCap);
            GUI.Label(new Rect(x+57,406,width-61,54),prompt,taskStyle);
        }
    }

    void OnGUI()
    {
        if(titleStyle==null) PrepareInterface();
        var previous=GUI.matrix;
        float scale=.965f*Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float left=(1280-Screen.width/scale)*.5f, top=(720-Screen.height/scale)*.5f;
        canvas=new Rect(left,top,1280-2*left,720-2*top);
        GUI.matrix=Matrix4x4.TRS(new Vector3(-left*scale,-top*scale,0),Quaternion.identity,new Vector3(scale,scale,1));
        if(!warningAccepted || optionsOpen) DrawOptions();
        else if(stage==Stage.Title && !chapterTwo)
        {
            DrawTitle();
            if(!confirmNew) DrawOptionLink();
        }
        else if(chapterTwoEnded || thirdEnded)
        {
            Panel(canvas,Color.black);
            GUI.Label(new Rect(0,277,1280,80),thirdEnded?"Wakas ng Kabanata III":"Wakas ng Kabanata II",titleStyle);
            if(ActionButton(431,"BUMALIK SA PAMAGAT",true))
            {
                CloseChapterInterior();
                SceneManager.LoadScene("Chapter1");
            }
        }
        else if(stage==Stage.End && !talking && !chapterTwo)
        {
            Panel(canvas,Overlay);
            ChapterLabel(235,"P A G - U W I");
            GUI.Label(new Rect(0,277,1280,80),"Wakas ng Kabanata I",titleStyle);
            if(ActionButton(413,"ITULOY SA KABANATA II",true)) StartCoroutine(StartChapterTwo());
            if(ActionButton(482,"BUMALIK SA PAMAGAT",true)) SceneManager.LoadScene("Chapter1");
        }
        else if(mapOpen) DrawVillageMap();
        else if(inventoryOpen) DrawInventory();
        else if(paused) { DrawPause(); if(showSettings) DrawOptionLink(); }
        else
        {
            if(!performance.LowPower) GUI.DrawTexture(canvas,grainVignette?grainVignette:vignette);
            if(cinematic || talking)
            {
                Panel(new Rect(canvas.x,canvas.y,canvas.width,33-canvas.y),Color.black);
                Panel(new Rect(canvas.x,687,canvas.width,canvas.yMax-687),Color.black);
                if (arriving)
                {
                    var previousColor=GUI.color;
                    GUI.color=new Color(1,1,1,locationOpacity);
                    GUI.Label(new Rect(0,480,1280,78),"Nagas, Spillway 2017",titleStyle);
                    GUI.color=previousColor;
                    GUI.Label(new Rect(1010,634,218,38),"Esc    Laktawan",caption);
                }
                if(dialogue!="") DrawDialogue();
            }
            else if(chapterTwo || stage==Stage.Third)
            {
                var delta=(stage==Stage.Third?chapterTwoTarget:TravelTarget)-player.transform.position;
                string objective=room==Interior.Grandparents && chapterTwoStep>=2 ? "Lumabas ng bahay" :
                    room==Interior.Outside && chapterTwoStep>=9 ? "Bumalik kina Tita Bebe" : chapterTwoGoal;
                delta.y=0;
                Panel(new Rect(26,26,425,80),Ink);
                DrawDirection(Vector3.SignedAngle(player.transform.forward,delta,Vector3.up));
                GUI.Label(new Rect(107,36,332,24),(stage==Stage.Third?"KABANATA III   /   ":"KABANATA II   /   ")+Mathf.RoundToInt(delta.magnitude)+" m",tagStyle);
                GUI.Label(new Rect(107,61,332,32),objective,taskStyle);
                if(prompt!="") GUI.Label(new Rect(350,398,580,45),"E   "+prompt,caption);
            }
            else DrawHud();
        }
        if(!reduceFlash) displayedFade=fade;
        else if(Event.current.type==EventType.Repaint)
            displayedFade=Mathf.MoveTowards(displayedFade,fade,Time.unscaledDeltaTime*2);
        if(displayedFade>0) Panel(canvas,new Color(0,0,0,displayedFade));
        GUI.matrix=previous;
    }
}
