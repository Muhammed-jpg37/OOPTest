using UnityEngine;

// Amount is the damage of the new weapon.
public class WeaponPickup : Interactable
{
    [SerializeField] private string weaponName = "Iron Sword";

    public override string Describe()
    {
        return "Weapon: " + base.Describe();
    }

    protected override void Apply(PlayerController player)
    {
        player.EquippedWeapon = new Weapon(weaponName, Amount);
    }
}
