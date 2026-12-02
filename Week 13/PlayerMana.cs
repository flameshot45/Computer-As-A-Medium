using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMana : MonoBehaviour
{
    public int mana = 100;
    public TextMeshProUGUI manaText;
    public Image manaBar;            // Blue Filling
    public Animator animator;        // Sword Animator
    public Animator playerAnimator;  // Soldier Animator

    void Update()
    {
        // Mana Text Just Below Hp
        manaText.text = "Mana: " + mana;
        manaBar.fillAmount = mana / 100f;   // full bar is  100 Mana or Energy

        //  R Should  cast Animation
        if (Keyboard.current.rKey.wasPressedThisFrame && mana >= 10)
        {
            animator.SetTrigger("Cast");
            playerAnimator.SetTrigger("Cast"); // Soldier attacks
            mana -= 10;
        }
    }
}
