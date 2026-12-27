using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
namespace CuuThien {
 public static class ProjectSetup {
  const string Scene="Assets/Scenes/ThanhVan.unity";
  [MenuItem("Cuu Thien/1. Create or open playable scene")]
  public static void Setup(){
   Directory.CreateDirectory("Assets/Scenes");
   var scene=File.Exists(Scene)?EditorSceneManager.OpenScene(Scene):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   if(Object.FindFirstObjectByType<Game>()==null)new GameObject("Cuu Thien Game").AddComponent<Game>();
   if(!EditorSceneManager.SaveScene(scene,Scene))throw new System.Exception("Cannot save gameplay scene");
   EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
   PlayerSettings.productName="Cuu Thien Tu Tien - Van Gioi Chinh Do";
   PlayerSettings.companyName="CuuThien";
   PlayerSettings.bundleVersion="0.6.0";
   PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
   PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.cuuthien.vangioi");
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
   PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
   PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)23;
   PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)35;
   PlayerSettings.Android.bundleVersionCode=6;
   PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
   PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3});
   AssetDatabase.SaveAssets();
  }
  [MenuItem("Cuu Thien/2. Build Windows x64")]
  public static void Windows(){Setup();Build(BuildTarget.StandaloneWindows64,"Builds/Windows/CuuThien.exe");}
  [MenuItem("Cuu Thien/3. Build Android APK")]
  public static void Android(){Setup();EditorUserBuildSettings.buildAppBundle=false;EditorUserBuildSettings.exportAsGoogleAndroidProject=false;PlayerSettings.Android.useCustomKeystore=false;Build(BuildTarget.Android,"Builds/Android/CuuThien.apk");}
  static void Build(BuildTarget target,string path){Directory.CreateDirectory(Path.GetDirectoryName(path));var r=BuildPipeline.BuildPlayer(new[]{Scene},path,target,BuildOptions.None);Debug.Log("Build result: "+r.summary.result+" / errors: "+r.summary.totalErrors);if(r.summary.result!=BuildResult.Succeeded||!File.Exists(path))throw new System.Exception("Build failed: "+r.summary.result);Debug.Log("Build: "+path);}
 }
}
