using Mono.Cecil.Cil;
using TMPro;
using UnityEngine;

public class NumButton : MonoBehaviour
{
    [SerializeField] private TMP_Text codeDisplay;

    public void PressNumber(string number)
    {
        if (codeDisplay.text.Length < 9){
            codeDisplay.text += number;
        }
    }
}
