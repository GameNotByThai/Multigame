using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManger : MonoBehaviour
{
    [SerializeField]
    protected ChatBoxManager chatBoxManager;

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
        InitChatBoxManager();
    }

    void InitChatBoxManager()
    {
        if (chatBoxManager !=  null) return;

        chatBoxManager = transform.GetChild(0).GetComponentInChildren<ChatBoxManager>();
        Debug.Log("UIManager: InitChatBoxManager", gameObject);
    }
}
