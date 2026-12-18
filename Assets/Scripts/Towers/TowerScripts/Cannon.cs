using UnityEngine;

public class Cannon : Tower
{
    protected override void Attack()
    {
        if (_currentTarget == null) return;

        float distance = Vector2.Distance(
            transform.position,
            _currentTarget.transform.position
        );

        if (distance > _data.range) return;

        Projectile proj = Instantiate(_projectile, transform.position, Quaternion.identity);
        proj.Init(_currentTarget);
    }
}
