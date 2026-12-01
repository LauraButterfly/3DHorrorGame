using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
//melissa code

public class CaughtScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text buttonText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.SetActive(false);
    }

    public void PlayerCaught(){
        panel.SetActive(true);
        PauseController.SetPause(true);
        if(GameController.getLives() <= 1) buttonText.text = "Restart";
    }

    public void Retry(){
        PauseController.SetPause(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if(GameController.getLives() >= 1){
            GameController.loseLife(); //will need ot add more logic behind this later
        } else {
            GameController.Restart();
        }
    }
}
