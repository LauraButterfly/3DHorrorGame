using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
//melissa code

public class CaughtScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private LosingScreen losingScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.SetActive(false);
    }

    public void PlayerCaught(){
        //last character caught -> all 4 are in the cage: play the losing cutscene instead of this screen
        if(GameController.getLives() <= 1 && losingScreen != null){
            losingScreen.PlayerLost();
            return;
        }

        panel.SetActive(true);
        PauseController.SetPause(true);
        if(GameController.getLives() <= 1) buttonText.text = "Restart";
        if(GameController.getLives() > 1){
            GameController.loseLife(); //will need ot add more logic behind this later
        } else {
            GameController.Restart();
        }
    }

    public void Retry(){
        PauseController.SetPause(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
