using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
//melissa code

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableRange = null;

    //everything the player is currently close to (e.g. several locks on the cage at once)
    private readonly List<IInteractable> inRange = new List<IInteractable>();

    //when player presses e
    public void OnInteract(InputAction.CallbackContext context){
        if(context.performed && IsAlive(interactableRange)){
            //Debug.Log("Interact pressed");
            interactableRange.Interact();
        }
    }


    //when player enters the radius of an interactable object
    private void OnTriggerEnter(Collider obj){
        if(!obj.TryGetComponent(out IInteractable interactable)) return;
        if(!inRange.Contains(interactable)) inRange.Add(interactable);

        if(interactable.CanInteract()) Select(interactable);
    }


    //when player leaves radius of interactable object
    private void OnTriggerExit(Collider obj){
        if(!obj.TryGetComponent(out IInteractable interactable)) return;
        inRange.Remove(interactable);

        if(interactable == interactableRange) Select(PickFromRange());
    }


    //objects can disappear while the player stands next to them (picked up key, opened lock)
    private void Update(){
        inRange.RemoveAll(i => !IsAlive(i));

        if(interactableRange != null && !IsAlive(interactableRange)){
            interactableRange = null;
        }
        if(interactableRange == null && inRange.Count > 0){
            Select(PickFromRange());
        }
    }


    private void Select(IInteractable interactable){
        if(interactable == interactableRange) return;
        if(IsAlive(interactableRange)) interactableRange.SetPromptVisible(false);
        interactableRange = interactable;
        interactableRange?.SetPromptVisible(true);
    }


    //most recently entered object that can still be used
    private IInteractable PickFromRange(){
        for(int i = inRange.Count - 1; i >= 0; i--){
            if(IsAlive(inRange[i]) && inRange[i].CanInteract()) return inRange[i];
        }
        return null;
    }


    private static bool IsAlive(IInteractable interactable) =>
        interactable is Component c && c != null && c.gameObject.activeInHierarchy;
}
