using UnityEngine;

public class HealthPack : MonoBehaviour
{
    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerHealth.health == 100)
            {

            }
            else
            {
                playerHealth.health += 10;

                if (playerHealth.health > 100)
                {
                    playerHealth.health = 100;
                }
            }
            Destroy(gameObject);
        }
    }
}
