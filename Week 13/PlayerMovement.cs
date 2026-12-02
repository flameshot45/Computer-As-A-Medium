using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;

    // The Soldier's sprite and Animator
    public SpriteRenderer spriteRenderer;
    public Animator playerAnimator;

    // The Weapon will move with the child(Player)
    public Transform weapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Updates Once per frame.
    void Update()
    {
        Movement();
    }
    void Movement()
    {
        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.flipX = true;                 // Soldier faces left
            weapon.eulerAngles = new Vector3(0, 0, 90);  // aim left
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            spriteRenderer.flipX = false;                // Soldier faces right
            weapon.eulerAngles = new Vector3(0, 0, -90); // aim right
        }
        else
        {
            speedX = 0;
        }
        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            weapon.eulerAngles = new Vector3(0, 0, 0);   // aim up
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            weapon.eulerAngles = new Vector3(0, 0, 180); // aim down
        }
        else
        {
            speedY = 0;
        }
        rb.linearVelocity = new Vector2(speedX, speedY);

        // Walking Animation, Character Idles when Not moving.
        if (speedX != 0 || speedY != 0)
        {
            playerAnimator.SetBool("isWalking", true);
        }
        else
        {
            playerAnimator.SetBool("isWalking", false);
        }
    }
}
