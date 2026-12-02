using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GameplayHUD : MonoBehaviour
{
    [SerializeField] private Playercontroller player;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private Text coinsText;
    [SerializeField] private Text healthText;
    [SerializeField] private GameObject gameOver;
    [SerializeField] private Button restartButton;
    private int displayedHealth = -1;
    private int displayedCoins = -1;
    private float timeScaleBeforeGameOver;
    private bool pausedByHud;

    private void OnEnable()
    {
        health.Died += ShowGameOver;
        restartButton.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        health.Died -= ShowGameOver;
        restartButton.onClick.RemoveListener(Restart);
        if (pausedByHud)
            Time.timeScale = timeScaleBeforeGameOver;
        pausedByHud = false;
    }

    private void Update()
    {
        if (displayedCoins != player.CoinCount)
        {
            displayedCoins = player.CoinCount;
            coinsText.text = $"Monedas: {displayedCoins}";
        }

        if (displayedHealth != health.CurrentHealth)
        {
            displayedHealth = health.CurrentHealth;
            healthText.text = $"Vida: {displayedHealth} / {health.MaxHealth}";
        }
    }

    private void ShowGameOver()
    {
        gameOver.SetActive(true);
        restartButton.Select();
        timeScaleBeforeGameOver = Time.timeScale;
        pausedByHud = true;
        Time.timeScale = 0f;
    }

    private void Restart()
    {
        Time.timeScale = timeScaleBeforeGameOver;
        pausedByHud = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
