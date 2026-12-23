using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button endButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private Button startScreenButton;

    public void Start()
    {
        startButton.onClick.AddListener(OnStartButtonClicked);
        endButton.onClick.AddListener(OnExitButtonClick);
#if UNITY_WEBGL && !UNITY_EDITOR
        endButton.gameObject.SetActive(false); // Beenden friert im Browser nur das Bild ein.
#endif
        optionButton.onClick.AddListener(OnOptionButtonClick);
        startScreenButton.onClick.AddListener(OnStartScreenButtonClick);
    }

    private void OnStartButtonClicked()
    {
        SceneManager.LoadScene("MainScene");
    }

    private void OnExitButtonClick()
    {
        Application.Quit();
    }

    private void OnOptionButtonClick()
    {
        SceneManager.LoadScene("OptionScreen");
    }

    private void OnStartScreenButtonClick()
    {
        SceneManager.LoadScene("StartScreen");
    }
}
