
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footstep Sounds")]
    [SerializeField] private AudioClip[] footstepSounds;

    [Header("Footstep Timing")]
    [SerializeField] private float walkInterval = 0.5f;
    [SerializeField] private float sprintInterval = 0.3f;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;

    private AudioSource audioSource;
    private CharacterController controller;
    private PlayerMovement movement;
    private float footstepTimer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        if (PauseController.IsGamePaused ||
            movement.getHiding() ||
            movement.GetPuzzleStatus())
        {
            footstepTimer = 0f;
            return;
        }

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        bool isMoving = velocity.magnitude > 0.1f;
        bool isGrounded = controller.isGrounded;

        if (!isMoving || !isGrounded)
        {
            footstepTimer = 0f;
            return;
        }

        float interval = movement.getSprinting()
            ? sprintInterval
            : walkInterval;

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            PlayFootstep();
            footstepTimer = interval;
        }
    }

    void PlayFootstep()
    {
        if (footstepSounds == null || footstepSounds.Length == 0)
            return;

        // SFX slider / mute toggle from the main menu settings
        float sfxVolume = SfxSettings.EffectiveVolume;
        if (sfxVolume <= 0f)
            return;

        int index = Random.Range(0, footstepSounds.Length);
        audioSource.PlayOneShot(footstepSounds[index], volume * sfxVolume);
    }
}
