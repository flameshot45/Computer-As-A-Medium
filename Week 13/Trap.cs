
using UnityEngine;
public class Trap : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Animator animator;   // the spikes' Animator
    // Start is called once before the first execution of Update after the  MonoBehaviour is created
void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth.health -= 10;
            animator.SetTrigger("activate");  // When Player Steps on plate spikes Appear
        }
    }
}
