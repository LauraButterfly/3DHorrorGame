using UnityEngine;

public class ObjectSafe : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] GameObject safeUI;

    public bool solved = false;

    string key = "257";

    public void SetPromptVisible(bool visible)
    {
        prompt.SetActive(visible);
    }

    public void Interact()
    {
        // Hide the "Press E" prompt
        SetPromptVisible(false);

        // Open the keypad UI
        safeUI.SetActive(true);

        // Pause gameplay
        PauseController.SetPause(true);
    }

    public bool CanInteract()
    {
        return !PauseController.IsGamePaused && !solved;
    }

    void LateUpdate()
    {
        if (!prompt.activeSelf)
            return;

        prompt.transform.rotation = Camera.main.transform.rotation;
    }
}
