using System;
using System.Collections;
using System.Collections.Generic;
using UDEV;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class Actor : MonoBehaviour
{
    [Header("Conmon:")]
    public ActorStats statsData;

    [LayerList]
    [SerializeField] private int _invincibleLayer;
    [LayerList]
    [SerializeField] private int _normalLayer;

    public Weapon weapon;

    protected bool _isKnockback;
    protected bool _isInvincible;
    private bool _isDead;
    private float _curHp;

    protected Rigidbody2D _rb;
    protected Animator _anim;

    protected Coroutine _stopKnockbackCo;
    protected Coroutine _invincibleCo;

    [Header("Events:")]
    public UnityEvent OnInit;
    public UnityEvent OnTakeDamage;
    public UnityEvent OnDead;

    public bool IsDead { get => _isDead; set => _isDead = value; }
    public float CurHp
    {
        get => _curHp;
        set => _curHp = value;
    }

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponentInChildren<Animator>();
    }

    protected virtual void Start()
    {
        Init();
        OnInit?.Invoke();
    }

    public virtual void Init()
    {

    }

    public virtual void TakeDamage(float damage)
    {
        if (damage < 0 || _isInvincible)
            return;

        _curHp -= damage;
        Knockback();
        if (_curHp <= 0)
        {
            _curHp = 0;
            Die();
        }
        OnTakeDamage?.Invoke();
    }

    protected virtual void Die()
    {
        _isDead = true;
        _rb.velocity = Vector2.zero;

        OnDead?.Invoke();
        Destroy(gameObject, 0.5f);
    }

    protected void Knockback()
    {
        if(_isInvincible || _isKnockback || _isDead)
            return;

        _isKnockback = true;
        _stopKnockbackCo = StartCoroutine(StopKnockback());
    }

    protected void Invincible(float invincibleTime)
    {
        _isKnockback = false;
        _isInvincible = false;

        gameObject.layer = _invincibleLayer;

        _invincibleCo = StartCoroutine(StopInvincible(invincibleTime));
    }

    private IEnumerator StopKnockback()
    {
        yield return new WaitForSeconds(statsData.knockbackTime);

        Invincible(statsData.invincibleTime);
    }

    private IEnumerator StopInvincible(float invincibleTime)
    {
        yield return new WaitForSeconds(invincibleTime);

        _isInvincible = false;
        gameObject.layer = _normalLayer;
    }

    protected virtual void Move()
    {

    }
}
