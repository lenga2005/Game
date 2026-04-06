using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SkinSceneController : MonoBehaviour
{
    private const int UnlockPrice = 100;
    private const int RewardAmount = 500;

    [Serializable]
    public class CategoryButtonBinding
    {
        public SkinCategory category;
        public Button button;
        public Image background;
        public TMP_Text label;
    }

    public Transform previewAnchor;
    public Transform previewSpinRoot;
    public RectTransform gridContent;
    public SkinTileUI skinTilePrefab;
    public TMP_Text coinsText;
    public TMP_Text titleText;
    public TMP_Text statusText;
    public TMP_Text actionText;
    public Button actionButton;
    public Button rewardButton;
    public List<CategoryButtonBinding> categoryButtons = new List<CategoryButtonBinding>();

    private readonly List<SkinTileUI> _tiles = new List<SkinTileUI>();
    private readonly Dictionary<SkinTileUI, SkinCategory> _categories = new Dictionary<SkinTileUI, SkinCategory>();

    private MeshRenderer _previewInstance;
    private SkinTileUI _selectedTile;
    private SkinCategory _currentCategory;

    private void Awake()
    {
        BuildGrid();
        var equippedSkinId = ResourceManager.GetSelectedSkin();
        var initialTile = _tiles.FirstOrDefault(tile => tile.MViewModel.Skin.id == equippedSkinId) ?? _tiles.FirstOrDefault();
        _currentCategory = initialTile != null ? _categories[initialTile] : SkinCategory.Basic;
        SetCategory(_currentCategory);
        SetSelectedTile(initialTile, false);
    }

    private void Update()
    {
        if (previewSpinRoot != null)
        {
            previewSpinRoot.Rotate(Vector3.up, 18f * Time.deltaTime, Space.World);
        }
    }

    public void OnClickBack()
    {
        SceneManager.LoadScene("Home");
    }

    public void OnClickMap()
    {
        SceneManager.LoadScene("Home");
    }

    public void OnClickLeague()
    {
        SceneManager.LoadScene("League");
    }

    public void OnClickReward()
    {
        ResourceManager.AddCoins(RewardAmount);
        RefreshTiles();
        UpdateCoins();
        UpdateSelectionState();
    }

    public void OnClickAction()
    {
        if (_selectedTile == null)
        {
            return;
        }

        var skin = _selectedTile.MViewModel.Skin;
        if (ResourceManager.IsSkinLocked(skin.id))
        {
            if (!ResourceManager.TrySpendCoins(UnlockPrice))
            {
                statusText.text = "Not enough coins.";
                return;
            }

            ResourceManager.UnlockSkin(skin.id);
        }

        ResourceManager.SetSelectedSkin(skin.id);
        RefreshTiles();
        UpdateCoins();
        UpdateSelectionState();
    }

    public void SetCategory(string categoryName)
    {
        if (!Enum.TryParse(categoryName, true, out SkinCategory parsed))
        {
            parsed = SkinCategory.Basic;
        }

        SetCategory(parsed);
    }

    private void BuildGrid()
    {
        var skins = ResourceManager.PlayerSkins.ToList();
        for (var i = 0; i < skins.Count; i++)
        {
            var tile = Instantiate(skinTilePrefab, gridContent);
            tile.MViewModel = new SkinTileUI.ViewModel
            {
                Skin = skins[i],
                Locked = ResourceManager.IsSkinLocked(skins[i].id)
            };
            tile.Clicked += HandleTileClicked;
            _tiles.Add(tile);
            _categories[tile] = GetCategoryForIndex(i, skins.Count);
        }
    }

    private void HandleTileClicked(SkinTileUI tile)
    {
        SetSelectedTile(tile, !tile.MViewModel.Locked);
    }

    private void SetSelectedTile(SkinTileUI tile, bool equipIfUnlocked)
    {
        if (tile == null)
        {
            return;
        }

        _selectedTile = tile;
        if (equipIfUnlocked && !tile.MViewModel.Locked)
        {
            ResourceManager.SetSelectedSkin(tile.MViewModel.Skin.id);
        }

        UpdateSelectionState();
        RebuildPreview(tile.MViewModel.Skin);
    }

    private void SetCategory(SkinCategory category)
    {
        _currentCategory = category;

        foreach (var tile in _tiles)
        {
            tile.gameObject.SetActive(_categories[tile] == category);
        }

        foreach (var binding in categoryButtons)
        {
            var active = binding.category == category;
            if (binding.background != null)
            {
                binding.background.color = active
                    ? new Color32(239, 248, 255, 255)
                    : new Color32(68, 112, 176, 255);
            }

            if (binding.label != null)
            {
                binding.label.color = active
                    ? new Color32(66, 98, 156, 255)
                    : Color.white;
            }
        }

        if (_selectedTile == null || !_selectedTile.gameObject.activeSelf)
        {
            SetSelectedTile(_tiles.FirstOrDefault(tile => tile.gameObject.activeSelf), false);
        }
        else
        {
            UpdateSelectionState();
        }
    }

    private void RefreshTiles()
    {
        foreach (var tile in _tiles)
        {
            var viewModel = tile.MViewModel;
            viewModel.Locked = ResourceManager.IsSkinLocked(viewModel.Skin.id);
            tile.MViewModel = viewModel;
        }
    }

    private void UpdateSelectionState()
    {
        foreach (var tile in _tiles)
        {
            tile.Selected = tile == _selectedTile;
        }

        UpdateCoins();

        if (_selectedTile == null)
        {
            return;
        }

        var skin = _selectedTile.MViewModel.Skin;
        var isLocked = ResourceManager.IsSkinLocked(skin.id);
        var isEquipped = !isLocked && ResourceManager.GetSelectedSkin() == skin.id;

        if (titleText != null)
        {
            titleText.text = skin.id.ToUpperInvariant().Replace("_", " ");
        }

        if (statusText != null)
        {
            statusText.text = isLocked
                ? $"Unlocks at level {skin.lockDetails.minLevel} or buy now."
                : isEquipped
                    ? "Currently equipped."
                    : "Tap use skin to equip it.";
        }

        if (actionText != null)
        {
            actionText.text = isLocked ? $"UNLOCK SKIN {UnlockPrice}" : isEquipped ? "EQUIPPED" : "USE SKIN";
        }

        if (actionButton != null)
        {
            actionButton.interactable = !isEquipped && (!isLocked || ResourceManager.Coins >= UnlockPrice);
        }
    }

    private void UpdateCoins()
    {
        if (coinsText != null)
        {
            coinsText.text = ResourceManager.Coins.ToString();
        }
    }

    private void RebuildPreview(PlayerSkin skin)
    {
        if (previewAnchor == null)
        {
            return;
        }

        if (_previewInstance != null)
        {
            Destroy(_previewInstance.gameObject);
        }

        _previewInstance = Instantiate(skin.meshPrefab, previewAnchor);
        var previewTransform = _previewInstance.transform;
        previewTransform.localPosition = Vector3.zero;
        previewTransform.localRotation = Quaternion.identity;
        previewTransform.localScale = Vector3.one * 2.25f;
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
}

public enum SkinCategory
{
    Basic,
    Rare,
    Funky,
    Epic,
    Chest
}
