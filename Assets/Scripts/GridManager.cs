using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int _width, _height;
    [SerializeField] private Tile _buildTilePrefab;
    [SerializeField] private Tile _pathTilePrefab;
    [SerializeField] private Tile _envTilePrefab;

    [SerializeField] private Transform _waypoitsParent;
    [SerializeField] private Transform _tilesParent;

    private Dictionary<Vector2, Tile> _tiles;

    private Vector2[] _waypoints;
    
    private void Start()
    {
        ReadMap();
        ReadWaypoints();
    }

    void ReadMap()
    {
        _tiles = new Dictionary<Vector2, Tile>();

        Tile[] tiles = _tilesParent.GetComponentsInChildren<Tile>();

        foreach (Tile tile in tiles)
        {
            Vector3 position = tile.transform.position;

            Vector2 gridPosition = new Vector2(
                Mathf.Round(position.x),
                Mathf.Round(position.y)
            );

            bool isOffset =
                (Mathf.RoundToInt(position.x) % 2 == 0 &&
                 Mathf.RoundToInt(position.y) % 2 != 0) ||
                (Mathf.RoundToInt(position.x) % 2 != 0 &&
                 Mathf.RoundToInt(position.y) % 2 == 0);

            tile.Init(isOffset, gridPosition);

            _tiles.Add(gridPosition, tile);
        }
    }

    void ReadWaypoints()
    {
        Transform[] points = _waypoitsParent.GetComponentsInChildren<Transform>();

        _waypoints = new Vector2[points.Length - 1];

        for (int i = 1; i < points.Length; i++)
        {
            _waypoints[i - 1] = points[i].position;
        }
    }

    public Tile GetTileAtPosition(Vector2 pos)
    {
        if ( _tiles.TryGetValue(pos, out var tile))
        {
            return tile;
        }

        return null;
    }
}
