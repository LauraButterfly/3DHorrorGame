using UnityEngine;
//melissa code

public class ObjectKey : MonoBehaviour, IInteractable
{
    [SerializeField] int keyId;
    [SerializeField] GameObject prompt;
    
    public void SetPromptVisible(bool visible) => prompt.SetActive(visible);

    public void Interact(){
        GameController.getKey(true, keyId);
        SetPromptVisible(false);
        Destroy(gameObject);
    }

    public bool CanInteract(){
        if(PauseController.IsGamePaused)
            return false;
        return true;
    }

    void LateUpdate(){
        if(!prompt.activeSelf) return;
        prompt.transform.rotation = Camera.main.transform.rotation;
    }
}
