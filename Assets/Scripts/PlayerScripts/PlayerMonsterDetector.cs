using UnityEngine;
using UnityEngine.Events;
using TMPro;
//melissa code

public class PlayerMonsterDetector : MonoBehaviour
{
    [SerializeField] private MonsterMovement monster;
    [SerializeField] private PlayerRoomTracker roomTracker;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private GameObject alertPanel;
    [SerializeField] private TMP_Text alertText;
    [SerializeField] private float arriveMargin = 1.5f;
    public UnityEvent onCaught;

    private bool warningActive;
    private bool caught;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        alertPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused) return;

        RoomZone? playerRoom = roomTracker.CurrentRoom;
        bool threatened = playerRoom.HasValue && playerRoom.Value == monster.TargetRoom;

        Debug.Log($"player: {roomTracker.CurrentRoom}  target: {monster.TargetRoom}");

        //monster picked different room or player moves
        if(!threatened){
            caught = false;
            if (warningActive) StopWarning();
            return;
        }
        
        if(caught) return;

        if(!warningActive) StartWarning();
        UpdateWarning();
    }

    private void StartWarning(){
        warningActive = true;
        alertPanel.SetActive(true);
    }

    private void StopWarning(){
        warningActive = false;
        alertPanel.SetActive(false);
    }

    private void UpdateWarning(){
        float dist = roomTracker.DistanceToRoom(monster.TargetRoom, monster.getMosterLoc());

        if (dist <= arriveMargin){
            if (player.getHiding()){
                alertText.text = "Stay hidden...";
            } else {
                caught = true;
                StopWarning();
                onCaught?.Invoke();
            }
            return;
        }

        float eta = (dist - arriveMargin) / Mathf.Max(monster.walkSpeed, 0.1f);
        alertText.text = $"GO HIDE! {Mathf.CeilToInt(eta)}";
    }
}
