using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData _data;
    private Transform _waypointParent;
    private Queue<GameObject> _waypoints;
    private GameObject _target;

    [Header("Debug fields")]
    [SerializeField] private float _currentHealth = 0;
    [SerializeField] private bool _isFrozen = false;
    [SerializeField] private float _freezeTimeLeft;

    private int _waypointNumber = 0;
    private float _waypointDist = 1000f;
    private float freeze_perc = 0.3f;

    private void Awake()
    {
        _waypoints = new Queue<GameObject>();

        _waypointParent = GameObject.Find("Waypoints").transform;
    }

    private void Start()
    {
        _currentHealth = _data.health;

        foreach (Transform w in _waypointParent) 
        {
            _waypoints.Enqueue(w.gameObject);
        }
    
        _target = _waypoints.Dequeue();
        _waypointNumber++; 
    }

    void Update()
    {
        if (PlayerManager.Instance.IsGameOver) return;

        SetTarget();
        Move();

        ReduceFreezeTime();

        if (_currentHealth <= 0)
            Die();
    }

    private void SetTarget()
    {
        if (_target == null) return;

        float distance = Vector2.Distance(
            transform.position,
            _target.transform.position
        );

        if (distance < 0.2f)
        {
            if(_waypoints.Count > 0)
            {
                _target = _waypoints.Dequeue();
                _waypointNumber++;
            }
            else
            {
                ReachEnd();
            }
        }
    }

    private void ReachEnd()
    {
        PlayerManager.Instance.GetHit();
        Destroy(gameObject);
    }

    public float PassProgress()
    {
        if (_target == null) return float.MaxValue;

        return _waypointNumber * _waypointDist - Vector2.Distance(transform.position, _target.transform.position);
    }
    private void Move()
    {
        if (_target == null) return;

        if (_isFrozen)
        {
            transform.position = Vector2.MoveTowards(transform.position,
                _target.transform.position,
                _data.speed * freeze_perc * Time.deltaTime
            );
        }

        transform.position = Vector2.MoveTowards(transform.position,
            _target.transform.position,
            _data.speed * Time.deltaTime
        );
    }

    public void GetHit(float damage)
    {
        _currentHealth -= damage;
    }

    public void Die()
    {
        PlayerManager.Instance.EarnMoney(_data.reward);
        Destroy(gameObject);
    }

    public void ApplyFreeze(float time)
    {
        if (_data.isFreezeImmune)
        {
            return;
        }
        _freezeTimeLeft = time;
        _isFrozen = true;
    }

    private void ReduceFreezeTime()
    {
        if (_freezeTimeLeft <= 0)
        {
            _isFrozen = false;
            return;
        }

        _freezeTimeLeft -= Time.deltaTime;
    }
}
