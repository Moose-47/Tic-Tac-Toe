using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public Button mainMenuBtn;
    public Button settingsBtn;
    public Button quitBtn;
    public Button backFromSettingsBtn;

    public GameObject settingsPanel;

    public SoundManager sm;

    void Start()
    {
        mainMenuBtn?.onClick.AddListener(ReturnToMainMenu);
        settingsBtn?.onClick.AddListener(OpenSettings);
        quitBtn?.onClick.AddListener(QuitGame);
        backFromSettingsBtn?.onClick.AddListener(CloseSettings);

        settingsPanel?.SetActive(false);
    }

    private void OnDisable()
    {
        mainMenuBtn?.onClick.RemoveAllListeners();
        settingsBtn?.onClick.RemoveAllListeners();
        quitBtn?.onClick.RemoveAllListeners();
        backFromSettingsBtn?.onClick.RemoveAllListeners();
    }

    void ReturnToMainMenu()
    {
        sm.CreateSound(sm.menuButton);
        SceneManager.LoadScene("MainMenu");
    }

    void OpenSettings()
    {
        sm.CreateSound(sm.menuButton);
        settingsPanel.SetActive(true);
    }

    void CloseSettings()
    {
        sm.CreateSound(sm.menuButton);
        settingsPanel.SetActive(false);
    }

    void QuitGame()
    {
        sm.CreateSound(sm.menuButton);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
