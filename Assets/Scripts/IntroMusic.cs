using UnityEngine;

public class IntroMusic : MonoBehaviour
{
    private static IntroMusic instance;

    private AudioSource musicSource;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        musicSource = GetComponent<AudioSource>();

        float volume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        bool muted = PlayerPrefs.GetInt("MusicMuted", 0) == 1;

        musicSource.volume = volume;
        musicSource.mute = muted;
    }
}