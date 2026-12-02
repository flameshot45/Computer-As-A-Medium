using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Animator playerAnimator;  // the Soldier's Animator
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Updates Once Per Frame.
    void Update()
    {
        Shoot();
    }
    void Shoot()
    {
        // Pressing Space Shoots Arrows, Used to be Magical Bullets.
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            playerAnimator.SetTrigger("Shoot"); // Triggers Soldiers Bow shot.
        }
    }
}
