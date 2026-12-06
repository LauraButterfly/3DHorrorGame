using TMPro;
using UnityEngine;

public class NumButton : MonoBehaviour
{
    [SerializeField] private TMP_Text codeDisplay;

    public void PressNumber(string number)
    {
        if (codeDisplay.text.Length < 8){
            codeDisplay.text += number;
        }
    }
}
