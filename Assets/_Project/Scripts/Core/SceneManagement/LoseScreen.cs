using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoseScreen : MonoBehaviour
{
    [SerializeField] private Button mainMenue;
    [SerializeField] private Button exit;

    public void Start()
    {
        mainMenue.onClick.AddListener(OnMainMenueWasClickes);
        exit.onClick.AddListener(OnExitWasClicked);
#if UNITY_WEBGL && !UNITY_EDITOR
        exit.gameObject.SetActive(false); // Beenden friert im Browser nur das Bild ein.
#endif
    }

    private void OnMainMenueWasClickes()
    {
        SceneManager.LoadScene("StartScreen");
    }

    private void OnExitWasClicked()
    {
        Application.Quit();
    }
}
