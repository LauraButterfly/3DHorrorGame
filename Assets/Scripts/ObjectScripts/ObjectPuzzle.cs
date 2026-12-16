using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
//melissa coded

public class ObjectPuzzle : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject prompt;
    [SerializeField] private PlayerMovement player;
    private Renderer[] playerRender;

    [SerializeField] private CinemachineCamera PuzzleCam;
    [SerializeField] ObjectPuzzlePiece[] pieces;
    [SerializeField] private LayerMask pieceLayer;
    [SerializeField] private float snapDistance = 0.1f;
    [SerializeField] CinemachineInputAxisController playerLook;
    [SerializeField] private UnityEvent onSolved;

    private ObjectPuzzlePiece held;
    private Plane dragPlane;
    private bool solved;


    public void SetPromptVisible(bool visible){
        if (visible && (player.GetPuzzleStatus() || solved)) visible = false;
        prompt.SetActive(visible);
    }

    private void Awake(){
        if(player == null){
            player = FindAnyObjectByType<PlayerMovement>();
        }

        playerRender = player.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < pieces.Length; i++){
            var p = pieces[i];
            if (p == null){
                continue;
            }
            if (p.id < 0 || p.id >= GameController.piecesCollected.Length){
                Debug.LogError($"{p.name} has id {p.id}, outside the array");
                continue;
            }
            p.gameObject.SetActive(GameController.piecesCollected[p.id] || p.placed);
        }

        foreach (var p in pieces) if (p != null) p.placed = false;
    }

    public void Interact(){
        if(solved) return;
        if(!player.GetPuzzleStatus()){
            PuzzleMode();
        } else {
            ExitPuzzle();
        } 
    }

    public bool CanInteract(){
        return !PauseController.IsGamePaused && !solved;
    }

    void LateUpdate(){
        if(!prompt.activeSelf) return;
        prompt.transform.rotation = Camera.main.transform.rotation;
    }

    private void PuzzleMode(){
        //Debug.Log("puzzle mode");
        player.SetPuzzleStatus(true);
        PuzzleCam.Priority = 10;
        playerLook.enabled = false;
        SetPromptVisible(false);
        SetVisible(false);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        foreach (var p in pieces)
            p.gameObject.SetActive(GameController.piecesCollected[p.id] || p.placed);
    }

    private void ExitPuzzle(bool keepCursor = false){
        //Debug.Log("exit puzzle mode");
        held = null;
        player.SetPuzzleStatus(false);
        PuzzleCam.Priority = 0;
        SetPromptVisible(true);
        SetVisible(true);
        playerLook.enabled = !keepCursor;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;

        foreach (var p in pieces)
            p.gameObject.SetActive(GameController.piecesCollected[p.id] || p.placed);
    }

    private bool[] wasVisible;
    private void SetVisible(bool status){
        if (!status){
            wasVisible = new bool[playerRender.Length];
            for (int i = 0; i < playerRender.Length; i++){
                wasVisible[i] = playerRender[i].enabled;
                playerRender[i].enabled = false;
            }
        } else if (wasVisible != null){
            for (int i = 0; i < playerRender.Length; i++)
                playerRender[i].enabled = wasVisible[i];
        }
    }

    private void Update(){
        if (PauseController.IsGamePaused){
            return;
        }
        if(!player.GetPuzzleStatus()){
            return;
        }

        var mouse = Mouse.current;
        if(Keyboard.current.escapeKey.wasPressedThisFrame){
            ExitPuzzle();
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
        if (mouse.leftButton.wasPressedThisFrame && Physics.Raycast(ray, out RaycastHit hit, 10f, pieceLayer)){
            //Debug.Log("click");
            var piece = hit.collider.GetComponentInParent<ObjectPuzzlePiece>();
            if (piece != null && !piece.placed){
                held = piece;
                dragPlane = new Plane(Vector3.up, piece.transform.position);
            }
        }

        if (held != null && mouse.leftButton.isPressed &&
            dragPlane.Raycast(ray, out float dist))
        {
            held.transform.position = ray.GetPoint(dist);
        }

        if (held != null && mouse.leftButton.wasReleasedThisFrame)
        {
            if (Vector3.Distance(held.transform.position, held.slot.position) <= snapDistance)
            {
                Debug.Log($"Placed {held.name} (id {held.id})");
                foreach (var other in pieces)
                    if (other != held && other.placed && other.slot == held.slot){
                        held = null;
                        return;
                    }

                held.transform.position = held.slot.position;
                held.placed = true;
                CheckSolved();
            }
            held = null;
        }

    }

    private void CheckSolved(){
        foreach(var p in pieces)
            if(!p.placed) return;

        solved = true;
        ExitPuzzle();
        onSolved?.Invoke();
    }

    public bool SolvedStatus(){
        return solved;
    }

    //returns how many puzzle pieces player has collected
    public int GetPuzzleCount(){
        int count = 0;
        foreach(bool p in GameController.piecesCollected){
            if(p == true) count++;
        }
        return count;
    }
}
