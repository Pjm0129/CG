#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class ArenaArchitect : EditorWindow
{
    const string PathRoot = "Assets/DodgeRushArena";
    float radius = 24.45f;
    Vector3 center = Vector3.zero;
    bool boundary = true;
    float yaw = 0f;
    [MenuItem("Tools/Dodge Rush/Architect Arena")]
    static void Open() => GetWindow<ArenaArchitect>("Architect Arena");
    void OnGUI()
    {
        EditorGUILayout.HelpBox("Creates an independent environment prefab. Existing gameplay objects are not modified. Disable the old floor and arena after checking alignment.", MessageType.Info);
        radius = EditorGUILayout.FloatField("Playable radius (m)", radius);
        center = EditorGUILayout.Vector3Field("Floor center", center);
        yaw = EditorGUILayout.FloatField("Rotation Y", yaw);
        boundary = EditorGUILayout.Toggle("Boundary collider", boundary);
        if (GUILayout.Button("Build prefab and place", GUILayout.Height(36))) Build();
    }
    static readonly Dictionary<string,Color> Colors = new Dictionary<string,Color>() {
        {"floor_a",new Color(.32f,.37f,.43f)}, {"floor_b",new Color(.27f,.32f,.38f)}, {"floor_c",new Color(.37f,.42f,.48f)}, {"lane",new Color(.21f,.29f,.36f)}, {"dark",new Color(.09f,.13f,.18f)}, {"steel",new Color(.40f,.46f,.53f)}, {"armor",new Color(.23f,.28f,.34f)}, {"edge",new Color(.53f,.60f,.67f)}, {"recess",new Color(.055f,.075f,.10f)}, {"cyan",new Color(.035f,.65f,1)}, {"blue",new Color(.04f,.30f,.85f)}, {"amber",new Color(1,.61f,.12f)}, {"white",new Color(.73f,.88f,1)}, {"rubber",new Color(.10f,.13f,.15f)}, {"gold",new Color(.59f,.38f,.12f)} };
    static bool Glow(string key) => key == "cyan" || key == "blue" || key == "amber" || key == "white";
    static Texture2D Texture(string name, bool normal = false, bool linear = false)
    {
        string p = PathRoot + "/Textures/" + name + ".png";
        var imp = AssetImporter.GetAtPath(p) as TextureImporter;
        if (imp != null) {
            var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (imp.textureType != type || imp.sRGBTexture == linear || imp.wrapMode != TextureWrapMode.Repeat) {
                imp.textureType = type; imp.sRGBTexture = !linear && !normal; imp.wrapMode = TextureWrapMode.Repeat; imp.SaveAndReimport();
            }
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }
    void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) { Debug.LogError("URP Lit shader is required."); return; }
        var paths = Directory.GetFiles(PathRoot + "/Models", "*.obj").OrderBy(p=>p).ToArray();
        if (paths.Length == 0) { Debug.LogError("Arena meshes not found."); return; }
        if (!AssetDatabase.IsValidFolder(PathRoot+"/Materials")) AssetDatabase.CreateFolder(PathRoot,"Materials");
        var albedo=Texture("Metal_Base"); var normal=Texture("Metal_Normal",true,true); var metal=Texture("Metal_MetallicSmoothness",false,true);
        var mats = new Dictionary<string,Material>();
        foreach (var kv in Colors) {
            string p=PathRoot+"/Materials/"+kv.Key+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(p);
            if(m==null) { m=new Material(shader); AssetDatabase.CreateAsset(m,p); }
            m.shader=shader; m.SetColor("_BaseColor",kv.Value);
            bool g=Glow(kv.Key), dull=kv.Key=="rubber"||kv.Key=="recess";
            m.SetTexture("_BaseMap",g?null:albedo); m.SetTexture("_BumpMap",g?null:normal); m.SetFloat("_BumpScale",.55f);
            m.SetTexture("_MetallicGlossMap",g||dull?null:metal); m.SetFloat("_Metallic",g||dull?0:.65f); m.SetFloat("_Smoothness",g?.4f:dull?.22f:.68f);
            if(!g) m.EnableKeyword("_NORMALMAP"); else m.DisableKeyword("_NORMALMAP");
            if(!g&&!dull) m.EnableKeyword("_METALLICSPECGLOSSMAP"); else m.DisableKeyword("_METALLICSPECGLOSSMAP");
            if(g) {m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",kv.Value*2.7f);} else {m.DisableKeyword("_EMISSION");m.SetColor("_EmissionColor",Color.black);}
            EditorUtility.SetDirty(m); mats[kv.Key]=m;
        }
        var root=new GameObject("SF_Arena_Architect");
        var groups=new Dictionary<string,Transform>();
        int loaded=0;
        foreach(var raw in paths) {
            string p=raw.Replace('\\','/'); string[] parts=System.IO.Path.GetFileNameWithoutExtension(p).Split(new[]{"__"},System.StringSplitOptions.None);
            if(parts.Length!=2) continue;
            bool collision=parts[0]=="Collision";
            if(collision && parts[1]=="boundary" && !boundary) continue;
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(p);
            if(asset==null) {Debug.LogWarning("Could not load "+p);continue;}
            if(!groups.TryGetValue(parts[0],out var group)) {group=new GameObject(parts[0]).transform;group.SetParent(root.transform,false);groups.Add(parts[0],group);}
            var inst=(GameObject)PrefabUtility.InstantiatePrefab(asset); inst.transform.SetParent(group,false);
            foreach(var r in inst.GetComponentsInChildren<MeshRenderer>(true)) {
                if(collision) {r.enabled=false; var mf=r.GetComponent<MeshFilter>(); if(mf!=null&&mf.sharedMesh!=null) {var mc=r.gameObject.AddComponent<MeshCollider>();mc.sharedMesh=mf.sharedMesh;}}
                else if(mats.TryGetValue(parts[1],out var mat)) {r.sharedMaterials=Enumerable.Repeat(mat,r.sharedMaterials.Length).ToArray(); if(Glow(parts[1])) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
            }
            loaded++;
        }
        if(loaded==0) {DestroyImmediate(root);return;}
        AssetDatabase.SaveAssets();
        string prefabPath=AssetDatabase.GenerateUniqueAssetPath(PathRoot+"/SF_Arena_Architect.prefab");
        PrefabUtility.SaveAsPrefabAssetAndConnect(root,prefabPath,InteractionMode.UserAction);
        root.transform.position=center;root.transform.rotation=Quaternion.Euler(0,yaw,0);root.transform.localScale=Vector3.one*Mathf.Max(.1f,radius/24.45f);
        Undo.RegisterCreatedObjectUndo(root,"Create Architect Arena");Selection.activeGameObject=root;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Architect Arena: loaded "+loaded+" mesh groups; prefab saved at "+prefabPath);
    }
}
#endif
