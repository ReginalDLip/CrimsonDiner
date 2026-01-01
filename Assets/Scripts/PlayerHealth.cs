using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("ADUH! Sisa Darah: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("GAME OVER");
            // Restart level saat mati
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}