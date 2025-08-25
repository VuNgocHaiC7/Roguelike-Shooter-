using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Base Setting:")]
    [SerializeField]private float _speed;
    private float _damage;

    private float _curSpeed;

    [SerializeField] private GameObject _bodyHitPrefab;

    private Vector2 _lastPosition;
    private RaycastHit2D _raycastHit;

    public float Damage { get => _damage; set => _damage = value; }

    private void Start()
    {
        _curSpeed = _speed;
        RefreshLastPos();
    }

    private void Update()
    {
        transform.Translate(transform.right * _speed * Time.deltaTime, Space.World);
        DealDamage();
        RefreshLastPos();
    }

    private void DealDamage()
    {
        Vector2 rayDirection = (Vector2)transform.position - _lastPosition;
        _raycastHit = Physics2D.Raycast(_lastPosition, rayDirection, rayDirection.magnitude);
        var collider = _raycastHit.collider;

        if (!_raycastHit || collider == null)
            return;
        
        if (collider.CompareTag(TagConst.ENEMY_TAG))
        {
            DealDamageToEnemy(collider);
        }

    }

    private void DealDamageToEnemy(Collider2D collider)
    {
        Actor actorComp = collider.GetComponent<Actor>();

        actorComp?.TakeDamage(_damage);
        
        if (_bodyHitPrefab)
        {
            Instantiate(_bodyHitPrefab, (Vector3)_raycastHit.point, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private void RefreshLastPos()
    {
        _lastPosition = (Vector2)transform.position;
    }

    private void OnDisable()
    {
        _raycastHit = new RaycastHit2D();
    }
}
