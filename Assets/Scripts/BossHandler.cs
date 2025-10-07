using UnityEngine;

public class BossHandler : MonoBehaviour
{
    [SerializeField] private GameObject _player;
    [SerializeField] private float _health;
    [SerializeField] private GameObject _bossProjectile;
    private Rigidbody _bossProjectileRb;
    private float _bossProjectileCooldown = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bossProjectileRb = _bossProjectile.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        _bossProjectileCooldown -= Time.deltaTime;
        if (_bossProjectileCooldown <= 0)
        {
            ShootProjectile();
            _bossProjectileCooldown = 5f;
        }
    }

    void ShootProjectile()
    {
        Vector3 directionToPlayer = (_player.transform.position - transform.position).normalized;
        _bossProjectileRb.AddForce(directionToPlayer * 3, ForceMode.Impulse);
        Debug.Log("Projectile Shot!");
    }

    public void ReturnProjectile()
    {
        _bossProjectileRb.AddForce(_bossProjectileRb.GetAccumulatedForce() * 2, ForceMode.Impulse);
        Debug.Log("Projectile Returned!");
    }

    public void ResetProjectile()
    {
        _bossProjectile.transform.position = transform.position;
        _bossProjectileRb.linearVelocity = Vector3.zero;
    }
}
