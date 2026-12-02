using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public PlayerHealth playerHealth; //define player health
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // A prefab can't link to the Player in the Inspector, so find it when the game starts
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && (playerHealth.health != 100)) //If Player touches Potion without 100 HP,
        {
            playerHealth.health += 10; //add 10 health
            Destroy(gameObject); //Destroy that Potion
        }
    }
}
