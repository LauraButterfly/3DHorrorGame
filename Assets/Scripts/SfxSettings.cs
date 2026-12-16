using UnityEngine;

// The saved sound-effect settings, shared by every script that plays SFX.
// The Settings panel in the main menu (AudioSettings.cs) writes them,
// the game scripts (footsteps, heartbeat, caught sound) read them.
public static class SfxSettings
{
    public const string VolumeKey = "SFXVolume";
    public const string MutedKey = "SFXMuted";

    // Slider value, 0 to 1
    public static float Volume => PlayerPrefs.GetFloat(VolumeKey, 1f);

    // True when the SFX toggle is switched off
    public static bool Muted => PlayerPrefs.GetInt(MutedKey, 0) == 1;

    // The volume a sound effect should play at: 0 when muted
    public static float EffectiveVolume => Muted ? 0f : Volume;
}
