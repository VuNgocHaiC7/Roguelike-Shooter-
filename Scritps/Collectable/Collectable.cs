using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private int _minBounus;
    [SerializeField] private int _maxBounus;
    [SerializeField] private int _lifeTime;
    [SerializeField] private int _spawnForce;
    private int _lifeTimeCounting;

    private Rigidbody2D _rb;
    private FlashVfx _flashVfx;

    protected int _bounus;
    protected Player _player;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _flashVfx = GetComponent<FlashVfx>();
    }

    private void Start()
    {
        _lifeTimeCounting = _lifeTime;
        _player = GameManager.Ins.Player;
        _bounus = Random.Range(_minBounus, _maxBounus) * _player.PlayerStats.level;

        Init();
        Explode();
        FlashVfxCompleted();
        StartCoroutine(DisappearNoticeCountDown());
    }

    private IEnumerator DisappearNoticeCountDown()
    {
        while (_lifeTimeCounting > 0)
        {
            float timeLifeLeftRate = Mathf.Round((float)_lifeTimeCounting / _lifeTime);
            yield return new WaitForSeconds(1f);
            _lifeTimeCounting--;
            if (timeLifeLeftRate <= 0.3f && _flashVfx != null)
            {
                _flashVfx.Flash(_lifeTimeCounting);
            }
        }

    }

    private void FlashVfxCompleted()
    {
        if(_flashVfx == null)
            return;

        _flashVfx.OnCompleted.RemoveAllListeners();
        _flashVfx.OnCompleted.AddListener(OnDestroyCollectable);
    }

    private void OnDestroyCollectable()
    {
        Destroy(gameObject);
    }

    private void Explode()
    {
        if (_rb == null)
            return;

        float randomForceX = Random.Range(-_spawnForce, _spawnForce);
        float randomForceY = Random.Range(-_spawnForce, _spawnForce);
        _rb.velocity = new Vector2(randomForceX, randomForceY) * Time.deltaTime;
        StartCoroutine(StopMoving());
    }

    private IEnumerator StopMoving()
    {
        yield return new WaitForSeconds(0.8f);
        if (_rb != null)
        {
            _rb.velocity = Vector2.zero;
        }

    }

    public virtual void Init()
    {
        
    }

    public virtual void Trigger()
    {

    }
}
