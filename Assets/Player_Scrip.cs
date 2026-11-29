using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player_Scrip : MonoBehaviour
{

    public Rigidbody2D RB;

    public float Speed = 5;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 vel = new Vector2(RB.linearVelocity.x, RB.linearVelocity.y);

        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            vel.y = Speed;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            vel.y = -Speed;
        }

        RB.linearVelocity = vel;
    }
}
