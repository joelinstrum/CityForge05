using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
namespace CityForge.V5.Editor {
public static class StandalonePanBuild {
 public static void Build(){
  string output="/Users/joelinstrum/Documents/Codex/2026-11-28/ok/outputs";
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/CityForge/Scenes/Startup.unity","Assets/CityForge/Scenes/ForestRiverVictorian.unity","Assets/CityForge/Scenes/TestDistrict.unity"},locationPathName=output+"/CityForge V5.app",target=BuildTarget.StandaloneOSX,options=BuildOptions.None});
  File.WriteAllText(output+"/Standalone-Build.txt",report.summary.result+"\nErrors: "+report.summary.totalErrors+"\nBytes: "+report.summary.totalSize+"\nDuration: "+report.summary.totalTime);
 }
}
}
