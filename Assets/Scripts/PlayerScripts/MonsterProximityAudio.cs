
using UnityEngine;

public class MonsterProximityAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform monster;
    [SerializeField] private AudioSource heartbeatSource;

    [Header("Distance Settings")]
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private float minDistance = 2f;

    [Header("Audio Settings")]
    [SerializeField, Range(0f, 1f)] private float maxVolume = 0.8f;
    [SerializeField] private float fadeSpeed = 2f;

    private bool playerCaught;

    void Awake()
    {
        if (heartbeatSource == null)
        {
            Debug.LogError("MonsterProximityAudio: Heartbeat Audio Source is missing!");
            enabled = false;
            return;
        }

        heartbeatSource.playOnAwake = false;
        heartbeatSource.loop = true;
        heartbeatSource.spatialBlend = 0f;
        heartbeatSource.volume = 0f;
    }

    void Start()
    {
        if (heartbeatSource.clip != null)
            heartbeatSource.Play();
    }

    void Update()
    {
        if (monster == null || heartbeatSource.clip == null)
            return;

        float targetVolume = 0f;

        if (!playerCaught &&
            !PauseController.IsGamePaused &&
            !GameController.cageOpened)
        {
            float distance = Vector3.Distance(
                transform.position,
                monster.position
            );

            float proximity = Mathf.InverseLerp(
                maxDistance,
                minDistance,
                distance
            );

            // SFX slider / mute toggle from the main menu settings
            targetVolume = proximity * maxVolume * SfxSettings.EffectiveVolume;
        }

        heartbeatSource.volume = Mathf.MoveTowards(
            heartbeatSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );
    }

    public void OnPlayerCaught()
    {
        playerCaught = true;
        heartbeatSource.Stop();
    }
}
