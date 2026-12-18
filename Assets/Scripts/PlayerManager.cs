using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    [SerializeField] private int _startMoney;
    [SerializeField] private int _startHealth;

    [SerializeField] private UIManager _UIManager;
    [SerializeField] private GameObject _gameOverPanel;

    private int _currentMoney;
    private int _currentHealth;

    private bool _isGameOver;

    public bool IsGameOver => _isGameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _currentHealth = _startHealth;
        _currentMoney = _startMoney;
    }

    public bool TryToBuy(int price)
    {
        if (price <= _currentMoney) 
        {
            _currentMoney -= price;
            _UIManager.UpdateMoney();
            return true;
        }

        return false;
    }

    public void GetHit()
    {
        if (_isGameOver) return;

        _currentHealth--;

        _UIManager.UpdateHealth();

        if (_currentHealth <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        _isGameOver = true;
        _gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void EarnMoney(int amount)
    {
        _currentMoney += amount;
        _UIManager.UpdateMoney();
    }

    public int GetHealth()
    {
        return _currentHealth;
    }

    public int GetMoney()
    {
        return _currentMoney;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}
