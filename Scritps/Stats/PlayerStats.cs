using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Stats", menuName = "GameResource/TDS/Create Player Stats")]
public class PlayerStats : ActorStats
{
    [Header("Level Up Base")]
    public int level;
    public int maxLevel;
    public float xp;
    public float levelUpXpRequired;

    [Header("Level Up: ")]
    public float levelUpXpRequiredUp;
    public float hpUp;

    public override bool IsMaxLevel()
    {
        return level >= maxLevel;
    }

    public override void Load() // nạp dữ liệu từ Pref
    {
        if (!string.IsNullOrEmpty(Pref.playerData))
        {
            JsonUtility.FromJsonOverwrite(Pref.playerData, this); // chuyển đổi dữ liệu từ JSON sang đối tượng này
        }
    }

    public override void Save()
    {
        Pref.playerData = JsonUtility.ToJson(this); // chuyển đổi đối tượng này sang JSON và lưu vào Pref
    }

    public override void Upgrade(Action OnSccess = null, Action OnFailed = null)
    {
        while (xp >= levelUpXpRequired && !IsMaxLevel())
        {
            level++;
            xp -= levelUpXpRequired;

            hp += hpUp * Helper.GetUpgradeFormula(level); // tăng HP theo công thức
            levelUpXpRequired += levelUpXpRequiredUp * Helper.GetUpgradeFormula(level); // tăng XP yêu cầu cho cấp độ tiếp theo

            Save(); // lưu lại dữ liệu sau khi nâng cấp

            OnSccess?.Invoke();
        }

        if (xp < levelUpXpRequired || IsMaxLevel())
        {
            OnFailed?.Invoke();
        }
    }
}
