using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// On-demand playable-scale terrain, not a second geographical generator.
public sealed class BayDistrictView:MonoBehaviour {
 GameObject front;TerrainData terrainData;Mesh waterMesh;VolumeProfile lighting;Camera cameraView;Vector3 focus;float distance=6500,pitch=45,yaw=-35;const int Layer=29;
 TerrainLayer[] ownedGroundLayers;Terrain terrainInstance;float halfWidth,halfDepth;Vector3 cameraVelocity;bool snapCamera=true,manualTilt,navigationDetail;Text zoomLabel;Button zoomIn,zoomOut;
 readonly float[] zoomDistances=new float[6];readonly float[] zoomPitches={45,45,40,32,25,20};int zoomLevel=1;
 RenderTexture fullTarget,motionTarget;RawImage worldImage;WaterSurface waterSurface;float navigationUntil;int qualityLevel=-1;
 public int RenderWidth=>cameraView!=null&&cameraView.targetTexture!=null?cameraView.targetTexture.width:0;
 public int RenderHeight=>cameraView!=null&&cameraView.targetTexture!=null?cameraView.targetTexture.height:0;
 public bool UsingMovementResolution=>cameraView!=null&&cameraView.targetTexture==motionTarget;
 public int ZoomLevel=>zoomLevel;
 public Vector3 FocusPoint=>focus;
 public float ClosePanSpeedMultiplier=2f;
 public float PanSpeedMetresPerSecond=>distance*.35f*(zoomLevel>=3?ClosePanSpeedMultiplier:1f);
 public const float ClosestHeightMetres=22.86f;
 public void SetZoomLevel(int level){zoomLevel=Mathf.Clamp(level,1,6);navigationUntil=Time.unscaledTime+.4f;distance=zoomDistances[zoomLevel-1];if(!manualTilt)pitch=zoomPitches[zoomLevel-1];if(zoomLabel!=null)zoomLabel.text="Zoom "+zoomLevel+" / 6";if(zoomIn!=null)zoomIn.interactable=zoomLevel<6;if(zoomOut!=null)zoomOut.interactable=zoomLevel>1;}
 public void StepZoom(int step){SetZoomLevel(zoomLevel+step);}

 public static void Open(int column,int row,FrontEnd owner){var go=new GameObject("Bay district "+column+","+row+" — authoritative terrain");var controller=go.AddComponent<BayDistrictView>();controller.front=owner.gameObject;controller.Build(column,row);owner.gameObject.SetActive(false);var input=new GameObject("Bay district input",typeof(EventSystem),typeof(InputSystemUIInputModule));input.transform.SetParent(go.transform,false);input.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();}
 void Build(int column,int row){var data=RegionalTerrainData.Bay;var w=data.Window(column,row);distance=w.widthMetres*1.3f;halfWidth=w.widthMetres*.5f;halfDepth=w.depthMetres*.5f;
 for(int i=0;i<5;i++)zoomDistances[i]=distance/Mathf.Pow(2,i);
 zoomDistances[5]=ClosestHeightMetres/Mathf.Sin(20*Mathf.Deg2Rad);
 terrainData=data.CreateDistrict(column,row);var terrain=Terrain.CreateTerrainGameObject(terrainData);terrainInstance=terrain.GetComponent<Terrain>();terrain.name="Source window "+column+","+row;terrain.layer=Layer;terrain.transform.SetParent(transform,false);terrain.transform.position=new Vector3(-w.widthMetres*.5f,data.Metadata.terrainMinMetres,-w.depthMetres*.5f);terrain.GetComponent<Terrain>().drawTreesAndFoliage=false;terrain.GetComponent<Terrain>().materialTemplate=Resources.Load<Material>("RegionalRelief/DistrictTerrain");var layer=Resources.Load<TerrainLayer>("RegionalRelief/DistrictGround");if(layer!=null)terrainData.terrainLayers=new[]{layer};var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");if(cover!=null)ownedGroundLayers=cover.Apply(terrainInstance,data,w);
 DistrictForestGrove.Plant(this,terrainInstance,data,w,column,row);
 DistrictGroundDebris.Attach(this,terrainInstance,data,w);
 DistrictSurroundings.Build(this,terrainInstance,data,w);
 BuildWater(data,w);
 cameraView=new GameObject("Bay district camera").AddComponent<Camera>();cameraView.transform.SetParent(transform,false);cameraView.cullingMask=1<<Layer;cameraView.fieldOfView=59;cameraView.nearClipPlane=1;cameraView.farClipPlane=25000;cameraView.depth=10;cameraView.allowHDR=true;cameraView.allowDynamicResolution=false;var hd=cameraView.gameObject.AddComponent<HDAdditionalCameraData>();hd.volumeLayerMask=1<<Layer;hd.antialiasing=HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;hd.clearColorMode=HDAdditionalCameraData.ClearColorMode.Sky;
 var sun=new GameObject("Bay district daylight").AddComponent<Light>();sun.transform.SetParent(transform,false);sun.gameObject.layer=Layer;sun.type=LightType.Directional;sun.cullingMask=1<<Layer;sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(60,315,0);var sunData=sun.gameObject.AddComponent<HDAdditionalLightData>();sunData.softnessScale=.5f;sunData.shadowDimmer=.6f;sun.lightUnit=LightUnit.Lux;sun.intensity=70000;lighting=RegionalReliefView.CreateLighting(transform,Layer,13f);var skyPreset=Resources.Load<VolumeProfile>("RegionalRelief/DistrictSky");if(skyPreset!=null&&skyPreset.TryGet<PhysicallyBasedSky>(out var approvedSky)){lighting.Remove<GradientSky>();lighting.components.Add(Instantiate(approvedSky));lighting.TryGet<VisualEnvironment>(out var environment);environment.skyType.Override(SkySettings.GetUniqueID(typeof(PhysicallyBasedSky)));}lighting.TryGet<HDShadowSettings>(out var shadows);shadows.maxShadowDistance.Override(6000);focus=new Vector3(0,Mathf.Max(0,data.Sample(column*w.widthMetres+w.widthMetres*.5f,row*w.depthMetres+w.depthMetres*.5f)),0);
 var canvas=new GameObject("District source information",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.transform.SetParent(transform,false);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=200;var button=new GameObject("Back to Bay region",typeof(RectTransform),typeof(Image),typeof(Button));button.transform.SetParent(canvas.transform,false);var rect=button.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(20,-20);rect.sizeDelta=new Vector2(430,70);button.GetComponent<Image>().color=new Color(.025f,.055f,.075f,.95f);button.GetComponent<Button>().onClick.AddListener(Close);var label=new GameObject("Label",typeof(RectTransform),typeof(Text));label.transform.SetParent(button.transform,false);var lr=label.GetComponent<RectTransform>();lr.anchorMin=Vector2.zero;lr.anchorMax=Vector2.one;lr.offsetMin=lr.offsetMax=Vector2.zero;var text=label.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=17;text.alignment=TextAnchor.MiddleCenter;text.text="← "+(RegionalTerrainData.PreviewSourceId==null?"Bay region":data.Metadata.displayName)+"  /  District "+(column+1)+","+(row+1)+"\n"+(w.widthMetres/1000).ToString("0.##")+" × "+(w.depthMetres/1000).ToString("0.##")+" km · true elevation · NOAA "+data.Metadata.verticalDatum;text.raycastTarget=false;
 zoomOut=ZoomButton(canvas.transform,"Zoom out","−",-244,()=>StepZoom(-1));
 zoomIn=ZoomButton(canvas.transform,"Zoom in","+",-64,()=>StepZoom(1));
 var status=new GameObject("Zoom level",typeof(RectTransform),typeof(Text));status.transform.SetParent(canvas.transform,false);var sr=status.GetComponent<RectTransform>();sr.anchorMin=sr.anchorMax=new Vector2(1,0);sr.pivot=new Vector2(.5f,0);sr.anchoredPosition=new Vector2(-154,30);sr.sizeDelta=new Vector2(120,56);zoomLabel=status.GetComponent<Text>();zoomLabel.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");zoomLabel.fontSize=20;zoomLabel.alignment=TextAnchor.MiddleCenter;zoomLabel.raycastTarget=false;zoomLabel.color=new Color(1,.87f,.57f);SetZoomLevel(1);BuildWorldImage();ApplySurfaceQuality();
 }
 Button ZoomButton(Transform parent,string name,string caption,float x,UnityEngine.Events.UnityAction action){var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);var r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(1,0);r.pivot=new Vector2(.5f,0);r.anchoredPosition=new Vector2(x,30);r.sizeDelta=new Vector2(64,56);go.GetComponent<Image>().color=new Color(.025f,.055f,.075f,.95f);var button=go.GetComponent<Button>();button.onClick.AddListener(action);var label=new GameObject("Label",typeof(RectTransform),typeof(Text));label.transform.SetParent(go.transform,false);var lr=label.GetComponent<RectTransform>();lr.anchorMin=Vector2.zero;lr.anchorMax=Vector2.one;lr.offsetMin=lr.offsetMax=Vector2.zero;var text=label.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.text=caption;text.fontSize=30;text.alignment=TextAnchor.MiddleCenter;text.color=new Color(1,.87f,.57f);text.raycastTarget=false;return button;}

 void BuildWorldImage(){
  var canvas=new GameObject("District world image — native UI separate",typeof(Canvas));canvas.transform.SetParent(transform,false);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=100;
  var image=new GameObject("Adaptive HDRP district image",typeof(RectTransform),typeof(CanvasRenderer),typeof(RawImage));image.transform.SetParent(canvas.transform,false);worldImage=image.GetComponent<RawImage>();worldImage.raycastTarget=false;var rect=image.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
  var clear=new GameObject("District display clear camera").AddComponent<Camera>();clear.transform.SetParent(transform,false);clear.cullingMask=0;clear.depth=-20;var hd=clear.gameObject.AddComponent<HDAdditionalCameraData>();hd.clearColorMode=HDAdditionalCameraData.ClearColorMode.Color;hd.backgroundColorHDR=new Color(.025f,.055f,.075f);hd.volumeLayerMask=0;
  ResizeTargets();
 }
 static RenderTexture NewTarget(int w,int h,string label){var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGBHalf){name=label,filterMode=FilterMode.Bilinear,useDynamicScale=false,antiAliasing=1};rt.Create();return rt;}
 static void ReleaseTarget(RenderTexture rt){if(rt!=null){rt.Release();Destroy(rt);}}
 void ResizeTargets(){int w=Mathf.Max(16,Screen.width),h=Mathf.Max(16,Screen.height);if(fullTarget!=null&&fullTarget.width==w&&fullTarget.height==h)return;cameraView.targetTexture=null;ReleaseTarget(fullTarget);ReleaseTarget(motionTarget);fullTarget=NewTarget(w,h,"Native district HDRP");motionTarget=NewTarget(Mathf.Max(16,Mathf.RoundToInt(w/3f)),Mathf.Max(16,Mathf.RoundToInt(h/3f)),"Navigation district HDRP");cameraView.aspect=w/(float)h;cameraView.targetTexture=fullTarget;worldImage.texture=fullTarget;}
 void UpdateResolution(bool moving){ResizeTargets();var next=moving?motionTarget:fullTarget;if(cameraView.targetTexture!=next){cameraView.targetTexture=next;worldImage.texture=next;}ApplyNavigationDetail(moving);Application.targetFrameRate=moving?60:30;}
 // Camera-local LOD bias avoids mutating thousands of tree groups or global quality.
 void ApplyNavigationDetail(bool moving){
  if(navigationDetail==moving)return;navigationDetail=moving;
  terrainInstance.heightmapPixelError=TerrainPixelError(zoomLevel,moving);
  var hd=cameraView.GetComponent<HDAdditionalCameraData>();hd.customRenderingSettings=true;
  hd.renderingPathCustomFrameSettings.lodBiasMode=LODBiasMode.ScaleQualitySettings;
  hd.renderingPathCustomFrameSettings.lodBias=.5f;
  hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.LODBiasMode]=moving;
  hd.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.LODBias]=moving;
 }
 static float TerrainPixelError(int zoom,bool moving){float normal=new float[]{40,28,18,8,4,2}[zoom-1];return moving?Mathf.Min(80,normal*4):normal;}
 void ApplySurfaceQuality(){if(qualityLevel==zoomLevel)return;qualityLevel=zoomLevel;if(lighting!=null&&lighting.TryGet<HDShadowSettings>(out var shadows))shadows.maxShadowDistance.Override(new float[]{6000,6000,6000,1200,600,300}[zoomLevel-1]);terrainInstance.heightmapPixelError=TerrainPixelError(zoomLevel,navigationDetail);if(waterSurface!=null){bool close=zoomLevel>=4;waterSurface.ripples=close;waterSurface.caustics=close;waterSurface.largeBand1Multiplier=close?1:0;}}
 void BuildWater(RegionalTerrainData data,RegionWindow w){
  var vertices=new List<Vector3>();var triangles=new List<int>();int n=w.samples;float spacing=w.widthMetres/(n-1);var signedDepth=new float[n*n];for(int z=0;z<n;z++)for(int x=0;x<n;x++)signedDepth[z*n+x]=data.TidalSignedDepth(w.originXMetres+x*spacing,w.originZMetres+z*spacing);
  var input=new Vector3[3];var depth=new float[3];var clipped=new Vector3[4];
  Vector3 Point(int x,int z)=>new Vector3(x*spacing-w.widthMetres*.5f,0,z*spacing-w.depthMetres*.5f);
  bool Full(int x,int z)=>signedDepth[z*n+x]>=0&&signedDepth[z*n+x+1]>=0&&signedDepth[(z+1)*n+x]>=0&&signedDepth[(z+1)*n+x+1]>=0;
  void Quad(int x0,int x1,int z){int a=vertices.Count;vertices.Add(Point(x0,z));vertices.Add(Point(x0,z+1));vertices.Add(Point(x1,z));vertices.Add(Point(x1,z+1));triangles.Add(a);triangles.Add(a+1);triangles.Add(a+2);triangles.Add(a+2);triangles.Add(a+1);triangles.Add(a+3);}
  void Triangle(int ax,int az,int bx,int bz,int cx,int cz){input[0]=Point(ax,az);input[1]=Point(bx,bz);input[2]=Point(cx,cz);depth[0]=signedDepth[az*n+ax];depth[1]=signedDepth[bz*n+bx];depth[2]=signedDepth[cz*n+cx];int count=0;for(int k=0;k<3;k++){int j=(k+1)%3;if(depth[k]>=0)clipped[count++]=input[k];if((depth[k]>=0)!=(depth[j]>=0))clipped[count++]=Vector3.LerpUnclamped(input[k],input[j],depth[k]/(depth[k]-depth[j]));}if(count<3)return;int a=vertices.Count;for(int k=0;k<count;k++)vertices.Add(clipped[k]);for(int k=1;k<count-1;k++){triangles.Add(a);triangles.Add(a+k);triangles.Add(a+k+1);}}
  // Merge wet interiors; interpolate shoreline crossings at the source datum contour.
  for(int z=0;z<n-1;z++)for(int x=0;x<n-1;){if(Full(x,z)){int start=x;do{x++;}while(x<n-1&&Full(x,z));Quad(start,x,z);}else{if(signedDepth[z*n+x]>=0||signedDepth[z*n+x+1]>=0||signedDepth[(z+1)*n+x]>=0||signedDepth[(z+1)*n+x+1]>=0){Triangle(x,z,x,z+1,x+1,z);Triangle(x+1,z,x,z+1,x+1,z+1);}x++;}}
 // Continue the same native water across the surrounding source-data scenery.
 var source=RegionalTerrainData.SelectionSource;float sourceX=data.Metadata.sourceOffsetXMetres+w.originXMetres,sourceZ=data.Metadata.sourceOffsetZMetres+w.originZMetres;
 for(int tz=-6;tz<=6;tz++)for(int tx=-6;tx<=6;tx++){
  if(tx==0&&tz==0)continue;float left=tx*w.widthMetres-w.widthMetres*.5f,bottom=tz*w.depthMetres-w.depthMetres*.5f;
  if(sourceX+left+w.widthMetres*.5f<0||sourceZ+bottom+w.depthMetres*.5f<0||sourceX+left+w.widthMetres*1.5f>source.Metadata.widthMetres||sourceZ+bottom+w.depthMetres*1.5f>source.Metadata.depthMetres)continue;
  int resolution=Mathf.Max(Mathf.Abs(tx),Mathf.Abs(tz))==1?64:16;
  float cellX=w.widthMetres/resolution,cellZ=w.depthMetres/resolution;
  void ContextTriangle(Vector3 a,Vector3 b,Vector3 c){input[0]=a;input[1]=b;input[2]=c;for(int i=0;i<3;i++)depth[i]=source.TidalSignedDepth(sourceX+input[i].x+w.widthMetres*.5f,sourceZ+input[i].z+w.depthMetres*.5f);int count=0;for(int i=0;i<3;i++){int j=(i+1)%3;if(depth[i]>=0)clipped[count++]=input[i];if((depth[i]>=0)!=(depth[j]>=0))clipped[count++]=Vector3.LerpUnclamped(input[i],input[j],depth[i]/(depth[i]-depth[j]));}if(count<3)return;int start=vertices.Count;for(int i=0;i<count;i++)vertices.Add(clipped[i]);for(int i=1;i<count-1;i++){triangles.Add(start);triangles.Add(start+i);triangles.Add(start+i+1);}}
  for(int z=0;z<resolution;z++)for(int x=0;x<resolution;x++){var a=new Vector3(left+x*cellX,0,bottom+z*cellZ);var b=a+new Vector3(0,0,cellZ);var c=a+new Vector3(cellX,0,0);var d=a+new Vector3(cellX,0,cellZ);ContextTriangle(a,b,c);ContextTriangle(c,b,d);}
 }
 if(vertices.Count==0)return;waterMesh=new Mesh{name="Continuous source-datum coastline",indexFormat=IndexFormat.UInt32};waterMesh.SetVertices(vertices);waterMesh.SetTriangles(triangles,0);waterMesh.RecalculateNormals();waterMesh.RecalculateBounds();var go=new GameObject("Native HDRP Bay water",typeof(MeshFilter),typeof(MeshRenderer));go.layer=Layer;go.transform.SetParent(transform,false);go.transform.localPosition=Vector3.up*data.Metadata.seaLevelMetres;go.GetComponent<MeshFilter>().sharedMesh=waterMesh;go.GetComponent<MeshRenderer>().enabled=false;var water=go.AddComponent<WaterSurface>();waterSurface=water;water.surfaceType=WaterSurfaceType.OceanSeaLake;water.geometryType=WaterGeometryType.Custom;water.meshRenderers=new List<MeshRenderer>{go.GetComponent<MeshRenderer>()};water.largeWindSpeed=5;water.largeBand0Multiplier=.05f;water.ripples=true;water.ripplesWindSpeed=2;water.absorptionDistance=18;water.refractionColor=new Color(.02f,.55f,.55f);water.scatteringColor=new Color(0,.4f,.45f).linear;water.foam=false;water.maxRefractionDistance=1;water.ambientScattering=.35f;}
 float GroundHeight(Vector3 point){return Mathf.Max(RegionalTerrainData.Bay.Metadata.seaLevelMetres,terrainInstance.SampleHeight(point)+terrainInstance.transform.position.y);}
 void Update(){
  float dt=Mathf.Min(Time.unscaledDeltaTime,.1f);var previousPosition=cameraView.transform.position;var previousRotation=cameraView.transform.rotation;var k=Keyboard.current;
  if(k!=null){
   bool editing=EventSystem.current!=null&&EventSystem.current.currentSelectedGameObject!=null&&EventSystem.current.currentSelectedGameObject.GetComponent<InputField>()!=null;
   if(!editing){bool shift=k.leftShiftKey.isPressed||k.rightShiftKey.isPressed;
    float horizontal=(k.rightArrowKey.isPressed?1:0)-(k.leftArrowKey.isPressed?1:0),vertical=(k.upArrowKey.isPressed?1:0)-(k.downArrowKey.isPressed?1:0);
    if(horizontal!=0||vertical!=0)navigationUntil=Time.unscaledTime+.4f;
    if(shift){yaw+=horizontal*55*dt;if(vertical!=0){manualTilt=true;pitch=Mathf.Clamp(pitch-vertical*35*dt,10,80);}}
    else focus+=Quaternion.Euler(0,yaw,0)*new Vector3(horizontal,0,vertical).normalized*PanSpeedMetresPerSecond*dt;
    if(k.equalsKey.wasPressedThisFrame||k.numpadPlusKey.wasPressedThisFrame)StepZoom(1);
    if(k.minusKey.wasPressedThisFrame||k.numpadMinusKey.wasPressedThisFrame)StepZoom(-1);
    if(k.homeKey.wasPressedThisFrame){focus=Vector3.zero;manualTilt=false;yaw=-35;SetZoomLevel(1);}
    if(k.escapeKey.wasPressedThisFrame){Close();return;}
   }
  }
  var mouse=Mouse.current;if(mouse!=null&&(EventSystem.current==null||!EventSystem.current.IsPointerOverGameObject())){float wheel=mouse.scroll.ReadValue().y;if(Mathf.Abs(wheel)>.01f)StepZoom(wheel>0?1:-1);}
  focus.x=Mathf.Clamp(focus.x,-halfWidth,halfWidth);focus.z=Mathf.Clamp(focus.z,-halfDepth,halfDepth);focus.y=GroundHeight(focus);
  var rotation=Quaternion.Euler(pitch,yaw,0);var destination=focus-rotation*Vector3.forward*distance;
  destination.y=Mathf.Max(destination.y,GroundHeight(destination)+3);
  if(zoomLevel==6&&!manualTilt){destination.y=GroundHeight(destination)+ClosestHeightMetres;rotation=Quaternion.LookRotation(focus-destination);}
  if(snapCamera){cameraView.transform.SetPositionAndRotation(destination,rotation);snapCamera=false;}
  else{cameraView.transform.position=Vector3.SmoothDamp(cameraView.transform.position,destination,ref cameraVelocity,.13f,Mathf.Infinity,dt);cameraView.transform.rotation=Quaternion.Slerp(cameraView.transform.rotation,rotation,1-Mathf.Exp(-16*dt));}
  var actual=cameraView.transform.position;float ground=GroundHeight(actual)+3;if(actual.y<ground){actual.y=ground;cameraView.transform.position=actual;cameraVelocity.y=Mathf.Max(0,cameraVelocity.y);}
  ApplySurfaceQuality();bool moving=Time.unscaledTime<navigationUntil||(cameraView.transform.position-previousPosition).sqrMagnitude>.000001f||Quaternion.Angle(previousRotation,cameraView.transform.rotation)>.01f;UpdateResolution(moving);
 }
 public void Close(){gameObject.SetActive(false);front.SetActive(true);Destroy(gameObject);}
 void OnDisable(){if(Application.isPlaying)Application.targetFrameRate=30;}
 void OnDestroy(){if(ownedGroundLayers!=null)foreach(var layer in ownedGroundLayers)if(layer!=null)Destroy(layer);ReleaseTarget(fullTarget);ReleaseTarget(motionTarget);if(terrainData!=null)Destroy(terrainData);if(waterMesh!=null)Destroy(waterMesh);if(lighting!=null)Destroy(lighting);}
}
}
