using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    private Button _restartButton;

    private void Awake()
    {
        _restartButton = GetComponent<Button>();

        if (_restartButton == null)
        {
            Debug.LogError("Restart: Button component is missing!", this);
        }
    }

    private void OnEnable()
    {
        if (_restartButton == null)
            return;

        _restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        if (_restartButton == null)
            return;

        _restartButton.onClick.RemoveListener(RestartGame);
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
