using UnityEngine;
using TMPro;
//melissa code

public class ObjectCage : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] TMP_Text promptText;
    [SerializeField] GameObject friend1;
    [SerializeField] GameObject friend2;
    [SerializeField] GameObject friend3;
    bool freed;
    
    public bool CanInteract() => !freed;

    void Start(){
        if(GameController.getLives() == 2) friend2.SetActive(true);
        if(GameController.getLives() <= 1){
            friend2.SetActive(true);
            friend3.SetActive(true);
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
    }
}
