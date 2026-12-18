using Unity.VisualScripting;
using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    [SerializeField] protected ProjectileData _data;
    protected Enemy _target;

    public abstract void Init(Enemy target);

    protected abstract void Move();
    protected bool IsInHitRange()
    {
        float distance = Vector2.Distance(
            transform.position,
            _target.transform.position
        );

        if (distance < 0.2f)
        {
            return true;
        }

        return false;
    }
}
