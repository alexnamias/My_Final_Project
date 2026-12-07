using System.Collections.Generic;
//using JetBrains.Annotations;
//using NUnit.Framework;
using UnityEngine;

public class Attack_Script : MonoBehaviour
{
   
    public int Damage = 1;
    private List<EnemyHealth> HitEnemies = new List<EnemyHealth>();
    private void Start()
    {
        GetComponent<Collider2D>().enabled = false;
    }
    public void ResetHits()
    {
        HitEnemies.Clear();
    }

    public void EnableHitBox()
    {
        GetComponent<Collider2D>().enabled = true;
    }

    public void DisableHitbox()
    {
        GetComponent<Collider2D>().enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //if (!other.CompareTag("Enemy")) return;
        Debug.Log("HITBOX: Toque Con" + other.name);

        EnemyHealth Enemy = other.GetComponentInParent<EnemyHealth>();

        //if (Enemy == null || HitEnemies.Contains(Enemy)) return;
        if (Enemy == null)
        {
            Debug.Log("No se encontro EnemyHealth");
            return;
            
        }

        if (HitEnemies.Contains(Enemy)) return;

        HitEnemies.Add(Enemy);

        Enemy.TakeDamage(Damage);
        Debug.Log("Enemigo recibio daño. Vida restante: " + Enemy.Health);
    }
}
   /*  Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
*/
