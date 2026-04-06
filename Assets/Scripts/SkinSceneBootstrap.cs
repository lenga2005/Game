using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SkinSceneBootstrap : MonoBehaviour
{
    private const int UnlockPrice = 100;
    private const int RewardAmount = 500;

    private readonly List<SkinTileRuntime> _tiles = new List<SkinTileRuntime>();
    private readonly List<CategoryButtonRuntime> _categoryButtons = new List<CategoryButtonRuntime>();

    private RectTransform _gridContent;
    private Text _coinsText;
    private Text _titleText;
    private Text _statusText;
    private Text _actionText;
    private Text _actionPriceText;
    private Image _actionCoinImage;
    private Button _actionButton;
    private Sprite _closeSprite;
    private Sprite _coinSprite;
    private Sprite _mapSprite;
    private Sprite _skinsSprite;
    private Sprite _leagueSprite;
    private Sprite _videoSprite;
    private Sprite _circleSprite;
    private Sprite _boxSprite;
    private Image _previewBallImage;
    private SkinTileRuntime _selectedTile;
    private SkinCategory _currentCategory;
    private Font _font;

    private void OnEnable()
    {
        if (!Application.isPlaying && CanEditScene())
        {
            RebuildScene(false);
        }
    }

    private void Awake()
    {
        if (Application.isPlaying)
        {
            RebuildScene(true);
        }
    }

    private void OnValidate()
    {
        if (!Application.isPlaying && CanEditScene())
        {
            RebuildScene(false);
        }
    }

    private void RebuildScene(bool runtimeMode)
    {
        if (!runtimeMode && !CanEditScene())
        {
            return;
        }

        ClearGeneratedObjects();
        _tiles.Clear();
        _categoryButtons.Clear();
        _gridContent = null;
        _coinsText = null;
        _titleText = null;
        _statusText = null;
        _actionText = null;
        _actionPriceText = null;
        _actionCoinImage = null;
        _actionButton = null;
        _selectedTile = null;

        if (runtimeMode)
        {
            EnsureManagers();
        }

        _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        LoadSprites();
        BuildWorld();
        BuildUi();
        PopulateTiles();

        var initialSkinId = GetSelectedSkinId();
        _selectedTile = _tiles.FirstOrDefault(tile => tile.Skin.id == initialSkinId) ?? _tiles.FirstOrDefault();
        _currentCategory = _selectedTile != null ? _selectedTile.Category : SkinCategory.Basic;
        ApplyCategory(_currentCategory);
        SelectTile(_selectedTile, false);
    }

    private void ClearGeneratedObjects()
    {
        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            return;
        }

        DestroyRootIfExists("Main Camera");
        DestroyRootIfExists("Directional Light");
        DestroyRootIfExists("EventSystem");
        DestroyRootIfExists("Canvas");
    }

    private void DestroyRootIfExists(string objectName)
    {
        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            return;
        }

        var rootObjects = gameObject.scene.GetRootGameObjects();
        foreach (var rootObject in rootObjects)
        {
            if (rootObject == null || rootObject == gameObject || rootObject.name != objectName)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(rootObject);
            }
            else
            {
                DestroyImmediate(rootObject);
            }
        }
    }

    private void LoadSprites()
    {
        _closeSprite = Resources.Load<Sprite>("SkinUI/x");
        _coinSprite = Resources.Load<Sprite>("SkinUI/coin");
        _mapSprite = Resources.Load<Sprite>("SkinUI/map");
        _skinsSprite = Resources.Load<Sprite>("SkinUI/skins");
        _leagueSprite = Resources.Load<Sprite>("SkinUI/league");
        _videoSprite = Resources.Load<Sprite>("SkinUI/video");
        _circleSprite = Resources.Load<Sprite>("HomeMenu/circle");
        _boxSprite = Resources.Load<Sprite>("HomeMenu/white_box");
    }

    private void Update()
    {
    }

    [ContextMenu("Rebuild Skin Scene")]
    public void RebuildSceneInEditor()
    {
        if (Application.isPlaying)
        {
            return;
        }

        RebuildScene(false);
    }

    private void EnsureManagers()
    {
        if (FindFirstObjectByType<ResourceManager>() == null)
        {
            new GameObject("ResourceManager").AddComponent<ResourceManager>();
        }

        if (FindFirstObjectByType<AudioManager>() == null)
        {
            new GameObject("AudioManager").AddComponent<AudioManager>();
        }
    }

    private void BuildWorld()
    {
        var cameraGo = new GameObject("Main Camera", typeof(Camera));
        var camera = cameraGo.GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.backgroundColor = new Color32(46, 134, 201, 255);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.orthographic = true;
        camera.orthographicSize = 9.2f;
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);
        cameraGo.transform.rotation = Quaternion.identity;

    }

    private void ApplyRoundedSprite(Image image)
    {
        if (image == null || _boxSprite == null)
        {
            return;
        }

        image.sprite = _boxSprite;
        image.type = Image.Type.Sliced;
    }

    private void BuildPreviewIllustration(RectTransform root)
    {
        var artRoot = CreateEmpty("PreviewArt", root, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(0f, 980f));

        var bottomRing = CreateImage("BottomRing", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(140f, 102f), new Vector2(940f, 292f), new Color32(255, 191, 34, 255), _circleSprite);
        var middleRing = CreateImage("MiddleRing", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(136f, 440f), new Vector2(956f, 314f), new Color32(243, 170, 18, 255), _circleSprite);
        var topRing = CreateImage("TopRing", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(148f, 756f), new Vector2(936f, 300f), new Color32(250, 178, 20, 255), _circleSprite);
        bottomRing.raycastTarget = false;
        middleRing.raycastTarget = false;
        topRing.raycastTarget = false;

        var tower = CreateImage("Tower", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(20f, 636f), new Vector2(332f, 1010f), new Color32(248, 239, 221, 255), _boxSprite);
        tower.raycastTarget = false;
        tower.type = Image.Type.Sliced;

        CreateImage("TowerHighlight", tower.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-56f, 0f), new Vector2(98f, 956f), new Color32(255, 249, 239, 180), null).raycastTarget = false;
        CreateImage("TowerShadow", tower.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-16f, 0f), new Vector2(44f, 956f), new Color32(228, 213, 190, 100), null).raycastTarget = false;

        CreateImage("RingGapTop", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-314f, 784f), new Vector2(344f, 220f), new Color32(46, 134, 201, 255), null).raycastTarget = false;
        CreateImage("RingGapMid", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-326f, 468f), new Vector2(344f, 228f), new Color32(46, 134, 201, 255), null).raycastTarget = false;

        CreateImage("BallShadow", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(118f, 422f), new Vector2(94f, 34f), new Color32(0, 113, 162, 120), _circleSprite).raycastTarget = false;
        CreateImage("Splat", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(118f, 418f), new Vector2(98f, 52f), new Color32(18, 155, 211, 180), _circleSprite).raycastTarget = false;
        _previewBallImage = CreateImage("PreviewBall", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(132f, 608f), new Vector2(88f, 88f), new Color32(26, 186, 232, 255), _circleSprite);
        _previewBallImage.raycastTarget = false;
        _previewBallImage.preserveAspect = true;

        CreateImage("BallTail", artRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(132f, 706f), new Vector2(14f, 144f), new Color32(130, 212, 243, 120), null).raycastTarget = false;
    }

    private void BuildUi()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        var root = canvasGo.GetComponent<RectTransform>();
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;

        var topBar = CreatePanel("TopBar", root, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(0f, -190f), Color.clear);
        var closeButton = CreateButton("Close", topBar, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(36f, -34f), new Vector2(132f, 132f), new Color32(250, 61, 45, 255));
        ApplyRoundedSprite(closeButton.GetComponent<Image>());
        AddDropShadow(closeButton.gameObject, new Color32(130, 0, 0, 55), new Vector2(0f, -8f));
        closeButton.onClick.AddListener(() => SceneManager.LoadScene("Home"));
        if (_closeSprite != null)
        {
            var closeIcon = CreateImage("CloseIcon", closeButton.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(86f, 86f), Color.white, _closeSprite);
            closeIcon.preserveAspect = true;
        }
        else
        {
            CreateLabel("X", closeButton.transform as RectTransform, 78, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);
        }

        var coinPanel = CreatePanel("CoinPanel", topBar, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-36f, -34f), new Vector2(244f, 94f), new Color32(17, 77, 133, 235));
        ApplyRoundedSprite(coinPanel.GetComponent<Image>());
        coinPanel.pivot = new Vector2(1f, 1f);
        AddDropShadow(coinPanel.gameObject, new Color32(7, 38, 71, 60), new Vector2(0f, -6f));
        if (_coinSprite != null)
        {
            var coinIcon = CreateImage("CoinIcon", coinPanel, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(36f, 0f), new Vector2(60f, 60f), Color.white, _coinSprite);
            coinIcon.preserveAspect = true;
        }
        else
        {
            CreateLabel("$", coinPanel, 50, FontStyle.Bold, TextAnchor.MiddleLeft, new Color32(255, 214, 48, 255)).rectTransform.offsetMin = new Vector2(24f, 0f);
        }
        _coinsText = CreateLabel(GetCoinCount().ToString(), coinPanel, 48, FontStyle.Bold, TextAnchor.MiddleRight, Color.white);
        _coinsText.rectTransform.offsetMin = new Vector2(84f, 0f);
        _coinsText.rectTransform.offsetMax = new Vector2(-18f, 0f);

        BuildPreviewIllustration(root);

        _titleText = CreateLabel(string.Empty, root, 1, FontStyle.Normal, TextAnchor.UpperCenter, new Color(1f, 1f, 1f, 0f));
        _titleText.gameObject.SetActive(false);

        _statusText = CreateLabel(string.Empty, root, 1, FontStyle.Normal, TextAnchor.UpperCenter, new Color(1f, 1f, 1f, 0f));
        _statusText.gameObject.SetActive(false);

        var bottomPanel = CreatePanel("BottomPanel", root, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 1042f), new Color32(240, 244, 251, 255));
        bottomPanel.pivot = new Vector2(0.5f, 0f);

        var tabsRoot = CreateEmpty("TabsRoot", bottomPanel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -6f), new Vector2(0f, 118f));
        CreateCategoryButton(tabsRoot, "BASIC", SkinCategory.Basic, new Vector2(74f, -58f), new Vector2(184f, 102f));
        CreateCategoryButton(tabsRoot, "RARE", SkinCategory.Rare, new Vector2(280f, -58f), new Vector2(184f, 102f));
        CreateCategoryButton(tabsRoot, "FUNKY", SkinCategory.Funky, new Vector2(488f, -58f), new Vector2(192f, 102f));
        CreateCategoryButton(tabsRoot, "EPIC", SkinCategory.Epic, new Vector2(700f, -58f), new Vector2(176f, 102f));
        CreateCategoryButton(tabsRoot, "CHEST", SkinCategory.Chest, new Vector2(906f, -58f), new Vector2(186f, 102f));

        var scrollView = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
        scrollView.transform.SetParent(bottomPanel, false);
        var scrollRectTransform = scrollView.GetComponent<RectTransform>();
        SetRect(scrollRectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -126f), new Vector2(0f, 586f));
        scrollRectTransform.pivot = new Vector2(0.5f, 1f);
        scrollView.GetComponent<Image>().color = new Color32(241, 245, 252, 255);
        scrollView.GetComponent<Mask>().showMaskGraphic = true;

        var viewport = CreateEmpty("Viewport", scrollRectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        viewport.offsetMin = new Vector2(22f, 12f);
        viewport.offsetMax = new Vector2(-22f, -12f);

        var contentGo = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewport, false);
        _gridContent = contentGo.GetComponent<RectTransform>();
        _gridContent.anchorMin = new Vector2(0f, 1f);
        _gridContent.anchorMax = new Vector2(1f, 1f);
        _gridContent.pivot = new Vector2(0.5f, 1f);
        var grid = contentGo.GetComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(286f, 236f);
        grid.spacing = new Vector2(24f, 28f);
        grid.padding = new RectOffset(4, 4, 18, 18);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var scrollRect = scrollView.GetComponent<ScrollRect>();
        scrollRect.viewport = viewport;
        scrollRect.content = _gridContent;
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        _actionButton = CreateButton("ActionButton", bottomPanel, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(14f, 324f), new Vector2(630f, 126f), new Color32(20, 205, 229, 255));
        ApplyRoundedSprite(_actionButton.GetComponent<Image>());
        AddDropShadow(_actionButton.gameObject, new Color32(12, 115, 134, 85), new Vector2(0f, -10f));
        _actionButton.onClick.AddListener(OnClickAction);
        _actionText = CreateLabel("UNLOCK A SKIN", _actionButton.transform as RectTransform, 34, FontStyle.Bold, TextAnchor.UpperCenter, Color.white);
        _actionText.rectTransform.offsetMin = new Vector2(22f, 24f);
        _actionText.rectTransform.offsetMax = new Vector2(-22f, -8f);
        _actionText.resizeTextForBestFit = true;
        _actionText.resizeTextMinSize = 18;
        _actionText.resizeTextMaxSize = 34;
        if (_coinSprite != null)
        {
            _actionCoinImage = CreateImage("UnlockCoin", _actionButton.transform as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-46f, 16f), new Vector2(42f, 42f), Color.white, _coinSprite);
            _actionCoinImage.preserveAspect = true;
        }
        _actionPriceText = CreateLabel(UnlockPrice.ToString(), _actionButton.transform as RectTransform, 28, FontStyle.Bold, TextAnchor.LowerCenter, Color.white);
        _actionPriceText.rectTransform.anchoredPosition = new Vector2(26f, 8f);

        var rewardButton = CreateButton("RewardButton", bottomPanel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 324f), new Vector2(402f, 126f), new Color32(109, 243, 0, 255));
        ApplyRoundedSprite(rewardButton.GetComponent<Image>());
        AddDropShadow(rewardButton.gameObject, new Color32(47, 131, 0, 80), new Vector2(0f, -10f));
        rewardButton.onClick.AddListener(OnClickReward);
        if (_videoSprite != null)
        {
            var video = CreateImage("RewardVideo", rewardButton.transform as RectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(42f, 0f), new Vector2(54f, 54f), Color.white, _videoSprite);
            video.preserveAspect = true;
        }
        if (_coinSprite != null)
        {
            var rewardCoin = CreateImage("RewardCoin", rewardButton.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-14f, 0f), new Vector2(42f, 42f), Color.white, _coinSprite);
            rewardCoin.preserveAspect = true;
        }
        var rewardText = CreateLabel("+500", rewardButton.transform as RectTransform, 32, FontStyle.Bold, TextAnchor.MiddleRight, Color.white);
        rewardText.rectTransform.offsetMin = new Vector2(114f, 0f);
        rewardText.rectTransform.offsetMax = new Vector2(-18f, 0f);

        var footer = CreateEmpty("Footer", bottomPanel, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 18f), new Vector2(0f, 248f));
        CreateFooterButton(footer, "MAP", _mapSprite, new Vector2(170f, 24f), new Vector2(150f, 150f), new Vector2(0f, -42f), new Vector2(58f, 58f), false, () => SceneManager.LoadScene("Home"));
        CreateFooterButton(footer, "SKINS", _skinsSprite, new Vector2(540f, 24f), new Vector2(200f, 200f), new Vector2(0f, -52f), new Vector2(76f, 76f), false, null);
        CreateFooterButton(footer, "LEAGUE", _leagueSprite, new Vector2(910f, 24f), new Vector2(150f, 150f), new Vector2(0f, -42f), new Vector2(58f, 58f), true, () => SceneManager.LoadScene("League"));
    }

    private void CreateFooterButton(RectTransform parent, string title, Sprite iconSprite, Vector2 anchoredPosition, Vector2 buttonSize, Vector2 iconPosition, Vector2 iconSize, bool showAlert, UnityEngine.Events.UnityAction action)
    {
        var button = CreateButton(title, parent, new Vector2(0f, 0f), new Vector2(0f, 0f), anchoredPosition, buttonSize, new Color32(255, 154, 22, 255));
        var buttonRect = button.transform as RectTransform;
        if (buttonRect != null)
        {
            buttonRect.pivot = new Vector2(0.5f, 0f);
        }

        ApplyRoundedSprite(button.GetComponent<Image>());
        if (_circleSprite != null)
        {
            button.GetComponent<Image>().sprite = _circleSprite;
            button.GetComponent<Image>().type = Image.Type.Simple;
        }
        AddDropShadow(button.gameObject, new Color32(202, 79, 0, 72), new Vector2(3f, -3f));
        if (action != null)
        {
            button.onClick.AddListener(action);
        }
        else
        {
            button.interactable = false;
        }

        if (iconSprite != null)
        {
            var icon = CreateImage($"{title}Icon", button.transform as RectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), iconPosition, iconSize, Color.white, iconSprite);
            icon.preserveAspect = true;
        }
        var label = CreateLabel(title, button.transform as RectTransform, title == "SKINS" ? 22 : 20, FontStyle.Normal, TextAnchor.LowerCenter, Color.white);
        label.rectTransform.offsetMin = new Vector2(0f, 12f);
        label.rectTransform.offsetMax = new Vector2(0f, -8f);

        if (showAlert)
        {
            var badge = CreateImage("AlertBadge", button.transform as RectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, -16f), new Vector2(38f, 38f), new Color32(246, 51, 45, 255), _circleSprite);
            badge.type = Image.Type.Simple;
            AddDropShadow(badge.gameObject, new Color32(120, 10, 10, 55), new Vector2(0f, -2f));
            CreateLabel("!", badge.rectTransform, 24, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);
        }
    }

    private void CreateCategoryButton(RectTransform parent, string title, SkinCategory category, Vector2 anchoredPosition, Vector2 size)
    {
        var button = CreateButton(title, parent, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPosition, size, new Color32(69, 108, 178, 255));
        ApplyRoundedSprite(button.GetComponent<Image>());
        AddDropShadow(button.gameObject, new Color32(16, 41, 86, 45), new Vector2(0f, -4f));
        var label = CreateLabel(title, button.transform as RectTransform, 26, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);
        button.onClick.AddListener(() => ApplyCategory(category));
        _categoryButtons.Add(new CategoryButtonRuntime
        {
            Category = category,
            Button = button,
            Background = button.GetComponent<Image>(),
            Label = label
        });
    }

    private void PopulateTiles()
    {
        var skins = GetAvailableSkins().ToList();
        for (var i = 0; i < skins.Count; i++)
        {
            var skin = skins[i];
            var tile = CreateSkinTile(skin, GetCategoryForIndex(i, skins.Count));
            _tiles.Add(tile);
        }
    }

    private SkinTileRuntime CreateSkinTile(PlayerSkin skin, SkinCategory category)
    {
        var root = CreateButton($"Tile_{skin.id}", _gridContent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(286f, 236f), new Color32(228, 234, 244, 255));
        ApplyRoundedSprite(root.GetComponent<Image>());
        AddDropShadow(root.gameObject, new Color32(116, 141, 175, 40), new Vector2(0f, -4f));
        var rect = root.transform as RectTransform;

        var iconRoot = CreateImage("IconBg", rect, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-22f, -22f), new Color32(230, 236, 245, 255), null);
        ApplyRoundedSprite(iconRoot);

        var icon = CreateImage("Icon", rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(136f, 136f), Color.white, skin.icon);
        icon.preserveAspect = true;

        var selected = CreateImage("Selected", rect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0f), null);
        selected.raycastTarget = false;

        var selectionBorder = new GameObject("SelectionBorder", typeof(RectTransform), typeof(Outline));
        selectionBorder.transform.SetParent(selected.transform, false);
        var border = selectionBorder.GetComponent<Outline>();
        border.effectColor = new Color32(73, 205, 255, 255);
        border.effectDistance = new Vector2(8f, 8f);
        selectionBorder.GetComponent<RectTransform>().anchorMin = Vector2.zero;
        selectionBorder.GetComponent<RectTransform>().anchorMax = Vector2.one;
        selectionBorder.GetComponent<RectTransform>().offsetMin = Vector2.zero;
        selectionBorder.GetComponent<RectTransform>().offsetMax = Vector2.zero;

        var selectedBadge = CreateImage("SelectedBadge", rect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-18f, -18f), new Vector2(68f, 68f), new Color32(55, 226, 24, 255), _circleSprite);
        CreateLabel("OK", selectedBadge.rectTransform, 22, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);
        selectedBadge.gameObject.SetActive(false);

        var lockBadge = CreateImage("LockBadge", rect, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 24f), new Vector2(58f, 58f), new Color32(66, 104, 171, 255), null);
        var lockText = CreateLabel("L", lockBadge.rectTransform, 24, FontStyle.Bold, TextAnchor.MiddleCenter, Color.white);

        var runtime = new SkinTileRuntime
        {
            Skin = skin,
            Category = category,
            Button = root,
            Icon = icon,
            IconBackground = iconRoot,
            SelectedImage = selected,
            SelectedBadge = selectedBadge,
            LockImage = lockBadge,
            LockText = lockText
        };

        root.onClick.AddListener(() => SelectTile(runtime, !runtime.Locked));
        RefreshTile(runtime);
        return runtime;
    }

    private void SelectTile(SkinTileRuntime tile, bool equipIfUnlocked)
    {
        if (tile == null)
        {
            return;
        }

        _selectedTile = tile;
        if (Application.isPlaying && equipIfUnlocked && !tile.Locked)
        {
            ResourceManager.SetSelectedSkin(tile.Skin.id);
        }

        foreach (var item in _tiles)
        {
            item.SelectedImage.color = item == tile ? new Color32(73, 205, 255, 42) : new Color(0f, 0f, 0f, 0f);
            item.SelectedBadge.gameObject.SetActive(item == tile);
            item.IconBackground.color = item == tile ? new Color32(205, 221, 230, 255) : new Color32(230, 236, 245, 255);
        }

        RebuildPreview(tile.Skin);
        UpdateInfo();
    }

    private void ApplyCategory(SkinCategory category)
    {
        _currentCategory = category;
        foreach (var button in _categoryButtons)
        {
            var active = button.Category == category;
            button.Background.color = active ? new Color32(246, 249, 255, 255) : new Color32(69, 108, 178, 255);
            button.Label.color = active ? new Color32(66, 98, 156, 255) : Color.white;
        }

        foreach (var tile in _tiles)
        {
            tile.Button.gameObject.SetActive(tile.Category == category);
        }

        if (_selectedTile == null || _selectedTile.Category != category)
        {
            SelectTile(_tiles.FirstOrDefault(tile => tile.Category == category), false);
        }
        else
        {
            UpdateInfo();
        }
    }

    private void RefreshTile(SkinTileRuntime tile)
    {
        tile.Locked = Application.isPlaying ? ResourceManager.IsSkinLocked(tile.Skin.id) : tile.Skin.preLocked;
        tile.LockImage.gameObject.SetActive(tile.Locked);
        tile.Icon.color = tile.Locked ? new Color32(255, 255, 255, 170) : Color.white;
        tile.IconBackground.color = tile == _selectedTile
            ? new Color32(205, 221, 230, 255)
            : tile.Locked ? new Color32(235, 239, 246, 255) : new Color32(230, 236, 245, 255);
    }

    private void RefreshAllTiles()
    {
        foreach (var tile in _tiles)
        {
            RefreshTile(tile);
        }
    }

    private void UpdateInfo()
    {
        _coinsText.text = GetCoinCount().ToString();

        if (_selectedTile == null)
        {
            return;
        }

        RefreshTile(_selectedTile);
        var equipped = !_selectedTile.Locked && GetSelectedSkinId() == _selectedTile.Skin.id;

        _titleText.text = _selectedTile.Skin.id.ToUpperInvariant().Replace("_", " ");
        _statusText.text = _selectedTile.Locked
            ? $"Unlocks at level {_selectedTile.Skin.lockDetails.minLevel} or buy now."
            : equipped
                ? "Currently equipped."
                : "Tap use skin to equip it.";

        _actionText.text = _selectedTile.Locked ? "UNLOCK A SKIN" : equipped ? "EQUIPPED" : "USE SKIN";
        _actionButton.interactable = !equipped && (!_selectedTile.Locked || ResourceManager.Coins >= UnlockPrice);
        if (_actionPriceText != null)
        {
            _actionPriceText.gameObject.SetActive(_selectedTile.Locked);
            _actionPriceText.text = UnlockPrice.ToString();
        }

        if (_actionCoinImage != null)
        {
            _actionCoinImage.gameObject.SetActive(_selectedTile.Locked);
        }
    }

    private void RebuildPreview(PlayerSkin skin)
    {
        if (_previewBallImage == null)
        {
            return;
        }

        if (skin.icon != null)
        {
            _previewBallImage.sprite = skin.icon;
            _previewBallImage.color = Color.white;
        }
        else
        {
            _previewBallImage.sprite = _circleSprite;
            _previewBallImage.color = new Color32(26, 186, 232, 255);
        }
    }

    private void OnClickAction()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (_selectedTile == null)
        {
            return;
        }

        if (_selectedTile.Locked)
        {
            if (!ResourceManager.TrySpendCoins(UnlockPrice))
            {
                _statusText.text = "Not enough coins.";
                return;
            }

            ResourceManager.UnlockSkin(_selectedTile.Skin.id);
            RefreshAllTiles();
        }

        ResourceManager.SetSelectedSkin(_selectedTile.Skin.id);
        UpdateInfo();
    }

    private void OnClickReward()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        ResourceManager.AddCoins(RewardAmount);
        UpdateInfo();
    }

    private IEnumerable<PlayerSkin> GetAvailableSkins()
    {
        if (Application.isPlaying)
        {
            return ResourceManager.PlayerSkins;
        }

        var previewSkins = Resources.Load<PlayerSkins>(nameof(PlayerSkins));
        return previewSkins != null ? previewSkins : Enumerable.Empty<PlayerSkin>();
    }

    private string GetSelectedSkinId()
    {
        if (Application.isPlaying)
        {
            return ResourceManager.GetSelectedSkin();
        }

        var firstSkin = GetAvailableSkins().FirstOrDefault();
        return string.IsNullOrEmpty(firstSkin.id) ? string.Empty : firstSkin.id;
    }

    private int GetCoinCount()
    {
        return Application.isPlaying ? ResourceManager.Coins : 100;
    }

    private static SkinCategory GetCategoryForIndex(int index, int total)
    {
        if (total <= 1)
        {
            return SkinCategory.Basic;
        }

        var normalized = (index + 0.5f) / total;
        if (normalized <= 0.35f)
        {
            return SkinCategory.Basic;
        }

        if (normalized <= 0.6f)
        {
            return SkinCategory.Rare;
        }

        if (normalized <= 0.8f)
        {
            return SkinCategory.Funky;
        }

        if (normalized <= 0.95f)
        {
            return SkinCategory.Epic;
        }

        return SkinCategory.Chest;
    }

    private RectTransform CreateEmpty(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        return rect;
    }

    private RectTransform CreatePanel(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        go.GetComponent<Image>().color = color;
        return rect;
    }

    private Button CreateButton(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        go.GetComponent<Image>().color = color;
        return go.GetComponent<Button>();
    }

    private Image CreateImage(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.sprite = sprite;
        return image;
    }

    private Text CreateLabel(string value, RectTransform parent, int fontSize, FontStyle style, TextAnchor anchor, Color color)
    {
        var go = new GameObject(value, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = _font;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = anchor;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        var rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
    }

    private sealed class SkinTileRuntime
    {
        public PlayerSkin Skin;
        public SkinCategory Category;
        public Button Button;
        public Image Icon;
        public Image IconBackground;
        public Image SelectedImage;
        public Image SelectedBadge;
        public Image LockImage;
        public Text LockText;
        public bool Locked;
    }

    private sealed class CategoryButtonRuntime
    {
        public SkinCategory Category;
        public Button Button;
        public Image Background;
        public Text Label;
    }

    private enum SkinCategory
    {
        Basic,
        Rare,
        Funky,
        Epic,
        Chest
    }

    private static void AddDropShadow(GameObject gameObject, Color color, Vector2 distance)
    {
        var shadow = gameObject.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = gameObject.AddComponent<Shadow>();
        }

        shadow.effectColor = color;
        shadow.effectDistance = distance;
        shadow.useGraphicAlpha = true;
    }

    private bool CanEditScene()
    {
        return gameObject != null
            && gameObject.scene.IsValid()
            && gameObject.scene.isLoaded;
    }
}
