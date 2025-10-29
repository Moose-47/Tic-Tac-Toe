using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button playBtn;
    public Button settingsBtn;
    public Button creditsBtn;
    public Button quitBtn;
    public Button backFromSettingsBtn;
    public Button backFromCreditsBtn;

    public GameObject settingsPanel;
    public GameObject creditsPanel;

    public SoundManager sm;
    void Start()
    {
        playBtn?.onClick.AddListener(Play);
        settingsBtn?.onClick.AddListener(OpenSettings);
        creditsBtn?.onClick.AddListener(OpenCredits);
        quitBtn?.onClick.AddListener(QuitGame);
        backFromSettingsBtn?.onClick.AddListener(CloseSettings);
        backFromCreditsBtn?.onClick.AddListener(CloseCredits);

        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }

    void Play()
    {
        sm.CreateSound(sm.menuButton);
        SceneManager.LoadScene("Game");
    }
    
    void OpenSettings()
    {
        sm.CreateSound(sm.menuButton);
        settingsPanel.SetActive(true);
    }

    void OpenCredits()
    {
        sm.CreateSound(sm.menuButton);
        creditsPanel.SetActive(true);
    }

    void CloseSettings() 
    {
        sm.CreateSound(sm.menuButton);
        settingsPanel.SetActive(false);
    }

    void CloseCredits() 
    {
        sm.CreateSound(sm.menuButton);
        creditsPanel.SetActive(false);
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
