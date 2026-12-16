using UnityEngine;

// Background music for the game scene (HauntedHouse).
// Put this on a GameObject that has an AudioSource with your music clip.
// It uses the volume and mute settings saved by the Settings panel
// in the main menu (AudioSettings.cs), so the music slider controls it.
[RequireComponent(typeof(AudioSource))]
public class GameMusic : MonoBehaviour
{
    private const string VolumeKey = "MusicVolume"; // same keys as AudioSettings.cs
    private const string MutedKey = "MusicMuted";

    private AudioSource musicSource;

    private void Awake()
    {
        // The intro music object is kept alive between scenes (DontDestroyOnLoad),
        // so remove it here, otherwise both tracks would play at the same time.
        IntroMusic introMusic = FindFirstObjectByType<IntroMusic>();
        if (introMusic != null)
            Destroy(introMusic.gameObject);

        musicSource = GetComponent<AudioSource>();
        musicSource.loop = true;

        ApplySavedSettings();

        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    // Reads the saved music settings. Call this again if you later add
    // a settings menu inside the game scene.
    public void ApplySavedSettings()
    {
        musicSource.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        musicSource.mute = PlayerPrefs.GetInt(MutedKey, 0) == 1;
    }
}
