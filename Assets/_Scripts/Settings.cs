using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("Audio")]
    public AudioMixer mixer;
    [Space]
    public Slider masterSlider;
    public TMP_Text masterTxt;
    [Space]
    public Slider musicSlider;
    public TMP_Text musicTxt;
    [Space]
    public Slider sfxSlider;
    public TMP_Text sfxTxt;

    public SoundManager sm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSettings();

        // Setup sliders
        SetupSlider(masterSlider, masterTxt, "Master");
        SetupSlider(musicSlider, musicTxt, "Music");
        SetupSlider(sfxSlider, sfxTxt, "SFX");

        EventTrigger trigger = sfxSlider.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = sfxSlider.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerUp;
        entry.callback.AddListener((data) => OnSfxSliderReleased());
        trigger.triggers.Add(entry);
    }

    private void OnSliderValueChanged(float value, Slider slider, TMP_Text sliderText, string parameterName)
    {
        float dB = (value == 0f) ? -80f : 20f * Mathf.Log10(value);
        sliderText.text = (value == 0f) ? "0%" : $"{(int)(value * 100)}%";

        mixer.SetFloat(parameterName, dB);
        PlayerPrefs.SetFloat(parameterName, value);
    }
    private void OnSfxSliderReleased()
    {
        sm.CreateSound(sm.playerSelect);
    }

    private void SetupSlider(Slider slider, TMP_Text sliderText, string parameterName)
    {
        slider.onValueChanged.AddListener((value) => OnSliderValueChanged(value, slider, sliderText, parameterName));
        OnSliderValueChanged(slider.value, slider, sliderText, parameterName);
    }
    private void LoadSettings()
    {
        float defaultVolume = 0.5f;

        // Load volumes
        float masterVol = PlayerPrefs.GetFloat("Master", defaultVolume);
        float musicVol = PlayerPrefs.GetFloat("Music", defaultVolume);
        float sfxVol = PlayerPrefs.GetFloat("SFX", defaultVolume);

        masterSlider.value = masterVol;
        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        mixer.SetFloat("Master", masterVol == 0f ? -80f : 20f * Mathf.Log10(masterVol));
        mixer.SetFloat("Music", musicVol == 0f ? -80f : 20f * Mathf.Log10(musicVol));
        mixer.SetFloat("SFX", sfxVol == 0f ? -80f : 20f * Mathf.Log10(sfxVol));

    }
}
