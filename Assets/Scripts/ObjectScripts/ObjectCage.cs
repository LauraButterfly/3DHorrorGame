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
        startingFriend.SetActive(true);
        for (int i = 0; i < cagedFriends.Length; i++){
            cagedFriends[i].SetActive(GameController.caged.Contains(i));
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
