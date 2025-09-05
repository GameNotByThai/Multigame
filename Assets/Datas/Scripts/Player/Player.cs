using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    protected PlayerMovement playerMovenent;

    [SerializeField]
    protected InputActionAsset inputActions;

    //[SerializeField]
    //protected 

    public InputActionAsset InputActions => inputActions;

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
        InitPlayerMovement();
        InitInputActionAsset();
    }

    void InitPlayerMovement()
    {
        if (playerMovenent != null) return;
        
        playerMovenent = transform.GetComponentInChildren<PlayerMovement>();
        Debug.Log("Player: InitPlayerMovement", gameObject);
    }

    void InitInputActionAsset()
    {
        if (inputActions != null) return;

        inputActions = transform.GetComponent<PlayerInput>().actions;
        Debug.Log("Player: InitInputActionAsset", gameObject);
    }
}
