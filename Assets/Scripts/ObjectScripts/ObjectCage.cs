using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
//melissa code

//The cage itself is no longer interacted with directly: the player opens its locks (ObjectLock) one key at a time.
//When the last lock is gone a short cutscene plays (the door opens), then the player wins.
public class ObjectCage : MonoBehaviour
{
    [SerializeField] GameObject startingFriend;
    [SerializeField] GameObject[] cagedFriends;
    [SerializeField] WinningScreen winningScreen;
    [Tooltip("The locks on this cage. Leave empty to use every ObjectLock under the cage.")]
    [SerializeField] ObjectLock[] locks;

    [Header("Ending cutscene")]
    [Tooltip("The Animator on the cage model (Cage 1).")]
    [SerializeField] Animator doorAnimator;
    [Tooltip("The DoorOpen clip from Cage 1.fbx.")]
    [SerializeField] AnimationClip doorOpenClip;
    [Tooltip("Optional: a camera looking at the cage. Leave empty to keep the player's camera.")]
    [SerializeField] Camera cutsceneCamera;
    [SerializeField] float delayBeforeOpen = 0.5f;
    [SerializeField] float delayAfterOpen = 1.5f;

    bool freed;
    PlayableGraph doorGraph;

    void Start(){
        //old placeholder; the starting friend is now one of the real characters (GameController.startingCaged)
        if (startingFriend != null) startingFriend.SetActive(false);
        if (GameController.startingCaged >= 0 && GameController.startingCaged < cagedFriends.Length){
            GameController.startingFriendName = cagedFriends[GameController.startingCaged].name;
            //Debug.Log(GameController.startingFriendName);
        }

        for (int i = 0; i < cagedFriends.Length; i++){
            bool inCage = i == GameController.startingCaged || GameController.caged.Contains(i);
            cagedFriends[i].SetActive(inCage);

            //keep them in the idle part of the locomotion blend tree (otherwise they'd play the falling animation)
            var animator = cagedFriends[i].GetComponent<Animator>();
            if (inCage && animator != null){
                animator.SetFloat("Speed", 0f);
                animator.SetBool("Grounded", true);
            }
        }

        if (locks == null || locks.Length == 0)
            locks = GetComponentsInChildren<ObjectLock>(true);

        if (locks.Length == 0)
            Debug.LogWarning("[ObjectCage] No locks assigned, the cage can never be opened.", this);

        foreach (var l in locks)
            if (l != null) l.SetCage(this);
    }

    //called by a lock when a key is used on it
    public void LockOpened(){
        if (freed) return;

        foreach (var l in locks)
            if (l != null && !l.IsOpen) return;

        freed = true;
        print("friends free!");

        //all locks opened -> play the door opening, then the player wins
        StartCoroutine(OpeningCutscene());
    }

    IEnumerator OpeningCutscene(){
        //from now on the monster can't catch the player (PlayerMonsterDetector checks this)
        GameController.cageOpened = true;

        //freezes the player, the camera look and the monster while the door opens
        PauseController.SetPause(true);
        StopPlayerAnimation();

        ShowCutsceneCamera();

        yield return new WaitForSeconds(delayBeforeOpen);

        if (doorAnimator != null && doorOpenClip != null){
            AnimationPlayableUtilities.PlayClip(doorAnimator, doorOpenClip, out doorGraph);
            yield return new WaitForSeconds(doorOpenClip.length);
        } else {
            Debug.LogWarning("[ObjectCage] Door Animator or Door Open Clip not set, skipping the door animation.", this);
        }

        yield return new WaitForSeconds(delayAfterOpen);

        winningScreen.PlayerWon();
    }

    //switches to the camera looking at the cage (used by the winning and the losing cutscene)
    public void ShowCutsceneCamera(){
        if (cutsceneCamera == null) return;

        var mainCam = Camera.main;
        if (mainCam != null && mainCam != cutsceneCamera)
            cutsceneCamera.depth = mainCam.depth + 1;
        cutsceneCamera.gameObject.SetActive(true);
    }

    //losing cutscene: every character ends up in the cage, including the one the player was just playing
    public void ShowAllCaged(){
        for (int i = 0; i < cagedFriends.Length; i++){
            if (cagedFriends[i] == null) continue;
            cagedFriends[i].SetActive(true);

            var animator = cagedFriends[i].GetComponent<Animator>();
            if (animator != null){
                animator.SetFloat("Speed", 0f);
                animator.SetBool("Grounded", true);
            }
        }
    }

    //the player's walk animation would keep playing in place while paused
    public void StopPlayerAnimation(){
        var player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        foreach (var animator in player.GetComponentsInChildren<Animator>()){
            animator.SetFloat("Speed", 0f);
        }
    }

    void OnDestroy(){
        if (doorGraph.IsValid()) doorGraph.Destroy();
    }
}
