using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class MakeDemo {
 public static void Build(){
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  new GameObject("Capsule Shift").AddComponent<PeelStudio>();
  EditorSceneManager.SaveScene(scene,"Assets/Opening.unity");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Opening.unity",true)};
  PlayerSettings.companyName="CapsuleDepartmentTrial";PlayerSettings.productName="CAPSULE DEPARTMENT Trial 63";
  PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.runInBackground=true;
  AssetDatabase.SaveAssets();
  string dest=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Win62/CapsuleShift.exe"));
  Directory.CreateDirectory(Path.GetDirectoryName(dest));
  var result=BuildPipeline.BuildPlayer(new[]{"Assets/Opening.unity"},dest,BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Player build failed");
  Debug.Log("CAPSULE BUILD COMPLETE");
 }
}

