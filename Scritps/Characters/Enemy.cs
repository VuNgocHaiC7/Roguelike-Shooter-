using UnityEngine;

public class Enemy : Actor
{
    private Player _player;
    private EnemyStats _enemyStats;

    private float _xpBonus;
    private float _curDamage;

    private float _baseHp; // lưu máu gốc để reset lại
    private float _baseDamage;

    public float CurDamage { get => _curDamage; private set => _curDamage = value; }

    public override void Init()
    {
        _player = GameManager.Ins.Player;

        if (statsData == null || _player == null)
            return;

        _enemyStats = (EnemyStats)statsData;
        _enemyStats.Load();

        StatsCaculate();

        OnDead.AddListener(OnSpawnCollectable);
        OnDead.AddListener(OnAddXpToPlayer);
    }

    private void StatsCaculate()
    {
        var playerStats = _player.PlayerStats;
        if (playerStats == null) return;

        float hpUpgrade = _enemyStats.hpUp * Helper.GetUpgradeFormula(playerStats.level + 1);
        float damageUpgrade = _enemyStats.damageUp * Helper.GetUpgradeFormula(playerStats.level + 1);
        float randomXpBonus = Random.Range(_enemyStats.minXpBonus, _enemyStats.maxXpBonus);

        // Lưu máu và damage gốc
        _baseHp = _enemyStats.hp + hpUpgrade;
        _baseDamage = _enemyStats.damage + damageUpgrade;

        // Set máu và damage hiện tại theo gốc
        CurHp = _baseHp;
        CurDamage = _baseDamage;
        _xpBonus = randomXpBonus * Helper.GetUpgradeFormula(playerStats.level + 1);
    }

    protected override void Die()
    {
        base.Die();

        _anim.SetTrigger(AnimConst.ENEMY_DEAD_PARAM);
    }
    private void OnSpawnCollectable()
    {
        CollectableManager.Ins.Spawn(transform.position);
    }

    private void OnAddXpToPlayer()
    {
        GameManager.Ins.Player.AddXp(_xpBonus);
    }

    private void FixedUpdate()
    {
        Move(); 
    }

    protected override void Move()
    {
        if(IsDead || _player == null) return;

        Vector2 playerDir = _player.transform.position - transform.position;
        playerDir.Normalize();

        if (!_isInvincible)
        {
            Flip(playerDir);
            _rb.velocity = playerDir * _enemyStats.moveSpeed * Time.deltaTime;
            return;
        }

        _rb.velocity = playerDir * -_enemyStats.knockbackForce * Time.deltaTime;
    }

    private void Flip(Vector2 playerDir)
    {
        if (playerDir.x > 0)
        {
            if (transform.localScale.x > 0)
                return;
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (playerDir.x < 0)
        {
            if (transform.localScale.x < 0)
                return;
            transform.localScale =  new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    private void OnDisable()
    {
        OnDead.RemoveListener(OnSpawnCollectable);
        OnDead.RemoveListener(OnAddXpToPlayer);
    }
    public void ResetHp()
    {
        CurHp = _baseHp;
    }
}
