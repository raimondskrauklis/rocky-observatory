using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Observatory.Greybox.EditorTools
{
    /// <summary>
    /// Generates the grey-box scene and applies project settings by code (D-025).
    /// Every entry point is batch-callable with -executeMethod.
    /// </summary>
    public static class GreyboxSceneBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/Greybox.unity";
        const string SettingsDir = "Assets/_Game/Settings";
        const string UrpAssetPath = SettingsDir + "/Greybox_URP.asset";
        const string UrpRendererPath = SettingsDir + "/Greybox_URP_Renderer.asset";
        const string WebGLOutput = "Build/WebGL";

        [MenuItem("Observatory/Greybox/Apply Project Settings")]
        public static void ApplyProjectSettings()
        {
            Run(() =>
            {
                SetActiveInputHandlingNew();
                var pipeline = EnsurePipelineAsset();
                GraphicsSettings.defaultRenderPipeline = pipeline;
                KeepOneQualityLevel(pipeline);
                ApplyWebGLSettings();
                AssetDatabase.SaveAssets();
            });
        }

        [MenuItem("Observatory/Greybox/Build Scene")]
        public static void Build()
        {
            Run(() =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                var camera = new GameObject("Camera");
                camera.AddComponent<Camera>();
                camera.tag = "MainCamera";

                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new Exception("Could not save " + ScenePath);
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
                AssetDatabase.SaveAssets();
            });
        }

        /// <summary>Builds the committed scene as-is. Never calls Build() and never writes tracked files.</summary>
        public static void BuildWebGL()
        {
            Run(() =>
            {
                if (!File.Exists(ScenePath))
                    throw new Exception(ScenePath + " is missing; run Build() first.");
                var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
                if (scenes.Length == 0 || scenes[0] != ScenePath)
                    throw new Exception("Build Settings index 0 must be " + ScenePath);

                // Release code optimization. Stored in Library/ (untracked), so set it on every build.
                // Release builds use Disk Size with LTO; D-024 forbids LTO only for development builds.
                EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", "DiskSizeLTO");
                EditorUserBuildSettings.development = false;

                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = WebGLOutput,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None,
                });
                Debug.Log($"[build] result={report.summary.result} bytes={report.summary.totalSize} seconds={report.summary.totalTime.TotalSeconds:F1}");
                if (report.summary.result != BuildResult.Succeeded)
                    throw new Exception("WebGL build failed: " + report.summary.result);
            });
        }

        static void Run(Action body)
        {
            try
            {
                body();
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[GreyboxSceneBuilder] " + e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                else throw;
            }
        }

        static SerializedObject ProjectSettingsAsset(string file) =>
            new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/" + file)[0]);

        static void SetActiveInputHandlingNew()
        {
            var so = ProjectSettingsAsset("ProjectSettings.asset");
            var prop = so.FindProperty("activeInputHandler")
                       ?? throw new Exception("activeInputHandler not found");
            prop.intValue = 1; // 0 = Input Manager (Old), 1 = Input System Package (New), 2 = Both
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static UniversalRenderPipelineAsset EnsurePipelineAsset()
        {
            Directory.CreateDirectory(SettingsDir);
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(UrpRendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, UrpRendererPath);
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, UrpAssetPath);
            }
            return pipeline;
        }

        static void KeepOneQualityLevel(RenderPipelineAsset pipeline)
        {
            var so = ProjectSettingsAsset("QualitySettings.asset");
            var levels = so.FindProperty("m_QualitySettings");
            var current = so.FindProperty("m_CurrentQuality");
            int keep = Mathf.Clamp(current.intValue, 0, levels.arraySize - 1);
            for (int i = levels.arraySize - 1; i >= 0; i--)
                if (i != keep) levels.DeleteArrayElementAtIndex(i);
            current.intValue = 0;

            var level = levels.GetArrayElementAtIndex(0);
            level.FindPropertyRelative("name").stringValue = "Greybox";
            level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;

            var perPlatform = so.FindProperty("m_PerPlatformDefaultQuality");
            if (perPlatform != null)
                for (int i = 0; i < perPlatform.arraySize; i++)
                    perPlatform.GetArrayElementAtIndex(i).FindPropertyRelative("second").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ApplyWebGLSettings()
        {
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.threadsSupport = false;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.maximumMemorySize = 2048;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.High);
            EditorUserBuildSettings.development = false;
        }
    }
}
