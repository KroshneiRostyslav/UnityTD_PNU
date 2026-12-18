using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Projectile/Projectile", order = 1)]
public class ProjectileData : ScriptableObject
{
    [SerializeField] public float speed;
    [SerializeField] public float damage;
}
