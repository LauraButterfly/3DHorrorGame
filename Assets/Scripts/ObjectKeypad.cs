using TMPro;
using UnityEngine;

public class ObjectKeypad : MonoBehaviour, IInteractable
{
    // Code
    [SerializeField] private string correctCode = "2710";

    // UI
    [SerializeField] private GameObject keypadPanel;
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private TMP_Text resultText;

    //Key
    public ObjectKey key;
    private Vector3 keySpawnPoint = new Vector3(-0.32241f, -5.54f, 21.52f);
    private Vector3 keyAwardedPoint = new Vector3(1.748f, -0.021f, 14.415f);


    // Prompt
    [SerializeField] private GameObject prompt;

    private bool keySpawned = false;

    private void Start()
    {
        keypadPanel.SetActive(false);
        key.transform.position = keySpawnPoint;

    }

    public bool CanInteract()
    {
        return !keySpawned && !PauseController.IsGamePaused;
    }

    public void Interact()
    {
        Debug.Log("Keypad interacted");
        keypadPanel.SetActive(true);
        codeInput.text = "";
        resultText.text = "";
        codeInput.ActivateInputField();
    }

    public void SubmitCode()
    {
        if (codeInput.text == correctCode)
        {
            keySpawned = true;
            resultText.text = "Correct! :)";
            key.transform.position = keyAwardedPoint;
            keypadPanel.SetActive(false);
        }
        else
        {
            resultText.text = "Incorrect code";
            codeInput.text = "";
        }
    }

    public void SetPromptVisible(bool visible) => prompt.SetActive(visible);
}
