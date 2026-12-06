using UnityEngine;

public class ObjectSafe : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] GameObject safeUI;

    [SerializeField] GameObject codeDisplay;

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

        // Show/unlock mouse cursor for UI
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public bool CanInteract()
    {
        if (PauseController.IsGamePaused)
            return false;

        return true;
    }

    void LateUpdate()
    {
        if (!prompt.activeSelf)
            return;

        prompt.transform.rotation = Camera.main.transform.rotation;
    }

    // Close window 

    // Success spawn key

    // checkinput
}
