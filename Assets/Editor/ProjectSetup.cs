
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEditor.Build.Reporting;
using System.IO;

namespace CuuThien
{
    public static class ProjectSetup
    {
        const string Scene = "Assets/Scenes/ThanhVan.unity";

        [MenuItem("Cuu Thien/1. Create or open playable scene")]
        public static void Setup()
        {
            Directory.CreateDirectory("Assets/Scenes");

            if (!File.Exists(Scene))
            {
                var s = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene,
                    NewSceneMode.Single
                );

                EditorSceneManager.SaveScene(s, Scene);
            }
            else
            {
                EditorSceneManager.OpenScene(Scene);
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(Scene, true)
            };

            PlayerSettings.productName =
                "Cuu Thien Tu Tien - Van Gioi Chinh Do";

            PlayerSettings.companyName = "CuuThien";

            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.LandscapeLeft;

            PlayerSettings.SetApplicationIdentifier(
                UnityEditor.Build.NamedBuildTarget.Android,
                "com.cuuthien.vangioi"
            );

            PlayerSettings.SetScriptingBackend(
                UnityEditor.Build.NamedBuildTarget.Android,
                ScriptingImplementation.IL2CPP
            );

            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;

            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel23;

            PlayerSettings.Android.targetSdkVersion =
                (AndroidSdkVersions)35;

            AssetDatabase.SaveAssets();
        }

        [MenuItem("Cuu Thien/2. Build Windows x64")]
        public static void Windows()
        {
            Setup();

            Build(
                BuildTarget.StandaloneWindows64,
                "Builds/Windows/CuuThien.exe"
            );
        }

        [MenuItem("Cuu Thien/3. Build Android APK")]
        public static void Android()
        {
            Setup();

            EditorUserBuildSettings.buildAppBundle = false;

            EditorUserBuildSettings.exportAsGoogleAndroidProject =
                false;

            PlayerSettings.Android.useCustomKeystore = false;

            Build(
                BuildTarget.Android,
                "Builds/Android/CuuThien.apk"
            );
        }

        static void Build(BuildTarget target, string path)
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(path)
            );

            var report = BuildPipeline.BuildPlayer(
                new[] { Scene },
                path,
                target,
                BuildOptions.None
            );

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception(
                    "Build failed: " + report.summary.result
                );
            }

            Debug.Log("Build: " + path);
        }
    }
}
