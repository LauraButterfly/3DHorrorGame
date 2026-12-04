using UnityEngine;

public class ItemGotScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    
    void Start()
    {
        panel.SetActive(false);
    }

    public void ItemGot(){
        panel.SetActive(true);
        PauseController.SetPause(true);
    }

    public void CloseWindow(){
        panel.SetActive(false);
        PauseController.SetPause(false);
    }

    public void GiveKey2(){
        GameController.getKey(true, 2);
    }
}
