using System.IO;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Builds the sample scene (Assets/Scenes/Main.unity) the first time the project is opened,
/// so the repo only needs to hold scripts and source art. Re-run any time from
/// Tools > Unity7 Sample > Rebuild Scene.
/// </summary>
[InitializeOnLoad]
public static class SampleSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Main.unity";
    const string SpriteDir = "Assets/Sprites/";
    const string MaterialPath = "Assets/Materials/NoFriction.physicsMaterial2D";
    const int PixelsPerUnit = 32;

    static SampleSceneBuilder()
    {
        EditorApplication.delayCall += TryAutoBuild;
    }

    const string UrpPackage = "com.unity.render-pipelines.universal";
    const string UrpRequestedKey = "Unity7Sample.UrpRequested";

    static void TryAutoBuild()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryAutoBuild;
            return;
        }

        // Unity 7 no longer supports the Built-In Render Pipeline, so URP must be installed
        // and assigned before anything renders. Install it once; Assets/Editor/URP/URPSetup.cs
        // creates and assigns the 2D URP asset (and rebuilds the scene) after it compiles.
        if (GraphicsSettings.defaultRenderPipeline == null)
        {
            if (!IsUrpInstalled() && !SessionState.GetBool(UrpRequestedKey, false))
            {
                SessionState.SetBool(UrpRequestedKey, true);
                Debug.Log("[Unity7 Sample] Installing the Universal Render Pipeline package...");
                Client.Add(UrpPackage); // the editor picks the URP version that matches it
            }
            return;
        }

        if (!File.Exists(ScenePath)) Build();
    }

    static bool IsUrpInstalled() =>
        System.Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime") != null;

    [MenuItem("Tools/Unity7 Sample/Rebuild Scene")]
    public static void Build()
    {
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;

        var player = ImportSprite("player");
        var ground = ImportSprite("ground");
        var coin = ImportSprite("coin");
        var sky = ImportSprite("sky");
        var noFriction = GetOrCreateNoFriction();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.53f, 0.78f, 0.98f);
        camGo.transform.position = new Vector3(0, 1.5f, -10);
        var follow = camGo.AddComponent<CameraFollow2D>();

        // Background (parented to camera so it always fills the view)
        var bg = new GameObject("Sky").AddComponent<SpriteRenderer>();
        bg.sprite = sky;
        bg.drawMode = SpriteDrawMode.Sliced;
        bg.size = new Vector2(30, 14);
        bg.sortingOrder = -10;
        bg.transform.SetParent(camGo.transform, false);
        bg.transform.localPosition = new Vector3(0, 0, 10);

        new GameObject("GameManager").AddComponent<GameManager>();

        // Level geometry
        var level = new GameObject("Level").transform;
        MakePlatform(level, ground, "Ground", new Vector2(0, -1), new Vector2(24, 2));
        MakePlatform(level, ground, "Platform A", new Vector2(-6, 2), new Vector2(4, 1));
        MakePlatform(level, ground, "Platform B", new Vector2(1, 4), new Vector2(4, 1));
        MakePlatform(level, ground, "Platform C", new Vector2(8, 2.5f), new Vector2(3, 1));
        MakePlatform(level, ground, "Island", new Vector2(18, 0), new Vector2(6, 1));

        // Coins
        var coins = new GameObject("Coins").transform;
        Vector2[] coinSpots =
        {
            new(-3, 0.8f), new(3, 0.8f), new(-6, 3.3f), new(1, 5.3f),
            new(8, 3.8f), new(16, 1.3f), new(18, 1.3f), new(20, 1.3f)
        };
        for (int i = 0; i < coinSpots.Length; i++)
        {
            var c = new GameObject($"Coin {i + 1}");
            c.transform.SetParent(coins);
            c.transform.position = coinSpots[i];
            var sr = c.AddComponent<SpriteRenderer>();
            sr.sprite = coin;
            sr.sortingOrder = 1;
            c.AddComponent<CircleCollider2D>().isTrigger = true;
            c.AddComponent<Collectible>();
        }

        // Player
        var p = new GameObject("Player");
        p.transform.position = new Vector3(-9, 1, 0);
        var psr = p.AddComponent<SpriteRenderer>();
        psr.sprite = player;
        psr.sortingOrder = 2;
        var rb = p.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.gravityScale = 3f;
        var box = p.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.85f, 0.85f);
        box.sharedMaterial = noFriction;
        p.AddComponent<PlayerController2D>();
        follow.target = p.transform;

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[Unity7 Sample] Built " + ScenePath + ". Press Play to try it.");
    }

    static void MakePlatform(Transform parent, Sprite sprite, string name, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        go.AddComponent<BoxCollider2D>().size = size;
    }

    static Sprite ImportSprite(string name)
    {
        string path = SpriteDir + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            importer = (TextureImporter)AssetImporter.GetAtPath(path);
        }

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spritePixelsPerUnit = PixelsPerUnit;
        settings.spriteMeshType = SpriteMeshType.FullRect; // required for Tiled/Sliced draw modes
        settings.filterMode = FilterMode.Point;
        settings.alphaIsTransparency = true;
        settings.mipmapEnabled = false;
        importer.SetTextureSettings(settings);
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static PhysicsMaterial2D GetOrCreateNoFriction()
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
        if (mat != null) return mat;
        Directory.CreateDirectory("Assets/Materials");
        mat = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
        AssetDatabase.CreateAsset(mat, MaterialPath);
        return mat;
    }
}
