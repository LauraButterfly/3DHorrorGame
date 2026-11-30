using UnityEngine;
using TMPro;

public class ObjectCage : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] TMP_Text promptText;
    bool freed;
    
    public bool CanInteract() => !freed;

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
