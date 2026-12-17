using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GeometryDodge.EditorScripts
{
    /// <summary>
    /// Builds the game for the web (WebGL). Used by the GitHub Actions workflow,
    /// and also available in the editor: menu "Geometry Dodge > Build WebGL".
    /// </summary>
    public static class WebGLBuild
    {
        const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Geometry Dodge/Build WebGL")]
        public static void Build()
        {
            string outputPath = "build/WebGL/WebGL";
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-customBuildPath") outputPath = args[i + 1];

            EnsureScene();

            // GitHub Pages cannot serve Unity's compressed files, so compression is off.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.productName = "Geometry Dodge";

            Directory.CreateDirectory(outputPath);
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.LogError("[Geometry Dodge] WebGL build failed: " + report.summary.result);
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }
            Debug.Log("[Geometry Dodge] WebGL build succeeded: " + Path.GetFullPath(outputPath));
        }

        // The scene only needs a camera; GameBootstrap creates everything else at runtime.
        static void EnsureScene()
        {
            if (File.Exists(ScenePath)) return;
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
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
        }
    }
}
