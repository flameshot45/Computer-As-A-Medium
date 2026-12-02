using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerAttack : MonoBehaviour
{
    public Animator animator;        // the Sword's Animator
    public Animator playerAnimator;  // the Soldier's Animator
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        Attack();
    }
    void Attack()
    {
        if (Keyboard.current.fKey.isPressed)
        {
            animator.SetBool("attack", true);
            playerAnimator.SetBool("attack", true); // Soldier sword slash
        }
        else
        {
            animator.SetBool("attack", false);
            playerAnimator.SetBool("attack", false);
        }
    }
}
