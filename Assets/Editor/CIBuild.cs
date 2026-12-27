using UnityEditor;
using UnityEngine;
using System;
using System.IO;
namespace CuuThien {
 public static class CIBuild {
  public static void Run(){
   Directory.CreateDirectory("Builds/Logs");
   try {
    File.WriteAllText("Builds/Logs/result.txt","Unity started: "+Application.unityVersion+"\nTarget: "+EditorUserBuildSettings.activeBuildTarget+"\n");
    if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)throw new InvalidOperationException("Expected Android target");
    ProjectSetup.Android();File.AppendAllText("Builds/Logs/result.txt","Build succeeded\n");EditorApplication.Exit(0);
   } catch(Exception e){Debug.LogException(e);File.AppendAllText("Builds/Logs/result.txt",e.ToString());EditorApplication.Exit(1);}
  }
 }
}
