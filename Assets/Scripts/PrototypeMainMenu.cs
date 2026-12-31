using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>First-launch menu for SpiderVR. Start enters the city; Close exits the app.</summary>
public class PrototypeMainMenu : MonoBehaviour
{
    Texture2D spiderArt;
    GUIStyle titleStyle, buttonStyle, subtitleStyle;

    void Awake()
    {
        Application.targetFrameRate = 72;
        spiderArt = BuildSpiderArt(256);
    }

    void OnDestroy()
    {
        if (spiderArt) Destroy(spiderArt);
    }

    void StartGame()
    {
        SceneManager.LoadScene("CityPrototype");
    }

    void CloseGame()
    {
        Application.Quit();
    }

    void OnGUI()
    {
        float scale = Mathf.Min(Screen.width / 900f, Screen.height / 650f);
        float panelWidth = Mathf.Min(620f, Screen.width - 36f);
        float panelHeight = Mathf.Min(650f, Screen.height - 28f);
        Rect panel = new Rect((Screen.width-panelWidth)*.5f, (Screen.height-panelHeight)*.5f, panelWidth, panelHeight);

        GUI.color = new Color(.025f,.035f,.07f,.96f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(42*scale), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            titleStyle.normal.textColor = Color.white;
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(17*scale), alignment = TextAnchor.MiddleCenter };
            subtitleStyle.normal.textColor = new Color(.72f,.82f,.95f);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(25*scale), fontStyle = FontStyle.Bold };
        }

        float artSize = Mathf.Min(panelWidth*.48f, panelHeight*.42f);
        Rect artRect = new Rect(panel.center.x-artSize*.5f, panel.y+panelHeight*.07f, artSize, artSize);
        if (spiderArt) GUI.DrawTexture(artRect, spiderArt, ScaleMode.ScaleToFit, true);

        GUI.Label(new Rect(panel.x+20, artRect.yMax+8, panelWidth-40, 62), "SPIDER VR", titleStyle);
        GUI.Label(new Rect(panel.x+24, artRect.yMax+68, panelWidth-48, 38), "YOUR CITY. YOUR STORY. YOUR RESPONSIBILITY.", subtitleStyle);

        float buttonWidth = Mathf.Min(390f, panelWidth-70f);
        float buttonHeight = Mathf.Clamp(64f*scale, 48f, 76f);
        float buttonsY = panel.yMax - buttonHeight*2f - 44f;
        if (GUI.Button(new Rect(panel.center.x-buttonWidth*.5f, buttonsY, buttonWidth, buttonHeight), "START", buttonStyle))
            StartGame();
        if (GUI.Button(new Rect(panel.center.x-buttonWidth*.5f, buttonsY+buttonHeight+14f, buttonWidth, buttonHeight), "CLOSE GAME", buttonStyle))
            CloseGame();
    }

    static Texture2D BuildSpiderArt(int size)
    {
        Texture2D tex = new Texture2D(size,size,TextureFormat.RGBA32,false);
        tex.name = "SpiderVR_MenuSpider";
        tex.filterMode = FilterMode.Bilinear;
        Color clear = new Color(0,0,0,0);
        Color red = new Color(.9f,.035f,.08f,1f);
        Color dark = new Color(.035f,.045f,.075f,1f);
        Color white = new Color(.92f,.96f,1f,1f);
        Color[] pixels = new Color[size*size];
        for(int i=0;i<pixels.Length;i++) pixels[i]=clear;

        // Red circular emblem with a simple, high-contrast spider silhouette.
        float cx=size*.5f, cy=size*.52f, radius=size*.43f;
        for(int y=0;y<size;y++) for(int x=0;x<size;x++)
        {
            float dx=x-cx, dy=y-cy;
            if(dx*dx+dy*dy<radius*radius) pixels[y*size+x]=red;
        }
        DrawLine(pixels,size,cx,cy+size*.22f,cx,cy-size*.24f,size*.055f,dark);
        DrawEllipse(pixels,size,cx,cy-size*.12f,size*.075f,size*.12f,dark);
        // Eight angular legs.
        for(int side=-1;side<=1;side+=2)
        {
            DrawLine(pixels,size,cx+side*size*.035f,cy+size*.02f,cx+side*size*.18f,cy+size*.12f,size*.045f,dark);
            DrawLine(pixels,size,cx+side*size*.18f,cy+size*.12f,cx+side*size*.34f,cy+size*.04f,size*.045f,dark);
            DrawLine(pixels,size,cx+side*size*.04f,cy-size*.02f,cx+side*size*.2f,cy-size*.12f,size*.045f,dark);
            DrawLine(pixels,size,cx+side*size*.2f,cy-size*.12f,cx+side*size*.34f,cy-size*.24f,size*.045f,dark);
        }
        // Small bright eyes.
        FillCircle(pixels,size,cx-size*.035f,cy-size*.16f,size*.018f,white);
        FillCircle(pixels,size,cx+size*.035f,cy-size*.16f,size*.018f,white);
        tex.SetPixels(pixels);
        tex.Apply(false,true);
        return tex;
    }

    static void DrawLine(Color[] p,int s,float x0,float y0,float x1,float y1,float thickness,Color c)
    {
        int steps=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(new Vector2(x0,y0),new Vector2(x1,y1))));
        for(int i=0;i<=steps;i++)
        {
            float t=(float)i/steps;
            FillCircle(p,s,Mathf.Lerp(x0,x1,t),Mathf.Lerp(y0,y1,t),thickness,c);
        }
    }

    static void DrawEllipse(Color[] p,int s,float cx,float cy,float rx,float ry,Color c)
    {
        for(int y=0;y<s;y++) for(int x=0;x<s;x++)
        {
            float dx=(x-cx)/Mathf.Max(1f,rx), dy=(y-cy)/Mathf.Max(1f,ry);
            if(dx*dx+dy*dy<=1f) p[y*s+x]=c;
        }
    }

    static void FillCircle(Color[] p,int s,float cx,float cy,float r,Color c)
    {
        int minX=Mathf.Max(0,Mathf.FloorToInt(cx-r)), maxX=Mathf.Min(s-1,Mathf.CeilToInt(cx+r));
        int minY=Mathf.Max(0,Mathf.FloorToInt(cy-r)), maxY=Mathf.Min(s-1,Mathf.CeilToInt(cy+r));
        for(int y=minY;y<=maxY;y++) for(int x=minX;x<=maxX;x++)
        {
            float dx=x-cx,dy=y-cy;
            if(dx*dx+dy*dy<=r*r) p[y*s+x]=c;
        }
    }
}
