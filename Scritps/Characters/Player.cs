using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Player : Actor
{
    [Header("Player Setting:")]
    [SerializeField] private float _accelerationSpeed;
    [SerializeField] private float _maxMousePosDistance;
    [SerializeField] private Vector2 _velocityLimit;

    [SerializeField] private float _enemyDectionRadius;
    [SerializeField] private LayerMask _enemyDetectionLayer;

    private float _curSpeed;
    private Actor _enemyTargeted;
    private Vector2 _enemyTargetedDir;
    private PlayerStats _playerStats;

    [Header("Player Events:")]
    public UnityEvent OnAddXp;
    public UnityEvent OnLevelUp;
    public UnityEvent OnLostLife;

    public PlayerStats PlayerStats { get => _playerStats; private set => _playerStats = value; }

    public override void Init()
    {
        LoadStats();
    }

    private void LoadStats()
    {
        if (statsData == null)
            return;

        _playerStats = (PlayerStats)statsData;
        _playerStats.Load();
        CurHp = _playerStats.hp;
    }

    private void Update()
    {
        Move();
    }

    private void FixedUpdate()
    {
        DectectEnemy();
    }

    private void DectectEnemy()
    {
        var enemyFindeds = Physics2D.OverlapCircleAll(transform.position, _enemyDectionRadius, _enemyDetectionLayer);

        var finalEnemy = FindNearesEnemy(enemyFindeds);

        if (finalEnemy == null)
            return;

        _enemyTargeted = finalEnemy;
        WeaponHandle();
    }

    private void WeaponHandle()
    {
        if (_enemyTargeted == null || weapon == null)
            return;

        _enemyTargetedDir = _enemyTargeted.transform.position - weapon.transform.position;
        _enemyTargetedDir.Normalize();

        float angle = Mathf.Atan2(_enemyTargetedDir.y, _enemyTargetedDir.x) * Mathf.Rad2Deg;
        weapon.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (_isKnockback)          
            return;

        weapon.Shoot(_enemyTargetedDir);
    }

    private Actor FindNearesEnemy(Collider2D[] enemyFindeds)
    {
        float minDistance = 0;
        Actor finalEnemy = null;

        if (enemyFindeds == null || enemyFindeds.Length <= 0)
            return null;

        for (int i = 0; i < enemyFindeds.Length; i++)
        {
            var enemyFided = enemyFindeds[i];
            if(enemyFided == null) continue;
            if (finalEnemy == null)
            {
                minDistance = Vector2.Distance(transform.position, enemyFided.transform.position);
            }
            else
            {
                float distanceTemp = Vector2.Distance(transform.position, enemyFided.transform.position);
                if (distanceTemp < minDistance) continue;
                minDistance = distanceTemp;
            }
            finalEnemy = enemyFided.GetComponent<Actor>();
        }
        return finalEnemy;
    }

    protected override void Move()
    {
        if (IsDead)
            return;
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 movingDir = mousePos - (Vector2)transform.position;
        movingDir.Normalize();

        if (!_isKnockback)
        {
            if (Input.GetMouseButton(0))
            {
                Run(mousePos, movingDir);
            }
            else
            {
                BackToIdle();
            }

            return;
        }
        _rb.velocity = _enemyTargetedDir * -statsData.knockbackForce * Time.deltaTime;
        _anim.SetBool(AnimConst.PLAYER_RUN_PARAM, false);
    }

    private void BackToIdle()
    {
        _curSpeed -= _accelerationSpeed * Time.deltaTime;
        _curSpeed = Mathf.Clamp(_curSpeed, 0, _curSpeed);

        _rb.velocity = Vector2.zero;

        _anim.SetBool(AnimConst.PLAYER_RUN_PARAM, false);
    }

    private void Run(Vector2 mousePos, Vector2 movingDir)
    {
        _curSpeed += _accelerationSpeed * Time.deltaTime;
        _curSpeed = Mathf.Clamp(_curSpeed, 0, _playerStats.moveSpeed);
        float delta = _curSpeed * Time.deltaTime;
        float distanceToMousePos = Vector2.Distance(mousePos, transform.position);
        distanceToMousePos = Mathf.Clamp(distanceToMousePos, 0, _maxMousePosDistance / 3);

        _rb.velocity = movingDir * delta;
        float velocityLimitX = Mathf.Clamp(_rb.velocity.x, -_velocityLimit.x, _velocityLimit.y);
        float velocityLimitY = Mathf.Clamp(_rb.velocity.y, -_velocityLimit.y, _velocityLimit.y);
        _rb.velocity = new Vector2(velocityLimitX, velocityLimitY);

        _anim.SetBool(AnimConst.PLAYER_RUN_PARAM, true);
    }

    public override void TakeDamage(float damage)
    {
        if (_isInvincible)
            return;

        CurHp -= damage;
        CurHp = Mathf.Clamp(CurHp, 0, _playerStats.hp);
        Knockback();

        OnTakeDamage?.Invoke();
        if (CurHp > 0)
            return;

        GameManager.Ins.GameoverChecking(OnLostLifeDelegate, OnDeadDelegate);
    }

    private void OnLostLifeDelegate()
    {
        CurHp = _playerStats.hp;

        if (_stopKnockbackCo != null)
        {
            StopCoroutine(_stopKnockbackCo);
        }

        if(_invincibleCo != null)
        {
            StopCoroutine(_invincibleCo);
        }

        Invincible(3.5f);
        OnLostLife?.Invoke();
    }

    private void OnDeadDelegate()
    {
        CurHp = 0;
        Die();
    }

    public void AddXp(float xpBonus)
    {
        if (_playerStats == null)
            return;

        _playerStats.xp += xpBonus;
        _playerStats.Upgrade(OnUpgradeStats);

        OnAddXp?.Invoke();

        _playerStats.Save();
    }

    private void OnUpgradeStats()
    {
        OnLevelUp?.Invoke();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(TagConst.ENEMY_TAG))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                TakeDamage(enemy.CurDamage);
            }
        }
        else if (collision.gameObject.CompareTag(TagConst.COLLECTABLE_TAG))
        {
            Collectable collectable = collision.gameObject.GetComponent<Collectable>();
            collectable?.Trigger();
            Destroy(collectable.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color32(133, 250, 47, 50);
        Gizmos.DrawSphere(transform.position, _enemyDectionRadius);
    }
}
