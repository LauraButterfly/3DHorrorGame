using UnityEngine;
using TMPro;

//One of the locks on the cage. Walk up to it with a key and press E: the key is used up and the lock disappears.
//When every lock is gone, the cage tells the player they won (see ObjectCage).
public class ObjectLock : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] TMP_Text promptText;
    [SerializeField] private NPC npc;

    ObjectCage cage;
    bool opened;
    

    public bool IsOpen => opened;

    //called by the cage in Start
    public void SetCage(ObjectCage owner) => cage = owner;

    public bool CanInteract() => !opened && !PauseController.IsGamePaused;

    public void SetPromptVisible(bool visible)
    {
        if (prompt == null) return;
        prompt.SetActive(visible);

        if (visible && promptText != null)
            promptText.text = GameController.HasUnusedKey() ? "Unlock (Hold E)" : "Locked - Find a key";
    }

    public void Interact()
    {
        if(npc.IsDialougeActive) {npc.Interact(); return;}
        if (!CanInteract() || !GameController.UseKey()){
            npc.Interact();
            return;
        }

        opened = true;
        SetPromptVisible(false);
        gameObject.SetActive(false);

        if (cage != null) cage.LockOpened();
    }
}
