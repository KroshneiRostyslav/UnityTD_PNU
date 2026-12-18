using TMPro;
using UnityEngine;

public abstract class Tower : MonoBehaviour
{
    [SerializeField] protected TowerData _data;
    [SerializeField] protected LayerMask _enemyLayer;
    [SerializeField] protected Projectile _projectile;

    [Header("Range Line values")]
    [SerializeField] protected LineRenderer _rangeIndicator;
    [SerializeField] protected int _segments = 100;
    
    protected Enemy _currentTarget;
    protected float _searchTime = 0.25f;
    protected float _attackCooldown;

    private void Start()
    {
        _attackCooldown = 0f;
        _currentTarget = FindTarget();
    }

    protected void Update()
    {
        if (PlayerManager.Instance.IsGameOver) return;
        _searchTime -= Time.deltaTime;

        if (_searchTime < 0)
        {
            _currentTarget = FindTarget();
            _searchTime = 0.25f;
        }

        if (_currentTarget == null) return;

        _attackCooldown -= Time.deltaTime;
        if (_attackCooldown <= 0)
        {
            Attack();
            _attackCooldown = 1f / _data.attackSpeed;
        }

        DrawRange();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        
        if (enemy == null) return;
        
        _currentTarget = FindTarget();
    }

    protected Enemy FindTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            _data.range,
            _enemyLayer
        );

        if (enemies.Length == 0)
        {
            return null;
        }

        Enemy furthestEnemy = enemies[0].GetComponent<Enemy>();
        for ( int i = 1; i < enemies.Length; i++)
        {
            Enemy enemy = enemies[i].GetComponent<Enemy>();
            if (enemy.PassProgress() > furthestEnemy.PassProgress())
            {
                furthestEnemy = enemy;
            }
        } 

        return furthestEnemy;
    }

    protected abstract void Attack();

    protected void DrawRange()
    {
        //TODO: add range indicator
    }

    public int GetPrice()
    {
        return _data.cost;
    }
}
