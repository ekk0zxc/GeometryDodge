using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GeometryDodge.EditorScripts
{
    /// <summary>
    /// Editor helpers:
    ///  - On first open, creates Assets/Scenes/Main.unity and adds it to Build Settings.
    ///  - Menu "Geometry Dodge > Build Windows EXE" builds the game in one click.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string BuildPath = "Builds/Windows/GeometryDodge.exe";

        static ProjectSetup()
        {
            EditorApplication.delayCall += AutoSetup;
        }

        static void AutoSetup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isBatchMode) return;
            if (!File.Exists(ScenePath))
            {
                CreateMainScene();
                Debug.Log("[Geometry Dodge] Created " + ScenePath + ". Press Play to start the game.");
            }
            EnsureBuildSettings();
        }

        [MenuItem("Geometry Dodge/Open Main Scene")]
        public static void OpenMainScene()
        {
            if (!File.Exists(ScenePath)) CreateMainScene();
            else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Geometry Dodge/Recreate Main Scene")]
        public static void CreateMainScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // The only object the scene needs: everything else is created by GameBootstrap at runtime.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.055f, 0.06f, 0.1f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureBuildSettings();
        }

        static void EnsureBuildSettings()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes.Length == 1 && scenes[0].path == ScenePath && scenes[0].enabled) return;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.productName = "Geometry Dodge";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        }

        [MenuItem("Geometry Dodge/Build Windows EXE")]
        public static void BuildWindows()
        {
            if (!File.Exists(ScenePath)) CreateMainScene();
            EnsureBuildSettings();

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = BuildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log("[Geometry Dodge] Build succeeded: " + Path.GetFullPath(BuildPath));
                EditorUtility.RevealInFinder(BuildPath);
            }
            else
            {
                Debug.LogError("[Geometry Dodge] Build failed: " + report.summary.result +
                               ". If Windows build support is missing, add it in Unity Hub > Installs > Add modules.");
            }
        }
    }
}
