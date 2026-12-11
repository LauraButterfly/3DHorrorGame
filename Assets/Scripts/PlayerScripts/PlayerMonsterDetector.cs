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
    [SerializeField] private float timeToCatch = 5f;
    [SerializeField] private float extendedTime = 10f;

    public UnityEvent onCaught;

    private float timeLeft;
    private bool caught;
    private bool warningActive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        alertPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //cage is open and the ending plays: the monster can't catch the player anymore
        if (GameController.cageOpened){
            ResetWarning();
            return;
        }

        if (PauseController.IsGamePaused) return;

        RoomZone? playerRoom = roomTracker.CurrentRoom;
        RoomZone? monsterRoom = roomTracker.GetRoomAt(monster.getMosterLoc());
        bool threatened = playerRoom.HasValue && monsterRoom.HasValue && playerRoom.Value == monsterRoom.Value;

        //Debug.Log($"player: {roomTracker.CurrentRoom}  monster: {roomTracker.GetRoomAt(monster.getMosterLoc())}");

        //monster and player not in the same room
        if(!threatened){
            ResetWarning();
            return;
        }

        if (caught) return;

        if(!warningActive){
            StartWarning();
        }

        Warning();
    }

    private void StartWarning(){
        warningActive = true;
        timeLeft = roomTracker.GetRoomAt(monster.getMosterLoc()) == RoomZone.Hallway ? extendedTime : timeToCatch;
        alertPanel.SetActive(true);
        monster.MonsterStall(timeToCatch);
    }

    private void Warning(){
        //Hiding stops the countdown, wait out until the monster is no longer in the room
        if (player.getHiding()){
            alertText.text = "Stay hidden...";
            monster.MonsterResume();
            return;
        }

        timeLeft -= Time.deltaTime;
        alertText.text = $"GO HIDE! {Mathf.CeilToInt(Mathf.Max(timeLeft, 0f))}";

        if (timeLeft <= 0f){
            caught = true;
            alertPanel.SetActive(false);
            warningActive = false;
            onCaught?.Invoke();
        }
    }

    private void ResetWarning(){
        timeLeft = timeToCatch;
        caught = false;
        alertPanel.SetActive(false);
        warningActive = false;
    }
}
