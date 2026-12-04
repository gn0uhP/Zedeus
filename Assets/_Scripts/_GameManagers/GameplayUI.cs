using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayUI : MonoBehaviour
{
    [SerializeField] private EventReference popup;
    [SerializeField] private StudioEventEmitter BGM;
    [SerializeField] private GameObject pausePopup;
    [SerializeField] private GameObject settingsPopup;
    [SerializeField] private GameObject levelCompletePopup;

    private void Start()
    {
        pausePopup.SetActive(false);
        settingsPopup.SetActive(false);
        levelCompletePopup.SetActive(false);

        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pausePopup.SetActive(true);
        RuntimeManager.PlayOneShot(popup);

    }

    public void ResumeGame()
    {
        pausePopup.SetActive(false);
        settingsPopup.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        settingsPopup.SetActive(true);
        RuntimeManager.PlayOneShot(popup);
    }

    public void CloseSettings()
    {
        settingsPopup.SetActive(false);
    }

    public void ShowLevelComplete()
    {
        BGM.Stop();
        levelCompletePopup.SetActive(true);
    }

    public void CloseLevelComplete()
    {
        levelCompletePopup.SetActive(false);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}