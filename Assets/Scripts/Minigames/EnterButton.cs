using UnityEngine;
using TMPro;

public class EnterButton : MonoBehaviour
{
    [SerializeField] GameObject safeUI;
    [SerializeField] private TMP_Text codeDisplay;
    private string answer = "257";
    public ObjectKey key;
    private Vector3 SpawnLoc = new Vector3(1.379f, 0.039f, 14.401f);

    public ObjectSafe safe;

    public void PressEnter()
    {
        if (codeDisplay.text == answer)
        {
            Debug.Log("Moving object: " + key.gameObject.name);
            Debug.Log("Before: " + key.transform.position);
            codeDisplay.text = "UNLOCK";
            key.transform.position = SpawnLoc;
            Debug.Log("After: " + key.transform.position);

            safe.solved = true;
        }
        else
        {
            codeDisplay.text = "ERROR";
        }
        
    }
}
