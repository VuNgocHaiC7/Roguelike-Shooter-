using UnityEngine;

public class HealCollectable : Collectable
{
    public override void Trigger()
    {
        if (_player == null)
            return;

        _player.CurHp += _bounus;
        _player.CurHp = Mathf.Clamp(_player.CurHp, 0, _player.PlayerStats.hp);
        GUIManager.Ins.UpdateHpInfo(_player.CurHp, _player.PlayerStats.hp);

        AudioController.Ins.PlaySound(AudioController.Ins.healthPickup);
    }
}
