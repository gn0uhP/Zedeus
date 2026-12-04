using FMODUnity;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private GameObject settingsPopup;

    [SerializeField] private EventReference popup;

    [SerializeField] private string gameplaySceneName;

    private void Start()
    {
        ShowMainMenu();
        settingsPopup.SetActive(false);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    public void ShowLevelSelect()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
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

    public void SelectLevel(int levelIndex)
    {
        PlayerPrefs.SetInt("SelectedLevel", levelIndex);

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}