using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunUpgradeDialog : Dialog
{
    [SerializeField] private GunStatUI _bulletStatUI;
    [SerializeField] private GunStatUI _damgeStatUI;
    [SerializeField] private GunStatUI _firerateStatUI;
    [SerializeField] private GunStatUI _reloadStatUI;
    [SerializeField] private Text _upgradeBtnText;

    private Weapon _weapon;
    private WeaponStats _weaponStats;

    public override void Show(bool isShow)
    {
        base.Show(isShow);

        Time.timeScale = 0f;

        _weapon = GameManager.Ins.Player.weapon;
        _weaponStats = _weapon.statsData;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_weapon == null || _weaponStats == null)
            return;

        if (tittleText)
            tittleText.text = $"LEVEL {_weaponStats.level.ToString("00")}";

        if (_upgradeBtnText)
        {
            _upgradeBtnText.text = $"UP [${_weaponStats.upgradePrice.ToString("00")}]";
        }

        if (_bulletStatUI)
        {
            _bulletStatUI.UpdateStat("Bullets :", _weaponStats.bullets.ToString("n0"),
                $"( +{_weaponStats.BulletsUpInfo.ToString("n0")})");
        }

        if (_damgeStatUI)
        {
            _damgeStatUI.UpdateStat("Damge :", _weaponStats.damage.ToString("F2"),
                $"( +{_weaponStats.DamgeUpInfo.ToString("F3")})");
        }

        if (_firerateStatUI)
        {
            _firerateStatUI.UpdateStat("Firerate :", _weaponStats.firerate.ToString("F2"),
                $"( +{_weaponStats.FirerateUpInfo.ToString("F3")})");
        }

        if (_reloadStatUI)
        {
            _reloadStatUI.UpdateStat("Reload :", _weaponStats.reloadTime.ToString("F2"),
                $"( +{_weaponStats.ReloadTimeUpInfo.ToString("F3")})");
        }
    }

    public void UpgradeGun()
    {
        if (_weaponStats == null)
            return;

        _weaponStats.Upgrade(OnUpgradeSuccess, OnUpgradeFail);
    }

    private void OnUpgradeSuccess()
    {
        UpdateUI();

        GUIManager.Ins.UpdateCoinsCounting(Pref.coins);

        AudioController.Ins.PlaySound(AudioController.Ins.upgradeSuccess);
    }

    private void OnUpgradeFail()
    {
        Debug.Log("Upgade Fail");
    }

    public override void Close()
    {
        base.Close();
        Time.timeScale = 1f;
    }
}
