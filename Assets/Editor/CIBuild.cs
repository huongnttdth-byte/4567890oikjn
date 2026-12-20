using UnityEditor;
using UnityEngine;
namespace CuuThien {
 public static class CIBuild {
  public static void Run() {
   try {
    switch (EditorUserBuildSettings.activeBuildTarget) {
     case BuildTarget.Android: ProjectSetup.Android(); break;
     case BuildTarget.StandaloneWindows64: ProjectSetup.Windows(); break;
     default: throw new System.InvalidOperationException("Unsupported CI build target: " + EditorUserBuildSettings.activeBuildTarget);
    }
    EditorApplication.Exit(0);
   } catch (System.Exception error) {
    Debug.LogException(error);
    EditorApplication.Exit(1);
   }
  }
 }
}
