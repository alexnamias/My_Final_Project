using UnityEngine;

public class EnemyDM : MonoBehaviour
{
    public int Damage = 1;

    private void OnCollisionEnter2D(Collision2D other)
    {
        PlayerHealth Player = other.gameObject.GetComponentInParent<PlayerHealth>();

        if (Player != null)
        { 
            Player.TakeDamage(Damage);
        }

    }

   /* private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth Player = other.GetComponentInParent<PlayerHealth>();

        if (Player != null)
        {
            Player.TakeDamage(Damage);
        }
    }*/
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
