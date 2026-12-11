using UnityEngine;
//melissa code

//The cage itself is no longer interacted with directly: the player opens its locks (ObjectLock) one key at a time.
//When the last lock is gone the friends are free and the player wins.
public class ObjectCage : MonoBehaviour
{
    [SerializeField] GameObject startingFriend;
    [SerializeField] GameObject[] cagedFriends;
    [SerializeField] WinningScreen winningScreen;
    [Tooltip("The locks on this cage. Leave empty to use every ObjectLock under the cage.")]
    [SerializeField] ObjectLock[] locks;
    bool freed;

    void Start(){
        //old placeholder; the starting friend is now one of the real characters (GameController.startingCaged)
        if (startingFriend != null) startingFriend.SetActive(false);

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

        //all locks opened -> player wins
        winningScreen.PlayerWon();
    }
}
