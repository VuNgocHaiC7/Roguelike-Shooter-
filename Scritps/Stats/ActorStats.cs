using System;
using UnityEngine;

public class ActorStats : Stats
{
    [Header("Base Stats:")]
    public float hp;
    public float damage;
    public float moveSpeed;
    public float knockbackForce; // Lực đẩy lùi
    public float knockbackTime; // Thời gian đẩy lùi
    public float invincibleTime; // Thời gian bất tử sau khi bị đánh

    public override bool IsMaxLevel()
    {
        return false;
    }

    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }

    public override void Upgrade(Action OnSccess = null, Action OnFailed = null)
    {
        
    }
}
