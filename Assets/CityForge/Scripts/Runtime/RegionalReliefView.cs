using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Full-viewport geographical selection, with a saved region view over one source DEM.
public sealed class RegionalReliefView : RawImage, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler {
 public FrontEnd owner; public int gridResolution=1025; public float verticalExaggeration=3.5f;
 public Camera RenderCamera=>view; public int RenderWidth=>target!=null?target.width:0; public int RenderHeight=>target!=null?target.height:0; public double LastMeshMilliseconds{get;private set;}
 public bool SelectionLocked=>selectionLocked;
 public bool AtFarthest=>zoomFactor>=.9995f;
 public float Tilt=>pitch; public float Heading=>yaw; public float ZoomFactor=>zoomFactor; public Vector3 PanOffset=>panOffset;
 public Rect SelectionBounds=>new Rect(selection.originXMetres,selection.originZMetres,selection.sizeMetres,selection.sizeMetres);
 readonly List<Mesh> ownedMeshes=new List<Mesh>();
 readonly Dictionary<int,Mesh> reliefCache=new Dictionary<int,Mesh>();
 MeshFilter reliefFilter;
 GameObject previewGrid;Material previewGridMaterial;
 GameObject hoverTile;Mesh hoverMesh;Material hoverMaterial;LineRenderer hoverOutline;int hoverColumn=-1,hoverRow=-1;Vector2 lastHoverPointer;Matrix4x4 lastHoverCamera;bool hoverSampled;
 readonly Vector3[] pixelCorners=new Vector3[4];
 readonly Vector2[] fadeCorners=new Vector2[4];
 RegionOutsideFade outsideFade;float fadeOpacity;bool fadeEnabled=true;
 public bool OutsideFadeEnabled=>selectionLocked&&fadeEnabled;
 GameObject world,districtGrid; Transform model; Camera view; RenderTexture target,fullTarget,motionTarget; Mesh landMesh;
 Material land,water,gridMaterial,selectionMaterial; VolumeProfile profile; RegionalTerrainData data;
 LineRenderer selectionOutline; RegionSelectionDefinition selection; bool selectionLocked,dragging; int dragEndedFrame=-1;
 Vector2 dragOffset; Vector3 panOffset; Vector3 contextFocus=>RegionalTerrainData.PreviewSourceId==null?new Vector3(-3.75f,0,-3.75f):SurfacePoint(SelectionBounds.center.x,SelectionBounds.center.y);
 Vector3 cameraVelocity;bool snapCamera=true;float navigationUntil;
 Rect lastCanvasPixels;float lastLayoutScale=-1;
 float homeDistance=30,homeHalfHeight=8,pitch=35.26439f,yaw=45,zoomFactor=1; const int Layer=30;
 float HalfWidth=>data.Metadata.widthMetres*.5f; float HalfDepth=>data.Metadata.depthMetres*.5f;
 protected override void Start(){base.Start();Build();}
 void Build(){
  data=RegionalTerrainData.SelectionSource;
  selection=RegionSelectionStore.Load(data);selectionLocked=selection!=null;
  if(selection==null)selection=new RegionSelectionDefinition{sourceRegionId=data.Metadata.regionId,sourceHeightSha256=data.Metadata.heightSha256,sourceWaterSha256=data.Metadata.waterSha256,originXMetres=7500,originZMetres=11000,sizeMetres=14000};
  if(selectionLocked)RegionalTerrainData.SetActiveSelection(data.Crop(selection.originXMetres,selection.originZMetres,selection.sizeMetres));
  world=new GameObject("Regional HDRP selection — isolated lighting");world.layer=Layer;world.transform.position=new Vector3(0,-1000,0);
  var m=new GameObject("Visual relief only");m.transform.SetParent(world.transform,false);model=m.transform;model.localScale=new Vector3(.001f,.001f*verticalExaggeration,.001f);
  string materialRoot=RegionalTerrainData.PreviewSourceId==null?"RegionalRelief/":"MapPreviews/"+RegionalTerrainData.PreviewSourceId+"/";land=new Material(Resources.Load<Material>(materialRoot+"CartographicLand"));water=new Material(Resources.Load<Material>(materialRoot+"CartographicWater"));
  gridMaterial=new Material(Resources.Load<Material>("RegionalRelief/DistrictGrid"));selectionMaterial=new Material(gridMaterial);selectionMaterial.SetColor("_UnlitColor",new Color(.98f,.73f,.26f,.95f));selectionMaterial.SetFloat("_ZTestTransparent",8);selectionMaterial.SetFloat("_ZTestDepthEqualForOpaque",8);selectionMaterial.SetFloat("_ZWrite",0);selectionMaterial.renderQueue=3100;
  SetResolution(2049);SetResolution(1025);BuildWater();
  view=new GameObject("Native-resolution regional camera").AddComponent<Camera>();view.gameObject.layer=Layer;view.transform.SetParent(world.transform,false);view.cullingMask=1<<Layer;view.allowHDR=true;view.allowMSAA=false;view.allowDynamicResolution=false;view.nearClipPlane=.1f;view.farClipPlane=200;view.fieldOfView=38;view.orthographic=true;view.depth=-10;
  var hd=view.gameObject.AddComponent<HDAdditionalCameraData>();hd.clearColorMode=HDAdditionalCameraData.ClearColorMode.Color;hd.backgroundColorHDR=new Color(.012f,.026f,.042f);hd.volumeLayerMask=1<<Layer;hd.antialiasing=HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;hd.allowDynamicResolution=false;
  var sun=new GameObject("Regional relief sun — 35 degrees").AddComponent<Light>();sun.gameObject.layer=Layer;sun.transform.SetParent(world.transform,false);sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(35,315,0);sun.color=Color.white;sun.shadows=LightShadows.Soft;sun.cullingMask=1<<Layer;sun.gameObject.AddComponent<HDAdditionalLightData>();sun.lightUnit=LightUnit.Lux;sun.intensity=70000;
  profile=CreateLighting(world.transform,Layer,13.35f);color=Color.white;raycastTarget=true;
  BuildSelectionOutline();BuildPreviewGrid();BuildFadeOverlay();if(selectionLocked){BuildLockedOverlays();fadeOpacity=.58f;}Resize();UpdateOutsideFade(0);owner?.UpdateRegionSelectionUI(this);
 }
 public static VolumeProfile CreateLighting(Transform parent,int layer,float ev){var go=new GameObject("Independent HDRP cartographic volume");go.layer=layer;go.transform.SetParent(parent,false);var v=go.AddComponent<Volume>();v.isGlobal=true;v.priority=100;var p=ScriptableObject.CreateInstance<VolumeProfile>();v.sharedProfile=p;
 var env=p.Add<VisualEnvironment>();env.skyType.Override(SkySettings.GetUniqueID(typeof(GradientSky)));env.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
 var sky=p.Add<GradientSky>();sky.top.Override(new Color(.42f,.48f,.56f));sky.middle.Override(new Color(.58f,.61f,.65f));sky.bottom.Override(new Color(.38f,.40f,.43f));sky.skyIntensityMode.Override(SkyIntensityMode.Lux);sky.desiredLuxValue.Override(15000);
 var e=p.Add<Exposure>();e.mode.Override(ExposureMode.Fixed);e.fixedExposure.Override(ev);p.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);p.Add<Fog>().enabled.Override(false);var shadow=p.Add<HDShadowSettings>();shadow.maxShadowDistance.Override(120);return p;}
 void Object(string name,Mesh mesh,Material mat){if(mesh!=landMesh)ownedMeshes.Add(mesh);var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.layer=Layer;go.transform.SetParent(model,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=mat;}
 public void SetResolution(int n){if(n!=513&&n!=1025&&n!=2049)throw new ArgumentOutOfRangeException();var sw=System.Diagnostics.Stopwatch.StartNew();if(model==null)return;gridResolution=n;if(reliefCache.TryGetValue(n,out var cached)){landMesh=cached;if(reliefFilter!=null)reliefFilter.sharedMesh=cached;LastMeshMilliseconds=sw.Elapsed.TotalMilliseconds;return;}int stride=(data.Metadata.samples-1)/(n-1);var vertices=new Vector3[n*n];var uv=new Vector2[n*n];var normals=new Vector3[n*n];var indices=new List<int>((n-1)*(n-1)*6);float spacing=data.Metadata.sampleSpacingMetres;
 for(int z=0;z<n;z++)for(int x=0;x<n;x++){int i=z*n+x,sx=x*stride,sz=z*stride;vertices[i]=new Vector3(sx*spacing-HalfWidth,data.Height(sx,sz),sz*spacing-HalfDepth);uv[i]=new Vector2(x/(float)(n-1),z/(float)(n-1));int xl=Mathf.Max(0,sx-1),xr=Mathf.Min(data.Metadata.samples-1,sx+1),zd=Mathf.Max(0,sz-1),zu=Mathf.Min(data.Metadata.samples-1,sz+1);normals[i]=new Vector3(-(data.Height(xr,sz)-data.Height(xl,sz))/((xr-xl)*spacing),1,-(data.Height(sx,zu)-data.Height(sx,zd))/((zu-zd)*spacing)).normalized;}
 for(int z=0;z<n-1;z++)for(int x=0;x<n-1;x++){int i=z*n+x; // Keep bathymetry geometry; coast clipping uses the canonical mask.
 indices.Add(i);indices.Add(i+n);indices.Add(i+1);indices.Add(i+1);indices.Add(i+n);indices.Add(i+n+1);}
 landMesh=new Mesh{name="Canonical Bay "+n,indexFormat=IndexFormat.UInt32};landMesh.vertices=vertices;landMesh.uv=uv;landMesh.normals=normals;landMesh.SetTriangles(indices,0);landMesh.RecalculateBounds();reliefCache.Add(n,landMesh);if(reliefFilter==null){Object("Source elevation mesh",landMesh,land);reliefFilter=model.Find("Source elevation mesh").GetComponent<MeshFilter>();}else reliefFilter.sharedMesh=landMesh;sw.Stop();LastMeshMilliseconds=sw.Elapsed.TotalMilliseconds;}
 void BuildWater(){var mesh=new Mesh{name="Datum water plane"};mesh.vertices=new[]{new Vector3(-HalfWidth,data.Metadata.seaLevelMetres,-HalfDepth),new Vector3(-HalfWidth,data.Metadata.seaLevelMetres,HalfDepth),new Vector3(HalfWidth,data.Metadata.seaLevelMetres,-HalfDepth),new Vector3(HalfWidth,data.Metadata.seaLevelMetres,HalfDepth)};mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.right,Vector2.one};mesh.triangles=new[]{0,1,2,2,1,3};mesh.RecalculateNormals();Object("MHW 0m — bathymetric coastal colour",mesh,water);}

 Vector3 SurfacePoint(float x,float z,float lift=.012f)=>new Vector3((x-HalfWidth)*.001f,data.SurfaceElevation(x,z)*.001f*verticalExaggeration+lift,(z-HalfDepth)*.001f);
 void BuildSelectionOutline(){
  var go=new GameObject("Movable region boundary");go.layer=Layer;go.transform.SetParent(world.transform,false);
  selectionOutline=go.AddComponent<LineRenderer>();selectionOutline.useWorldSpace=false;selectionOutline.sharedMaterial=selectionMaterial;selectionOutline.widthMultiplier=.035f;selectionOutline.positionCount=4;selectionOutline.loop=true;selectionOutline.shadowCastingMode=ShadowCastingMode.Off;selectionOutline.receiveShadows=false;UpdateSelectionOutline();
 }
 void UpdateSelectionOutline(){
  if(selectionOutline==null)return;var r=SelectionBounds;
  selectionOutline.SetPosition(0,GuidePoint(r.xMin,r.yMin));selectionOutline.SetPosition(1,GuidePoint(r.xMax,r.yMin));selectionOutline.SetPosition(2,GuidePoint(r.xMax,r.yMax));selectionOutline.SetPosition(3,GuidePoint(r.xMin,r.yMax));
  if(previewGrid!=null)previewGrid.transform.localPosition=GuidePoint(r.xMin,r.yMin);
 }
 void BuildPreviewGrid(){
  previewGrid=new GameObject("Movable district grid preview");previewGrid.layer=Layer;previewGrid.transform.SetParent(world.transform,false);
  previewGridMaterial=new Material(selectionMaterial);previewGridMaterial.SetColor("_UnlitColor",new Color(.98f,.73f,.26f,.48f));previewGridMaterial.renderQueue=3095;
  float size=selection.sizeMetres*.001f;int count=Mathf.RoundToInt(selection.sizeMetres/RegionalTerrainData.SelectedDistrictSizeMetres);
  for(int axis=0;axis<2;axis++)for(int i=1;i<count;i++){
   var go=new GameObject("Preview district boundary");go.layer=Layer;go.transform.SetParent(previewGrid.transform,false);var line=go.AddComponent<LineRenderer>();line.useWorldSpace=false;line.sharedMaterial=previewGridMaterial;line.widthMultiplier=.012f;line.positionCount=2;line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;
   float p=i*RegionalTerrainData.SelectedDistrictSizeMetres*.001f;line.SetPosition(0,new Vector3(axis==0?p:0,0,axis==0?0:p));line.SetPosition(1,new Vector3(axis==0?p:size,0,axis==0?size:p));
  }
  previewGrid.SetActive(!selectionLocked);UpdateSelectionOutline();
 }
 void BuildFadeOverlay(){
  var go=new GameObject("Outside-region fade",typeof(RectTransform),typeof(CanvasRenderer));go.transform.SetParent(rectTransform,false);
  var r=go.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
  // Isolate the moving mask from the static menu batching. No extra raycaster.
  go.AddComponent<Canvas>();
  outsideFade=go.AddComponent<RegionOutsideFade>();outsideFade.raycastTarget=false;
 }
 void UpdateOutsideFade(float seconds){
  if(outsideFade==null||view==null)return;float target=OutsideFadeEnabled?.58f:0;
  fadeOpacity=Mathf.MoveTowards(fadeOpacity,target,seconds*2.4f);
  var rect=outsideFade.rectTransform.rect;var r=SelectionBounds;
  for(int i=0;i<4;i++){float x=(i==0||i==3)?r.xMin:r.xMax,z=i<2?r.yMin:r.yMax;var q=view.WorldToViewportPoint(world.transform.TransformPoint(GuidePoint(x,z)));fadeCorners[i]=new Vector2(rect.xMin+q.x*rect.width,rect.yMin+q.y*rect.height);}
  outsideFade.SetRegion(fadeCorners,fadeOpacity);
 }
 public void ToggleOutsideFade(){if(selectionLocked)fadeEnabled=!fadeEnabled;}
 void BuildLockedOverlays(){
  districtGrid=new GameObject("Locked region district grid");districtGrid.layer=Layer;districtGrid.transform.SetParent(world.transform,false);var r=SelectionBounds;int tile=RegionalTerrainData.SelectedDistrictSizeMetres;int count=Mathf.RoundToInt(selection.sizeMetres/tile);
  for(int axis=0;axis<2;axis++)for(int line=1;line<count;line++){
   var go=new GameObject("District boundary");go.layer=Layer;go.transform.SetParent(districtGrid.transform,false);var lr=go.AddComponent<LineRenderer>();lr.useWorldSpace=false;lr.sharedMaterial=gridMaterial;lr.widthMultiplier=.008f;lr.positionCount=513;lr.shadowCastingMode=ShadowCastingMode.Off;lr.receiveShadows=false;
   for(int i=0;i<513;i++)lr.SetPosition(i,SurfacePoint(axis==0?r.xMin+line*tile:Mathf.Lerp(r.xMin,r.xMax,i/512f),axis==0?Mathf.Lerp(r.yMin,r.yMax,i/512f):r.yMin+line*tile));
  }
 }
 public void LockRegion(){
  if(selectionLocked)return;
  var chosen=data.Crop(selection.originXMetres,selection.originZMetres,selection.sizeMetres);
  RegionSelectionStore.Save(selection);RegionalTerrainData.SetActiveSelection(chosen);selectionLocked=true;if(previewGrid!=null)previewGrid.SetActive(false);dragging=false;dragEndedFrame=-1;BuildLockedOverlays();ResetView();owner?.UpdateRegionSelectionUI(this);
 }
 public void MoveSelection(Vector2 delta){
  if(selectionLocked||delta.sqrMagnitude<.0001f)return;var current=new Vector2(selection.originXMetres,selection.originZMetres);var next=current+delta;next.x=Mathf.Clamp(next.x,0,data.Metadata.widthMetres-selection.sizeMetres);next.y=Mathf.Clamp(next.y,0,data.Metadata.depthMetres-selection.sizeMetres);

  selection.originXMetres=next.x;selection.originZMetres=next.y;UpdateSelectionOutline();
 }
 void Update(){
  if(view==null)return;Resize();var key=Keyboard.current;
  bool editing=EventSystem.current!=null&&EventSystem.current.currentSelectedGameObject!=null&&EventSystem.current.currentSelectedGameObject.GetComponent<InputField>()!=null;
  if(!editing&&key!=null){
   if(!selectionLocked&&(key.enterKey.wasPressedThisFrame||key.numpadEnterKey.wasPressedThisFrame)){LockRegion();if(EventSystem.current!=null)EventSystem.current.SetSelectedGameObject(null);}
   if(selectionLocked&&key.fKey.wasPressedThisFrame)ToggleOutsideFade();
   if(key.homeKey.wasPressedThisFrame)ResetView();if(key.gKey.wasPressedThisFrame&&districtGrid!=null)districtGrid.SetActive(!districtGrid.activeSelf);
   bool shift=key.leftShiftKey.isPressed||key.rightShiftKey.isPressed;float horizontal=(key.rightArrowKey.isPressed?1:0)-(key.leftArrowKey.isPressed?1:0),vertical=(key.upArrowKey.isPressed?1:0)-(key.downArrowKey.isPressed?1:0);
   Vector2 pan=new Vector2((key.dKey.isPressed?1:0)-(key.aKey.isPressed?1:0)+(shift?0:horizontal),(key.wKey.isPressed?1:0)-(key.sKey.isPressed?1:0)+(shift?0:vertical));
   float turn=(key.eKey.isPressed?1:0)-(key.qKey.isPressed?1:0)+(shift?horizontal:0);float zoom=((key.equalsKey.isPressed||key.numpadPlusKey.isPressed)?1:0)-((key.minusKey.isPressed||key.numpadMinusKey.isPressed)?1:0);
   Navigate(pan,Mathf.Clamp(turn,-1,1),shift?-vertical:0,zoom,Time.unscaledDeltaTime);
  }
  var mouse=Mouse.current;if(selectionLocked&&!editing&&mouse!=null&&RectTransformUtility.RectangleContainsScreenPoint(rectTransform,mouse.position.ReadValue(),null)){
   float wheel=mouse.scroll.ReadValue().y;if(Mathf.Abs(wheel)>.01f){zoomFactor=Mathf.Clamp(zoomFactor*Mathf.Exp(-Mathf.Sign(wheel)*.15f),.08f,1);navigationUntil=Time.unscaledTime+.35f;}
   if(!AtFarthest&&mouse.rightButton.isPressed){yaw+=mouse.delta.ReadValue().x*.12f;navigationUntil=Time.unscaledTime+.35f;}
  }
  // Cache both meshes once; switches do not rebuild or allocate during navigation.
  if(gridResolution==1025&&zoomFactor<.28f)SetResolution(2049);else if(gridResolution==2049&&zoomFactor>.36f)SetResolution(1025);
  Application.targetFrameRate=Time.unscaledTime<navigationUntil?60:30;
  ApplyView();SetNavigationResolution(Time.unscaledTime<navigationUntil);UpdateOutsideFade(Time.unscaledDeltaTime);UpdateTileHover();
 }
 public void Navigate(Vector2 pan,float turn,float tilt,float zoom,float seconds){
  float dt=Mathf.Clamp(seconds,0,.1f);
  if(!selectionLocked){var direction=Quaternion.Euler(0,45,0)*new Vector3(pan.x,0,pan.y).normalized;MoveSelection(new Vector2(direction.x,direction.z)*selection.sizeMetres*.3f*dt);return;}
  if(zoom!=0||(!AtFarthest&&(pan.sqrMagnitude>0||turn!=0||tilt!=0)))navigationUntil=Time.unscaledTime+.35f;
  zoomFactor=Mathf.Clamp(zoomFactor*Mathf.Exp(-zoom*dt),.08f,1);
  if(AtFarthest){panOffset=Vector3.zero;return;}
  yaw+=turn*55*dt;pitch=Mathf.Clamp(pitch+tilt*35*dt,20,80);
  panOffset+=Quaternion.Euler(0,yaw,0)*new Vector3(pan.x,0,pan.y).normalized*homeDistance*zoomFactor*.25f*dt;
  panOffset.x=Mathf.Clamp(panOffset.x,-selection.sizeMetres*.0005f,selection.sizeMetres*.0005f);panOffset.z=Mathf.Clamp(panOffset.z,-selection.sizeMetres*.0005f,selection.sizeMetres*.0005f);
 }
 public void ResetView(){snapCamera=true;cameraVelocity=Vector3.zero;pitch=35.26439f;yaw=45;zoomFactor=1;panOffset=Vector3.zero;ApplyView();}
 void ApplyView(){
  if(view==null)return;Vector3 focus=contextFocus;
  if(!selectionLocked||AtFarthest){pitch=35.26439f;yaw=45;panOffset=Vector3.zero;}
  else {var r=SelectionBounds;var centre=SurfacePoint(r.center.x,r.center.y);focus=Vector3.Lerp(contextFocus,centre,Mathf.Clamp01((1-zoomFactor)/.2f))+panOffset;focus.x=Mathf.Clamp(focus.x,(r.xMin-HalfWidth)*.001f,(r.xMax-HalfWidth)*.001f);focus.z=Mathf.Clamp(focus.z,(r.yMin-HalfDepth)*.001f,(r.yMax-HalfDepth)*.001f);// Orthographic navigation uses a stable focus plane, not per-frame terrain following.
  focus.y=Mathf.Max(focus.y,centre.y+.2f);}
  var rotation=Quaternion.Euler(pitch,yaw,0);var position=focus-rotation*Vector3.forward*homeDistance;float size=homeHalfHeight*zoomFactor;
  if(snapCamera||!selectionLocked||AtFarthest){view.transform.localPosition=position;view.transform.rotation=rotation;view.orthographicSize=size;cameraVelocity=Vector3.zero;snapCamera=false;}
  else {float dt=Mathf.Min(Time.unscaledDeltaTime,.1f);view.transform.localPosition=Vector3.SmoothDamp(view.transform.localPosition,position,ref cameraVelocity,.085f,Mathf.Infinity,dt);float blend=1-Mathf.Exp(-18*dt);view.transform.rotation=Quaternion.Slerp(view.transform.rotation,rotation,blend);view.orthographicSize=Mathf.Lerp(view.orthographicSize,size,blend);}
  view.farClipPlane=200;
 }
 void Resize(){
  // Fill all available physical pixels between the existing header and footer.
  var canvas=GetComponentInParent<Canvas>().rootCanvas;var pixel=canvas.pixelRect;float scale=rectTransform.parent.lossyScale.x;if(target!=null&&pixel==lastCanvasPixels&&Mathf.Approximately(scale,lastLayoutScale))return;
  lastCanvasPixels=pixel;lastLayoutScale=scale;float bottom=100*scale,top=pixel.height-150*scale;
  rectTransform.position=new Vector3(pixel.width*.5f,(bottom+top)*.5f,0);rectTransform.sizeDelta=new Vector2(pixel.width/scale,Mathf.Max(100,top-bottom)/scale);
  rectTransform.GetWorldCorners(pixelCorners);int w=Mathf.Max(16,Mathf.RoundToInt(Vector3.Distance(pixelCorners[0],pixelCorners[3]))),h=Mathf.Max(16,Mathf.RoundToInt(Vector3.Distance(pixelCorners[0],pixelCorners[1])));
  if(fullTarget==null||fullTarget.width!=w||fullTarget.height!=h){
   view.targetTexture=null;ReleaseTarget(fullTarget);ReleaseTarget(motionTarget);
   fullTarget=CreateTarget(w,h,"Native regional relief");
   // One third per axis: roughly 89% fewer map pixels while navigating.
   motionTarget=CreateTarget(Mathf.Max(16,Mathf.RoundToInt(w/3f)),Mathf.Max(16,Mathf.RoundToInt(h/3f)),"Navigation regional relief");
   target=fullTarget;view.targetTexture=target;texture=target;view.aspect=w/(float)h;
   // Orthographic framing keeps metre scale consistent across the whole chooser.
   float guideHeight=selection.sizeMetres*.001f*Mathf.Sqrt(2)*Mathf.Sin(35.26439f*Mathf.Deg2Rad)*.5f/.93f;
   float guideWidth=selection.sizeMetres*.001f*Mathf.Sqrt(2)*.5f/(view.aspect*.85f);
   homeHalfHeight=Mathf.Max(guideHeight,guideWidth);
   homeDistance=Mathf.Max(30,homeHalfHeight/Mathf.Tan(19*Mathf.Deg2Rad));ApplyView();
  }
 }
 static RenderTexture CreateTarget(int w,int h,string label){var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGBHalf){name=label+" "+w+"x"+h,antiAliasing=1,useDynamicScale=false,filterMode=FilterMode.Bilinear};rt.Create();return rt;}
 static void ReleaseTarget(RenderTexture rt){if(rt!=null){rt.Release();Destroy(rt);}}
 void SetNavigationResolution(bool moving){var next=moving?motionTarget:fullTarget;if(next==null||target==next)return;target=next;view.targetTexture=next;texture=next;}
 // The selection is a flat, always-visible guide. Its input never samples relief.
 Vector3 GuidePoint(float x,float z)=>new Vector3((x-HalfWidth)*.001f,.02f,(z-HalfDepth)*.001f);
 bool SelectionPlanePoint(Vector2 screen,out Vector2 point){
  point=Vector2.zero;if(view==null)return false;Vector2 local;
  if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screen,null,out local))return false;
  var rect=rectTransform.rect;var ray=view.ViewportPointToRay(new Vector3((local.x-rect.xMin)/rect.width,(local.y-rect.yMin)/rect.height));
  var plane=new Plane(Vector3.up,world.transform.position+Vector3.up*.02f);float distance;
  if(!plane.Raycast(ray,out distance))return false;var p=world.transform.InverseTransformPoint(ray.GetPoint(distance));point=new Vector2(p.x*1000+HalfWidth,p.z*1000+HalfDepth);return true;
 }
 bool SourcePoint(Vector2 screen,out Vector2 point){
  point=Vector2.zero;if(view==null||!RectTransformUtility.RectangleContainsScreenPoint(rectTransform,screen,null))return false;
  Vector2 local;if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screen,null,out local))return false;var r=rectTransform.rect;var ray=view.ViewportPointToRay(new Vector3((local.x-r.xMin)/r.width,(local.y-r.yMin)/r.height));
  var o=model.InverseTransformPoint(ray.origin);var d=model.InverseTransformVector(ray.direction).normalized;var bounds=new Bounds(new Vector3(0,(data.Metadata.minElevationMetres+data.Metadata.maxElevationMetres)*.5f,0),new Vector3(data.Metadata.widthMetres,data.Metadata.maxElevationMetres-data.Metadata.minElevationMetres+800,data.Metadata.depthMetres));float enter;if(!bounds.IntersectRay(new Ray(o,d),out enter))return false;float previous=enter;
  for(float t=enter;t<enter+(data.Metadata.widthMetres+data.Metadata.depthMetres)*2;t+=Mathf.Max(2,data.Metadata.sampleSpacingMetres*2)){
   var q=o+d*t;if(q.x< -HalfWidth||q.x>HalfWidth||q.z< -HalfDepth||q.z>HalfDepth)continue;
   if(q.y<=data.SurfaceElevation(q.x+HalfWidth,q.z+HalfDepth)){float lo=previous,hi=t;for(int i=0;i<15;i++){float mid=(lo+hi)*.5f;var p=o+d*mid;if(p.y>data.SurfaceElevation(p.x+HalfWidth,p.z+HalfDepth))lo=mid;else hi=mid;}q=o+d*hi;point=new Vector2(q.x+HalfWidth,q.z+HalfDepth);return true;}previous=t;
  }return false;
 }
 void UpdateTileHover(){
  var mouse=Mouse.current;if(!selectionLocked||mouse==null){ClearTileHover();return;}
  var pointer=mouse.position.ReadValue();var matrix=view.cameraToWorldMatrix*Matrix4x4.Scale(Vector3.one*view.orthographicSize);
  if(hoverSampled&&pointer==lastHoverPointer&&matrix==lastHoverCamera)return;
  hoverSampled=true;lastHoverPointer=pointer;lastHoverCamera=matrix;
  int c,r;if(!Pick(pointer,out c,out r)){ClearTileHover();return;}ShowTileHover(c,r);
 }
 void ClearTileHover(){hoverColumn=hoverRow=-1;if(hoverTile!=null)hoverTile.SetActive(false);}
 void ShowTileHover(int column,int row){
  if(column==hoverColumn&&row==hoverRow)return;hoverColumn=column;hoverRow=row;
  if(hoverTile==null){
   hoverMaterial=new Material(gridMaterial);hoverMaterial.SetColor("_UnlitColor",new Color(1,.73f,.22f,.22f));hoverMaterial.SetFloat("_ZTestTransparent",8);hoverMaterial.renderQueue=3090;
   hoverTile=new GameObject("Hovered district — ground and water",typeof(MeshFilter),typeof(MeshRenderer));hoverTile.layer=Layer;hoverTile.transform.SetParent(world.transform,false);
   hoverMesh=new Mesh{name="Reusable district hover"};hoverTile.GetComponent<MeshFilter>().sharedMesh=hoverMesh;var renderer=hoverTile.GetComponent<MeshRenderer>();renderer.sharedMaterial=hoverMaterial;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
   var edge=new GameObject("Hovered district boundary");edge.layer=Layer;edge.transform.SetParent(hoverTile.transform,false);hoverOutline=edge.AddComponent<LineRenderer>();hoverOutline.useWorldSpace=false;hoverOutline.sharedMaterial=selectionMaterial;hoverOutline.widthMultiplier=.025f;hoverOutline.loop=true;hoverOutline.shadowCastingMode=ShadowCastingMode.Off;hoverOutline.receiveShadows=false;
  }
  hoverTile.SetActive(true);int tile=RegionalTerrainData.SelectedDistrictSizeMetres;var bounds=SelectionBounds;float x0=bounds.xMin+column*tile,z0=bounds.yMin+row*tile;
  const int n=33;var vertices=new Vector3[n*n];var triangles=new int[(n-1)*(n-1)*6];int at=0;
  for(int z=0;z<n;z++)for(int x=0;x<n;x++)vertices[z*n+x]=SurfacePoint(x0+x*tile/(n-1f),z0+z*tile/(n-1f),.02f);
  for(int z=0;z<n-1;z++)for(int x=0;x<n-1;x++){int i=z*n+x;triangles[at++]=i;triangles[at++]=i+n;triangles[at++]=i+1;triangles[at++]=i+1;triangles[at++]=i+n;triangles[at++]=i+n+1;}
  hoverMesh.Clear();hoverMesh.vertices=vertices;hoverMesh.triangles=triangles;hoverMesh.RecalculateBounds();
  hoverOutline.positionCount=128;for(int i=0;i<128;i++){int side=i/32;float t=i%32/32f;float x=side==0?t:side==1?1:side==2?1-t:0;float z=side==0?0:side==1?t:side==2?1:1-t;hoverOutline.SetPosition(i,SurfacePoint(x0+x*tile,z0+z*tile,.025f));}
 }
 public bool Pick(Vector2 screen,out int column,out int row){column=row=0;Vector2 point;if(!selectionLocked||!SourcePoint(screen,out point)||!SelectionBounds.Contains(point))return false;int tile=RegionalTerrainData.SelectedDistrictSizeMetres;int count=Mathf.RoundToInt(selection.sizeMetres/tile);column=Mathf.Clamp((int)((point.x-selection.originXMetres)/tile),0,count-1);row=Mathf.Clamp((int)((point.y-selection.originZMetres)/tile),0,count-1);return true;}
 public void OnPointerClick(PointerEventData e){
  if(e.button!=PointerEventData.InputButton.Left)return;if(Time.frameCount==dragEndedFrame)return;
  if(!selectionLocked){Vector2 point;if(SelectionPlanePoint(e.position,out point))MoveSelection(point-Vector2.one*(selection.sizeMetres*.5f)-SelectionBounds.position);return;}
  int c,r;if(e.clickCount==2&&Pick(e.position,out c,out r))BayDistrictView.Open(c,r,owner);
 }
 public void OnBeginDrag(PointerEventData e){if(selectionLocked||e.button!=PointerEventData.InputButton.Left)return;Vector2 p;if(SelectionPlanePoint(e.position,out p)&&SelectionBounds.Contains(p)){dragging=true;dragOffset=p-SelectionBounds.position;}}
 public void OnDrag(PointerEventData e){if(!dragging)return;Vector2 p;if(SelectionPlanePoint(e.position,out p)){MoveSelection(p-dragOffset-SelectionBounds.position);}}
 public void OnEndDrag(PointerEventData e){if(dragging)dragEndedFrame=Time.frameCount;dragging=false;}
 protected override void OnDisable(){ClearTileHover();hoverSampled=false;base.OnDisable();if(Application.isPlaying)Application.targetFrameRate=30;if(world!=null)world.SetActive(false);}
 protected override void OnEnable(){base.OnEnable();if(world!=null)world.SetActive(true);}
 protected override void OnDestroy(){if(previewGridMaterial!=null)Destroy(previewGridMaterial);if(hoverMesh!=null)Destroy(hoverMesh);if(hoverMaterial!=null)Destroy(hoverMaterial);foreach(var mesh in ownedMeshes)if(mesh!=null)Destroy(mesh);if(world!=null)Destroy(world);ReleaseTarget(fullTarget);ReleaseTarget(motionTarget);foreach(var mesh in reliefCache.Values)if(mesh!=null)Destroy(mesh);foreach(var mat in new[]{land,water,gridMaterial,selectionMaterial})if(mat!=null)Destroy(mat);if(profile!=null)Destroy(profile);base.OnDestroy();}
}
}
