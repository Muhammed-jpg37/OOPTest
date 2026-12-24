using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Text healthText;
    [SerializeField] private Text weaponText;
    [SerializeField] private Text messageText;

    private void Update()
    {
        healthText.text = "Health: " + player.Health + " / " + player.MaximumHealth;
        weaponText.text = "Weapon: " + player.EquippedWeapon.Describe();
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
    }
}
