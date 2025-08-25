using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon Stats", menuName = "GameResource/TDS/Create Weapon Stats")]
public class WeaponStats : Stats
{
    [Header("Base Stats:")]
    public int bullets;
    public float firerate;
    public float reloadTime;
    public float damage;

    [Header("Upgrade:")]
    public int level;
    public int maxLevel;
    public int bulletsUp;
    public float firerateUp;
    public float reloadTimeUp;
    public float damageUp;
    public int upgradePrice;
    public int upgradePriceUp;

    [Header("Limit:")]
    public float minFirerate = 0.1f;
    public float minReloadTime = 0.01f;

    public int BulletsUpInfo
    {
        get => bulletsUp * (level + 1);
    }

    public float FirerateUpInfo
    {
        get => firerateUp * Helper.GetUpgradeFormula(level + 1);
    }

    public float ReloadTimeUpInfo
    {
        get => reloadTimeUp * Helper.GetUpgradeFormula(level + 1);
    }

    public float DamgeUpInfo
    {
        get => damageUp * Helper.GetUpgradeFormula(level + 1);
    }

    public override bool IsMaxLevel()
    {
        return level >= maxLevel;
    }

    public override void Load() // nạp dữ liệu từ Pref
    {
        if (!string.IsNullOrEmpty(Pref.playerWeaponData))
        {
            JsonUtility.FromJsonOverwrite(Pref.playerWeaponData, this); // chuyển đổi dữ liệu từ JSON sang đối tượng này
        }
    }

    public override void Save()
    {
        Pref.playerWeaponData = JsonUtility.ToJson(this); // chuyển đổi đối tượng này sang JSON và lưu vào Pref
    }

    public override void Upgrade(Action OnSccess = null, Action OnFailed = null)
    {
        if (Pref.IsEnoughCoins(upgradePrice) && !IsMaxLevel())
        {
            Pref.coins -= upgradePrice; // trừ tiền khi nâng cấp
            level++;
            bullets += bulletsUp * level;
            firerate -= firerateUp * Helper.GetUpgradeFormula(level);
            firerate = Math.Clamp(firerate, minFirerate, firerate);

            reloadTime -= reloadTimeUp * Helper.GetUpgradeFormula(level);
            reloadTime = Math.Clamp(reloadTime, minReloadTime, reloadTime);

            damage += damageUp * Helper.GetUpgradeFormula(level);
            upgradePrice += upgradePriceUp * level;

            Save();
            OnSccess?.Invoke();

            return;
        }

        OnFailed?.Invoke();
    }
}
