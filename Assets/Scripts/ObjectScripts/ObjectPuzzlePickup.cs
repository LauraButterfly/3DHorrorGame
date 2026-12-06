using UnityEngine;
//melissa code

public class ObjectPuzzlePickup : MonoBehaviour, IInteractable
{
    [SerializeField] int puzzleId;
    [SerializeField] GameObject prompt;
    
    public void SetPromptVisible(bool visible) => prompt.SetActive(visible);

    public void Interact(){
        GameController.piecesCollected[puzzleId] = true;
        SetPromptVisible(false);
        Destroy(gameObject);
    }

    public bool CanInteract(){
        return !PauseController.IsGamePaused;
    }

    void LateUpdate(){
        if(!prompt.activeSelf) return;
        prompt.transform.rotation = Camera.main.transform.rotation;
    }
}
