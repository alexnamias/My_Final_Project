using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int Health = 3;
    [SerializeField]private ParticleSystem DMParticles;
    private ParticleSystem DPInstance;

    public void TakeDamage(int Damage)
    {
        Health -= Damage;
        SpawnDamageParticles();

        if (Health <= 0)
        {
            Destroy(gameObject);
        }    
    }
     private void SpawnDamageParticles()
    {
        DPInstance = Instantiate(DMParticles, transform.position, Quaternion.identity);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
