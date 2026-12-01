using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CityForge.V5
{
    // A deliberately lightweight front end; no HDRP world is loaded behind it.
    public sealed class FrontEnd : MonoBehaviour
    {
        public static bool ReturnToRegion;
        bool enteringDistrict;
        public enum GameMode { Player, Developer }
        public static GameMode SelectedMode { get; private set; }
        const string ModeKey = "CityForge.V5.Mode";
        readonly List<Sprite> sprites = new List<Sprite>();
        readonly List<Material> regionUiMaterials = new List<Material>();
        RectTransform canvasRect, design;
        GameObject splash, menu, modal, region;
        Image modeImage;
        Sprite playerMode, developerMode;
        Font font;
        bool leavingSplash;
        int previousFps, previousVsync;

        void Awake()
        {
            previousFps = Application.targetFrameRate;
            previousVsync = QualitySettings.vSyncCount;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 30;
            SelectedMode = PlayerPrefs.GetInt(ModeKey, 0) == 1 ? GameMode.Developer : GameMode.Player;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            // A clear-only camera suppresses Unity's "No cameras rendering" overlay.
            // It renders no world geometry; the screen-space canvas supplies the picture.
            var cameraObject = new GameObject("Front End Clear Camera", typeof(Camera));
            cameraObject.transform.SetParent(transform, false);
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.useOcclusionCulling = false;
            var canvas = new GameObject("Front End Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.GetComponent<Canvas>().sortingOrder = 100;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1672, 941);
            scaler.matchWidthOrHeight = .5f;
            canvasRect = canvas.GetComponent<RectTransform>();
            if (EventSystem.current == null)
            {
                var events = new GameObject("Menu Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform, false);
                events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            var background = Picture("Harbor background", canvasRect, Full("Harbor"), 0, 0, 1672, 941);
            Stretch(background.rectTransform);
            var cover = background.gameObject.AddComponent<AspectRatioFitter>();
            cover.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            cover.aspectRatio = 1672f / 941f;
            design = Panel("Design safe area", canvasRect);
            design.anchorMin = design.anchorMax = new Vector2(.5f, .5f);
            design.pivot = new Vector2(.5f,.5f);
            BuildSplash(); BuildMenu();
            menu.SetActive(false);
            if (ReturnToRegion)
            {
                ReturnToRegion=false; leavingSplash=true; splash.SetActive(false); OpenRegion();
            }
            else StartCoroutine(SplashTimer());
        }

        void Update()
        {
            // Fit the entire authored UI, while the background fills any aspect ratio.
            var size = canvasRect.rect.size;
            float scale = Mathf.Min(size.x / 1672f, size.y / 941f);
            design.sizeDelta = new Vector2(1672, 941);
            design.localScale = Vector3.one * scale;
            if (splash.activeSelf && Keyboard.current != null &&
                (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame))
                BeginMenu();
            else if (region != null && region.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseRegion();
            else if (modal != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseModal();
        }

        void BuildSplash()
        {
            var root = Panel("Splash", design); Stretch(root); splash = root.gameObject;
            var hit = root.gameObject.AddComponent<Image>(); hit.color = Color.clear;
            root.gameObject.AddComponent<Button>().onClick.AddListener(BeginMenu);
            Picture("CityForge logo", root, Full("Logo"), 836, 252, 1100, 468);
            Label("Version", root, "v0.5", 836, 446, 180, 46, 35);
            Label("Continue hint", root, "Click or press Enter to continue", 836, 891, 700, 35, 20);
            root.gameObject.AddComponent<CanvasGroup>();
        }

        void BuildMenu()
        {
            var root = Panel("Main Menu", design); Stretch(root); menu = root.gameObject;
            Picture("CityForge logo", root, Full("Logo"), 836, 212, 680, 289);
            Label("Version badge", root, "v0.5", 836, 332, 110, 30, 20);
            string[] titles = { "Regions", "Lot Editor", "Mods" };
            for (int i = 0; i < 3; i++)
            {
                string title = titles[i];
                var normal = Slice("Buttons", i * 724, 0, 724, 362, 2172, 724);
                var image = Picture(title, root, normal, 414 + i * 422, 612, 410, 205);
                image.raycastTarget = true;
                var button = image.gameObject.AddComponent<Button>();
                // Keep one sprite and one rect for every state: supplied hover art
                // has different internal padding, which made the buttons jump.
                button.targetGraphic = image;
                button.transition = Selectable.Transition.ColorTint;
                var colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1.18f, 1.14f, 1.06f, 1f);
                colors.selectedColor = colors.highlightedColor;
                colors.pressedColor = new Color(.88f, .84f, .76f, 1f);
                colors.fadeDuration = .12f;
                button.colors = colors;
                button.onClick.AddListener(() => ShowPanel(title));
            }
            playerMode = Slice("Modes", 40, 40, 1640, 325, 2168, 725);
            developerMode = Slice("Modes", 40, 385, 1640, 325, 2168, 725);
            modeImage = Picture("Developer Player mode", root, SelectedMode == GameMode.Player ? playerMode : developerMode, 236, 842, 360, 71);
            var dev = Hit("Select Developer", modeImage.rectTransform, new Vector2(0,0), new Vector2(.5f,1));
            dev.onClick.AddListener(() => SetMode(GameMode.Developer));
            var player = Hit("Select Player", modeImage.rectTransform, new Vector2(.5f,0), new Vector2(1,1));
            player.onClick.AddListener(() => SetMode(GameMode.Player));
            var gear = Picture("Settings", root, Slice("Modes", 1735, 175, 425, 390, 2168, 725), 1590, 842, 75, 69);
            gear.raycastTarget = true;
            gear.gameObject.AddComponent<Button>().onClick.AddListener(() => ShowPanel("Settings"));
            Label("Version", root, "Version 0.5", 836, 892, 260, 35, 21);
        }

        void SetMode(GameMode value)
        {
            SelectedMode = value;
            PlayerPrefs.SetInt(ModeKey, value == GameMode.Developer ? 1 : 0);
            PlayerPrefs.Save();
            modeImage.sprite = value == GameMode.Developer ? developerMode : playerMode;
        }

        IEnumerator SplashTimer() { yield return new WaitForSecondsRealtime(3.5f); BeginMenu(); }
        void BeginMenu() { if (!leavingSplash) { leavingSplash = true; StartCoroutine(RevealMenu()); } }
        IEnumerator RevealMenu()
        {
            var group = splash.GetComponent<CanvasGroup>(); group.interactable = false;
            for (float t = 0; t < .35f; t += Time.unscaledDeltaTime)
            { group.alpha = 1 - t / .35f; yield return null; }
            splash.SetActive(false); menu.SetActive(true);
            EventSystem.current.SetSelectedGameObject(menu.transform.Find("Regions").gameObject);
        }

        void ShowPanel(string title)
        {
            if (title == "Regions") { OpenRegion(); return; }
            CloseModal();
            var shade = Panel("Dialog", design); Stretch(shade); modal = shade.gameObject;
            var blocker = shade.gameObject.AddComponent<Image>(); blocker.color = new Color(0,0,0,.7f);
            var box = Picture("Dialog panel", shade, null, 836, 470, 680, 330);
            box.color = new Color(.025f,.08f,.13f, .98f);
            Label("Title", shade, title, 836, 385, 600, 55, 32);
            Label("Message", shade, title == "Settings" ? "Menu frame rate: 30 FPS\nDeveloper / Player selection is saved automatically."
                : title + " is being built for CityForge V5.\nYour selected mode: " + SelectedMode, 836, 465, 600, 95, 22);
            var close = Picture("Back", shade, null, 836, 565, 180, 48);
            close.raycastTarget = true;
            close.color = new Color(.16f,.24f,.29f);
            Label("Back label", close.rectTransform, "Back", 90, 24, 180, 48, 22);
            close.gameObject.AddComponent<Button>().onClick.AddListener(CloseModal);
            EventSystem.current.SetSelectedGameObject(close.gameObject);
        }
        public void OpenMapPreviewRegion(){if(region!=null){region.SetActive(false);Destroy(region);region=null;}OpenRegion();}
        void OpenRegion()
        {
            CloseModal();
            menu.SetActive(false);
            if (region != null)
            {
                region.SetActive(true);
                StartCoroutine(RefreshRegionControls(region.GetComponent<RectTransform>()));
                EventSystem.current.SetSelectedGameObject(null);
                return;
            }
            var root = Panel("Test Region Overview", design); Stretch(root); region = root.gameObject;
            // Cover the harbor while preserving the shared front-end safe area.
            var background = Picture("Overview background", canvasRect, null, 0, 0, 0, 0);
            Stretch(background.rectTransform);
            background.color = new Color(.025f,.055f,.075f);
            background.transform.SetSiblingIndex(design.GetSiblingIndex());
            // Parent the background to the region while stretching beyond the safe area.
            background.transform.SetParent(root, false);
            background.rectTransform.anchorMin = Vector2.zero;
            background.rectTransform.anchorMax = Vector2.one;
            background.rectTransform.offsetMin = new Vector2(-4000,-4000);
            background.rectTransform.offsetMax = new Vector2(4000,4000);
            background.transform.SetAsFirstSibling();
            Picture("Region logo", root, Full("Logo"), 124, 75, 190, 81);
            Label("Region name", root, "Test Region", 520, 65, 500, 55, 36);
            Label("Region subtitle", root, "REGIONAL OVERVIEW", 520, 110, 500, 30, 16);
            Label("Selection prompt",root,"Hit <Enter> to select region",1060,100,560,38,22);var prompt=root.Find("Selection prompt").GetComponent<Text>();prompt.supportRichText=false;prompt.raycastTarget=false;
            var slab = Panel("Isometric earth slab", root);
            Place(slab, 836, 485, 1540, 680);
            var relief = slab.gameObject.AddComponent<RegionalReliefView>();
            relief.raycastTarget = true;
            relief.owner = this;
            var lockImage=Picture("Lock Region",root,null,1450,845,250,52);
            lockImage.color=new Color(.24f,.20f,.10f);lockImage.raycastTarget=true;
            Label("Lock label",lockImage.rectTransform,"Lock Region",125,26,250,52,22);
            lockImage.gameObject.AddComponent<Button>().onClick.AddListener(relief.LockRegion);
            Label("Overview note", root, "Choose a 14 × 14 km region", 836, 832, 700, 32, 20);
            Label("Overview hint", root, "Move the square · Enter selects this region", 836, 870, 700, 28, 16);
            var back = Picture("Back to Main Menu", root, null, 1485, 78, 240, 50);
            back.color = new Color(.12f,.18f,.20f); back.raycastTarget = true;
            Label("Back label", back.rectTransform, "Back to Main Menu", 120, 25, 240, 50, 20);
            back.gameObject.AddComponent<Button>().onClick.AddListener(CloseRegion);
            // Keep the header and controls above the relief batch.
            root.Find("Region logo").SetAsLastSibling();
            root.Find("Region name").SetAsLastSibling();
            root.Find("Region subtitle").SetAsLastSibling();
            // HDRP offscreen-camera UI batching can drop this shared-material batch.
            // Isolate only the three existing header graphics; retain their layout/art.
            foreach(string name in new[]{"Region logo","Region name","Region subtitle","Selection prompt"})
            {
                var graphic=root.Find(name).GetComponent<Graphic>();
                var material=new Material(Graphic.defaultGraphicMaterial){name="Region UI "+name};
                regionUiMaterials.Add(material);graphic.material=material;
            }
            EventSystem.current.SetSelectedGameObject(null);
            StartCoroutine(RefreshRegionControls(root));
        }
        IEnumerator RefreshRegionControls(RectTransform root)
        {
            // The map's initial geometry and dynamic font atlas must settle first.
            yield return null;yield return null;
            if(root==null || !root.gameObject.activeInHierarchy)yield break;
            foreach(string name in new[]{"Region logo","Region name","Region subtitle","Back to Main Menu","Overview note","Overview hint","Selection prompt"})
            {
                var node=root.Find(name);node.SetAsLastSibling();
                foreach(var graphic in node.GetComponentsInChildren<Graphic>())graphic.SetAllDirty();
            }
            Canvas.ForceUpdateCanvases();
        }
        public void UpdateRegionSelectionUI(RegionalReliefView view)
        {
            if(region==null)return;
            region.transform.Find("Region name").GetComponent<Text>().text=view.SelectionLocked?(RegionalTerrainData.PreviewSourceId==null?"Test Region":RegionalTerrainData.SelectionSource.Metadata.displayName):"Choose Region";
            region.transform.Find("Region subtitle").GetComponent<Text>().text=view.SelectionLocked?"REGIONAL OVERVIEW":"REGION SELECTION";
            region.transform.Find("Overview note").GetComponent<Text>().text=view.SelectionLocked?"Region locked · 14 × 14 km · 7 × 7 districts · 2 km squares":"Move the 14 × 14 km square to choose your region";
            region.transform.Find("Overview hint").GetComponent<Text>().text=view.SelectionLocked?"Zoom in to pan · Double-click a district · F toggles fade":"Move the square · Enter selects this region";
            region.transform.Find("Selection prompt").GetComponent<Text>().text=view.SelectionLocked?"Region selected":"Hit <Enter> to select region";
            var button=region.transform.Find("Lock Region").GetComponent<Button>();button.interactable=!view.SelectionLocked;
            button.transform.Find("Lock label").GetComponent<Text>().text=view.SelectionLocked?"Region Locked":"Lock Region";
        }
        public void EnterTestDistrict()
        {
            if(enteringDistrict)return;
            if(!UnityEngine.SceneManagement.SceneManager.GetActiveScene().IsValid())return;
            if(!Application.CanStreamedLevelBeLoaded("TestDistrict"))
            { ShowPanel("District unavailable"); return; }
            enteringDistrict=true;
            StartCoroutine(LoadDistrict());
        }
        IEnumerator LoadDistrict()
        {
            var overlay=Panel("Loading district",canvasRect);Stretch(overlay);
            var shade=overlay.gameObject.AddComponent<Image>();shade.color=new Color(.015f,.035f,.05f,.98f);
            var labelObject=new GameObject("Loading label",typeof(RectTransform),typeof(Text));
            labelObject.transform.SetParent(overlay,false);
            var rect=labelObject.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(900,140);
            var label=labelObject.GetComponent<Text>();label.font=font;label.fontSize=28;label.alignment=TextAnchor.MiddleCenter;label.color=new Color(1,.94f,.77f);
            label.text="Test Region / River District\nLoading HDRP terrain and native river…";
            yield return null;
            var operation=UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("TestDistrict");
            while(!operation.isDone)yield return null;
        }
        void CloseRegion()
        {
            region.SetActive(false); menu.SetActive(true);
            EventSystem.current.SetSelectedGameObject(menu.transform.Find("Regions").gameObject);
        }
        void CloseModal()
        {
            if (modal == null) return;
            Destroy(modal); modal = null;
            EventSystem.current.SetSelectedGameObject(menu.transform.Find("Regions").gameObject);
        }
        Button Hit(string name, RectTransform parent, Vector2 min, Vector2 max)
        {
            var p = Panel(name, parent); p.anchorMin=min; p.anchorMax=max; p.offsetMin=p.offsetMax=Vector2.zero;
            var image=p.gameObject.AddComponent<Image>(); image.color=Color.clear;
            return p.gameObject.AddComponent<Button>();
        }
        RectTransform Panel(string name, Transform parent)
        {
            var obj=new GameObject(name,typeof(RectTransform)); obj.transform.SetParent(parent,false);
            return obj.GetComponent<RectTransform>();
        }
        static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
        static void Place(RectTransform r,float x,float y,float w,float h)
        { r.anchorMin=r.anchorMax=new Vector2(0,1); r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,-y); r.sizeDelta=new Vector2(w,h); }
        Image Picture(string name, Transform parent, Sprite sprite,float x,float y,float w,float h)
        {
            var r=Panel(name,parent); Place(r,x,y,w,h);
            var image=r.gameObject.AddComponent<Image>(); image.sprite=sprite; image.raycastTarget=false; return image;
        }
        void Label(string name, Transform parent,string value,float x,float y,float w,float h,int size)
        {
            var r=Panel(name,parent); Place(r,x,y,w,h);
            var t=r.gameObject.AddComponent<Text>(); t.font=font; t.text=value; t.fontSize=size;
            t.color=new Color(1,.93f,.73f); t.alignment=TextAnchor.MiddleCenter; t.raycastTarget=false;
        }
        Sprite Full(string name)
        {
            var t=Resources.Load<Texture2D>("FrontEnd/"+name);
            return Make(t,new Rect(0,0,t.width,t.height));
        }
        Sprite Slice(string name,float x,float top,float w,float h,float sourceW,float sourceH)
        {
            var t=Resources.Load<Texture2D>("FrontEnd/"+name);
            return Make(t,new Rect(x/sourceW*t.width,(sourceH-top-h)/sourceH*t.height,w/sourceW*t.width,h/sourceH*t.height));
        }
        Sprite Make(Texture2D texture,Rect rect)
        {
            var sprite=Sprite.Create(texture,rect,new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
            sprites.Add(sprite); return sprite;
        }
        void OnDestroy()
        {
            Application.targetFrameRate=previousFps; QualitySettings.vSyncCount=previousVsync;
            foreach (var sprite in sprites) if (sprite != null) Destroy(sprite);
            foreach(var material in regionUiMaterials)if(material!=null)Destroy(material);
        }
    }
}
