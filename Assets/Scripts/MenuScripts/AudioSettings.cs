using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Controls the music settings in the Settings panel.
// The slider, toggle and buttons are connected in code (Awake),
// so you don't need to add On Value Changed / On Click entries in the Inspector.
public class AudioSettings : MonoBehaviour
{
    private const string VolumeKey = "MusicVolume";
    private const string MutedKey = "MusicMuted";

    [Header("Audio")]
    public AudioSource musicSource;

    [Header("UI Elements")]
    public Slider musicSlider;
    public Toggle musicToggle;     // On = music plays, Off = muted
    public TMP_Text volumeText;
    public Button applyButton;
    public Button closeButton;     // The X button
    public GameObject settingsPanel; // Closed after Apply

    // Current values (what you hear right now)
    private float musicVolume = 1f;
    private bool isMuted = false;

    private void Awake()
    {
        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        musicToggle.onValueChanged.AddListener(ToggleMusic);

        if (applyButton != null)
            applyButton.onClick.AddListener(ApplySettings);

        if (closeButton != null)
            closeButton.onClick.AddListener(RevertUnsavedChanges);
    }

    private void Start()
    {
        LoadSettings();
    }

    // Called when the slider moves
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        // Moving the slider turns the music back on
        if (isMuted)
        {
            isMuted = false;
            musicToggle.SetIsOnWithoutNotify(true);
        }

        UpdateAudio();
    }

    // Called when the mute toggle is clicked
    public void ToggleMusic(bool isOn)
    {
        isMuted = !isOn;
        UpdateAudio();
    }

    // Called by the Apply button: saves the current settings and closes the panel
    public void ApplySettings()
    {
        PlayerPrefs.SetFloat(VolumeKey, musicVolume);
        PlayerPrefs.SetInt(MutedKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // Called by the X button: throws away changes that were not applied
    public void RevertUnsavedChanges()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        isMuted = PlayerPrefs.GetInt(MutedKey, 0) == 1;

        // Update the UI without triggering the listeners above
        musicSlider.SetValueWithoutNotify(musicVolume);
        musicToggle.SetIsOnWithoutNotify(!isMuted);

        UpdateAudio();
    }

    private void UpdateAudio()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
            musicSource.mute = isMuted;
        }

        int percentage = Mathf.RoundToInt((isMuted ? 0f : musicVolume) * 100f);
        volumeText.text = "Music Volume: " + percentage + "%";
    }
}
