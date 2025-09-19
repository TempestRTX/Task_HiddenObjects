using System;
using UnityEngine;
/// <summary>
/// This Parent class will be in herited by all screen scripts
/// to  ensure game manager is decoupled from unity UI elements
/// </summary>
public class GameScreenManager : MonoBehaviour
{
    protected GameManager gameManager;
    protected EventManager eventManager;

    private void Start()
    {
        InitManager();
    }

    protected virtual void InitManager()
    {
        gameManager= GameManager.Instance;
        eventManager = EventManager.Instance;
    }
    
}
