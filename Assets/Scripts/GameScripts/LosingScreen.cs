using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

//shows the losing screen (all 4 characters caught) after a short cutscene of everyone in the cage
public class LosingScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private ObjectCage cage;
    [Tooltip("How long the camera shows the full cage before the losing screen appears (seconds).")]
    [SerializeField] private float cutsceneDuration = 3f;
    [SerializeField] private string mainMenuScene = "MainMenu";

    bool lost;

    void Start()
    {
        panel.SetActive(false);
    }

    //called by CaughtScreen when the last character gets caught
    public void PlayerLost(){
        if (lost) return;
        lost = true;
        StartCoroutine(LosingCutscene());
    }

    IEnumerator LosingCutscene(){
        //freezes the player, the camera look and the monster
        PauseController.SetPause(true);

        if (cage != null){
            cage.StopPlayerAnimation();
            cage.ShowAllCaged();
            cage.ShowCutsceneCamera();
        }

        //the caught character now stands in the cage, so hide the player's own copy
        var player = FindAnyObjectByType<PlayerMovement>();
        if (player != null){
            foreach (var r in player.GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }

        yield return new WaitForSeconds(cutsceneDuration);

        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //all lives used up: next round starts from scratch
        GameController.Restart();
    }

    //Restart / Play Again button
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
