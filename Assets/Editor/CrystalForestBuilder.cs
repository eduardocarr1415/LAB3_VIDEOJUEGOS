using System;
using System.IO;
using System.Linq;
using CrystalForest;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

// Rebuilds real serialized assets through Unity APIs; no YAML scene manipulation.
[InitializeOnLoad]
public static class CrystalForestBuilder
{
    const string Forest = "Assets/pineForset_MayoGames_free/";
    const string Gems = "Assets/Aztech Games/GemsAndCrystals/";
    const string Request = "Temp/CrystalForest.command";
    static TMP_FontAsset font;
    static CrystalForestBuilder() { EditorApplication.update += Poll; }
    static void Poll()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || !File.Exists(Request)) return;
        try
        {
            string command = File.ReadAllText(Request).Trim(); File.Delete(Request);
            if (command == "build") Build();
            else if (command == "windows") BuildWindows();
            else if (command == "test") { EditorApplication.isPlaying = true; }
        }
        catch (Exception e) { File.WriteAllText("Documentation/automation-error.txt", e.ToString()); Debug.LogException(e); }
    }

    [MenuItem("Crystal Forest/Construir juego local")]
    public static void Build()
    {
        foreach (var f in new[]{"Assets/Materials","Assets/Prefabs","Assets/Animations","Assets/UI","Assets/Scenes","Documentation"}) Directory.CreateDirectory(f);
        AssetDatabase.Refresh();
        if (!AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
        {
            var package = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories).First();
            AssetDatabase.ImportPackage(package, false);
            // ImportPackage schedules the import; resume once its settings have been registered.
            EditorApplication.delayCall += () => File.WriteAllText(Request,"build");
            return;
        }
        ImportCharacters(); ConvertForestMaterials();
        var scene = EditorSceneManager.OpenScene("Assets/Arena.unity", OpenSceneMode.Single);
        // Back up the original on disk before the first execution. Only replace generated content on reruns.
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Crystal Forest" || root.name == "Suelo") UnityEngine.Object.DestroyImmediate(root);
        var network = GameObject.Find("NetworkManager"); if (network) network.SetActive(false);
        var rootGO = new GameObject("Crystal Forest");
        var environment = new GameObject("Bosque"); environment.transform.SetParent(rootGO.transform);
        MakeEnvironment(environment.transform);
        var camera = Camera.main;
        if (!camera) camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 27, -23);
        camera.transform.LookAt(new Vector3(0,0,1)); camera.orthographic = true; camera.orthographicSize = 16;
        camera.nearClipPlane = .1f; camera.farClipPlane = 140;
        camera.backgroundColor = new Color(.045f,.10f,.12f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        var sun = UnityEngine.Object.FindFirstObjectByType<Light>();
        if (sun) { sun.type = LightType.Directional; sun.transform.rotation = Quaternion.Euler(48,-35,0); sun.color = new Color(1,.88f,.68f); sun.intensity = 1.5f; sun.shadows = LightShadows.Soft; }
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.55f,.68f,.70f); RenderSettings.ambientEquatorColor = new Color(.3f,.42f,.37f); RenderSettings.ambientGroundColor = new Color(.16f,.22f,.21f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = .009f; RenderSettings.fogColor = new Color(.12f,.23f,.25f);
        QualitySettings.shadowDistance = 65;
        var game = new GameObject("Partida local",typeof(LocalGame)).GetComponent<LocalGame>(); game.transform.SetParent(rootGO.transform);
        game.players = new[]{MakePlayer("Arissa", "Arissa.fbx", "Arissa@Idle.fbx", "Arissa@Walking (1).fbx", "JugadorArissa"),
            MakePlayer("SkeletonZombie", "Skeletonzombie T Avelange.fbx", "Skeletonzombie T Avelange@Idle.fbx", "Skeletonzombie T Avelange@Walking.fbx", "JugadorSkeletonZombie")};
        game.spawnPoints = new Transform[2];
        for(int i=0;i<2;i++)
        {
            game.players[i].transform.SetParent(rootGO.transform); game.players[i].gameObject.SetActive(false);
            var sp = new GameObject("Posición inicial " + (i+1)); sp.transform.SetParent(rootGO.transform); sp.transform.position = new Vector3(i==0?-3:3,.12f,-6); game.spawnPoints[i] = sp.transform;
        }
        game.crystals = new CrystalCollectible[6];
        var positions = new[]{new Vector3(-8,0,-4),new Vector3(0,0,-2),new Vector3(8,0,-4),new Vector3(-7,0,6),new Vector3(1,0,8),new Vector3(8,0,5)};
        for(int i=0;i<6;i++) game.crystals[i] = MakeCrystal(i,positions[i],rootGO.transform,game);
        game.ui = MakeUI(rootGO.transform,game);
        var events = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (!events) events = new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule)).GetComponent<EventSystem>();
        if (!events.GetComponent<InputSystemUIInputModule>()) events.gameObject.AddComponent<InputSystemUIInputModule>();
        events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        PlayerSettings.productName = "Crystal Forest"; PlayerSettings.companyName = "Laboratorio 3";
        PlayerSettings.defaultScreenWidth = 1100; PlayerSettings.defaultScreenHeight = 650;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene("Assets/Arena.unity",true)};
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        File.WriteAllText("Documentation/build-scene.txt", "Escena Arena construida mediante Unity Editor.\nPersonajes: 2. Cristales: 6. NetworkManager conservado e inactivo.\n" + DateTime.Now);
        Debug.Log("CRYSTAL_FOREST_SCENE_READY");
    }

    static void ImportCharacters()
    {
        foreach (string path in AssetDatabase.FindAssets("t:Model", new[]{"Assets/Characters"}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p.Contains("/Animations/")?1:0))
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = path.Contains("/Animations/");
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            importer.SaveAndReimport();
            if (path.Contains("/Animations/"))
            {
                var clips = importer.defaultClipAnimations;
                foreach (var c in clips) { c.loopTime = true; c.loopPose = true; c.lockRootRotation = true; c.lockRootHeightY = true; c.lockRootPositionXZ = true; c.keepOriginalPositionXZ = true; }
                importer.clipAnimations = clips; importer.SaveAndReimport();
            }
            string directory = Path.GetDirectoryName(path).Replace('\\','/') + "/Extracted";
            Directory.CreateDirectory(directory); AssetDatabase.Refresh();
            importer.ExtractTextures(directory);
            foreach (var mat in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>())
            {
                string materialPath = directory + "/" + Safe(mat.name) + ".mat";
                var existing = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (!existing) { existing = new Material(mat); existing.shader = Shader.Find("Universal Render Pipeline/Lit"); AssetDatabase.CreateAsset(existing,materialPath); }
                var texture = mat.mainTexture;
                if (!texture)
                {
                    var candidates = AssetDatabase.FindAssets("t:Texture2D",new[]{directory}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>!p.ToLower().Contains("normal")).ToArray();
                    var best = candidates.FirstOrDefault(p=>Path.GetFileNameWithoutExtension(p).IndexOf(mat.name,StringComparison.OrdinalIgnoreCase)>=0) ?? candidates.FirstOrDefault(p=>p.ToLower().Contains("diffuse") || p.ToLower().Contains("albedo"));
                    if(best!=null) texture = AssetDatabase.LoadAssetAtPath<Texture2D>(best);
                }
                if (texture) { existing.SetTexture("_BaseMap",texture); existing.SetColor("_BaseColor",Color.white); }
                existing.SetFloat("_Smoothness",.22f);
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),mat.name),existing);
            }
            importer.SaveAndReimport();
        }
        foreach(string path in AssetDatabase.FindAssets("t:Material",new[]{"Assets/Characters"}).Select(AssetDatabase.GUIDToAssetPath))
        {
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            var directory=Path.GetDirectoryName(path).Replace('\\','/');
            string textureName=path.Contains("Arissa")?"Arissa_DIFF_diffuse.png":path.Contains("Material1")?"skeletonZombie_body_diffuse.png":"skeletonZombie_diffuse.png";
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(directory+"/"+textureName);
            material.shader=Shader.Find("Universal Render Pipeline/Lit");
            material.DisableKeyword("_EMISSION"); material.SetColor("_EmissionColor",Color.black);
            material.SetFloat("_Surface",0); material.SetFloat("_ZWrite",1); material.SetFloat("_Smoothness",.15f);
            if(texture) { material.SetTexture("_BaseMap",texture); material.SetColor("_BaseColor",Color.white); }
            EditorUtility.SetDirty(material);
        }
    }
    static string Safe(string s) { foreach(char c in Path.GetInvalidFileNameChars()) s=s.Replace(c,'_'); return s; }
    static void ConvertForestMaterials()
    {
        foreach(string path in AssetDatabase.FindAssets("t:Material",new[]{Forest.TrimEnd('/'),Gems.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath))
        {
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            var tex=m.HasProperty("_BaseMap")?m.GetTexture("_BaseMap"):m.mainTexture;
            if (!tex && m.HasProperty("_MainTex")) tex=m.GetTexture("_MainTex");
            if(path.StartsWith(Forest))
            {
                string textureName = path.Contains("Foliage") ? "mish_fur-tree_branches_.png" :
                    path.Contains("fern") ? "paprotnik.png" : path.Contains("brunch") ? "mish_branches_lambert1_AlbedoTransparency.png" :
                    path.Contains("rock") ? "mish_rock_1_lambert1_AlbedoTransparency.png" : path.Contains("bark") ? "mish_bark.png" : "earth_moss.png";
                tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Forest+"textures/"+textureName);
            }
            m.shader=Shader.Find("Universal Render Pipeline/Lit");
            if(tex) m.SetTexture("_BaseMap",tex);
            m.SetColor("_BaseColor",Color.white); m.SetFloat("_Smoothness",.12f);
            bool foliage=path.Contains("Foliage") || path.Contains("fern") || path.Contains("brunch");
            if(foliage) { m.SetFloat("_AlphaClip",1); m.SetFloat("_Cutoff",.4f); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull",0); m.renderQueue=2450; }
            EditorUtility.SetDirty(m);
        }
    }
    static Material Mat(string name,Color color,string texture=null,bool emission=false)
    {
        string path="Assets/Materials/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m) { m=new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m,path); }
        m.SetColor("_BaseColor",color); m.SetFloat("_Smoothness",emission?.7f:.15f);
        if(texture!=null) { m.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texture)); m.SetTextureScale("_BaseMap",new Vector2(9,9)); }
        if(emission) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",color*1.3f); m.SetFloat("_Metallic",.3f); }
        return m;
    }
    static GameObject Primitive(string name,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale,Material material)
    {
        var go=GameObject.CreatePrimitive(type); go.name=name; go.transform.SetParent(parent); go.transform.position=position; go.transform.localScale=scale;
        // Unity cylinders use a capsule collider. Flattening that capsule creates a huge sphere
        // instead of a thin walkable disc, so decorative discs must rely on the solid ground below.
        if(type==PrimitiveType.Cylinder) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        if(material) go.GetComponent<Renderer>().sharedMaterial=material;
        return go;
    }
    static GameObject Place(string prefab,Transform parent,Vector3 pos,float scale,float rotation)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Forest+"prefabs/"+prefab+".prefab");
        if(!asset) throw new Exception("Recurso faltante: "+prefab);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(asset); go.transform.SetParent(parent); go.transform.position=pos; go.transform.localScale=Vector3.one*scale; go.transform.rotation=Quaternion.Euler(0,rotation,0); return go;
    }
    static void MakeEnvironment(Transform parent)
    {
        var ground=Mat("Suelo musgo",new Color(.58f,.66f,.46f),Forest+"textures/earth_moss.png");
        Primitive("Suelo del bosque",PrimitiveType.Cube,parent,new Vector3(0,-.2f,0),new Vector3(64,.4f,52),ground);
        var path=Mat("Tierra natural",new Color(.7f,.64f,.48f),Forest+"textures/earth_pine_needles_2.png");
        Primitive("Claro central",PrimitiveType.Cylinder,parent,new Vector3(0,.003f,1),new Vector3(24,.008f,22),path);
        // Four actual collision walls just behind the visible rocky perimeter.
        foreach(var d in new[]{new Vector4(-13.5f,0,1,24),new Vector4(13.5f,0,1,24),new Vector4(0,-11,28,1),new Vector4(0,12,28,1)})
        {
            var wall=new GameObject("Límite físico"); wall.transform.SetParent(parent); wall.transform.position=new Vector3(d.x,2,d.y);
            wall.AddComponent<BoxCollider>().size=new Vector3(d.z,5,d.w);
        }
        var random=new System.Random(741);
        for(int i=0;i<34;i++)
        {
            float a=i*Mathf.PI*2/34; var pos=new Vector3(Mathf.Cos(a)*16,0,Mathf.Sin(a)*14);
            var tree=Place(i%3==0?"furTreeSmall":"furTree",parent,pos,.65f+(float)random.NextDouble()*.30f,random.Next(360));
            var collider=tree.AddComponent<CapsuleCollider>(); collider.radius=.35f; collider.height=7; collider.center=Vector3.up*3.5f;
        }
        for(int i=0;i<44;i++)
        {
            float a=i*Mathf.PI*2/44; var p=new Vector3(Mathf.Cos(a)*(12.8f+(float)random.NextDouble()*1.4f),0,Mathf.Sin(a)*11.5f);
            Place("fern",parent,p,.8f+(float)random.NextDouble(),random.Next(360));
            if(i%3==0) { var rock=Place("rock_1",parent,p, .65f+(float)random.NextDouble()*.35f,random.Next(360)); foreach(var mf in rock.GetComponentsInChildren<MeshFilter>()) if(!mf.GetComponent<Collider>()) mf.gameObject.AddComponent<MeshCollider>(); }
        }
        for(int i=0;i<7;i++) Place("brunch_"+(1+i%3),parent,new Vector3(i%2==0?-12:12,0,-8+i*2.7f),.8f,i*63);
    }
    static AnimationClip Clip(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c=>!c.name.StartsWith("__"));
    static PlayerMotor MakePlayer(string folder,string modelName,string idleName,string walkName,string prefabName)
    {
        string basePath="Assets/Characters/"+folder+"/";
        var root=new GameObject(prefabName);
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(basePath+"Models/"+modelName);
        var visual=(GameObject)PrefabUtility.InstantiatePrefab(source); visual.name="Modelo"; visual.transform.SetParent(root.transform,false);
        var bounds=new Bounds(); bool first=true;
        foreach(var r in visual.GetComponentsInChildren<Renderer>()) { if(first) {bounds=r.bounds;first=false;} else bounds.Encapsulate(r.bounds); }
        float scale=2.05f/Mathf.Max(bounds.size.y,.01f); visual.transform.localScale=Vector3.one*scale;
        visual.transform.localPosition=Vector3.up*(-bounds.min.y*scale);
        var animator=visual.GetComponent<Animator>(); if(!animator) animator=visual.AddComponent<Animator>();
        animator.avatar=AssetDatabase.LoadAllAssetsAtPath(basePath+"Models/"+modelName).OfType<Avatar>().FirstOrDefault();
        if(!animator.avatar || !animator.avatar.isValid || !animator.avatar.isHuman) throw new Exception("Avatar inválido: "+folder);
        animator.applyRootMotion=false; animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        string controllerPath="Assets/Animations/"+folder+".controller";
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath)) AssetDatabase.DeleteAsset(controllerPath);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath); controller.AddParameter("Caminando",AnimatorControllerParameterType.Bool);
        var sm=controller.layers[0].stateMachine;
        var idle=sm.AddState("Idle"); idle.motion=Clip(basePath+"Animations/"+idleName); sm.defaultState=idle;
        var walk=sm.AddState("Walking"); walk.motion=Clip(basePath+"Animations/"+walkName);
        var t=idle.AddTransition(walk); t.hasExitTime=false; t.duration=.16f; t.AddCondition(AnimatorConditionMode.If,0,"Caminando");
        t=walk.AddTransition(idle); t.hasExitTime=false; t.duration=.16f; t.AddCondition(AnimatorConditionMode.IfNot,0,"Caminando"); animator.runtimeAnimatorController=controller;
        var cc=root.AddComponent<CharacterController>(); cc.height=2.05f; cc.center=new Vector3(0,1.025f,0); cc.radius=.36f; cc.stepOffset=.25f; cc.skinWidth=.04f;
        root.AddComponent<LocalPlayerInput>(); var motor=root.AddComponent<PlayerMotor>(); root.AddComponent<PlayerAnimation>().animator=animator;
        PrefabUtility.SaveAsPrefabAsset(root,"Assets/Prefabs/"+prefabName+".prefab");
        return motor;
    }
    static CrystalCollectible MakeCrystal(int id,Vector3 pos,Transform parent,LocalGame game)
    {
        var root=new GameObject("Cristal "+(id+1)); root.transform.SetParent(parent); root.transform.position=pos;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Gems+"Prefabs/Crystal_"+(id+2)+".prefab"));
        model.transform.SetParent(root.transform,false); model.transform.localPosition=Vector3.up*1.2f;
        var r=model.GetComponentsInChildren<Renderer>(); var b=r[0].bounds; foreach(var renderer in r) b.Encapsulate(renderer.bounds);
        model.transform.localScale*=1.35f/Mathf.Max(b.size.y,.01f);
        Color color=Color.HSVToRGB(.42f+id*.045f,.65f,1);
        foreach(var renderer in r) renderer.sharedMaterial=Mat("Cristal "+id,color,null,true);
        var trigger=root.AddComponent<SphereCollider>(); trigger.isTrigger=true; trigger.radius=1.05f; trigger.center=Vector3.up*.8f;
        var body=root.AddComponent<Rigidbody>(); body.isKinematic=true; body.useGravity=false;
        var collectible=root.AddComponent<CrystalCollectible>(); collectible.crystalId=id; collectible.game=game;
        var visual=root.AddComponent<CrystalVisual>(); visual.model=model.transform;
        const string burstPath="Assets/Materials/Destello.mat";
        var burst=AssetDatabase.LoadAssetAtPath<Material>(burstPath);
        if(!burst) { burst=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(burst,burstPath); }
        visual.burstMaterial=burst;
        var pedestal=Primitive("Piedra de cristal",PrimitiveType.Cylinder,parent,pos+Vector3.up*.09f,new Vector3(1.6f,.09f,1.6f),Mat("Piedra antigua",new Color(.22f,.3f,.28f)));
        var light=new GameObject("Resplandor").AddComponent<Light>(); light.transform.SetParent(root.transform,false); light.transform.localPosition=Vector3.up*1.7f; light.type=LightType.Point; light.color=color; light.intensity=1.5f; light.range=3; light.shadows=LightShadows.None;
        return collectible;
    }

    static GameObject UIObject(string name,Transform parent,Vector2 anchorMin,Vector2 anchorMax,Vector2 offsetMin,Vector2 offsetMax)
    {
        var go=new GameObject(name,typeof(RectTransform)); go.transform.SetParent(parent,false); var rt=(RectTransform)go.transform;
        rt.anchorMin=anchorMin;rt.anchorMax=anchorMax;rt.offsetMin=offsetMin;rt.offsetMax=offsetMax; return go;
    }
    static GameObject Box(string name,Transform parent,float x,float y,float w,float h,Color color)
    {
        var go=UIObject(name,parent,new Vector2(0,1),new Vector2(0,1),new Vector2(x,-y-h),new Vector2(x+w,-y));
        go.AddComponent<Image>().color=color; return go;
    }
    static TMP_Text Text(string name,Transform parent,string value,float x,float y,float w,float h,int size,Color? color=null)
    {
        var go=UIObject(name,parent,new Vector2(0,1),new Vector2(0,1),new Vector2(x,-y-h),new Vector2(x+w,-y));
        var text=go.AddComponent<TextMeshProUGUI>(); text.font=font; text.text=value; text.fontSize=size; text.color=color??new Color(.90f,.96f,.92f); text.alignment=TextAlignmentOptions.MidlineLeft;
        text.textWrappingMode=TextWrappingModes.Normal; text.raycastTarget=false; return text;
    }
    static Button Button(string name,Transform parent,string label,float x,float y,float w,float h,UnityEngine.Events.UnityAction action,bool accent=false)
    {
        var go=Box(name,parent,x,y,w,h,accent?new Color(.39f,.89f,.68f):new Color(.12f,.24f,.24f));
        var button=go.AddComponent<Button>(); button.targetGraphic=go.GetComponent<Image>();
        var c=button.colors;c.highlightedColor=new Color(.8f,1,.9f);c.pressedColor=new Color(.55f,.8f,.65f);button.colors=c;
        var t=Text("Etiqueta",go.transform,label,12,0,w-24,h,20,accent?new Color(.035f,.12f,.12f):Color.white); t.alignment=TextAlignmentOptions.Center;
        UnityEventTools.AddPersistentListener(button.onClick,action); return button;
    }
    static ForestUI MakeUI(Transform parent,LocalGame game)
    {
        var fontPath="Assets/UI/ForestFont.asset"; font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
        if(!font)
        {
            var source=AssetDatabase.LoadAssetAtPath<Font>("Assets/UI/ForestFont.ttf");
            if(!source) throw new Exception("Falta Assets/UI/ForestFont.ttf");
            font=TMP_FontAsset.CreateFontAsset(source); font.name="ForestFont"; AssetDatabase.CreateAsset(font,fontPath);
            font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789ÁÉÍÓÚÑáéíóúñü¿¡ /:.-•()",out string missing);
            foreach(var atlas in font.atlasTextures) if(atlas && !AssetDatabase.Contains(atlas)) AssetDatabase.AddObjectToAsset(atlas,font);
            if(font.material && !AssetDatabase.Contains(font.material)) AssetDatabase.AddObjectToAsset(font.material,font);
        }
        var canvas=new GameObject("Interfaz Crystal Forest",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(ForestUI));
        canvas.transform.SetParent(parent,false); canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        var ui=canvas.GetComponent<ForestUI>(); ui.game=game;
        var menu=UIObject("Menú principal",canvas.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);ui.menu=menu;
        Box("Fondo",menu.transform,0,0,1280,720,new Color(.02f,.07f,.09f,.87f));
        Text("Edición",menu.transform,"LABORATORIO 03     /     AVENTURA LOCAL",68,38,900,30,15,new Color(.44f,.87f,.71f));
        Text("Título",menu.transform,"CRYSTAL\nFOREST",64,82,700,160,68);
        Text("Descripción",menu.transform,"El bosque guarda seis fragmentos de luz.\nElige a tu guardián y recupéralos todos.",68,260,600,70,23,new Color(.68f,.79f,.76f));
        ui.arissaCard=Button("Elegir Arissa",menu.transform,"01    ARISSA",68,375,280,76,game.SelectArissa).GetComponent<Image>();
        ui.skeletonCard=Button("Elegir Skeleton",menu.transform,"02    SKELETON ZOMBIE",364,375,315,76,game.SelectSkeleton).GetComponent<Image>();
        ui.selection=Text("Selección",menu.transform,"",68,466,640,40,16,new Color(.45f,.89f,.72f));
        Button("Jugar",menu.transform,"JUGAR  →",68,540,280,64,game.Play,true);
        Button("Salir",menu.transform,"SALIR",364,540,180,64,game.Quit);
        Text("Controles",menu.transform,"WASD / FLECHAS    Mover       ESC    Menú",68,651,700,32,16,new Color(.65f,.76f,.74f));
        var portrait=Box("Vista del guardián",menu.transform,785,95,390,495,new Color(.08f,.18f,.19f,.95f));
        ui.preview=UIObject("Modelo 3D",portrait.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero).AddComponent<RawImage>();
        ui.portraits=new Texture[2];
        for(int i=0;i<2;i++) ui.portraits[i]=RenderPortrait(game.players[i],i);
        Text("Vista",menu.transform,"TU PRÓXIMA AVENTURA EMPIEZA AQUÍ",785,604,420,35,14,new Color(.44f,.87f,.71f));
        ui.hud=UIObject("Marcador",canvas.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Box("Panel superior",ui.hud.transform,24,20,1232,112,new Color(.025f,.085f,.10f,.94f));
        ui.character=Text("Personaje",ui.hud.transform,"",46,29,900,32,19,new Color(.44f,.87f,.71f));
        ui.score=Text("Puntaje",ui.hud.transform,"",46,67,1120,44,23);
        Box("Panel inferior",ui.hud.transform,24,642,920,55,new Color(.025f,.085f,.10f,.94f));
        ui.status=Text("Estado",ui.hud.transform,"",44,649,850,38,20);
        Button("Menú",ui.hud.transform,"MENÚ / ESC",1010,642,246,55,game.ShowMenu);
        ui.results=UIObject("Partida completada",canvas.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        Box("Sombra",ui.results.transform,0,0,1280,720,new Color(.02f,.06f,.08f,.85f));
        var panel=Box("Resultados",ui.results.transform,300,95,680,535,new Color(.045f,.14f,.15f,.99f));
        Text("Completada",panel.transform,"PARTIDA COMPLETADA",40,30,600,65,36,new Color(.44f,.93f,.72f));
        Text("Mensaje",panel.transform,"La luz ha vuelto al bosque.",40,100,590,45,24);
        ui.resultDetails=Text("Detalle",panel.transform,"",40,160,590,170,25);
        Button("Reiniciar",panel.transform,"VOLVER A JUGAR",40,360,600,58,game.Play,true);
        Button("Volver al menú",panel.transform,"MENÚ PRINCIPAL",40,440,350,55,game.ShowMenu);
        Button("Salir",panel.transform,"SALIR",410,440,230,55,game.Quit);
        ui.hud.SetActive(false);ui.results.SetActive(false);return ui;
    }
    static Texture RenderPortrait(PlayerMotor player,int index)
    {
        var instance=UnityEngine.Object.Instantiate(player.gameObject); instance.SetActive(true); instance.transform.position=new Vector3(200+index*10,0,0); instance.transform.rotation=Quaternion.Euler(0,180,0);
        foreach(var b in instance.GetComponentsInChildren<MonoBehaviour>()) b.enabled=false;
        var a=instance.GetComponentInChildren<Animator>(); if(a && a.runtimeAnimatorController) { a.Rebind(); a.Update(0); }
        var cam=new GameObject("Cámara retrato").AddComponent<Camera>(); cam.transform.position=instance.transform.position+new Vector3(0,1.35f,-3.4f);cam.transform.LookAt(instance.transform.position+Vector3.up*1.1f);
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.06f,.14f,.15f);cam.fieldOfView=35;
        var light=new GameObject("Luz retrato").AddComponent<Light>();light.type=LightType.Point;light.transform.position=cam.transform.position+Vector3.up;light.intensity=5;light.range=8;
        var rt=new RenderTexture(512,640,24);cam.targetTexture=rt;cam.Render();
        var old=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(512,640,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,512,640),0,0);tex.Apply();RenderTexture.active=old;
        string path="Assets/UI/Portrait"+index+".png";File.WriteAllBytes(path,tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(instance);UnityEngine.Object.DestroyImmediate(cam.gameObject);UnityEngine.Object.DestroyImmediate(light.gameObject);UnityEngine.Object.DestroyImmediate(tex);rt.Release();UnityEngine.Object.DestroyImmediate(rt);
        AssetDatabase.ImportAsset(path);return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    [MenuItem("Crystal Forest/Compilar Windows x64")]
    public static void BuildWindows()
    {
        PlayerSettings.defaultScreenWidth = 1100; PlayerSettings.defaultScreenHeight = 650;
        PlayerSettings.resizableWindow = true;
        var output=Path.GetFullPath("../CrystalForest_Entregas/Windows/Crystal Forest.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Arena.unity"},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        File.WriteAllText("Documentation/windows-build.txt",report.summary.result+"\nErrores: "+report.summary.totalErrors+"\nTamaño: "+report.summary.totalSize+"\n"+output);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("Falló la compilación de Windows");
    }
}
