using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerSound : MonoBehaviour
{
    public AudioSource AS;
    public AudioClip Jump;
    public AudioClip Sound;
    public AudioClip Attack;


    public void PlayJump()
    {
        AS.PlayOneShot(Jump);
    }

    public void PlayAttack()
    {
        AS.PlayOneShot(Attack);
    }

    private void Start()
    {
        AS.clip = Sound;
        AS.Play();
    }    
}