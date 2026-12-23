public class Enemy : Interactable
{
    private void Reset()
    {
        Amount = 30;
    }

    public override string Describe()
    {
        return "Enemy: " + base.Describe();
    }

    // The player's weapon blocks part of the attack.
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(Amount - player.EquippedWeapon.Damage);
    }
}
