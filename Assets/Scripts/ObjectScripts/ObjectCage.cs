using UnityEngine;
using TMPro;
//melissa code

public class ObjectCage : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] TMP_Text promptText;
    [SerializeField] GameObject startingFriend;
    [SerializeField] GameObject[] cagedFriends;
    [SerializeField] WinningScreen winningScreen;
    bool freed;
    
    public bool CanInteract() => !freed;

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
    }

    bool HasAllKeys() =>
        GameController.hasKey1 && GameController.hasKey2 && GameController.hasKey3;

    public void SetPromptVisible(bool visible)
    {
        if (prompt == null) return;
        prompt.SetActive(visible);

        if (visible)
            promptText.text = HasAllKeys() ? "Unlock (Hold E)" : "Locked";
    }

    public void Interact()
    {
        if (!HasAllKeys()) return;

        freed = true;
        print("friends free!");

        //all keys used and cage unlocked -> player wins
        winningScreen.PlayerWon();
    }
}
