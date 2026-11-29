using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

public static class BuildCoinCatcherScene
{
    static readonly Color Ink = Hex("23364A");
    static readonly Color Teal = Hex("237A78");
    static readonly Color Gold = Hex("F2B84B");

    [MenuItem("Workshop/Build Coin Catcher Scene")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera"; cam.orthographic = true; cam.orthographicSize = 5.2f;
        cam.transform.position = new Vector3(0, 0, -10); cam.backgroundColor = Hex("152434");
        cam.clearFlags = CameraClearFlags.SolidColor;

        Sprite panel = LoadOrCreateSprite("Assets/Art/RoundedPanel.png", 64, false);
        Sprite sky = LoadOrCreateSprite("Assets/Art/SoftArcadeSky.png", 128, false);
        Sprite coin = LoadOrCreateSprite("Assets/Art/GoldToken.png", 128, true);
        Sprite glow = LoadOrCreateSprite("Assets/Art/PlayfieldGlow.png", 128, false);

        // The cabinet is a few clean colored layers, like a small tabletop arcade.
        SpriteObj("Cabinet Shadow", panel, new Vector3(0,-.06f,0), new Vector3(18.1f,9.8f,1), Hex("101C2B"), -10);
        SpriteObj("Cabinet Frame", panel, new Vector3(0,.06f,0), new Vector3(17.8f,9.55f,1), Hex("D98C54"), -9);
        SpriteObj("Cabinet Inner Trim", panel, new Vector3(0,.08f,0), new Vector3(17.35f,9.15f,1), Hex("253950"), -8);
        SpriteObj("Playfield", panel, new Vector3(0,.12f,0), new Vector3(16.95f,8.78f,1), Hex("D9EEE3"), -7);
        SpriteObj("Playfield Sky", sky, new Vector3(0,.12f,0), new Vector3(16.75f,8.58f,1), Color.white, -6);
        SpriteObj("Warm Playfield Glow", glow, new Vector3(-3.25f,1.05f,0), new Vector3(6.2f,6.2f,1), new Color(1f,.72f,.43f,.23f), -5);
        SpriteObj("Cool Playfield Glow", glow, new Vector3(4.1f,-.8f,0), new Vector3(5.2f,5.2f,1), new Color(.45f,.81f,.72f,.18f), -4);
        SpriteObj("Soft Cloud Left",panel,new Vector3(-5.25f,1.8f,0),new Vector3(1.8f,.19f,1),new Color(1f,.94f,.79f,.62f),-3);
        SpriteObj("Soft Cloud Right",panel,new Vector3(5.5f,.65f,0),new Vector3(1.25f,.16f,1),new Color(1f,.94f,.79f,.5f),-3);

        // Small printed details give the playfield a little depth without adding clutter.
        SpriteObj("Left Rail", panel, new Vector3(-7.95f,.08f,0), new Vector3(.34f,8.55f,1), Teal, -2);
        SpriteObj("Right Rail", panel, new Vector3(7.95f,.08f,0), new Vector3(.34f,8.55f,1), Teal, -2);
        SpriteObj("Left Rail Highlight", panel, new Vector3(-7.77f,.08f,0), new Vector3(.075f,8.5f,1), Gold, -1);
        SpriteObj("Right Rail Highlight", panel, new Vector3(7.77f,.08f,0), new Vector3(.075f,8.5f,1), Gold, -1);
        SpriteObj("Cabinet Base", panel, new Vector3(0,-4.62f,0), new Vector3(16.35f,.42f,1), Hex("263B4D"), 1);
        SpriteObj("Base Pinstripe", panel, new Vector3(0,-4.40f,0), new Vector3(15.9f,.055f,1), Gold, 2);
        AddDot(panel,"Top Lamp Left",-7.28f,4.42f,.16f,Gold,-1);
        AddDot(panel,"Top Lamp Right",7.28f,4.42f,.16f,Gold,-1);
        AddDot(panel,"Playfield Dot 1",-6.85f,3.78f,.10f,Hex("F5D38B"),-1);
        AddDot(panel,"Playfield Dot 2",6.7f,2.8f,.08f,Hex("F5D38B"),-1);
        AddDot(panel,"Playfield Dot 3",-5.9f,-2.8f,.08f,Hex("F5D38B"),-1);

        SpriteObj("Catch Point Shadow", panel, new Vector3(0,-3.36f,0), new Vector3(13.9f,.18f,1), Hex("46645F"), 2);
        SpriteObj("Catch Point", panel, new Vector3(0,-3.29f,0), new Vector3(13.9f,.12f,1), Hex("F4D397"), 3);

        GameObject catcher = new GameObject("Catcher");
        catcher.transform.position = new Vector3(0,-3.88f,0);
        SpriteObjChild("Catcher Shadow",panel,catcher.transform,new Vector3(0,-.10f,0),new Vector3(4.20f,.70f,1),Hex("183B46"),4);
        SpriteObjChild("Catcher Bowl",panel,catcher.transform,new Vector3(0,-.02f,0),new Vector3(4.08f,.67f,1),Teal,5);
        SpriteObjChild("Catcher Inner",panel,catcher.transform,new Vector3(0,-.035f,0),new Vector3(3.70f,.43f,1),Hex("58A59A"),6);
        SpriteObjChild("Catcher Front",panel,catcher.transform,new Vector3(0,-.24f,0),new Vector3(3.90f,.18f,1),Hex("DB8456"),7);
        SpriteObjChild("Catcher Lip",panel,catcher.transform,new Vector3(0,.22f,0),new Vector3(4.20f,.16f,1),Gold,8);
        var catchCollider = catcher.AddComponent<BoxCollider2D>();
        catchCollider.isTrigger = true;
        catchCollider.size = new Vector2(4.2f,1.05f);
        catchCollider.offset = new Vector2(0,.15f);

        GameObject ground = SpriteObj("Miss Zone", panel, new Vector3(0,-5.02f,0), new Vector3(16.2f,.2f,1), Color.clear, -1);
        ground.AddComponent<BoxCollider2D>().isTrigger = true;

        Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);
        canvas.gameObject.AddComponent<GraphicRaycaster>();
        MakeImage(canvas.transform,"Header Bar",Hex("23364A"),new Vector2(0,1),new Vector2(1,1),new Vector2(0,-63),new Vector2(0,126));
        Text title=MakeText(canvas.transform,"Title","COIN CATCHER",29,TextAnchor.MiddleCenter,new Vector2(.5f,1),new Vector2(0,-25),new Vector2(450,42));title.color=Hex("FFF1D4");title.fontStyle=FontStyle.Bold;
        MakeHudCard(canvas.transform,"Score Card",new Vector2(0,1),new Vector2(24,-68),new Vector2(225,48),Hex("314B5D"),new Vector2(0,1));
        MakeHudCard(canvas.transform,"Timer Card",new Vector2(.5f,1),new Vector2(0,-68),new Vector2(155,48),Hex("314B5D"),new Vector2(.5f,1));
        MakeHudCard(canvas.transform,"Misses Card",new Vector2(1,1),new Vector2(-24,-68),new Vector2(225,48),Hex("314B5D"),new Vector2(1,1));
        Text score=MakeText(canvas.transform,"Score","COINS  0 / 8",18,TextAnchor.MiddleCenter,new Vector2(0,1),new Vector2(24,-68),new Vector2(225,44));score.rectTransform.pivot=new Vector2(0,1);score.color=Hex("FFF1D4");
        Text timer=MakeText(canvas.transform,"Timer","TIME  30",18,TextAnchor.MiddleCenter,new Vector2(.5f,1),new Vector2(0,-68),new Vector2(155,44));timer.rectTransform.pivot=new Vector2(.5f,1);timer.color=Hex("FFF1D4");
        Text misses=MakeText(canvas.transform,"Misses","MISSED  0 / 3",18,TextAnchor.MiddleCenter,new Vector2(1,1),new Vector2(-24,-68),new Vector2(225,44));misses.rectTransform.pivot=new Vector2(1,1);misses.color=Hex("FFF1D4");
        Text instruction=MakeText(canvas.transform,"Instruction","A / D   OR   ← / →      MOVE THE CATCHER",15,TextAnchor.MiddleCenter,new Vector2(.5f,0),new Vector2(0,12),new Vector2(560,32));instruction.color=Ink;

        GameObject resultPanel=new GameObject("Result Panel");resultPanel.transform.SetParent(canvas.transform,false);
        var panelRect=resultPanel.AddComponent<RectTransform>();panelRect.anchorMin=new Vector2(.5f,.5f);panelRect.anchorMax=new Vector2(.5f,.5f);panelRect.sizeDelta=new Vector2(430,240);
        var image=resultPanel.AddComponent<Image>();image.color=Hex("FFF3D7");
        Text result=MakeText(resultPanel.transform,"Result","YOU WIN!",38,TextAnchor.MiddleCenter,new Vector2(.5f,.73f),Vector2.zero,new Vector2(390,72));result.color=Ink;result.fontStyle=FontStyle.Bold;
        GameObject buttonObj=new GameObject("Play Again");buttonObj.transform.SetParent(resultPanel.transform,false);var br=buttonObj.AddComponent<RectTransform>();br.anchorMin=new Vector2(.5f,.23f);br.anchorMax=new Vector2(.5f,.23f);br.sizeDelta=new Vector2(205,54);
        var bi=buttonObj.AddComponent<Image>();bi.color=Teal;var button=buttonObj.AddComponent<Button>();
        Text buttonText=MakeText(buttonObj.transform,"Label","PLAY AGAIN",18,TextAnchor.MiddleCenter,new Vector2(.5f,.5f),Vector2.zero,new Vector2(195,48));buttonText.color=Color.white;buttonText.fontStyle=FontStyle.Bold;
        GameObject es=new GameObject("EventSystem");es.AddComponent<EventSystem>();es.AddComponent<StandaloneInputModule>();

        var game= new GameObject("Coin Catcher Game").AddComponent<CoinCatcherGame>();
        game.scoreText=score;game.missesText=misses;game.timerText=timer;game.resultText=result;game.resultPanel=resultPanel;game.catcher=catcher.transform;game.coinSprite=coin;
        button.onClick.AddListener(game.Restart);
        resultPanel.SetActive(false);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/CoinCatcher.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/CoinCatcher.unity",true)};
        AssetDatabase.SaveAssets();
    }

    static Sprite LoadOrCreateSprite(string path,int size,bool coin)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        for(int y=0;y<size;y++)for(int x=0;x<size;x++)
        {
            float px=(x-(size-1)*.5f)/((size-1)*.5f),py=(y-(size-1)*.5f)/((size-1)*.5f);
            float d=Mathf.Max(Mathf.Abs(px),Mathf.Abs(py));
            Color c=Color.clear;
            if(coin)
            {
                float r=Mathf.Sqrt(px*px+py*py);
                if(r<=.98f){ c=r>.84f?Hex("9C5D28"):r>.77f?Hex("FFE299"):Hex("F2B84B"); if(r>.63f&&r<.69f)c=Hex("B8752E");
                    float angle=Mathf.Atan2(py,px);float starRadius=.31f+.105f*Mathf.Cos(5f*angle);
                    if(r<starRadius)c=Hex("FFF0BE");
                    if(r>.70f&&r<.74f)c=Hex("FFDC83"); }
            }
            else if(path.Contains("PlayfieldGlow"))
            {
                float r=Mathf.Sqrt(px*px+py*py);float a=(1f-Mathf.SmoothStep(.15f,1f,r))*.30f;c=new Color(1f,1f,1f,a);
            }
            else if(path.Contains("SoftArcadeSky"))
            {
                float t=y/(float)(size-1);c=Color.Lerp(Hex("BDE5DA"),Hex("8AC5C3"),t);
                if(d>.97f)c=Color.clear;
            }
            else
            {
                float radius=.16f;float qx=Mathf.Abs(px)-1f+radius;float qy=Mathf.Abs(py)-1f+radius;
                float sd=Mathf.Min(Mathf.Max(qx,qy),0f)+Mathf.Sqrt(Mathf.Max(qx,0)*Mathf.Max(qx,0)+Mathf.Max(qy,0)*Mathf.Max(qy,0))-radius;
                if(sd<=0)c=Color.white;
            }
            texture.SetPixel(x,y,c);
        }
        texture.Apply();File.WriteAllBytes(path,texture.EncodeToPNG());Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=coin||path.Contains("Glow")||path.Contains("RoundedPanel")||path.Contains("SoftArcadeSky");importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static GameObject SpriteObj(string n,Sprite s,Vector3 p,Vector3 z,Color c,int order){var o=new GameObject(n);o.transform.position=p;o.transform.localScale=z;var r=o.AddComponent<SpriteRenderer>();r.sprite=s;r.color=c;r.sortingOrder=order;return o;}
    static GameObject SpriteObjChild(string n,Sprite s,Transform parent,Vector3 p,Vector3 z,Color c,int order){var o=SpriteObj(n,s,p,z,c,order);o.transform.SetParent(parent,false);o.transform.localPosition=p;return o;}
    static void AddDot(Sprite sprite,string name,float x,float y,float scale,Color color,int order){SpriteObj(name,sprite,new Vector3(x,y,0),new Vector3(scale,scale,1),color,order);}
    static Image MakeImage(Transform parent,string name,Color color,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 size){var o=new GameObject(name);o.transform.SetParent(parent,false);var r=o.AddComponent<RectTransform>();r.anchorMin=amin;r.anchorMax=amax;r.sizeDelta=size;r.anchoredPosition=pos;var i=o.AddComponent<Image>();i.color=color;return i;}
    static void MakeHudCard(Transform parent,string name,Vector2 anchor,Vector2 pos,Vector2 size,Color color,Vector2 pivot){var image=MakeImage(parent,name,color,anchor,anchor,pos,size);image.rectTransform.pivot=pivot;}
    static Text MakeText(Transform parent,string name,string value,int size,TextAnchor align,Vector2 anchors,Vector2 offset,Vector2 dimensions){var o=new GameObject(name);o.transform.SetParent(parent,false);var r=o.AddComponent<RectTransform>();r.anchorMin=anchors;r.anchorMax=anchors;r.sizeDelta=dimensions;r.anchoredPosition=offset;var t=o.AddComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.alignment=align;t.color=Ink;t.raycastTarget=false;return t;}
    static Color Hex(string h){ColorUtility.TryParseHtmlString("#"+h,out var c);return c;}
}
