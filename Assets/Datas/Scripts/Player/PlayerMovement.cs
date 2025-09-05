using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    protected Player player;

    [SerializeField]
    protected Rigidbody rb;

    [SerializeField]
    protected float moveSpeed = 100;

    [SerializeField]
    protected float rotateSpeed = 10;

    Vector2 moveDirection;
    InputActionReference moveActionRef;

    private void Reset()
    {
        Init();
    }

    private void Awake()
    {
        Init();
    }

    void Init()
    {
        InitPlayer();
        InitInputActions();
        InitRigidbody();
    }

    void InitPlayer()
    {
        if (this.player != null) return;

        player = transform.parent.GetComponent<Player>();
        Debug.Log("PlayerMovement: InitPlayer", gameObject);
    }

    void InitInputActions()
    {
        InitMoveAction();
    }

    void InitMoveAction()
    {
        InputAction moveAction = player.InputActions.FindAction("Move");
        if (moveAction == null)
            Debug.Log("Move action not found");

        moveActionRef = InputActionReference.Create(moveAction);
    }

    void InitRigidbody()
    {
        if (rb != null) return;

        rb = transform.parent.GetComponent<Rigidbody>();
        Debug.Log("PlayerMovement: InitRigidbody", gameObject);
    }

    private void Update()
    {
        moveDirection = moveActionRef.action.ReadValue<Vector2>();

        if (moveDirection != Vector2.zero)
        {
            Vector3 movementDirection = new Vector3(moveDirection.x, 0, moveDirection.y);

            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);

            transform.parent.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector3(moveDirection.x, 0, moveDirection.y) * moveSpeed * Time.fixedDeltaTime;
    }
}
