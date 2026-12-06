using TMPro;
using UnityEngine;

public class ExitButton : MonoBehaviour
{
    [SerializeField] GameObject safeUI;
    [SerializeField] private TMP_Text codeDisplay;

    public void PressExit()
    {
        codeDisplay.text = "";
        safeUI.SetActive(false);
        
        PauseController.SetPause(false);
    }
}

