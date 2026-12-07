using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Roomzone allow the monster to choose a random valid spot in the room to move to
public enum RoomZone
    {
        Bedroom1,
        Bedroom2,
        Bathroom1,
        Bathroom2,
        LivingRoom,
        Kitchen,
        DiningRoom,
        Hallway
    }

public class MonsterMovement : MonoBehaviour
{
    // Define new object types MonsterState and RoomZone
    public enum MonsterState
    {
        Idle,
        Walk
    }

    // Define Speeds
    public float walkSpeed = 2f;
    public float IdleTime = 2f;

    public RoomZone TargetRoom => roomState; //melissa added this 

    // room zone area
    public Transform[] bedroom1;
    public Transform[] bedroom2;
    public Transform[] bathroom1;
    public Transform[] bathroom2;
    public Transform[] kitchen;
    public Transform[] livingroom;
    public Transform[] diningroom;
    public Transform[] hallway;

    // indexable list of the room zones
    RoomZone[] rooms = {RoomZone.Bedroom1, RoomZone.Bedroom2, RoomZone.Bathroom1, RoomZone.Bathroom2, RoomZone.Kitchen, RoomZone.LivingRoom, RoomZone.DiningRoom, RoomZone.Hallway};

    private MonsterState monsterState;

    private NavMeshAgent agent;
    private Coroutine pauseCoroutine;

    private RoomZone roomState;

    private Animator animator;

    private bool hasDestination = false;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        monsterState = MonsterState.Walk;
        roomState = RoomZone.LivingRoom;
        animator = GetComponent<Animator>();
    }
   

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            agent.isStopped = true;
            animator.SetFloat("Speed", 0f);
            return;         
        }
        animator.SetFloat("Speed", agent.velocity.magnitude);

        if (pauseCoroutine != null)
        {
            return;
        }

        agent.isStopped = false;

        switch (monsterState)
        {
            case MonsterState.Idle:
                MonsterStall(IdleTime);
                break;

            case MonsterState.Walk:

                if (!hasDestination)
                {
                    agent.speed = walkSpeed;
                    int roll = Random.Range(0, rooms.Length);
                    roomState = rooms[roll];
                    hasDestination = agent.SetDestination(GetRandomPositionForRoom(roomState));
                }
                else if (!agent.pathPending &&
                        agent.remainingDistance <= agent.stoppingDistance)
                {
                    hasDestination = false;
                    monsterState = MonsterState.Idle;
                }

                break;
        }

    }

    Vector3 GetRandomPositionForRoom(RoomZone room)
    {
        switch (room)
        {
            case RoomZone.Bathroom1:
                return choosePos(bathroom1);

            case RoomZone.Bathroom2:
                return choosePos(bathroom2);

            case RoomZone.Bedroom1:
                return choosePos(bedroom1);

            case RoomZone.Bedroom2:
                return choosePos(bedroom2);

            case RoomZone.DiningRoom:
                return choosePos(diningroom);

            case RoomZone.LivingRoom:
                return choosePos(livingroom);

            case RoomZone.Kitchen:
                return choosePos(kitchen);
                
            case RoomZone.Hallway:
                return choosePos(hallway);
        }

        return transform.position;
    }

    Vector3 choosePos(Transform[] zones)
    {
        int index = Random.Range(0, zones.Length);

        Vector3 center = zones[index].position;
        Vector3 size = zones[index].localScale;

        float randomX = Random.Range(-size.x / 2f, size.x / 2f);
        float randomZ = Random.Range(-size.z / 2f, size.z / 2f);

        return new Vector3(
            center.x + randomX,
            center.y,
            center.z + randomZ
        );
    }

    public Vector3 getMosterLoc()
    {
        return transform.position;
    }

    public void MonsterStall(float duration)
    {
        if (pauseCoroutine != null)
        {
            StopCoroutine(pauseCoroutine);
        }

        pauseCoroutine = StartCoroutine(MonsterIdle(duration));
    }

    //melissa added this
    public void MonsterResume(){
        if (pauseCoroutine == null) return; 

        StopCoroutine(pauseCoroutine);
        pauseCoroutine = null;
        agent.isStopped = false;
        monsterState = MonsterState.Walk;
    }

    private IEnumerator MonsterIdle(float duration)
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        //yield return new WaitForSeconds(duration);
        float timer = 0f;

        while (timer < duration)
        {
            if (!PauseController.IsGamePaused)
            {
                timer += Time.deltaTime;
            }

            yield return null;
        }

        pauseCoroutine = null;
        monsterState = MonsterState.Walk;
    }

}