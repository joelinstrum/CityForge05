using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
namespace CityForge.V5 {
// Opt-in standalone diagnostic. Normal launches never instantiate this component.
public sealed class RegionPanBenchmark : MonoBehaviour {
 const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(Array.IndexOf(Environment.GetCommandLineArgs(),"--region-pan-benchmark")>=0)new GameObject("Opt-in regional pan benchmark").AddComponent<RegionPanBenchmark>();}
 IEnumerator Start(){
  yield return new WaitForSecondsRealtime(5);
  var f=FindFirstObjectByType<FrontEnd>();if(f==null)yield break;
  typeof(FrontEnd).GetMethod("OpenRegion",Flags).Invoke(f,null);
  yield return null;yield return null;
  var v=FindFirstObjectByType<RegionalReliefView>();if(v==null||!v.SelectionLocked){Debug.LogError("Benchmark requires existing locked region");yield break;}
  typeof(RegionalReliefView).GetField("zoomFactor",Flags).SetValue(v,.5406266f);
  typeof(RegionalReliefView).GetField("panOffset",Flags).SetValue(v,new Vector3(.3168341f,0,.37553522f));
  typeof(RegionalReliefView).GetField("snapCamera",Flags).SetValue(v,true);
  // Warm shaders, TAA history and caches without including startup in results.
  for(int i=0;i<120;i++){v.Navigate(Vector2.zero,0,0,.00001f,Time.unscaledDeltaTime);yield return null;}
  var times=new List<float>(360);var timings=new FrameTiming[1];double gpu=0,cpu=0;int samples=0;
  for(int i=0;i<360;i++){
   v.Navigate(new Vector2(i<180?1:-1,0),0,0,0,Time.unscaledDeltaTime);
   FrameTimingManager.CaptureFrameTimings();yield return null;
   times.Add(Time.unscaledDeltaTime*1000);
   if(FrameTimingManager.GetLatestTimings(1,timings)>0){gpu+=timings[0].gpuFrameTime;cpu+=timings[0].cpuMainThreadFrameTime;samples++;}
  }
  float total=0;foreach(float t in times)total+=t;times.Sort();
  var result=new Results{frames=times.Count,meanFrameMs=total/times.Count,medianFrameMs=times[times.Count/2],p95FrameMs=times[(int)(times.Count*.95f)],meanGpuMs=samples>0?gpu/samples:0,meanMainThreadMs=samples>0?cpu/samples:0,screenWidth=Screen.width,screenHeight=Screen.height,renderWidth=v.RenderWidth,renderHeight=v.RenderHeight,meshResolution=v.gridResolution,device=SystemInfo.graphicsDeviceName,developmentBuild=Debug.isDebugBuild};
  yield return new WaitForSecondsRealtime(.8f);result.idleRenderWidth=v.RenderWidth;result.idleRenderHeight=v.RenderHeight;
  var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"--benchmark-output");string path=at>=0&&at+1<args.Length?args[at+1]:Path.Combine(Application.persistentDataPath,"Standalone-Panning.json");
  Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,JsonUtility.ToJson(result,true));
  typeof(RegionalReliefView).GetField("panOffset",Flags).SetValue(v,new Vector3(.3168341f,0,.37553522f));typeof(RegionalReliefView).GetField("snapCamera",Flags).SetValue(v,true);
  Debug.Log("Standalone regional benchmark complete: "+path);Destroy(gameObject);
 }
 [Serializable]class Results{public int frames,screenWidth,screenHeight,renderWidth,renderHeight,idleRenderWidth,idleRenderHeight,meshResolution;public float meanFrameMs,medianFrameMs,p95FrameMs;public double meanGpuMs,meanMainThreadMs;public string device;public bool developmentBuild;}
}
}
