using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public TextMeshProUGUI bestScoreText;

    private void Start()
    {
        if (bestScoreText != null && GameManager.Instance != null)
        {
            string bestName = string.IsNullOrEmpty(GameManager.Instance.highScorePlayerName)
                ? "None"
                : GameManager.Instance.highScorePlayerName;

            bestScoreText.text = $"Best Score: {bestName} | {GameManager.Instance.highScore}";
        }
    }

    public void StartNewGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.currentPlayerName = string.IsNullOrEmpty(nameInputField.text)
                ? "Player"
                : nameInputField.text;
        }

        SceneManager.LoadScene(1);
    }
}
