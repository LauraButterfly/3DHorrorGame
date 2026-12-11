using UnityEngine;
using UnityEngine.SceneManagement;

//shows the winning screen and handles its buttons
public class WinningScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private string mainMenuScene = "MainMenu";

    void Start()
    {
        panel.SetActive(false);
    }

    //call this when the player wins
    public void PlayerWon(){
        panel.SetActive(true);
        PauseController.SetPause(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    //Restart / Play Again button: reset lives, keys etc. and reload the current level
    public void PlayAgain(){
        GameController.Restart();
        PauseController.SetPause(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //Main Menu button
    public void MainMenu(){
        GameController.Restart();
        PauseController.SetPause(false);
        SceneManager.LoadScene(mainMenuScene);
    }
}
