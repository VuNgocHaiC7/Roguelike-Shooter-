using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Actor))]
public class ActorVisual : MonoBehaviour
{
    private FlashVfx _flashVfx;

    protected Actor _actor;

    protected virtual void Awake()
    {
        _flashVfx = GetComponentInChildren<FlashVfx>();
        _actor = GetComponentInChildren<Actor>();
    }

    public virtual void OnTakeDamage()
    {
        if(_flashVfx == null || _actor == null || _actor.IsDead)
            return;

        _flashVfx.Flash(_actor.statsData.knockbackTime);

    }
}
