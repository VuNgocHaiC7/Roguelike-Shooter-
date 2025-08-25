using UnityEngine;
using UnityEngine.Events;

public class Weapon : MonoBehaviour
{
    public WeaponStats statsData;

    [SerializeField] private Transform _shootingPoint;

    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private GameObject _muzzleFlashPrefab;

    private float _curFR;
    private int _curBullets;
    private float _curReloadTime;

    private bool _isShooted;
    private bool _isReloading;

    [Header("Events:")]
    public UnityEvent OnShoot;
    public UnityEvent OnReLoad;
    public UnityEvent OnReloadDone;

    private void Start()
    {
        LoadStats();
    }

    private void LoadStats()
    {
        if (statsData == null)
            return;

        statsData.Load();
        _curFR = statsData.firerate;
        _curReloadTime = statsData.reloadTime;
        _curBullets = statsData.bullets;
    }

    private void Update()
    {
        ReduceFirerate();

        ReduceReloadTime();
    }

    private void ReduceReloadTime()
    {
        if(!_isReloading)
            return;

        _curReloadTime -= Time.deltaTime;
        if (_curReloadTime > 0) 
            return;

        LoadStats();

        _isReloading = false;

        OnReloadDone?.Invoke();
    }

    private void ReduceFirerate()
    {
        if (!_isShooted)
            return;

        _curFR -= Time.deltaTime;
        if(_curFR >0)
            return;

        _curFR = statsData.firerate; // reset firerate
        _isShooted = false;
    }

    public void Shoot(Vector3 targetDirection)
    {
        if (_isShooted || _shootingPoint == null || _curBullets <= 0)
            return;

        if (_muzzleFlashPrefab)
        {
           var muzzleFlashClone = Instantiate(_muzzleFlashPrefab, _shootingPoint.position, Quaternion.identity);
           muzzleFlashClone.transform.SetParent(_shootingPoint);
        }

        if (_bulletPrefab)
        {
            var bulletClone = Instantiate(_bulletPrefab, _shootingPoint.position, transform.rotation);
            var projectileComp = bulletClone.GetComponent<Projectile>();

            if (projectileComp != null)
            {
                projectileComp.Damage = statsData.damage;
            }
        }

        _curBullets--;
        _isShooted = true;
        if (_curBullets <= 0)
        {
            Reload();
        }
        OnShoot?.Invoke();
    }

    public void Reload()
    {
        _isReloading = true;
        OnReLoad?.Invoke();
    }
}
