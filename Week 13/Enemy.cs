using UnityEngine;
public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public Animator animator;        // the Orc's Animator
    private bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Updates Once per Frame.
    void Update()
    {
        Death();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
            animator.SetTrigger("hurt");   // play the hurt animation
        }
        if (other.CompareTag("Bullet"))
        {
            enemyHealth -= 10;          // bullet does 10 damage
            Destroy(other.gameObject);  // destroys the bullet 
            animator.SetTrigger("hurt");   // play the hurt animation
        }
    }
    void Death()
    {
        if (enemyHealth <= 0 && isDead == false)
        {
            isDead = true;
            animator.SetBool("dead", true);  // play the death animation
            Destroy(gameObject, 0.5f);       // remove the Orc after the animation
        }
    }
}
