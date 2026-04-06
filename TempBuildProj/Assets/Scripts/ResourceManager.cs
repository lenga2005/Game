using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResourceManager : Singleton<ResourceManager>
{
    public static event Action<PlayerSkin> PlayerSkinSelectionChanged;

    public const string SKIN_LOCK_PREFIX = "skin_locked";
    public const string SKIN_UNLOCK_PREFIX = "skin_unlocked";
    private const string COINS_KEY = "Coins";
    private const string SELECTED_SKIN_KEY = "SelectedSkin";

    [SerializeField] private PlayerSkins _playerSkins;

    public static PlayerSkins PlayerSkins => Instance._playerSkins != null
        ? Instance._playerSkins
        : Resources.Load<PlayerSkins>(nameof(PlayerSkins));

    // Ads luôn tắt (không có quảng cáo trong bài tập)
    public static bool EnableAds => false;
    public static bool AbleToRestore => false;

    public static GameSettings GameSettings => Resources.Load<GameSettings>(nameof(GameSettings));

    public static int Coins
    {
        get => PrefManager.GetInt(COINS_KEY, 100);
        set => PrefManager.SetInt(COINS_KEY, Mathf.Max(0, value));
    }

    public static PlayerSkin GetSkinById(string id) => PlayerSkins.FirstOrDefault(skin => skin.id == id);

    public static void SetSelectedSkin(string id)
    {
        PrefManager.SetString(SELECTED_SKIN_KEY, id);
        PlayerSkinSelectionChanged?.Invoke(GetSkinById(id));
    }

    public static string GetSelectedSkin()
    {
        return PrefManager.GetString(SELECTED_SKIN_KEY, PlayerSkins.FirstOrDefault().id);
    }

    public static bool IsSkinLocked(string skinId)
    {
        var skin = GetSkinById(skinId);
        if (string.IsNullOrEmpty(skin.id))
        {
            return true;
        }

        if (!skin.preLocked)
        {
            return false;
        }

        if (PrefManager.GetBool($"{SKIN_UNLOCK_PREFIX}_{skinId}"))
        {
            return false;
        }

        return skin.lockDetails.minLevel > GameManager.CurrentLevel;
    }

    public static void UnlockSkin(string skinId)
    {
        if (string.IsNullOrEmpty(skinId))
        {
            return;
        }

        PrefManager.SetBool($"{SKIN_UNLOCK_PREFIX}_{skinId}", true);
    }

    public static bool TrySpendCoins(int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (Coins < amount)
        {
            return false;
        }

        Coins -= amount;
        return true;
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Coins += amount;
    }
}
