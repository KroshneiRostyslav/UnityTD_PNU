using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [SerializeField] private GridManager _gridManager;
    [SerializeField] private RectTransform _shopPanel;
    [SerializeField] private RectTransform _canvas;
    [SerializeField] private Camera _camera;

    [SerializeField] private Vector2 _offset = new Vector2(0, 0);

    [SerializeField] private Transform _towers;
    [SerializeField] private Archer _archerTower;
    [SerializeField] private Cannon _cannonTower;
    [SerializeField] private Freezer _freezerTower;
    [SerializeField] private Mage _mageTower;

    [SerializeField] private TMP_Text _archerPrice;
    [SerializeField] private TMP_Text _cannonPrice;
    [SerializeField] private TMP_Text _freezerPrice;
    [SerializeField] private TMP_Text _magePrice;

    private bool _isActive = false;
    private int _openedFrame = -1;
    private BuildTile _currentTile = null;

    private void Awake()
    {   
        Instance = this;
    }

    private void Start()
    {
        _archerPrice.text = $"price {_archerTower.GetPrice()}";
        _cannonPrice.text = $"price {_cannonTower.GetPrice()}";
        _freezerPrice.text = $"price {_freezerTower.GetPrice()}";
        _magePrice.text = $"price {_mageTower.GetPrice()}";
    }

    private void Update()
    {
        if (!_isActive || Time.frameCount == _openedFrame) return;

        if (Input.GetMouseButtonDown(0))
        {
            if(!RectTransformUtility.RectangleContainsScreenPoint(
                _shopPanel,
                Input.mousePosition,
                null
                ))
            {
                HideShopPanel();
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            HideShopPanel();
        }

    }

    public void ShowShopPanel(Vector2 pos)
    {
        if (_gridManager.GetTileAtPosition(pos) is not BuildTile buildTile)
            return;
        
        _currentTile = buildTile;
        Vector2 screenPos = _camera.WorldToScreenPoint(pos);

        Vector2 panelSize = _shopPanel.rect.size;

        float x = screenPos.x + _offset.x;
        float y = screenPos.y + _offset.y;

        if (x + panelSize.x / 2 > Screen.width) 
            x = screenPos.x - panelSize.x - _offset.x;
        
        if (y + panelSize.y > Screen.height) 
            y = screenPos.y - panelSize.y - _offset.y;

        x = Mathf.Clamp(x, 0, Screen.width - panelSize.x);
        y = Mathf.Clamp(y, 0, Screen.height - panelSize.y);

        _shopPanel.position = new Vector3(
            x + panelSize.x * _shopPanel.pivot.x,
            y + panelSize.y * _shopPanel.pivot.y,
            0
        );

        _shopPanel.gameObject.SetActive(true);
        _isActive = true;
        _openedFrame = Time.frameCount;
    }

    public void BuyArcher()
    {
        BuyTower(_archerTower);
    }

    public void BuyCannon()
    {
        BuyTower(_cannonTower);
    }

    public void BuyFreezer()
    {
        BuyTower(_freezerTower);
    }

    public void BuyMage()
    {
        BuyTower(_mageTower);
    }

    private void BuyTower(Tower tower)
    {
        if (PlayerManager.Instance.TryToBuy(tower.GetPrice()))
        {
            _currentTile.BuildTower(tower);
            HideShopPanel();
        }
    }

    public void HideShopPanel()
    {
        _shopPanel.gameObject.SetActive(false);
        _currentTile.SetTileInactive();
        _isActive = false;
    }
}
