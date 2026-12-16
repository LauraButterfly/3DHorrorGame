using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Collections.Generic;
// Basic player movement
// Melissa & Laura coded


public class PlayerMovement : MonoBehaviour
{
    public float speed = 2f;
    public float rotationSpeed = 10f;
    public float jumpPower = 0.8f; // jump height in meters
    public float gravity = -20f;
    public float sprintSpeed = 4f;
    public float sprintTiming = .3f;
   
    public float verticalVelocity;


    public CharacterController controller;
    [SerializeField] private CinemachineInputAxisController[] lookController;
    public Transform cameraTransform;
    [SerializeField] private GameObject[] characters; // drag HelloKitty, Pochacco, Chococat, Pompompurin in here (same order as the cage)
    private Animator animator;
    private Vector2 moveInput;
    [SerializeField] private PlayerStamina stamina;


    //to have the sprint activate when w or arrow is pressed twice quickly
    private bool isSprinting;
    private bool wasPressed;
    private float lastForwardPressTime = -10f;


    private bool isHiding;
    private bool inPuzzle;
   
    void Awake() {
        //Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        controller = GetComponent<CharacterController>();
        //pick a random character as long as it is not in cage
        if (characters != null && characters.Length > 0){
            //at the start of a new game one random character is already locked in the cage
            if (GameController.startingCaged < 0 && characters.Length > 1)
                GameController.startingCaged = Random.Range(0, characters.Length);

            var available = new List<int>();
            for(int i = 0; i < characters.Length; i++){
                if(i != GameController.startingCaged && !GameController.caged.Contains(i)) available.Add(i);
            }

            if(available.Count == 0){
                for (int i = 0; i < characters.Length; i++)
                    if (i != GameController.startingCaged) available.Add(i);
            }

            int pick = available[Random.Range(0, available.Count)];
            GameController.currentCharacter = pick;
            for (int i = 0; i < characters.Length; i++)
                characters[i].SetActive(i == pick);
            animator = characters[pick].GetComponent<Animator>();
        }
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
        if (lookController == null || lookController.Length == 0)
            lookController = FindObjectsByType<CinemachineInputAxisController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }


    void Update(){
        //pause controller here
        foreach(var c in lookController)
            c.enabled = !PauseController.IsGamePaused;
        if (isHiding || PauseController.IsGamePaused || inPuzzle){
            return;
        }

        controller.enabled = !PauseController.IsGamePaused;

        //camera slows down without normalizing these values:
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();


        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x);


        //turn player to face the direction of movement
        if(moveDirection.sqrMagnitude > 0.01f){
            Quaternion roto = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, roto, rotationSpeed * Time.deltaTime);
        }


        //handle gravity
        if(controller.isGrounded && verticalVelocity < 0f){
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;


        //calculate correct velocity depending on where player is sprinting or not
        Vector3 velocity = moveDirection * speed;
        if(isSprinting && stamina.getStamina()){
            velocity = moveDirection * sprintSpeed;
        }


        velocity.y = verticalVelocity;
        CollisionFlags hits = controller.Move(velocity * Time.deltaTime);

        //head hit the ceiling: start falling right away instead of sticking to it
        if((hits & CollisionFlags.Above) != 0 && verticalVelocity > 0f){
            verticalVelocity = 0f;
        }


        //tell the animator how fast we move and if we're on the ground
        if (animator != null){
            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            animator.SetFloat("Speed", flat.magnitude, 0.1f, Time.deltaTime);
            animator.SetBool("Grounded", controller.isGrounded);
        }
    }


    public void Move(InputAction.CallbackContext context){
        Vector2 input = context.ReadValue<Vector2>();
        bool justPressed = input.sqrMagnitude > 0.25f;


        //double press move to activate sprint
        if(justPressed && !wasPressed && stamina.getStamina()){
            if(Time.time - lastForwardPressTime <= sprintTiming){
                //print("sprinting");
                isSprinting = true;
            }
            lastForwardPressTime = Time.time;
        }


        //once player lets go of w or arrow, stops sprinting
        if(!justPressed || !stamina.getStamina()){
            //print("no longer sprinting");
            isSprinting = false;
        }


        wasPressed = justPressed;
        moveInput = input;
    }


    //player jump
    public void Jump(InputAction.CallbackContext context){
        if(context.performed && controller.isGrounded && stamina.currentStamina >= stamina.jump){
            verticalVelocity = Mathf.Sqrt(jumpPower * -2f * gravity);
            stamina.Jump();
            if (animator != null) animator.SetTrigger("Jump");
       }
    }


    public bool getSprinting(){
        return isSprinting;
    }


    public bool getHiding(){
        return isHiding;
    }


    public void setHiding(bool status){
        isHiding = status;
    }

    public bool GetPuzzleStatus(){
        return inPuzzle;
    }

    public void SetPuzzleStatus(bool status){
        inPuzzle = status;
    }
}

