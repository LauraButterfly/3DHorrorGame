using UnityEngine;

// Put this next to an AudioSource that plays a sound effect
// (for example PlayerCaughtAudio). It scales the AudioSource's volume
// with the SFX slider and mutes it with the SFX toggle from the main menu.
// Not needed for footsteps and the heartbeat: those scripts handle it themselves.
[RequireComponent(typeof(AudioSource))]
public class SfxAudioSource : MonoBehaviour
{
    private AudioSource source;
    private float baseVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume; // the volume you set in the Inspector
        ApplySavedSettings();
    }

    public void ApplySavedSettings()
    {
        source.volume = baseVolume * SfxSettings.Volume;
        source.mute = SfxSettings.Muted;
    }
}
