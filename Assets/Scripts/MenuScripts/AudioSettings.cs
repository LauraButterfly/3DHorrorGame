using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Controls the music and sound-effect settings in the Settings panel.
// The sliders, toggles and buttons are connected in code (Awake),
// so you don't need to add On Value Changed / On Click entries in the Inspector.
public class AudioSettings : MonoBehaviour
{
    private const string VolumeKey = "MusicVolume";
    private const string MutedKey = "MusicMuted";

    [Header("Audio")]
    public AudioSource musicSource;

    [Header("Music UI")]
    public Slider musicSlider;
    public Toggle musicToggle;     // On = music plays, Off = muted
    public TMP_Text volumeText;

    [Header("SFX UI")]
    public Slider sfxSlider;
    public Toggle sfxToggle;       // On = sound effects play, Off = muted
    public TMP_Text sfxVolumeText;

    [Header("Buttons")]
    public Button applyButton;
    public Button closeButton;     // The X button
    public GameObject settingsPanel; // Closed after Apply

    // Current values (what you hear right now)
    private float musicVolume = 1f;
    private bool isMuted = false;
    private float sfxVolume = 1f;
    private bool isSfxMuted = false;

    private void Awake()
    {
        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        musicToggle.onValueChanged.AddListener(ToggleMusic);

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }

        if (sfxToggle != null)
            sfxToggle.onValueChanged.AddListener(ToggleSfx);

        if (applyButton != null)
            applyButton.onClick.AddListener(ApplySettings);

        if (closeButton != null)
            closeButton.onClick.AddListener(RevertUnsavedChanges);
    }

    private void Start()
    {
        LoadSettings();
    }

    // Called when the music slider moves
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

    // Called when the music mute toggle is clicked
    public void ToggleMusic(bool isOn)
    {
        isMuted = !isOn;
        UpdateAudio();
    }

    // Called when the SFX slider moves
    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        // Moving the slider turns the sound effects back on
        if (isSfxMuted)
        {
            isSfxMuted = false;
            if (sfxToggle != null)
                sfxToggle.SetIsOnWithoutNotify(true);
        }

        UpdateSfxText();
    }

    // Called when the SFX mute toggle is clicked
    public void ToggleSfx(bool isOn)
    {
        isSfxMuted = !isOn;
        UpdateSfxText();
    }

    // Called by the Apply button: saves the current settings and closes the panel
    public void ApplySettings()
    {
        PlayerPrefs.SetFloat(VolumeKey, musicVolume);
        PlayerPrefs.SetInt(MutedKey, isMuted ? 1 : 0);
        PlayerPrefs.SetFloat(SfxSettings.VolumeKey, sfxVolume);
        PlayerPrefs.SetInt(SfxSettings.MutedKey, isSfxMuted ? 1 : 0);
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
        sfxVolume = SfxSettings.Volume;
        isSfxMuted = SfxSettings.Muted;

        // Update the UI without triggering the listeners above
        musicSlider.SetValueWithoutNotify(musicVolume);
        musicToggle.SetIsOnWithoutNotify(!isMuted);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfxVolume);
        if (sfxToggle != null)
            sfxToggle.SetIsOnWithoutNotify(!isSfxMuted);

        UpdateAudio();
        UpdateSfxText();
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

    // There are no sound effects in the menu, so only the text changes here.
    // The game scene reads the saved values through SfxSettings.
    private void UpdateSfxText()
    {
        if (sfxVolumeText == null)
            return;

        int percentage = Mathf.RoundToInt((isSfxMuted ? 0f : sfxVolume) * 100f);
        sfxVolumeText.text = "SFX Volume: " + percentage + "%";
    }
}
