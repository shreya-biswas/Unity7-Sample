using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Compiles only once the URP package is installed (see the asmdef's version define).
/// Creates a URP asset that uses the 2D Renderer, assigns it in Project Settings > Graphics
/// and > Quality, then rebuilds the sample scene so sprites pick up URP's default materials.
/// Re-run from Tools > Unity7 Sample > Set Up URP 2D.
/// </summary>
[InitializeOnLoad]
static class URPSetup
{
    const string SettingsDir = "Assets/Settings";
    const string RendererPath = SettingsDir + "/Renderer2D.asset";
    const string PipelinePath = SettingsDir + "/URP-2D.asset";

    static URPSetup()
    {
        EditorApplication.delayCall += TryAutoSetup;
    }

    static void TryAutoSetup()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryAutoSetup;
            return;
        }
        if (GraphicsSettings.defaultRenderPipeline == null) Setup();
    }

    [MenuItem("Tools/Unity7 Sample/Set Up URP 2D")]
    static void Setup()
    {
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
        if (pipeline == null)
        {
            Directory.CreateDirectory(SettingsDir);

            var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, PipelinePath);
            AssetDatabase.SaveAssets();
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline; // other quality levels fall back to the default
        AssetDatabase.SaveAssets();
        Debug.Log("[Unity7 Sample] Assigned " + PipelinePath + " as the render pipeline.");

        // Regenerate the scene so every SpriteRenderer uses URP's default sprite material.
        EditorApplication.delayCall += () => EditorApplication.ExecuteMenuItem("Tools/Unity7 Sample/Rebuild Scene");
    }
}
