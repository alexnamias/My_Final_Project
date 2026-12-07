using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int Health = 5;
    public float ITime = 1.5f;
    public TMP_Text HealthText;
    private float NextDamageT = 0;
    public static string LastLevel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHealthText();
    }

    public void TakeDamage(int Damage)
    {
        if (Time.time < NextDamageT) return;

        Health -= Damage;
        NextDamageT = Time.time + ITime;
        UpdateHealthText();

        if (Health <= 0)
        {
            LastLevel = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene("Game Over");
        }
    }

    // Update is called once per frame
    void UpdateHealthText()
    {
        HealthText.text = "Health: " + Health;
    }
}
