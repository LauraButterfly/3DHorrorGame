using UnityEngine;
using UnityEngine.InputSystem;
//melissa code

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableRange = null;

    //when player presses e
    public void OnInteract(InputAction.CallbackContext context){
        if(context.performed){
            //Debug.Log("Interact pressed");
            interactableRange?.Interact();
        }
    }


    //when player enters the radius of an interactable object
    private void OnTriggerEnter(Collider obj){
        if(obj.TryGetComponent(out IInteractable interactable) && interactable.CanInteract()){
            interactableRange?.SetPromptVisible(false);
            interactableRange = interactable;
            interactable.SetPromptVisible(true);
        }
    }


    //when player leaves radius of interactable object
    private void OnTriggerExit(Collider obj){
        if(obj.TryGetComponent(out IInteractable interactable) && interactable == interactableRange){
            interactable.SetPromptVisible(false);
            interactableRange = null;
        }
    }
}



