using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class SkinSceneBuilder
{
    private const string HomeScenePath = "Assets/Scenes/Home.unity";
    private const string SkinScenePath = "Assets/Scenes/Skin.unity";

    [MenuItem("Tools/Build Skin Scene")]
    public static void BuildAll()
    {
        BuildSkinScene();
        PatchHomeScene();
        UpdateBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Skin scene build completed.");
    }

    public static void BuildSkinScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Skin";

        var tmpFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var tilePrefab = AssetDatabase.LoadAssetAtPath<SkinTileUI>("Assets/Prefabs/SkinTileUI.prefab");
        var mapSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Home/Skins/map.png");
        var skinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Home/Skins/skins.png");
        var leagueSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Home/Skins/league.png");
        var coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Home/map/coin.png");
        var closeSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Home/League/x.png");

        CreateWorld();
        var previewAnchor = CreatePreviewWorld();

        var canvasRoot = CreateCanvasRoot();
        CreateEventSystem();

        var controller = new GameObject("SkinSceneController", typeof(SkinSceneController)).GetComponent<SkinSceneController>();
        controller.previewAnchor = previewAnchor;
        controller.previewSpinRoot = previewAnchor.parent;
        controller.skinTilePrefab = tilePrefab;

        BuildUi(canvasRoot, controller, tmpFont, mapSprite, skinSprite, leagueSprite, coinSprite, closeSprite);

        var coreManagers = new GameObject("CoreManagers");
        coreManagers.AddComponent<AudioManager>();
        coreManagers.AddComponent<ResourceManager>();

        EditorSceneManager.SaveScene(scene, SkinScenePath);
    }

    private static void BuildUi(RectTransform root, SkinSceneController controller, TMP_FontAsset font, Sprite mapSprite, Sprite skinSprite, Sprite leagueSprite, Sprite coinSprite, Sprite closeSprite)
    {
        var topBar = CreatePanel("TopBar", root, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(0f, -180f), Color.clear);

        var closeButton = CreateButton("CloseButton", topBar, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(32f, -32f), new Vector2(152f, 152f), new Color32(250, 61, 45, 255));
        UnityEventTools.AddPersistentListener(closeButton.onClick, controller.OnClickBack);
        var closeIcon = CreateImage("CloseIcon", closeButton.transform as RectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.white, closeSprite);
        closeIcon.preserveAspect = true;

        var coinPanel = CreatePanel("CoinPanel", topBar, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -38f), new Vector2(290f, 108f), new Color32(17, 77, 133, 230));
        coinPanel.pivot = new Vector2(1f, 1f);
        CreateImage("CoinIcon", coinPanel, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(64f, 64f), Color.white, coinSprite);
        controller.coinsText = CreateText("CoinText", coinPanel, font, "100", 56, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, Color.white);
        StretchText(controller.coinsText.rectTransform, new Vector2(98f, 0f), new Vector2(-18f, 0f));

        var title = CreateText("SkinTitle", root, font, "SKINS", 56, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(500f, 70f));

        controller.titleText = CreateText("SelectedSkinTitle", root, font, "DEFAULT", 52, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        SetRect(controller.titleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -760f), new Vector2(720f, 60f));

        controller.statusText = CreateText("SelectedSkinStatus", root, font, "Tap a skin to preview it.", 28, FontStyles.Normal, TextAlignmentOptions.Center, new Color32(227, 239, 251, 255));
        SetRect(controller.statusText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -810f), new Vector2(860f, 52f));

        var bottomPanel = CreatePanel("BottomPanel", root, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 980f), new Color32(241, 245, 252, 255));
        bottomPanel.pivot = new Vector2(0.5f, 0f);

        var tabsRoot = CreatePanel("TabsRoot", bottomPanel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(26f, -20f), new Vector2(-26f, 110f), Color.clear);
        controller.categoryButtons = new List<SkinSceneController.CategoryButtonBinding>();
        CreateCategoryButton("BASIC", SkinCategory.Basic, controller, tabsRoot, font, new Vector2(0f, 0f), new Vector2(176f, 110f));
        CreateCategoryButton("RARE", SkinCategory.Rare, controller, tabsRoot, font, new Vector2(188f, 0f), new Vector2(176f, 110f));
        CreateCategoryButton("FUNKY", SkinCategory.Funky, controller, tabsRoot, font, new Vector2(376f, 0f), new Vector2(200f, 110f));
        CreateCategoryButton("EPIC", SkinCategory.Epic, controller, tabsRoot, font, new Vector2(588f, 0f), new Vector2(176f, 110f));
        CreateCategoryButton("CHEST", SkinCategory.Chest, controller, tabsRoot, font, new Vector2(776f, 0f), new Vector2(210f, 110f));

        BuildGrid(bottomPanel, controller);

        controller.actionButton = CreateButton("ActionButton", bottomPanel, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 286f), new Vector2(570f, 144f), new Color32(23, 201, 230, 255));
        UnityEventTools.AddPersistentListener(controller.actionButton.onClick, controller.OnClickAction);
        controller.actionText = CreateText("ActionText", controller.actionButton.transform as RectTransform, font, "UNLOCK SKIN 100", 42, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        FillRect(controller.actionText.rectTransform, 24f, 16f);

        controller.rewardButton = CreateButton("RewardButton", bottomPanel, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-28f, 286f), new Vector2(420f, 144f), new Color32(101, 237, 0, 255));
        UnityEventTools.AddPersistentListener(controller.rewardButton.onClick, controller.OnClickReward);
        var rewardText = CreateText("RewardText", controller.rewardButton.transform as RectTransform, font, "+500", 42, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        rewardText.rectTransform.offsetMin = new Vector2(90f, 16f);
        rewardText.rectTransform.offsetMax = new Vector2(-18f, -16f);
        CreateImage("RewardCoin", controller.rewardButton.transform as RectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 0f), new Vector2(56f, 56f), Color.white, coinSprite);

        var footer = CreatePanel("Footer", bottomPanel, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 28f), new Vector2(0f, 240f), Color.clear);
        var mapButton = CreateNavButton("MapButton", footer, font, "MAP", mapSprite, new Vector2(160f, 120f));
        var skinsButton = CreateNavButton("SkinsButton", footer, font, "SKINS", skinSprite, new Vector2(540f, 120f));
        var leagueButton = CreateNavButton("LeagueButton", footer, font, "LEAGUE", leagueSprite, new Vector2(920f, 120f));
        UnityEventTools.AddPersistentListener(mapButton.onClick, controller.OnClickMap);
        skinsButton.interactable = false;
        UnityEventTools.AddPersistentListener(leagueButton.onClick, controller.OnClickLeague);
    }

    private static void BuildGrid(RectTransform bottomPanel, SkinSceneController controller)
    {
        var scrollViewGo = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(Mask), typeof(ScrollRect));
        scrollViewGo.transform.SetParent(bottomPanel, false);
        var scrollRectTransform = scrollViewGo.GetComponent<RectTransform>();
        SetRect(scrollRectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -130f), new Vector2(-48f, 540f));
        scrollRectTransform.pivot = new Vector2(0.5f, 1f);
        var scrollImage = scrollViewGo.GetComponent<Image>();
        scrollImage.color = new Color32(233, 239, 248, 255);
        scrollViewGo.GetComponent<Mask>().showMaskGraphic = true;

        var viewport = CreatePanel("Viewport", scrollRectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.clear);
        viewport.offsetMin = new Vector2(12f, 12f);
        viewport.offsetMax = new Vector2(-12f, -12f);

        var contentGo = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewport, false);
        var contentRect = contentGo.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        var grid = contentGo.GetComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(280f, 280f);
        grid.spacing = new Vector2(26f, 26f);
        grid.padding = new RectOffset(8, 8, 8, 8);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        var fitter = contentGo.GetComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var scrollRect = scrollViewGo.GetComponent<ScrollRect>();
        scrollRect.viewport = viewport;
        scrollRect.content = contentRect;
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        controller.gridContent = contentRect;
    }

    private static void CreateWorld()
    {
        var cameraGo = new GameObject("Main Camera", typeof(Camera));
        var camera = cameraGo.GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.backgroundColor = new Color32(46, 134, 201, 255);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.fieldOfView = 32f;
        cameraGo.transform.position = new Vector3(0f, 5.5f, -19f);
        cameraGo.transform.rotation = Quaternion.Euler(16f, 0f, 0f);

        var lightGo = new GameObject("Directional Light", typeof(Light));
        var light = lightGo.GetComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color32(255, 244, 227, 255);
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static Transform CreatePreviewWorld()
    {
        var previewRoot = new GameObject("PreviewRoot");
        previewRoot.transform.position = new Vector3(0f, 0f, 8f);

        var spinRoot = new GameObject("PreviewSpinRoot");
        spinRoot.transform.SetParent(previewRoot.transform, false);

        var tower = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tower.name = "Tower";
        tower.transform.SetParent(spinRoot.transform, false);
        tower.transform.localPosition = new Vector3(0f, 4.3f, 0f);
        tower.transform.localScale = new Vector3(3.3f, 6.4f, 3.3f);
        tower.GetComponent<Renderer>().sharedMaterial.color = new Color32(248, 239, 221, 255);

        CreatePlatform(spinRoot.transform, new Vector3(0f, 2.2f, 0f), new Vector3(8.8f, 0.7f, 7f), 30f, new Color32(245, 175, 24, 255));
        CreatePlatform(spinRoot.transform, new Vector3(0f, -1.2f, 0f), new Vector3(9.4f, 0.7f, 7.6f), -18f, new Color32(247, 185, 43, 255));
        CreatePlatform(spinRoot.transform, new Vector3(0f, -4.6f, 0f), new Vector3(9.8f, 0.7f, 8.2f), 8f, new Color32(245, 181, 30, 255));

        var previewAnchor = new GameObject("PreviewAnchor");
        previewAnchor.transform.SetParent(spinRoot.transform, false);
        previewAnchor.transform.localPosition = new Vector3(0f, 1.45f, 0f);
        return previewAnchor.transform;
    }

    private static RectTransform CreateCanvasRoot()
    {
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvasGo.GetComponent<RectTransform>();
    }

    private static void CreateEventSystem()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static void PatchHomeScene()
    {
        var scene = EditorSceneManager.OpenScene(HomeScenePath);
        var sceneLoader = Object.FindAnyObjectByType<ChuyenTrang>();
        if (sceneLoader == null)
        {
            sceneLoader = new GameObject("SceneLoader").AddComponent<ChuyenTrang>();
        }

        foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var lowerName = button.gameObject.name.ToLowerInvariant();
            if (lowerName == "skins")
            {
                button.onClick = new Button.ButtonClickedEvent();
                UnityEventTools.AddStringPersistentListener(button.onClick, sceneLoader.VaoGame, "Skin");
            }
            else if (lowerName == "league")
            {
                button.onClick = new Button.ButtonClickedEvent();
                UnityEventTools.AddStringPersistentListener(button.onClick, sceneLoader.VaoGame, "League");
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void UpdateBuildSettings()
    {
        var orderedPaths = new[]
        {
            "Assets/LoadingScene.unity",
            "Assets/Scenes/Home.unity",
            "Assets/Scenes/Skin.unity",
            "Assets/Scenes/League.unity",
            "Assets/Scenes/Splash.unity",
            "Assets/Scenes/Main.unity"
        };

        EditorBuildSettings.scenes = orderedPaths
            .Where(System.IO.File.Exists)
            .Select(path => new EditorBuildSettingsScene(path, true))
            .ToArray();
    }

    private static void CreateCategoryButton(string label, SkinCategory category, SkinSceneController controller, RectTransform parent, TMP_FontAsset font, Vector2 anchoredPosition, Vector2 size)
    {
        var button = CreateButton($"{label}Button", parent, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPosition, size, new Color32(68, 112, 176, 255));
        var text = CreateText($"{label}Label", button.transform as RectTransform, font, label, 36, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        FillRect(text.rectTransform, 0f, 0f);
        UnityEventTools.AddStringPersistentListener(button.onClick, controller.SetCategory, category.ToString());
        controller.categoryButtons.Add(new SkinSceneController.CategoryButtonBinding
        {
            category = category,
            button = button,
            background = button.GetComponent<Image>(),
            label = text
        });
    }

    private static Button CreateNavButton(string name, RectTransform parent, TMP_FontAsset font, string label, Sprite icon, Vector2 anchoredPosition)
    {
        var button = CreateButton(name, parent, new Vector2(0f, 0f), new Vector2(0f, 0f), anchoredPosition, new Vector2(240f, 200f), new Color32(255, 154, 22, 255));
        CreateImage($"{name}_Icon", button.transform as RectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(76f, 76f), Color.white, icon);
        var text = CreateText($"{name}_Label", button.transform as RectTransform, font, label, 30, FontStyles.Bold, TextAlignmentOptions.Bottom, Color.white);
        text.rectTransform.anchorMin = new Vector2(0f, 0f);
        text.rectTransform.anchorMax = new Vector2(1f, 1f);
        text.rectTransform.offsetMin = new Vector2(12f, 16f);
        text.rectTransform.offsetMax = new Vector2(-12f, -16f);
        return button;
    }

    private static TMP_Text CreateText(string name, RectTransform parent, TMP_FontAsset font, string value, float fontSize, FontStyles style, TextAlignmentOptions alignment, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = color;
        return text;
    }

    private static RectTransform CreatePanel(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        go.GetComponent<Image>().color = color;
        return rect;
    }

    private static Button CreateButton(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, anchoredPosition, sizeDelta);
        go.GetComponent<Image>().color = color;
        return go.GetComponent<Button>();
    }

    private static Image CreateImage(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta, Color color, Sprite sprite)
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

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
    }

    private static void FillRect(RectTransform rect, float horizontalPadding, float verticalPadding)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(horizontalPadding, verticalPadding);
        rect.offsetMax = new Vector2(-horizontalPadding, -verticalPadding);
    }

    private static void StretchText(RectTransform rect, Vector2 leftOffset, Vector2 rightOffset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(leftOffset.x, 0f);
        rect.offsetMax = new Vector2(rightOffset.x, 0f);
    }

    private static void CreatePlatform(Transform parent, Vector3 localPosition, Vector3 scale, float angle, Color color)
    {
        var platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        platform.transform.SetParent(parent, false);
        platform.transform.localPosition = localPosition;
        platform.transform.localRotation = Quaternion.Euler(0f, angle, 90f);
        platform.transform.localScale = scale;
        platform.GetComponent<Renderer>().sharedMaterial.color = color;
    }
}
