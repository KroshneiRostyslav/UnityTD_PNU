using UnityEngine;

public class MageProjectile : Projectile
{
    [SerializeField] private float _explosionRadius = 1.5f;
    [SerializeField] private float _lifetime = 5f;
    [SerializeField] private LayerMask _enemyLayer; 

    private Vector3 _direction;

    public override void Init(Enemy target)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        _target = target;
        Vector2 direction = (target.transform.position - transform.position).normalized;
        _direction = new Vector3(direction.x, direction.y, 0f);
        Destroy(gameObject, _lifetime);

    }

    private void Update()
    {
        Move();
    }

    protected override void Move()
    {
        transform.position += _direction * _data.speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();

        if (enemy == null) return;

        Explode();
    }

    private void Explode()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            _explosionRadius,
            _enemyLayer
        );

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();

            if (enemy == null) continue;

            enemy.GetHit(_data.damage);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
}