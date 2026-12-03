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
    [SerializeField] private GameObject victory;
    [SerializeField] private Button victoryRestartButton;
    private int displayedHealth = -1;
    private int displayedCoins = -1;
    private float timeScaleBeforePause;
    private bool pausedByHud;

    private void OnEnable()
    {
        health.Died += ShowGameOver;
        restartButton.onClick.AddListener(Restart);
        victoryRestartButton?.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        health.Died -= ShowGameOver;
        restartButton.onClick.RemoveListener(Restart);
        victoryRestartButton?.onClick.RemoveListener(Restart);
        if (pausedByHud)
            Time.timeScale = timeScaleBeforePause;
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

    private void ShowGameOver() => PauseWith(gameOver, restartButton);

    public void ShowVictory() => PauseWith(victory, victoryRestartButton);

    private void PauseWith(GameObject overlay, Button button)
    {
        if (pausedByHud)
            return;

        overlay.SetActive(true);
        button.Select();
        timeScaleBeforePause = Time.timeScale;
        pausedByHud = true;
        Time.timeScale = 0f;
    }

    private void Restart()
    {
        Time.timeScale = timeScaleBeforePause;
        pausedByHud = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
