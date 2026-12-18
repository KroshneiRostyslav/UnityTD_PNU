using UnityEngine;
using UnityEngine.EventSystems;

public class BuildTile : Tile, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        _isSelected = true;
        ShopManager.Instance.ShowShopPanel(GridPosition);
    }

    public void BuildTower(Tower tower)
    {
        Instantiate(tower, transform.position + new Vector3(0, 0, -2), Quaternion.identity, transform);
    } 
}