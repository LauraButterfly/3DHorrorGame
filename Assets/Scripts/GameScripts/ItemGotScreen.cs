using UnityEngine;
using TMPro;

public class ItemGotScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text panelText;
   
    void Start()
    {
        panel.SetActive(false);
    }


    public void ItemGot(string item){
        panel.SetActive(true);
        PauseController.SetPause(true);
        panelText.text = $"{item} got!";
    }


    public void CloseWindow(){
        panel.SetActive(false);
        PauseController.SetPause(false);
    }


    public void GiveKey2(){
        GameController.getKey(true, 2);
    }
}
