using UnityEngine;

public class Mage : Tower
{
    protected override void Attack()
    {
        if (_currentTarget == null) return;

        Projectile projectile = Instantiate(
            _projectile,
            transform.position,
            Quaternion.identity
        );

        projectile.Init(_currentTarget);
    }
}