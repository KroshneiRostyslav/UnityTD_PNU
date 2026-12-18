using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Color _baseColor, _offsetColor;
    [SerializeField] private SpriteRenderer _render;
    [SerializeField] private GameObject _highlight;

    protected bool _isSelected = false;

    public Vector2 GridPosition { get; private set; }

    public void Init(bool isOffset, Vector2 pos)
    {
        _render.color = isOffset ? _offsetColor : _baseColor;
        GridPosition = pos;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _highlight.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData) 
    {
        _highlight.SetActive(false);
    }
    
    public void SetTileInactive()
    {
        _isSelected = false;
    }

    public bool isTileSelected()
    {
        return _isSelected;
    }
}
