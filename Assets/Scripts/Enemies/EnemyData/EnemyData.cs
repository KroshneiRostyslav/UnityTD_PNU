using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemies/EnemyData", order = 1)]
public class EnemyData : ScriptableObject
{
    public float health;
    public float speed;
    public int reward;

    public bool isFreezeImmune;
}
