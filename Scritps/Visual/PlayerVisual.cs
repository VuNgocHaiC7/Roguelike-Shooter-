using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : ActorVisual
{
    [SerializeField] private GameObject _deathVfxPrefab;
    private Player _player;
    private PlayerStats _playerStats;

    private void Start()
    {
        _player = (Player)_actor;
        _playerStats = _player.PlayerStats;
    }

    public override void OnTakeDamage()
    {
        base.OnTakeDamage();

        GUIManager.Ins.UpdateHpInfo(_actor.CurHp, _actor.statsData.hp);
    }

    public void OnLostLife()
    {
        if (_player == null || _playerStats == null)
            return;

        AudioController.Ins.PlaySound(AudioController.Ins.lostLife);

        GUIManager.Ins.UpdateLifeInfo(GameManager.Ins.CurLife);

        GUIManager.Ins.UpdateHpInfo(_player.CurHp, _playerStats.hp);
    }

    public void OnDead()
    {
        if (_deathVfxPrefab)
        {
            Instantiate(_deathVfxPrefab, transform.position, Quaternion.identity);
        }

        AudioController.Ins.PlaySound(AudioController.Ins.playerDeath);

        GUIManager.Ins.ShowGameoverDialog();
    }

    public void OnAddXp()
    {
        if(_playerStats == null)
            return;

        GUIManager.Ins.UpdateLevelInfo(_playerStats.level, _playerStats.xp, _playerStats.levelUpXpRequired);
    }

    public void OnLevelUp()
    {
        AudioController.Ins.PlaySound(AudioController.Ins.levelUp);
    }
}
