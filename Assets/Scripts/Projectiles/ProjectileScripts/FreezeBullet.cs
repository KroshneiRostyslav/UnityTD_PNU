using UnityEngine;

public class FreezeBullet : Projectile
{
    [SerializeField] private float _freezeDuration = 2f;
    [SerializeField] private float _lifetime = 5f;


    private Vector3 _direction;

    public override void Init(Enemy target)
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        _target = target;
        Vector2 direction = (target.transform.position - transform.position).normalized;
        _direction = new Vector3(direction.x, direction.y, 0f);

        _direction = direction;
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

        enemy.ApplyFreeze(_freezeDuration);

        Destroy(gameObject);
    }
}