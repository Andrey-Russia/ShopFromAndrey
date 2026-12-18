using UnityEngine;
using UnityEngine.SceneManagement;
using KTs.Practice.Scripts;

public class GameOverManager : MonoBehaviour
{
    [Header("GameOver_panel")]
    [SerializeField] private GameObject _gameOverPanel;

    [SerializeField] private Unit _player;


    void Awake()
    {
        _gameOverPanel.SetActive(false);
    }

    private void Start()
    {
        _player.HealthChanged += OnHealthChanged;
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.HealthChanged -= OnHealthChanged;
        }
    }

    private void OnHealthChanged(int health)
    {
        if (health == 0)
        {
            TriggerGameOver();
        }
    }
    public void TriggerGameOver()
    {
        _gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}