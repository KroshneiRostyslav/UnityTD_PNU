using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Arrow : Projectile
{
    public override void Init(Enemy target)
    {
        _target = target;
    }

    private void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        Move();

        if (IsInHitRange())
        {
            _target.GetHit(_data.damage);
            Destroy(gameObject);
            return;
        }
    }
        
    protected override void Move()
    {
        transform.position = Vector3.MoveTowards(
        transform.position,
            _target.transform.position,
            _data.speed * Time.deltaTime
        );
    }
}
