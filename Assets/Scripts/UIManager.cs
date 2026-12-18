using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _healthText;

    private void Start()
    {
        UpdateHealth();
        UpdateMoney();
    }

    public void UpdateMoney()
    {
        int money = PlayerManager.Instance.GetMoney();
        _moneyText.text = $"Money: {money}";
    }

    public void UpdateHealth()
    {
        int health = PlayerManager.Instance.GetHealth();
        _healthText.text = $"Health: {health}";
    }
}
