using System.IO.Enumeration;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Towers/TowerData", order = 1)]
public class TowerData : ScriptableObject
{
    public float range;
    public float attackSpeed;
    public int cost;
}
