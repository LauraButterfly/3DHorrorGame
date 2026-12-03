using UnityEngine;
using Unity.Cinemachine;
//melissa coded

public class ObjectPuzzle : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] private CinemachineCamera PuzzleCam;
    [SerializeField] private PlayerMovement player;
    private Renderer[] playerRender;

    public void SetPromptVisible(bool visible) => prompt.SetActive(visible);

    public void Interact(){
        if(!player.GetPuzzleStatus()){
            PuzzleMode();
        } else {
            ExitPuzzle();
        } 
    }

    public bool CanInteract(){
          return !PauseController.IsGamePaused;
    }

    void LateUpdate(){
        if(!prompt.activeSelf) return;
        prompt.transform.rotation = Camera.main.transform.rotation;
    }

    private void PuzzleMode(){
        Debug.Log("puzzle mode");
        player.SetPuzzleStatus(true);
        PuzzleCam.Priority = 10;
        SetPromptVisible(false);
        SetVisible(false);
    }

    private void ExitPuzzle(){
        Debug.Log("puzzle mode");
        player.SetPuzzleStatus(false);
        PuzzleCam.Priority = 0;
        SetPromptVisible(true);
        SetVisible(true);
    }

    private void SetVisible(bool status){
        foreach (Renderer r in playerRender){
            r.enabled = status;
        }
    }
}
