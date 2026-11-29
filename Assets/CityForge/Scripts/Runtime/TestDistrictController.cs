using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering.HighDefinition;

namespace CityForge.V5
{
    public sealed class TestDistrictController : MonoBehaviour
    {
        public bool customArrival;
        public Vector3 arrivalFocus;
        public int arrivalZoom=6;
        public float arrivalPitch=8,arrivalHeading;
        public string comparisonNote;
        public int treeCount;
        public float canopyCoverage;
        public int ZoomLevel { get; private set; } = 6;
        public float ReferenceHalfHeight => CityScale.ZoomHalfHeights[ZoomLevel-1];
        public Vector3 Focus => focus;
        public float Tilt => pitch;
        public float Heading => yaw;
        Camera view;
        HDAdditionalCameraData cameraData;
        PlanarReflectionProbe riverReflection;
        HDShadowSettings districtShadows;
        Vector3 reflectionPosition;
        Quaternion reflectionRotation;
        float nextReflection;
        bool manualTilt;
        float targetPitch=5;
        static readonly float[] OverviewPitches={45,45,40,30,20,5};
        Text zoomLabel;
        Vector3 focus;
        float pitch=8, yaw=40, framing=37.5f, nextWheelTime;
        int oldFps, oldSync;
        static readonly string[] ZoomNames={"Entire city","District","Neighborhood","City block","Buildings","Architectural detail"};
        void Start()
        {
            oldFps=Application.targetFrameRate; oldSync=QualitySettings.vSyncCount;
            QualitySettings.vSyncCount=0; Application.targetFrameRate=30;
            view=Camera.main;cameraData=view.GetComponent<HDAdditionalCameraData>();
            var lighting=GetComponentInChildren<UnityEngine.Rendering.Volume>();
            if(lighting!=null)lighting.profile.TryGet<HDShadowSettings>(out districtShadows);
            riverReflection=GetComponentInChildren<PlanarReflectionProbe>();
            if(riverReflection!=null)riverReflection.realtimeMode=ProbeSettings.RealtimeMode.OnDemand;
            ResetView();
            var ui=new GameObject("District HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            ui.transform.SetParent(transform,false);
            ui.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=ui.GetComponent<CanvasScaler>(); scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1672,941);scale.matchWidthOrHeight=.5f;
            var header=new GameObject("District title",typeof(RectTransform),typeof(Image));header.transform.SetParent(ui.transform,false);
            var r=header.GetComponent<RectTransform>();r.anchorMin=new Vector2(0,1);r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(.5f,1);r.sizeDelta=new Vector2(0,106);
            header.GetComponent<Image>().color=new Color(.02f,.05f,.07f,.9f);
            Text(ui.transform,"Test Region / River District — Small · 1,024 × 1,024 m",new Vector2(24,-12),new Vector2(1250,30),22);
            Text(ui.transform,string.IsNullOrEmpty(comparisonNote)?$"64 × 64 city tiles · 16 m tiles / 4 m lot grid · Canopy {canopyCoverage:P1} · {treeCount:N0} trees":comparisonNote,new Vector2(24,-44),new Vector2(1250,24),16);
            zoomLabel=Text(ui.transform,"",new Vector2(24,-73),new Vector2(1200,24),17);
            UpdateZoomLabel();
            var back=new GameObject("Back to Region",typeof(RectTransform),typeof(Image),typeof(Button));back.transform.SetParent(ui.transform,false);
            r=back.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(1,1);r.anchoredPosition=new Vector2(-24,-18);r.sizeDelta=new Vector2(200,42);
            back.GetComponent<Image>().color=new Color(.15f,.23f,.25f,.95f);
            var label=Text(back.transform,"Back to Region",Vector2.zero,new Vector2(200,42),18);label.alignment=TextAnchor.MiddleCenter;
            back.GetComponent<Button>().onClick.AddListener(Back);
            var help=Text(ui.transform,"WASD / arrows: pan · Shift + arrows: tilt / turn · + / - / wheel: zoom 1–6 · Q E / right-drag: turn · Home: reset · Esc: region",new Vector2(24,22),new Vector2(1590,34),16);
            help.rectTransform.anchorMin=help.rectTransform.anchorMax=new Vector2(0,0);help.rectTransform.pivot=new Vector2(0,0);
            if(EventSystem.current==null)
            {
                var input=new GameObject("District Input",typeof(EventSystem),typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
                input.transform.SetParent(transform,false);input.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
            }
        }
        static Text Text(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize)
        {
            var obj=new GameObject(value,typeof(RectTransform),typeof(Text));obj.transform.SetParent(parent,false);
            var t=obj.GetComponent<Text>();var r=t.rectTransform;r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=pos;r.sizeDelta=size;
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=value;t.fontSize=fontSize;t.color=new Color(1,.94f,.77f);t.raycastTarget=false;return t;
        }
        public void SetZoomLevel(int level,bool immediate=false)
        {
            ZoomLevel=Mathf.Clamp(level,1,6);
            if(!manualTilt)targetPitch=OverviewPitches[ZoomLevel-1];
            if(immediate){framing=ReferenceHalfHeight;pitch=targetPitch;}
            UpdateZoomLabel();
            if(view!=null && immediate)ApplyView();
        }
        void UpdateZoomLabel()
        {
            if(zoomLabel!=null)zoomLabel.text=$"Zoom {ZoomLevel} / 6 — {ZoomNames[ZoomLevel-1]} · {ReferenceHalfHeight:0.#} m reference half-height";
        }
        public void ResetView()
        {
            focus=customArrival?arrivalFocus:new Vector3(26,0,37);
            manualTilt=customArrival;pitch=customArrival?arrivalPitch:5;targetPitch=pitch;
            yaw=customArrival?arrivalHeading:40;SetZoomLevel(customArrival?arrivalZoom:6,true);
        }
        public void AdjustTilt(float degrees) { if(degrees==0)return;manualTilt=true;pitch=Mathf.Clamp(pitch+degrees,5,80);targetPitch=pitch; }
        void Update()
        {
            if(view==null)return;
            var key=Keyboard.current;var mouse=Mouse.current;
            if(EventSystem.current!=null && EventSystem.current.currentSelectedGameObject!=null && EventSystem.current.currentSelectedGameObject.GetComponent<InputField>()!=null)return;
            if(key!=null && key.escapeKey.wasPressedThisFrame){Back();return;}
            if(key!=null && key.homeKey.wasPressedThisFrame){ResetView();return;}
            Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
            Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right;
            Vector3 movement=Vector3.zero;
            if(key!=null)
            {
                bool shift=key.leftShiftKey.isPressed || key.rightShiftKey.isPressed;
                if(key.wKey.isPressed || (!shift && key.upArrowKey.isPressed))movement+=forward;
                if(key.sKey.isPressed || (!shift && key.downArrowKey.isPressed))movement-=forward;
                if(key.dKey.isPressed || (!shift && key.rightArrowKey.isPressed))movement+=right;
                if(key.aKey.isPressed || (!shift && key.leftArrowKey.isPressed))movement-=right;
                if(shift)AdjustTilt(((key.downArrowKey.isPressed?1:0)-(key.upArrowKey.isPressed?1:0))*35*Time.unscaledDeltaTime);
                bool plus=key.equalsKey.wasPressedThisFrame || key.numpadPlusKey.wasPressedThisFrame;
                bool minus=key.minusKey.wasPressedThisFrame || key.numpadMinusKey.wasPressedThisFrame;
                if(plus!=minus)SetZoomLevel(ZoomLevel+(plus?1:-1));
                float turnRight=(key.eKey.isPressed || (shift && key.rightArrowKey.isPressed))?1:0;
                float turnLeft=(key.qKey.isPressed || (shift && key.leftArrowKey.isPressed))?1:0;
                yaw+=(turnRight-turnLeft)*55*Time.unscaledDeltaTime;
            }
            focus+=movement.normalized*framing*.65f*Time.unscaledDeltaTime;
            bool overUI=EventSystem.current!=null && EventSystem.current.IsPointerOverGameObject();
            if(mouse!=null && !overUI)
            {
                if(mouse.rightButton.isPressed)yaw+=mouse.delta.ReadValue().x*.12f;
                float wheel=mouse.scroll.ReadValue().y;
                if(Mathf.Abs(wheel)>.01f && Time.unscaledTime>=nextWheelTime)
                {SetZoomLevel(ZoomLevel+(wheel>0?1:-1));nextWheelTime=Time.unscaledTime+.14f;}
            }
            framing=Mathf.Lerp(framing,ReferenceHalfHeight,1-Mathf.Exp(-12*Time.unscaledDeltaTime));
            pitch=Mathf.Lerp(pitch,targetPitch,1-Mathf.Exp(-8*Time.unscaledDeltaTime));
            ApplyView();
        }
        void ApplyView()
        {
            var bounds=CityScale.TestDistrictBounds;
            focus.x=Mathf.Clamp(focus.x,bounds.xMin,bounds.xMax);
            focus.z=Mathf.Clamp(focus.z,bounds.yMin,bounds.yMax);
            var terrain=Terrain.activeTerrain;
            focus.y=(terrain!=null?Mathf.Max(0,terrain.SampleHeight(focus)+terrain.transform.position.y):0)+6;
            // Preserve the approved Victorian river test's perspective lens.
            // Zoom sizes still describe the half-height at the focus plane.
            view.orthographic=false;view.fieldOfView=59;
            float distance=framing/Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad);
            var rotation=Quaternion.Euler(pitch,yaw,0);
            view.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*distance,rotation);
            view.nearClipPlane=.08f;view.farClipPlane=distance+4000;
            if(cameraData!=null)
            {
                bool overview=ZoomLevel<=4 && pitch>=25;
                cameraData.clearColorMode=overview?HDAdditionalCameraData.ClearColorMode.Color:HDAdditionalCameraData.ClearColorMode.Sky;
                cameraData.backgroundColorHDR=new Color(.008f,.02f,.028f,1);
                cameraData.customRenderingSettings=true;
                cameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.AtmosphericScattering,!overview);
                cameraData.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.AtmosphericScattering]=true;
                cameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Volumetrics,!overview);
                cameraData.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)FrameSettingsField.Volumetrics]=true;
            }
            if(districtShadows!=null)districtShadows.maxShadowDistance.Override(Mathf.Max(150,distance+80));
            if(riverReflection!=null && ZoomLevel>=5 && Time.unscaledTime>=nextReflection &&
                ((view.transform.position-reflectionPosition).sqrMagnitude>.25f || Quaternion.Angle(view.transform.rotation,reflectionRotation)>.5f))
            {
                riverReflection.RequestRenderNextUpdate();
                reflectionPosition=view.transform.position;reflectionRotation=view.transform.rotation;
                nextReflection=Time.unscaledTime+.4f;
            }
        }
        void Back(){FrontEnd.ReturnToRegion=true;SceneManager.LoadScene("Startup");}
        void OnDestroy(){Application.targetFrameRate=oldFps;QualitySettings.vSyncCount=oldSync;}
    }
}
