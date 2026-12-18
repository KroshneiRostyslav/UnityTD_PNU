using System;
using UnityEngine;

public class Archer : Tower
{
    protected override void Attack()
    {
        Projectile proj = Instantiate(_projectile, transform.position, Quaternion.identity);
        proj.Init(_currentTarget);
    }
}
