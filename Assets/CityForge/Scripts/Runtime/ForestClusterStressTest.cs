using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
namespace CityForge.V5 {
// Dedicated Manhattan stress scene. Uses runtime copies of the approved definition.
[DefaultExecutionOrder(100)]
public sealed class ForestClusterStressTest:MonoBehaviour {
 [Serializable]public sealed class Result {public string name;public int clusters,trees,frames,renderWidth,renderHeight,movingFrames,cpuSamples,gpuSamples;public double frameMeanMs,frameMedianMs,frameP95Ms,cpuMeanMs,cpuP95Ms,gpuMeanMs,gpuP95Ms,drawCallsMean,trianglesMean;}
 [Serializable]public sealed class Placement {public int seed,core,detailed;public Vector3 centre;public float rotation,minGroundClearance;}
 [Serializable]public sealed class Report {public string unity,device,gpu,os;public int screenWidth,screenHeight,vsync;public bool lightweight;public string source="nyc-lower-manhattan-40km-v1",district="3,3 (zero-based)",environment="Unity Editor, native 30 FPS idle / 60 FPS movement caps";public List<Placement> placements=new List<Placement>();public List<Result> results=new List<Result>();}
 public bool lightweightBenchmark; public Shader buildUnlitReference;
 public int requestedClusters=6,activeClusters=6;public bool ready,benchmarkRunning;public string status="Loading Manhattan district";public int visibleClusters;
 public Report report=new Report();public string outputPath;
 ForestCanopyLab host;BayDistrictView district;Terrain terrain;Camera cameraView;
 readonly List<ForestClusterLab> clusters=new List<ForestClusterLab>();readonly List<ForestClusterDefinition> owned=new List<ForestClusterDefinition>();readonly List<List<Matrix4x4>> matrices=new List<List<Matrix4x4>>();
 readonly List<double> frameMs=new List<double>(),cpuMs=new List<double>(),gpuMs=new List<double>(),calls=new List<double>(),triangles=new List<double>();readonly FrameTiming[] timings=new FrameTiming[1];ulong lastTimestamp;int stage=-1,movingFrames;float caseStart;double nextTiming;Vector3 overview;float emaFrame;
 static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
 public int CoreCount{get{int n=0;foreach(var f in clusters)n+=f.InteriorPoints.Count;return n;}}
 public int DetailedCount{get{int n=0;foreach(var f in clusters)n+=f.DetailedTreeCount;return n;}}
 public int ClusterCount=>clusters.Count;
 void Start(){host=GetComponent<ForestCanopyLab>();district=host.District;terrain=district.GetComponentInChildren<Terrain>();cameraView=host.ViewCamera;host.enabled=false;Build();}
 float Ground(Vector3 p)=>terrain.SampleHeight(p)+terrain.transform.position.y;
 bool DryFootprint(Vector3 p){float sea=RegionalTerrainData.Bay.Metadata.seaLevelMetres,min=float.MaxValue,max=float.MinValue;for(int z=-2;z<=2;z++)for(int x=-2;x<=2;x++){var q=p+new Vector3(x*55,0,z*55);float h=Ground(q);if(h<sea+1)return false;min=Mathf.Min(min,h);max=Mathf.Max(max,h);}return max-min<18;}
 void Build(){var rng=new System.Random(10291);var candidates=new List<Vector3>();for(int z=-780;z<=780;z+=65)for(int x=-780;x<=780;x+=65){var p=new Vector3(x,0,z);if(DryFootprint(p))candidates.Add(p);}var centres=new List<Vector3>();var targets=new[]{new Vector3(0,0,-230),new Vector3(-320,0,-230),new Vector3(320,0,-230),new Vector3(-320,0,160),new Vector3(0,0,160),new Vector3(320,0,160)};
  for(int i=0;i<requestedClusters;i++){Vector3? chosen=null;float best=float.MaxValue;foreach(var p in candidates){bool near=false;foreach(var old in centres)if((old-p).sqrMagnitude<235*235){near=true;break;}if(near)continue;float score=(p-targets[i%targets.Length]).sqrMagnitude+(float)rng.NextDouble()*200;if(score<best){best=score;chosen=p;}}if(!chosen.HasValue)break;centres.Add(chosen.Value);}
  var template=Resources.Load<ForestClusterDefinition>("ForestCanopyLab/ForestCluster");for(int i=0;i<centres.Count;i++){var def=Instantiate(template);owned.Add(def);def.name="Stress instance definition "+(i+1);def.seed=template.seed+i*101;float yaw=i==0?0:(i*71)%360;var polygon=new Vector2[template.boundary.Length];var rotation=Quaternion.Euler(0,yaw,0);for(int j=0;j<polygon.Length;j++){var p=rotation*new Vector3(template.boundary[j].x,0,template.boundary[j].y);polygon[j]=new Vector2(p.x,p.z);}def.boundary=polygon;def.edgeVisible=true;
   ForestClusterLab f;if(i==0)f=host.Cluster;else f=new GameObject("Forest cluster stress instance "+(i+1)).AddComponent<ForestClusterLab>();if(i>0)f.transform.SetParent(transform,false);f.Initialize(terrain,centres[i],district,def);clusters.Add(f);var list=new List<Matrix4x4>();float clearance=float.MaxValue;foreach(var p in f.InteriorPoints)clearance=Mathf.Min(clearance,p.y-RegionalTerrainData.Bay.Metadata.seaLevelMetres);foreach(var p in f.DetailedLocalPoints)clearance=Mathf.Min(clearance,Ground(centres[i]+new Vector3(p.x,0,p.y))-RegionalTerrainData.Bay.Metadata.seaLevelMetres);
   for(int j=0;j<f.InteriorPoints.Count;j++){int seedIndex=j+i*397;float h=.75f+Hash(seedIndex,3)*.5f,w=.8f+Hash(seedIndex,7)*.4f,z=.85f+Hash(seedIndex,11)*.3f;list.Add(Matrix4x4.TRS(f.InteriorPoints[j],Quaternion.Euler(0,Hash(seedIndex,17)*360,0),new Vector3(w,h,z)));}matrices.Add(list);report.placements.Add(new Placement{seed=def.seed,centre=centres[i],rotation=yaw,core=f.InteriorPoints.Count,detailed=f.DetailedTreeCount,minGroundClearance=clearance});overview+=centres[i];}
  if(clusters.Count==0)throw new InvalidOperationException("No dry forest stress locations found");overview/=clusters.Count;activeClusters=clusters.Count;ApplyCount();ready=true;AutoStartPlayer();status=$"Ready: {clusters.Count} forest clusters";ViewDistrict();}
 static float Hash(int i,int offset){unchecked{uint h=(uint)(i*374761393+offset*668265263);h=(h^(h>>13))*1274126177;return (h&65535)/65535f;}}
 void ApplyCount(){activeClusters=Mathf.Clamp(activeClusters,0,clusters.Count);for(int i=0;i<clusters.Count;i++)clusters[i].SetActive(i<activeClusters);}
 void Focus(Vector3 point,int zoom){district.SetZoomLevel(zoom);typeof(BayDistrictView).GetField("focus",Flags).SetValue(district,point);typeof(BayDistrictView).GetField("yaw",Flags).SetValue(district,325f);}
 public void ViewDistrict(){Focus(overview,2);}
 public void Visit(int index){if(index<clusters.Count)Focus(clusters[index].Origin+new Vector3(0,0,-30),6);}
 public void SetCount(int count){activeClusters=count;ApplyCount();}
 void LateUpdate(){if(!ready)return;ApplyCount();visibleClusters=0;var planes=GeometryUtility.CalculateFrustumPlanes(cameraView);for(int i=0;i<activeClusters;i++){var centre=clusters[i].Origin;centre.y=Ground(centre)+15;if(!GeometryUtility.TestPlanesAABB(planes,new Bounds(centre,new Vector3(210,100,210))))continue;visibleClusters++;host.SharedCanopyRenderer.Draw(matrices[i],cameraView,host.SharedFoliage,true,clusters[i].definition.seed);}}
 public void StartBenchmark(){if(!ready||benchmarkRunning)return;report.unity=Application.unityVersion;report.device=SystemInfo.processorType;report.gpu=SystemInfo.graphicsDeviceName;report.os=SystemInfo.operatingSystem;report.screenWidth=Screen.width;report.screenHeight=Screen.height;report.vsync=QualitySettings.vSyncCount;report.lightweight=lightweightBenchmark;report.environment=Application.isEditor?"Unity Editor":"Standalone macOS release";report.results.Clear();benchmarkRunning=true;stage=-1;BeginNext();}
 void BeginNext(){stage++;if(stage>=6){benchmarkRunning=false;status="Benchmark complete";SetCount(clusters.Count);ViewDistrict();if(!string.IsNullOrEmpty(outputPath))SaveReport(outputPath);return;}int count=stage==0?0:stage==1?1:stage==2?Mathf.Min(3,clusters.Count):clusters.Count;SetCount(count);if(stage<4)ViewDistrict();else Visit(0);frameMs.Clear();cpuMs.Clear();gpuMs.Clear();calls.Clear();triangles.Clear();movingFrames=0;lastTimestamp=0;caseStart=Time.realtimeSinceStartup;status=CaseName()+" — warming";}
 string CaseName()=>stage<4?$"{activeClusters} clusters / district overview":stage==4?"All clusters / zoom 6 idle":"All clusters / zoom 6 pan";
 void AutoStartPlayer(){
#if !UNITY_EDITOR
 var args=Environment.GetCommandLineArgs();for(int i=0;i<args.Length-1;i++)if(args[i]=="-forestReport"){outputPath=args[i+1];lightweightBenchmark=true;Invoke(nameof(StartBenchmark),8);}
#endif
 }
 void Update(){if(!ready)return;emaFrame=Mathf.Lerp(emaFrame,Time.unscaledDeltaTime*1000,.08f);if(!benchmarkRunning)return;float elapsed=Time.realtimeSinceStartup-caseStart;if(stage==5){var a=clusters[0].Origin+new Vector3(0,0,-30);var b=clusters[Mathf.Min(1,clusters.Count-1)].Origin+new Vector3(0,0,-30);float t=Mathf.PingPong(elapsed*45/Mathf.Max(1,Vector3.Distance(a,b)),1);typeof(BayDistrictView).GetField("focus",Flags).SetValue(district,Vector3.Lerp(a,b,t));}
  if(!lightweightBenchmark)FrameTimingManager.CaptureFrameTimings();if(elapsed<3)return;status=CaseName()+" — sampling";frameMs.Add(Time.unscaledDeltaTime*1000);if(district.UsingMovementResolution)movingFrames++;
  if(!lightweightBenchmark&&FrameTimingManager.GetLatestTimings(1,timings)>0&&timings[0].frameStartTimestamp!=lastTimestamp){lastTimestamp=timings[0].frameStartTimestamp;if(timings[0].cpuFrameTime>0)cpuMs.Add(timings[0].cpuFrameTime);if(timings[0].gpuFrameTime>0)gpuMs.Add(timings[0].gpuFrameTime);}
#if UNITY_EDITOR
  if(!lightweightBenchmark){calls.Add(UnityEditor.UnityStats.drawCalls);triangles.Add(UnityEditor.UnityStats.triangles);}
#endif
  if(elapsed>=9){report.results.Add(new Result{name=CaseName(),clusters=activeClusters,trees=ActiveTreeCount(),frames=frameMs.Count,renderWidth=district.RenderWidth,renderHeight=district.RenderHeight,movingFrames=movingFrames,frameMeanMs=Mean(frameMs),frameMedianMs=Percentile(frameMs,.5),frameP95Ms=Percentile(frameMs,.95),cpuSamples=cpuMs.Count,cpuMeanMs=Mean(cpuMs),cpuP95Ms=Percentile(cpuMs,.95),gpuSamples=gpuMs.Count,gpuMeanMs=Mean(gpuMs),gpuP95Ms=Percentile(gpuMs,.95),drawCallsMean=Mean(calls),trianglesMean=Mean(triangles)});BeginNext();}}
 int ActiveTreeCount(){int n=0;for(int i=0;i<activeClusters;i++)n+=clusters[i].InteriorPoints.Count+clusters[i].DetailedTreeCount;return n;}
 static double Mean(List<double> values){if(values.Count==0)return 0;double sum=0;foreach(double v in values)sum+=v;return sum/values.Count;}
 static double Percentile(List<double> values,double p){if(values.Count==0)return 0;var sorted=values.ToArray();Array.Sort(sorted);return sorted[Mathf.Clamp((int)Math.Ceiling((sorted.Length-1)*p),0,sorted.Length-1)];}
 public void SaveReport(string path){Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,JsonUtility.ToJson(report,true));}
 void OnGUI(){if(!ready){GUI.Label(new Rect(20,100,500,30),status);return;}GUI.Box(new Rect(16,100,350,345),"Lower Manhattan — district 3,3 stress test");GUI.Label(new Rect(26,130,330,24),$"{activeClusters}/{ClusterCount} clusters · {ActiveTreeCount():N0} trees");GUI.Label(new Rect(26,157,330,24),$"Core {CoreCount:N0} · detailed {DetailedCount:N0} (all)");GUI.Label(new Rect(26,184,330,24),$"Visible groups {visibleClusters} · frame {emaFrame:F1}ms");if(!benchmarkRunning){for(int i=0;i<4;i++){int value=i==0?0:i==1?1:i==2?3:ClusterCount;if(GUI.Button(new Rect(26+i*82,216,76,28),value+" clusters"))SetCount(value);}if(GUI.Button(new Rect(26,254,158,28),"District overview"))ViewDistrict();if(GUI.Button(new Rect(192,254,158,28),"Run benchmark"))StartBenchmark();for(int i=0;i<ClusterCount;i++)if(GUI.Button(new Rect(26+(i%3)*110,293+(i/3)*32,102,26),"Visit cluster "+(i+1)))Visit(i);}GUI.Label(new Rect(26,365,330,48),status);GUI.Label(new Rect(26,416,330,24),"Native lighting / camera / adaptive panning");}
 void OnDestroy(){foreach(var def in owned)if(def!=null)Destroy(def);}
}
}
