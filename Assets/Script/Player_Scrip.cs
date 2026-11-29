using JetBrains.Annotations;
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
    public Collider2D Coll;
    //public ParticleSystem PS;
    //public AudioSource AS;
    public float Speed = 5;
    public float Jump_Force = 10;
    public float Gravity = 3;
    public bool OnGround = false;
    public List<GameObject> Touching;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB.gravityScale = Gravity;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
        }

        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
        }

        else
        {
            vel.x = 0;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            vel.y = Jump_Force;
            //PS.Emit(5);
            //AS.PlayOneShot(JumpS)
        }

        RB.linearVelocity = vel;

        
    }

    public bool CanJump()
    {
        if (Touching.Count > 0) return true;
        else return false;
        //return OnGround;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //OnGround = true;

        if (!Touching.Contains(other.gameObject)) Touching.Add(other.gameObject);
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        //OnGround = false;
        Touching.Remove(other.gameObject);
    }
}

