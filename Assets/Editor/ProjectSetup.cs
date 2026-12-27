using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
namespace CuuThien {
 public static class ProjectSetup {
  const string Scene="Assets/Scenes/Boot.unity";
  [MenuItem("Cuu Thien/1. Create or open playable scene")]
  public static void Setup(){
   Directory.CreateDirectory("Assets/Scenes");
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   new GameObject("Cuu Thien BootLoader").AddComponent<BootLoader>();
   if(!EditorSceneManager.SaveScene(scene,Scene))throw new System.Exception("Cannot save boot scene");
   EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
   PlayerSettings.productName="Cuu Thien Tu Tien - Van Gioi Chinh Do";
   PlayerSettings.companyName="CuuThien";
   PlayerSettings.bundleVersion="0.8.0";
   PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
   PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.cuuthien.vangioi");
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
   PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
   PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)23;
   PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)35;
   PlayerSettings.Android.bundleVersionCode=8;
   PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
   PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
   var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/AppIcon.png");
   if(icon!=null){var sizes=PlayerSettings.GetIconSizes(NamedBuildTarget.Android,IconKind.Application);if(sizes.Length>0){var icons=new Texture2D[sizes.Length];for(int i=0;i<icons.Length;i++)icons[i]=icon;PlayerSettings.SetIcons(NamedBuildTarget.Android,icons,IconKind.Application);}}
   PlayerSettings.stripEngineCode=false;
   AssetDatabase.SaveAssets();
  }
  [MenuItem("Cuu Thien/2. Build Windows x64")]
  public static void Windows(){Setup();Build(BuildTarget.StandaloneWindows64,"Builds/Windows/CuuThien.exe");}
  [MenuItem("Cuu Thien/3. Build Android APK")]
  public static void Android(){Setup();EditorUserBuildSettings.buildAppBundle=false;EditorUserBuildSettings.exportAsGoogleAndroidProject=false;PlayerSettings.Android.useCustomKeystore=false;Build(BuildTarget.Android,"Builds/Android/CuuThien.apk");}
  static void Build(BuildTarget target,string path){Directory.CreateDirectory(Path.GetDirectoryName(path));var r=BuildPipeline.BuildPlayer(new[]{Scene},path,target,BuildOptions.None);Debug.Log("Build result: "+r.summary.result+" / errors: "+r.summary.totalErrors);if(r.summary.result!=BuildResult.Succeeded||!File.Exists(path))throw new System.Exception("Build failed: "+r.summary.result);Debug.Log("Build: "+path);}
 }
}
