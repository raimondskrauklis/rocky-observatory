using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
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
        public const string GreyMaterialPath = "Assets/_Game/Scenes/Greybox_Grey.mat";
        public const string GameEventsPath = "Assets/_Game/ScriptableObjects/GameEvents.asset";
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
                // NewScene unloads unreferenced assets, so load the shared assets after it.
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var material = EnsureGreyMaterial();
                var events = EnsureGameEvents();

                SetDarkEnvironment();
                BuildLayout(material, events);

                if (!EditorSceneManager.SaveScene(scene, ScenePath))
                    throw new Exception("Could not save " + ScenePath);
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
                AssetDatabase.SaveAssets();
            });
        }

        // ---- Layout (general plan, Q7). Units are metres; floor top y = 0; walls 0.1 m, centred on the boundary line.

        const float Wall = 0.1f;
        const float DoorHeight = 2.2f;

        static void BuildLayout(Material grey, GameEvents events)
        {
            // Tower base: x -5..5, z -5..5, ceiling 4. Doorway in the south wall, x -0.6..0.6.
            var tower = new GameObject("TowerBase").transform;
            Slab("Floor", tower, grey, -5, 5, -5, 5, -Wall, 0);
            Slab("Ceiling", tower, grey, -5, 5, -5, 5, 4f, 4f + Wall);
            WallZ("Wall_North", tower, grey, 5, -5, 5, 4f);
            WallX("Wall_East", tower, grey, 5, -5, 5, 4f);
            WallX("Wall_West", tower, grey, -5, -5, 5, 4f);
            WallZ("Wall_South_W", tower, grey, -5, -5, -0.6f, 4f);
            WallZ("Wall_South_E", tower, grey, -5, 0.6f, 5, 4f);
            Box("Wall_South_Lintel", tower, grey, -0.6f, 0.6f, DoorHeight, 4f, -5 - Wall / 2, -5 + Wall / 2);

            // Generator room: x -3..3, z -11..-5, ceiling 3. North wall is the tower's south wall.
            // The west wall is shared with the stairwell, so it rises to the stairwell ceiling (6).
            var generator = new GameObject("GeneratorRoom").transform;
            Slab("Floor", generator, grey, -3, 3, -11, -5, -Wall, 0);
            Slab("Ceiling", generator, grey, -3, 3, -11, -5, 3f, 3f + Wall);
            WallZ("Wall_South", generator, grey, -11, -3, 3, 3f);
            WallX("Wall_East", generator, grey, 3, -11, -5, 3f);
            WallX("Wall_West_S", generator, grey, -3, -11, -9.1f, 6f);
            WallX("Wall_West_N", generator, grey, -3, -7.9f, -5, 6f);
            Box("Wall_West_Lintel", generator, grey, -3 - Wall / 2, -3 + Wall / 2, DoorHeight, 6f, -9.1f, -7.9f);

            // Stairwell: x -6..-3, z -10..-7, ceiling 6. East wall is the generator room's west wall.
            var stairwell = new GameObject("Stairwell").transform;
            Slab("Floor", stairwell, grey, -6, -3, -10, -7, -Wall, 0);
            Slab("Ceiling", stairwell, grey, -6, -3, -10, -7, 6f, 6f + Wall);
            WallZ("Wall_North", stairwell, grey, -7, -6, -3, 6f);
            WallZ("Wall_South", stairwell, grey, -10, -6, -3, 6f);
            WallX("Wall_West", stairwell, grey, -6, -10, -7, 6f);

            // Lights, all off at start. Enabled is the on/off switch, never intensity.
            var mainLight = PointLight("MainLight", new Vector3(0, 3.5f, 0), 10f, 2f);
            var stairLights = new[]
            {
                PointLight("StairLight_0", new Vector3(-4.5f, 1.0f, -8.5f), 4f, 1.5f),
                PointLight("StairLight_1", new Vector3(-4.5f, 2.5f, -8.5f), 4f, 1.5f),
                PointLight("StairLight_2", new Vector3(-4.5f, 4.0f, -8.5f), 4f, 1.5f),
            };

            // Switch plate on the south wall at adult chest height. Only requiresPluto keeps Sofi from using it.
            var sw = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sw.name = "Switch";
            sw.transform.position = new Vector3(2.5f, 1.6f, -4.9f);
            sw.transform.localScale = new Vector3(0.2f, 0.3f, 0.1f);
            sw.GetComponent<Renderer>().sharedMaterial = grey;
            var switchComponent = sw.AddComponent<Switch>();
            switchComponent.RequiresPluto = true;
            UnityEventTools.AddVoidPersistentListener(switchComponent.OnFlipped, events.RaiseSwitchFlipped);

            Box("GeneratorBox", null, grey, 0.5f, 2.5f, 0, 1, -9.5f, -8.5f);

            // Cable: two segments with a gap from x -0.5 to -1.5. Segment_Gap is off until Pluto bridges it.
            var cable = new GameObject("CableLine").transform;
            Line("Segment_Generator", cable, grey, new Vector3(0.5f, 0.02f, -9), new Vector3(-0.5f, 0.02f, -9));
            var gapSegment = Line("Segment_Gap", cable, grey, new Vector3(-0.5f, 0.02f, -9), new Vector3(-1.5f, 0.02f, -9));
            gapSegment.enabled = false;
            Line("Segment_Stairwell", cable, grey,
                new Vector3(-1.5f, 0.02f, -9), new Vector3(-2.9f, 0.02f, -9.6f),
                new Vector3(-3.1f, 0.02f, -9.6f), new Vector3(-3.1f, 4.0f, -9.6f));
            var cableGap = Empty("CableGap", new Vector3(-1.0f, 0.02f, -9)).transform;

            var sofi = BuildSofi();
            var pluto = BuildPluto(grey, events, sofi, switchComponent, cableGap, gapSegment);

            var managers = new GameObject("Managers").transform;
            var group = Child("LightGroup_Main", managers).AddComponent<LightGroup>();
            group.Events = events;
            group.Lights.Add(mainLight);
            var sequence = Child("LightSequence_Stair", managers).AddComponent<LightSequence>();
            sequence.Events = events;
            sequence.Lights.AddRange(stairLights);
            Child("VersionDisplay", managers).AddComponent<VersionDisplay>();

            var toneGo = Child("TonePlayer", managers);
            var source = toneGo.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            toneGo.AddComponent<TonePlayer>().Events = events;

            var beacon = Child("Beacon", managers).AddComponent<Beacon>();
            var smoke = Child("SmokeRunner", managers).AddComponent<SmokeRunner>();
            smoke.Events = events;
            smoke.Sofi = sofi.GetComponent<SimpleController>();
            smoke.Pluto = pluto;
            smoke.LightSwitch = switchComponent;
            smoke.Beacon = beacon;
        }

        /// <summary>Sofi: pivot at the feet, 1.2 m capsule, CameraRig 1.0 m up, Camera under the rig (Q6, D-027).</summary>
        static Transform BuildSofi()
        {
            var sofi = Empty("Sofi", Vector3.zero);
            sofi.transform.rotation = Quaternion.Euler(0, 180, 0); // faces -z
            var body = sofi.AddComponent<Rigidbody>();
            body.mass = 30f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            var capsule = sofi.AddComponent<CapsuleCollider>();
            capsule.height = 1.2f;
            capsule.radius = 0.25f;
            capsule.center = new Vector3(0, 0.6f, 0);

            var rig = Child("CameraRig", sofi.transform);
            rig.transform.localPosition = new Vector3(0, 1.0f, 0);
            var cam = Child("Camera", rig.transform);
            cam.tag = "MainCamera";
            var camera = cam.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.05f;
            cam.AddComponent<AudioListener>();

            var controller = sofi.AddComponent<SimpleController>();
            controller.CameraRig = rig.transform;
            controller.CameraTransform = cam.transform;
            sofi.AddComponent<Interactor>().Controller = controller;
            return sofi.transform;
        }

        /// <summary>Pluto: a small sphere, trigger collider, kinematic. It never pushes Sofi.</summary>
        static PlutoFollower BuildPluto(Material grey, GameEvents events, Transform sofi, Switch sw, Transform cableGap, LineRenderer gapSegment)
        {
            var pluto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pluto.name = "Pluto";
            pluto.transform.position = new Vector3(-3.5f, 0.8f, 3.5f);
            pluto.transform.localScale = Vector3.one * 0.5f; // radius 0.25
            pluto.GetComponent<Renderer>().sharedMaterial = grey;
            pluto.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            pluto.GetComponent<SphereCollider>().isTrigger = true;
            pluto.AddComponent<Rigidbody>().isKinematic = true;

            var follower = pluto.AddComponent<PlutoFollower>();
            follower.Sofi = sofi;
            follower.CableGap = cableGap;
            var assist = pluto.AddComponent<PlutoAssist>();
            assist.Follower = follower;
            var stretch = pluto.AddComponent<PlutoStretch>();
            stretch.Events = events;
            stretch.Follower = follower;
            stretch.CableGap = cableGap;
            stretch.GapSegment = gapSegment;

            sw.Pluto = follower;
            sw.Assist = assist;
            return follower;
        }

        static void SetDarkEnvironment()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.03f, 0.03f, 0.04f);
            RenderSettings.fog = false;
        }

        static GameObject Empty(string name, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            return go;
        }

        static GameObject Child(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        static GameObject Box(string name, Transform parent, Material mat,
            float x0, float x1, float y0, float y1, float z0, float z1)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2);
            go.transform.localScale = new Vector3(x1 - x0, y1 - y0, z1 - z0);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static void Slab(string name, Transform parent, Material mat, float x0, float x1, float z0, float z1, float y0, float y1) =>
            Box(name, parent, mat, x0, x1, y0, y1, z0, z1);

        /// <summary>Wall along x at a fixed z.</summary>
        static void WallZ(string name, Transform parent, Material mat, float z, float x0, float x1, float height) =>
            Box(name, parent, mat, x0, x1, 0, height, z - Wall / 2, z + Wall / 2);

        /// <summary>Wall along z at a fixed x.</summary>
        static void WallX(string name, Transform parent, Material mat, float x, float z0, float z1, float height) =>
            Box(name, parent, mat, x - Wall / 2, x + Wall / 2, 0, height, z0, z1);

        static Light PointLight(string name, Vector3 position, float range, float intensity)
        {
            var light = Empty(name, position).AddComponent<Light>();
            light.type = LightType.Point;
            light.range = range;
            light.intensity = intensity;
            light.color = new Color(1f, 0.93f, 0.8f);
            light.shadows = LightShadows.None;
            light.enabled = false;
            return light;
        }

        static LineRenderer Line(string name, Transform parent, Material mat, params Vector3[] points)
        {
            var line = Child(name, parent).AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = points.Length;
            line.SetPositions(points);
            line.widthMultiplier = 0.04f;
            line.sharedMaterial = mat;
            line.shadowCastingMode = ShadowCastingMode.Off;
            return line;
        }

        static Material EnsureGreyMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(GreyMaterialPath);
            if (mat != null) return mat;
            var shader = Shader.Find("Universal Render Pipeline/Lit")
                         ?? throw new Exception("URP Lit shader not found");
            mat = new Material(shader) { color = new Color(0.5f, 0.5f, 0.5f) };
            AssetDatabase.CreateAsset(mat, GreyMaterialPath);
            return mat;
        }

        static GameEvents EnsureGameEvents()
        {
            var events = AssetDatabase.LoadAssetAtPath<GameEvents>(GameEventsPath);
            if (events != null) return events;
            Directory.CreateDirectory(Path.GetDirectoryName(GameEventsPath));
            events = ScriptableObject.CreateInstance<GameEvents>();
            AssetDatabase.CreateAsset(events, GameEventsPath);
            return events;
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
                // Clean output: the size line (find | wc -c) must not count stale files from an older build.
                if (Directory.Exists(WebGLOutput)) Directory.Delete(WebGLOutput, true);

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
