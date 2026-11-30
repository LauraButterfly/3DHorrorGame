using UnityEngine;
using UnityEngine.SceneManagement;
//melissa code

public class CaughtScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panel.SetActive(false);
    }

    public void PlayerCaught(){
        panel.SetActive(true);
        PauseController.SetPause(true);
    }

    public void Retry(){
        PauseController.SetPause(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        GameController.loseLife(); //will need ot add more logic behind this later
        print(GameController.lives);
    }
}
