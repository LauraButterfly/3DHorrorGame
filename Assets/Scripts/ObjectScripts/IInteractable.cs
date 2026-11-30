using UnityEngine;
//Interface for interactable objects
//Melissa coded


public interface IInteractable
{
    //when player presses e
    void Interact();
    bool CanInteract();
    void SetPromptVisible(bool visible);
}



