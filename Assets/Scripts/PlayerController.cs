using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [Header("Params")]
    [SerializeField] private float speed;
    [SerializeField] private float MouseSens;

    [Header("Components")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject Head;

    private PlayerInput playerInput;

    private Vector3 gravity;

    private bool bWalking = false;
    private bool canMove = true;
    private bool blockLook = false;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        playerInput = new PlayerInput();

        gravity = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        AnimationWalk();
        GetPlayerInput();
        Movement();
        Look();
        ApplyGravity();
        //CheckWalking();
    }

    private void GetPlayerInput()
    {
        playerInput.movement.x = Input.GetAxis("Horizontal");
        playerInput.movement.y = Input.GetAxis("Vertical");

        playerInput.mouse.x = Input.GetAxis("Mouse X");
        playerInput.mouse.y = Input.GetAxis("Mouse Y");
    }
    public void Movement()
    {
        if (canMove)
        {
            Vector3 forwardMovement = transform.forward * playerInput.movement.y * speed * Time.deltaTime;
            Vector3 rightMovement = transform.right * playerInput.movement.x * speed * Time.deltaTime;

            characterController.Move(forwardMovement);
            characterController.Move(rightMovement);
        }
    }
    private IEnumerator PlayStep()
    {
        yield return new WaitForSeconds(0.1f);
        while (true)
        {
            SoundController.singletonSound.Play2DSongByIndex(0);
            yield return new WaitForSeconds(0.4f);
        }
    }

    public void ApplyGravity()
    {
        if (canMove)
        {
            if (characterController.isGrounded && gravity.y < 0)
            {
                gravity.y = 0;
            }

            gravity.y += Physics.gravity.y * Time.deltaTime * Time.deltaTime;

            characterController.Move(gravity);
        }
    }

    private void Look()
    {
        if(!blockLook)
        {
            transform.Rotate(0, playerInput.mouse.x * MouseSens, 0);
            Head.transform.Rotate(-playerInput.mouse.y * MouseSens, 0, 0);
        }
    }

    private void CheckWalking()
    {
        bWalking = playerInput.movement != Vector2.zero;
    }
    private void AnimationWalk()
    {
        animator.SetBool("Walk", playerInput.movement != Vector2.zero);
    }
    private void BlockMoveAndLook(bool canDo)
    {
        blockLook = canDo;
        canMove = canDo;
    }
}

[System.Serializable]
public class PlayerInput
{
    public Vector2 movement;
    public Vector2 mouse;
}
