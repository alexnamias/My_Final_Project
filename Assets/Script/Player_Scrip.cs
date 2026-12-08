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
    public ParticleSystem PS;
    public AudioSource AS;
    public PlayerSound PSC;
    public float Speed = 5;
    public float Jump_Force = 10;
    public float Gravity = 3;
    public bool OnGround = false;
    public List<GameObject> Touching;
    public int Direction = 1;
    public float TD = 3;
    public float MTD = 5;
    public float Charge_Time = 1;
    public float Current_Charge = 0;
    private bool Charging = false;
    private Animator An;

    public Collider2D AttackHitbox;
    public int AttackDamage = 1;
    private bool Attacking = false;

    public Attack_Script Hitbox;
    public static string LastLevel;

    public GameObject TeleportPreview;
    private bool IsTeleporting = false;
    private Vector3 TeleportPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB.gravityScale = Gravity;

        CheckFlip();

        An = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {

        An.SetFloat("Horizontal", Mathf.Abs(RB.linearVelocity.x));
        An.SetBool("IsGround", OnGround);
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
            Direction = 1;
            //PS.Emit(5);
        }

        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
            Direction = -1;
            //PS.Emit(5);
        }

        else
        {
            vel.x = 0;
        }

        CheckFlip();

        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            vel.y = Jump_Force;
            //PS.Emit(5);
            //AS.PlayOneShot(JumpS)
            An.SetTrigger("Jump");
        }

        RB.linearVelocity = vel;
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            IsTeleporting = true;
            TeleportPreview.SetActive(true);
        }
        
        if (IsTeleporting)
        {
            TeleportPosition = transform.position + new Vector3(TD * Direction, 0, 0);

            TeleportPreview.transform.position = TeleportPosition;

        }

        if(Keyboard.current.tKey.wasReleasedThisFrame && IsTeleporting)
        {
            //Charging = true;
            transform.position = TeleportPosition;

            TeleportPreview.SetActive(false);

            IsTeleporting = false;
        }

        if (Keyboard.current.kKey.wasPressedThisFrame && !Attacking)
        {
            Attacking = true;
            Hitbox.ResetHits();
            An.SetTrigger("Attack");
            //PSC.PlayJump();

        }  
        
        
    }

    public bool CanJump()
    {
        if (Touching.Count > 0) return true;
        else return false;
        //return OnGround;
        //An.SetTrigger("Jump");
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        //

        if (!Touching.Contains(other.gameObject)) Touching.Add(other.gameObject);
        
        OnGround = true;
        

        //An.SetTrigger("Jump");
        if (other.gameObject.CompareTag("Hazard"))
        {
            //Run your 'you lose' function!
            Die();
        }

        if (other.gameObject.CompareTag("Win"))
        {
            Win();
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        //
        Touching.Remove(other.gameObject);
        OnGround = false;
        PSC.PlayJump();

        //An.SetTrigger("Jump");
    }

    void CheckFlip()
    {
        transform.localScale = new Vector3(Direction, 1, 1);
    }

    public void EnableAttackHitBox()
    {
        //AttackHitbox.enabled = true;
        Debug.Log("Player: Activando hitbox");
        Hitbox.EnableHitBox();
    }

    public void DisableAttackHitBox()
    {
        //AttackHitbox.enabled = false;
        Debug.Log("Player: Desactivando hitbox");
        Hitbox.DisableHitbox();
    }

    public void FinishAttack()
    {
        //AttackHitbox.enabled = false;
        Debug.Log("PLAYER: FinishAttack ejecutado");
        Hitbox.DisableHitbox();
        Attacking = false;
    }

    public void Die()
    {
        LastLevel = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("Game Over");
    }

    public void Win()
    {
        SceneManager.LoadScene("Win");
    }
}

