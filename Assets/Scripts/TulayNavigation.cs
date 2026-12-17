using UnityEngine;

public partial class TulayGame
{
    Texture2D arrow;
    void DrawDirection(float angle)
    {
        if(arrow==null)
        {
            const int size=32;
            arrow=new Texture2D(size,size,TextureFormat.RGBA32,false);
            arrow.filterMode=FilterMode.Bilinear;
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float dx=Mathf.Abs(x-15.5f);
                bool tip=y>=15 && y<=29 && dx<=(29-y)*.8f;
                bool stem=y>=3 && y<17 && dx<=3;
                pixels[y*size+x]=tip || stem?Color.white:Color.clear;
            }
            arrow.SetPixels(pixels);arrow.Apply();
        }
        var matrix=GUI.matrix;var color=GUI.color;
        GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(64,66,0),Quaternion.Euler(0,0,angle),Vector3.one);
        GUI.color=new Color(.83f,.77f,.58f);
        GUI.DrawTexture(new Rect(-12,-12,24,24),arrow);
        GUI.color=color;GUI.matrix=matrix;
    }

    bool mapOpen;
    BoxCollider CurrentDestination => stage == Stage.Visit ? welcomeTarget : stage == Stage.Meal ? mealTarget :
        stage == Stage.Johann ? johannTarget :
        stage == Stage.Home && !NightTrailComplete ? nightTrail[nightTrailStep] : bedTarget;

    void SetMapOpen(bool open)
    {
        mapOpen = open;
        Time.timeScale = open ? 0 : 1;
        AudioListener.pause = open;
        Lock(!open);
    }

    static void MapLine(Vector2 start, Vector2 end, float width, Color color)
    {
        Vector2 delta = end - start;
        var saved = GUI.matrix;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        GUI.matrix = saved * Matrix4x4.TRS(start, Quaternion.Euler(0,0,angle), Vector3.one);
        Panel(new Rect(-width/2, -width/2, delta.magnitude + width, width), color);
        GUI.matrix = saved;
    }

    void DrawVillageMap()
    {
        Panel(canvas, Overlay);
        Panel(new Rect(64,36,1152,648), Ink);
        GUI.Label(new Rect(80,48,1120,45), "Purok Spillway", itemStyle);
        GUI.Label(new Rect(90,52,320,36), "NAGAS   /   TIWI, ALBAY", tagStyle);
        if (GUI.Button(new Rect(1040,52,150,36), "Isara   /   M", keyCap)) SetMapOpen(false);

        var area = new Rect(88,109,1104,485);
        Panel(area,new Color(.115f,.176f,.155f));
        var location=room==Interior.Bebe ? BebePorch :
            room==Interior.Grandparents ? GrandparentsPorch : player.transform.position;
        var position = location / TulayWorld.MapSpread;
        var destination = (stage==Stage.Third?chapterTwoTarget:VillageGoal) / TulayWorld.MapSpread;
        // North is +Z. Expand the map for players exploring beyond the village.
        float scale = Mathf.Min(4.25f, 490 / (Mathf.Abs(position.x + 7) + 6),
            218 / (Mathf.Abs(position.z - 16) + 4));
        var bike=bicycle.position/TulayWorld.MapSpread;
        if(!riding) scale=Mathf.Min(scale,450/(Mathf.Abs(bike.x+7)+6),185/(Mathf.Abs(bike.z-16)+4));
        Vector2 Point(float x, float z) => area.center + new Vector2(x + 7, 16 - z) * scale;
        Vector2 Project(Vector3 point) => Point(point.x, point.z);
        var road = new Color(.72f,.61f,.43f);
        var water = new Color(.22f,.41f,.45f);
        for (int x = -114; x < 68; x += 2)
        {
            float River(float u) => 49 + Mathf.Sin(u*.065f)*3.2f + (Mathf.PerlinNoise(u*.045f,2)-.5f)*2;
            MapLine(Point(x,River(x)), Point(x+2,River(x+2)), scale*6, water);
        }
        GUI.Label(new Rect(Point(-68,49)-new Vector2(45,13),new Vector2(90,26)), "ILOG", keyCap);
        float crest=(TulayWorld.DryingFront+TulayWorld.DryingBack)*.5f;
        MapLine(Point(-114.5f,crest),Point(53,crest),scale*2.6f,Muted);
        foreach(float x in StairSites)
            MapLine(Point(x,crest),Point(x,TulayWorld.DryingFront-StairRun/BankScale),6,Paper);
        var route = world.VillageRoadPoints;
        for (int i = 1; i < route.Count; i++)
            MapLine(Point(route[i-1].x,route[i-1].y), Point(route[i].x,route[i].y), 7, road);
        MapLine(Point(53.7f,32),Point(58,32),7,road);
        MapLine(Point(58,-37),Point(58,67),12,road);
        MapLine(Point(58,36.5f),Point(58,61.5f),17,Paper);
        MapLine(Point(58,36.5f),Point(58,61.5f),10,Ink);

        void Landmark(Vector3 location, string name, float dx, float dy)
        {
            var pin = Project(location);
            var label = pin + new Vector2(dx,dy);
            float width = caption.CalcSize(new GUIContent(name)).x + 16;
            MapLine(pin,label,1,Muted);
            Diamond(pin.x,pin.y,5,Paper);
            var box = new Rect(label.x-width/2,label.y-13,width,26);
            Panel(box,Ink);
            GUI.Label(box,name,caption);
        }
        Landmark(new Vector3(18,0,crest),"Biladan ng palay",0,-65);
        Landmark(TulayWorld.GrandparentsHome,"Lolo at Lola",-76,-37);
        Landmark(TulayWorld.NetnetHome,"Netnet",76,-10);
        Landmark(TulayWorld.BebeHome,"Tita Bebe",0,50);
        Landmark(TulayWorld.CourtCenter,"Court",-57,42);
        Landmark(new Vector3(5,0,22),"Sari-sari store",-40,-42);
        Landmark(new Vector3(58,0,49),"Tulay ng Nagas",92,0);
        if(!riding)
        {
            float dx=bike.x<-7?-79:79;
            Landmark(bike,"Bisikleta",dx,bike.z>30?-36:35);
        }
        GUI.Label(new Rect(1110,128,50,28),"N",keyCap);
        MapLine(new Vector2(1135,162),new Vector2(1135,198),2,Paper);
        Diamond(1135,163,4,Paper);

        Vector2 goal = Project(destination);
        Diamond(goal.x,goal.y,13,Brass);
        Diamond(goal.x,goal.y,8,Ink);
        Vector2 here = Project(position);
        var saved = GUI.matrix;
        GUI.matrix = saved * Matrix4x4.TRS(here,Quaternion.Euler(0,0,player.transform.eulerAngles.y),Vector3.one);
        var blue = new Color(.39f,.91f,.91f);
        MapLine(new Vector2(-7,6),new Vector2(0,-10),4,blue);
        MapLine(new Vector2(7,6),new Vector2(0,-10),4,blue);
        GUI.matrix = saved;

        Diamond(111,638,6,blue);
        GUI.Label(new Rect(132,618,220,40),"Ikaw",taskStyle);
        Diamond(332,638,7,Brass);
        string goalName = stage==Stage.Third ? chapterTwoGoal : stage == Stage.Visit ? "Lolo at Lola" : stage == Stage.Meal ? "Salu-salo" : stage == Stage.Johann ? "Johann" : NightTrailGoal;
        int metres = Mathf.RoundToInt(Vector2.Distance(goal,here) / scale * TulayWorld.MapSpread);
        GUI.Label(new Rect(355,618,490,40),goalName + "   /   " + metres + " m",taskStyle);
        GUI.Label(new Rect(910,618,280,40),"M  /  Esc     Bumalik",caption);
    }
}
