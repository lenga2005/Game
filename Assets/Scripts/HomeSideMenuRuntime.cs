using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

[ExecuteAlways]
public class HomeSideMenuRuntime : MonoBehaviour
{
    private const string HomeSceneName = "Home";
    private const string SkinSceneName = "Skin";
    private const string VibrationPrefKey = "HomeSideMenu_VibrationEnabled";
    private const float ButtonSpacing = -80f;

    private RectTransform _settingsRect;
    private Transform _buttonsParent;
    private RectTransform _coinGroupRect;
    private Font _defaultFont;
    private TMP_Text _coinsText;

    private Sprite _buttonBackgroundSprite;
    private Sprite _dialogBackgroundSprite;
    private Sprite _headerBackgroundSprite;
    private Sprite _policySprite;
    private Sprite _skinSprite;
    private Sprite _soundOnSprite;
    private Sprite _soundOffSprite;
    private Sprite _vibrationSprite;
    private Sprite _promoSprite;

    private Button _settingsButton;
    private Button _policyButton;
    private Button _skinButton;
    private Button _soundButton;
    private Button _vibrationButton;
    private Image _groupBackground;
    private Image _groupBackgroundTop;
    private Image _groupBackgroundBody;
    private Image _groupBackgroundBottom;

    private Image _policyIcon;
    private Image _skinIcon;
    private Image _soundIcon;
    private Image _vibrationIcon;
    private Image _promoImage;

    private GameObject _overlay;
    private Text _popupTitle;
    private Text _popupBody;

    private void OnEnable()
    {
        EnsureMenu();
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying && NeedsEditorRefresh())
        {
            EnsureMenu();
        }
    }

    private void EnsureMenu()
    {
        if (SceneManager.GetActiveScene().name != HomeSceneName)
        {
            return;
        }

        if (!TryResolveSceneReferences())
        {
            return;
        }

        LoadResources();
        EnsureButtons();
        EnsurePopup();
        ApplySoundStateToScene();
        RefreshState();
    }

    private bool TryResolveSceneReferences()
    {
        _settingsButton = FindButton("Btn_Settings");
        if (_settingsButton == null)
        {
            return false;
        }

        _settingsRect = _settingsButton.transform as RectTransform;
        _buttonsParent = _settingsButton.transform.parent;
        _coinGroupRect = FindRect("CoinGroup");
        _defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (_defaultFont == null)
        {
            _defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        if (_coinGroupRect != null)
        {
            _coinsText = _coinGroupRect.GetComponentInChildren<TMP_Text>(true);
        }

        return _settingsRect != null && _buttonsParent != null && _defaultFont != null;
    }

    private void LoadResources()
    {
        var settingsImage = _settingsButton != null ? _settingsButton.GetComponent<Image>() : null;
        _buttonBackgroundSprite = settingsImage != null ? settingsImage.sprite : Resources.Load<Sprite>("HomeMenu/circle");
        _dialogBackgroundSprite = Resources.Load<Sprite>("HomeMenu/white_box");
        _headerBackgroundSprite = Resources.Load<Sprite>("sub_btn_bg");
        _policySprite = Resources.Load<Sprite>("HomeMenu/policy");
        _skinSprite = Resources.Load<Sprite>("HomeMenu/skins");
        _soundOnSprite = Resources.Load<Sprite>("HomeMenu/sound_on");
        _soundOffSprite = Resources.Load<Sprite>("HomeMenu/sound_off");
        _vibrationSprite = Resources.Load<Sprite>("HomeMenu/vibration");
        _promoSprite = Resources.Load<Sprite>("HomeMenu/left_promo");
        if (_promoSprite == null)
        {
            _promoSprite = Resources.Load<Sprite>("HomeMenu/1");
        }
    }

    private void EnsureButtons()
    {
        EnsureGroupBackground();
        NormalizeSettingsButton();
        EnsurePromoImage();

        _settingsButton.onClick.RemoveAllListeners();
        _settingsButton.onClick.AddListener(ShowSettingsPopup);

        _policyButton = CreateOrReuseSideButton("Btn_Policy", 1f, _policySprite, ShowPolicyPopup, out _policyIcon);
        _skinButton = CreateOrReuseSideButton("Btn_SkinQuick", 2f, _skinSprite, HandleSkinClick, out _skinIcon);
        _soundButton = CreateOrReuseSideButton("Btn_SoundQuick", 3f, _soundOnSprite, ToggleSound, out _soundIcon);
        _vibrationButton = CreateOrReuseSideButton("Btn_VibrationQuick", 4f, _vibrationSprite, ToggleVibration, out _vibrationIcon);
    }

    private void NormalizeSettingsButton()
    {
        _settingsRect.sizeDelta = new Vector2(182f, 182f);

        var settingsIcon = _settingsButton.transform.Find("Text (TMP)") as RectTransform;
        if (settingsIcon != null)
        {
            settingsIcon.sizeDelta = new Vector2(74f, 74f);
            settingsIcon.anchoredPosition = Vector2.zero;
        }
    }

    private void EnsureGroupBackground()
    {
        var existing = _buttonsParent.Find("SideMenuGroupBg");
        GameObject backgroundObject;
        if (existing != null)
        {
            backgroundObject = existing.gameObject;
            if (backgroundObject.GetComponent<RectTransform>() == null)
            {
                backgroundObject.AddComponent<RectTransform>();
            }
            if (backgroundObject.GetComponent<Image>() == null)
            {
                backgroundObject.AddComponent<Image>();
            }
        }
        else
        {
            backgroundObject = new GameObject("SideMenuGroupBg", typeof(RectTransform));
            backgroundObject.transform.SetParent(_buttonsParent, false);
        }

        var rect = backgroundObject.GetComponent<RectTransform>();
        rect.anchorMin = _settingsRect.anchorMin;
        rect.anchorMax = _settingsRect.anchorMax;
        rect.pivot = _settingsRect.pivot;
        rect.localRotation = Quaternion.identity;
        rect.sizeDelta = new Vector2(88f, 510f);
        rect.anchoredPosition = _settingsRect.anchoredPosition + new Vector2(0f, -176f);

        _groupBackgroundTop = EnsureGroupBackgroundPart(backgroundObject.transform, "TopCap");
        _groupBackgroundBody = EnsureGroupBackgroundPart(backgroundObject.transform, "Body");
        _groupBackgroundBottom = EnsureGroupBackgroundPart(backgroundObject.transform, "BottomCap");
        _groupBackground = _groupBackgroundBody;

        ConfigureGroupBackgroundPart(_groupBackgroundTop, _buttonBackgroundSprite, new Vector2(88f, 88f), new Vector2(0f, 211f));
        ConfigureGroupBackgroundPart(_groupBackgroundBody, _dialogBackgroundSprite, new Vector2(72f, 360f), Vector2.zero);
        ConfigureGroupBackgroundPart(_groupBackgroundBottom, _buttonBackgroundSprite, new Vector2(88f, 88f), new Vector2(0f, -211f));

        var backgroundIndex = Mathf.Max(0, _settingsButton.transform.GetSiblingIndex() - 1);
        backgroundObject.transform.SetSiblingIndex(backgroundIndex);
    }

    private void EnsurePromoImage()
    {
        var existing = _buttonsParent.Find("LeftPromoImage");
        GameObject promoObject;
        if (existing != null)
        {
            promoObject = existing.gameObject;
            if (promoObject.GetComponent<RectTransform>() == null)
            {
                promoObject.AddComponent<RectTransform>();
            }
            if (promoObject.GetComponent<Image>() == null)
            {
                promoObject.AddComponent<Image>();
            }
        }
        else
        {
            promoObject = new GameObject("LeftPromoImage", typeof(RectTransform), typeof(Image));
            promoObject.transform.SetParent(_buttonsParent, false);
        }

        _promoImage = promoObject.GetComponent<Image>();
        _promoImage.sprite = _promoSprite;
        _promoImage.preserveAspect = true;
        _promoImage.raycastTarget = false;
        _promoImage.color = _promoSprite != null ? Color.white : new Color(1f, 1f, 1f, 0f);

        var rect = promoObject.GetComponent<RectTransform>();
        rect.anchorMin = _settingsRect.anchorMin;
        rect.anchorMax = _settingsRect.anchorMax;
        rect.pivot = _settingsRect.pivot;
        rect.sizeDelta = new Vector2(170f, 170f);
        rect.anchoredPosition = _settingsRect.anchoredPosition + new Vector2(0f, -5f * (_settingsRect.sizeDelta.y + ButtonSpacing) - 130f);
    }

    private void EnsurePopup()
    {
        if (_overlay != null)
        {
            return;
        }

        var canvas = _settingsButton.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return;
        }

        _overlay = new GameObject("HomeSideMenuPopup", typeof(RectTransform), typeof(Image), typeof(Button));
        _overlay.transform.SetParent(canvas.transform, false);

        var overlayRect = _overlay.GetComponent<RectTransform>();
        StretchToParent(overlayRect);
        var overlayImage = _overlay.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.58f);
        var overlayButton = _overlay.GetComponent<Button>();
        overlayButton.onClick.AddListener(HidePopup);

        var dialog = new GameObject("Dialog", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Button));
        dialog.transform.SetParent(_overlay.transform, false);
        var dialogRect = dialog.GetComponent<RectTransform>();
        dialogRect.anchorMin = new Vector2(0.5f, 0.5f);
        dialogRect.anchorMax = new Vector2(0.5f, 0.5f);
        dialogRect.pivot = new Vector2(0.5f, 0.5f);
        dialogRect.sizeDelta = new Vector2(520f, 280f);
        dialogRect.anchoredPosition = new Vector2(0f, 20f);
        var dialogImage = dialog.GetComponent<Image>();
        dialogImage.sprite = _dialogBackgroundSprite;
        dialogImage.type = Image.Type.Sliced;
        dialogImage.color = new Color32(255, 255, 255, 252);
        var dialogOutline = dialog.GetComponent<Outline>();
        dialogOutline.effectColor = new Color32(24, 36, 58, 60);
        dialogOutline.effectDistance = new Vector2(6f, -6f);
        dialog.GetComponent<Button>().transition = Selectable.Transition.None;

        var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
        header.transform.SetParent(dialog.transform, false);
        var headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 92f);
        headerRect.anchoredPosition = Vector2.zero;
        var headerImage = header.GetComponent<Image>();
        headerImage.sprite = _headerBackgroundSprite;
        headerImage.type = Image.Type.Sliced;
        headerImage.color = new Color32(255, 154, 22, 255);

        _popupTitle = CreateText("Title", dialogRect, 32, FontStyle.Bold, TextAnchor.MiddleLeft);
        var titleRect = _popupTitle.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.offsetMin = new Vector2(34f, -82f);
        titleRect.offsetMax = new Vector2(-110f, 0f);
        _popupTitle.color = Color.white;

        _popupBody = CreateText("Body", dialogRect, 24, FontStyle.Normal, TextAnchor.UpperLeft);
        var bodyRect = _popupBody.rectTransform;
        bodyRect.anchorMin = new Vector2(0f, 0f);
        bodyRect.anchorMax = new Vector2(1f, 1f);
        bodyRect.offsetMin = new Vector2(32f, 26f);
        bodyRect.offsetMax = new Vector2(-32f, -100f);
        _popupBody.horizontalOverflow = HorizontalWrapMode.Wrap;
        _popupBody.verticalOverflow = VerticalWrapMode.Overflow;
        _popupBody.lineSpacing = 1.15f;
        _popupBody.color = new Color32(48, 58, 74, 255);

        var closeButton = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
        closeButton.transform.SetParent(dialog.transform, false);
        var closeRect = closeButton.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(1f, 1f);
        closeRect.anchorMax = new Vector2(1f, 1f);
        closeRect.pivot = new Vector2(1f, 1f);
        closeRect.sizeDelta = new Vector2(54f, 54f);
        closeRect.anchoredPosition = new Vector2(-18f, -18f);
        var closeImage = closeButton.GetComponent<Image>();
        closeImage.sprite = _buttonBackgroundSprite;
        closeImage.color = Color.white;
        closeButton.GetComponent<Button>().onClick.AddListener(HidePopup);

        var closeText = CreateText("CloseLabel", closeRect, 22, FontStyle.Bold, TextAnchor.MiddleCenter);
        StretchToParent(closeText.rectTransform);
        closeText.text = "X";
        closeText.color = new Color32(82, 89, 102, 255);

        _overlay.SetActive(false);
    }

    private Button CreateOrReuseSideButton(string objectName, float orderIndex, Sprite iconSprite, UnityAction onClick, out Image iconImage)
    {
        var existing = _buttonsParent.Find(objectName);
        GameObject buttonObject;
        if (existing != null)
        {
            buttonObject = existing.gameObject;
            if (buttonObject.GetComponent<RectTransform>() == null)
            {
                buttonObject.AddComponent<RectTransform>();
            }
            if (buttonObject.GetComponent<Image>() == null)
            {
                buttonObject.AddComponent<Image>();
            }
            if (buttonObject.GetComponent<Button>() == null)
            {
                buttonObject.AddComponent<Button>();
            }
        }
        else
        {
            buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(_buttonsParent, false);
        }

        var rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = _settingsRect.anchorMin;
        rect.anchorMax = _settingsRect.anchorMax;
        rect.pivot = _settingsRect.pivot;
        rect.sizeDelta = _settingsRect.sizeDelta;
        rect.anchoredPosition = _settingsRect.anchoredPosition + new Vector2(0f, -orderIndex * (_settingsRect.sizeDelta.y + ButtonSpacing));

        var image = buttonObject.GetComponent<Image>();
        image.sprite = _buttonBackgroundSprite;
        image.color = Color.white;
        image.type = Image.Type.Simple;

        var shadow = buttonObject.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = buttonObject.AddComponent<Shadow>();
        }
        shadow.effectColor = new Color32(38, 50, 71, 55);
        shadow.effectDistance = new Vector2(3f, -3f);
        shadow.useGraphicAlpha = true;

        var button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);

        var existingIcon = buttonObject.transform.Find("Icon");
        GameObject iconObject;
        if (existingIcon != null)
        {
            iconObject = existingIcon.gameObject;
            if (iconObject.GetComponent<RectTransform>() == null)
            {
                iconObject.AddComponent<RectTransform>();
            }
            if (iconObject.GetComponent<Image>() == null)
            {
                iconObject.AddComponent<Image>();
            }
        }
        else
        {
            iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconObject.transform.SetParent(buttonObject.transform, false);
        }

        iconImage = iconObject.GetComponent<Image>();
        iconImage.sprite = iconSprite;
        iconImage.color = new Color32(61, 67, 79, 255);
        iconImage.preserveAspect = true;

        var iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(74f, 74f);
        iconRect.anchoredPosition = Vector2.zero;
        return button;
    }

    private void ToggleSound()
    {
        AudioManager.IsSoundEnable = !AudioManager.IsSoundEnable;
        ApplySoundStateToScene();
        RefreshState();
        RefreshCoins();
        ShowPopup("Am thanh", AudioManager.IsSoundEnable ? "Da bat am thanh." : "Da tat am thanh.");
    }

    private void ToggleVibration()
    {
        PrefManager.SetBool(VibrationPrefKey, !IsVibrationEnabled());
        RefreshState();
        ShowPopup("Rung", IsVibrationEnabled() ? "Da bat rung." : "Da tat rung.");
    }

    private void HandleSkinClick()
    {
        if (SceneCanBeLoaded(SkinSceneName))
        {
            SceneManager.LoadScene(SkinSceneName);
            return;
        }

        ShowPopup("Skin", "Scene Skin hien chua co trong project hoac chua duoc them vao Build Settings.");
    }

    private void ShowSettingsPopup()
    {
        var soundState = AudioManager.IsSoundEnable ? "Bat" : "Tat";
        var vibrationState = IsVibrationEnabled() ? "Bat" : "Tat";
        var skinState = SceneCanBeLoaded(SkinSceneName) ? "San sang mo scene Skin." : "Scene Skin chua co san.";

        ShowPopup("Cai dat", "Am thanh: " + soundState + "\nRung: " + vibrationState + "\nSkin: " + skinState);
    }

    private void ShowPolicyPopup()
    {
        ShowPopup("Chinh sach", "We care about privacy and data security. We keep this app free by showing ads.\n\nCan we continue use your data to tailor ads for you?");
    }

    private void ShowPopup(string title, string body)
    {
        if (_overlay == null)
        {
            return;
        }

        _popupTitle.text = title;
        _popupBody.text = body;
        _overlay.SetActive(true);
    }

    private void HidePopup()
    {
        if (_overlay != null)
        {
            _overlay.SetActive(false);
        }
    }

    private void RefreshState()
    {
        if (_soundIcon != null)
        {
            _soundIcon.sprite = AudioManager.IsSoundEnable ? _soundOnSprite : _soundOffSprite;
            _soundIcon.color = AudioManager.IsSoundEnable ? new Color32(61, 67, 79, 255) : new Color32(175, 74, 74, 255);
        }

        if (_soundButton != null)
        {
            _soundButton.GetComponent<Image>().color = AudioManager.IsSoundEnable ? Color.white : new Color32(245, 232, 232, 255);
        }

        if (_vibrationIcon != null)
        {
            _vibrationIcon.color = IsVibrationEnabled() ? new Color32(61, 67, 79, 255) : new Color32(175, 74, 74, 255);
        }

        if (_vibrationButton != null)
        {
            _vibrationButton.GetComponent<Image>().color = IsVibrationEnabled() ? Color.white : new Color32(245, 232, 232, 255);
        }

        if (_policyIcon != null)
        {
            _policyIcon.color = new Color32(61, 67, 79, 255);
        }

        if (_skinIcon != null)
        {
            _skinIcon.color = Color.white;
        }
    }

    private void RefreshCoins()
    {
        if (_coinsText == null)
        {
            return;
        }

        _coinsText.text = ResourceManager.Coins.ToString();
        _coinsText.fontSize = 72f;
        _coinsText.color = Color.white;

        if (_coinGroupRect != null)
        {
            var coinBg = _coinGroupRect.GetComponent<Image>();
            if (coinBg != null)
            {
                coinBg.color = new Color32(39, 53, 73, 188);
            }
        }
    }

    private void ApplySoundStateToScene()
    {
        var soundEnabled = AudioManager.IsSoundEnable;
        AudioListener.volume = soundEnabled ? 1f : 0f;

        foreach (var audioSource in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            audioSource.mute = !soundEnabled;
        }

        foreach (var videoPlayer in FindObjectsByType<VideoPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var trackCount = videoPlayer.controlledAudioTrackCount;
            for (ushort i = 0; i < trackCount; i++)
            {
                videoPlayer.SetDirectAudioMute(i, !soundEnabled);
            }
        }
    }

    private bool SceneCanBeLoaded(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            return true;
        }

        var sceneCount = SceneManager.sceneCountInBuildSettings;
        for (var i = 0; i < sceneCount; i++)
        {
            var path = SceneUtility.GetScenePathByBuildIndex(i);
            if (path.EndsWith("/" + sceneName + ".unity"))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsVibrationEnabled()
    {
        return PrefManager.GetBool(VibrationPrefKey, true);
    }

    private static Button FindButton(string name)
    {
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (button.name == name)
            {
                return button;
            }
        }

        return null;
    }

    private static RectTransform FindRect(string name)
    {
        foreach (var rect in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (rect.name == name)
            {
                return rect;
            }
        }

        return null;
    }

    private Text CreateText(string objectName, RectTransform parent, int fontSize, FontStyle fontStyle, TextAnchor anchor)
    {
        var textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        var text = textObject.GetComponent<Text>();
        text.font = _defaultFont;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.alignment = anchor;
        text.color = new Color32(45, 52, 64, 255);
        return text;
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;
    }

    private Image EnsureGroupBackgroundPart(Transform parent, string objectName)
    {
        var existing = parent.Find(objectName);
        GameObject childObject;
        if (existing != null)
        {
            childObject = existing.gameObject;
            if (childObject.GetComponent<RectTransform>() == null)
            {
                childObject.AddComponent<RectTransform>();
            }
            if (childObject.GetComponent<Image>() == null)
            {
                childObject.AddComponent<Image>();
            }
        }
        else
        {
            childObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            childObject.transform.SetParent(parent, false);
        }

        var image = childObject.GetComponent<Image>();
        image.color = new Color32(255, 255, 255, 228);
        image.raycastTarget = false;
        return image;
    }

    private void ConfigureGroupBackgroundPart(Image image, Sprite sprite, Vector2 size, Vector2 anchoredPosition)
    {
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        var rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
    }


    private bool NeedsEditorRefresh()
    {
        if (_settingsButton == null || _groupBackground == null)
        {
            return true;
        }

        return _buttonsParent == null
            || _buttonsParent.Find("Btn_Policy") == null
            || _buttonsParent.Find("Btn_SkinQuick") == null
            || _buttonsParent.Find("Btn_SoundQuick") == null
            || _buttonsParent.Find("Btn_VibrationQuick") == null;
    }
}
