using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChatBoxManager : MonoBehaviour
{
    [SerializeField]
    protected TMP_InputField inputField;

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
        InitInputField();
    }

    void InitInputField()
    {
        if (inputField != null) return;

        inputField = transform.GetComponentInChildren<TMP_InputField>();
        Debug.Log("ChatBoxManager: InitInputField", gameObject);
    }
}
