
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public TMP_Text healthText;
    public Image healthBar;   // Red Filling
    // Start is called once before the first execution of Update after the
void Start()
    {
        healthText.text = "Health: " + health;
    }
    // Update is called once per frame
    void Update()
    {
        healthText.text = "Health: " + health;
        healthBar.fillAmount = health / 100f;   // full bar is 100 HP
    }
}
