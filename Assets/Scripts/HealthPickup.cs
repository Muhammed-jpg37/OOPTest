public class HealthPickup : Interactable
{
    private void Reset()
    {
        Amount = 25;
    }

    public override string Describe()
    {
        return "Heal: " + base.Describe();
    }

    // At full health the pickup stays for later.
    protected override bool CanApply(PlayerController player)
    {
        return player.IsAlive && player.Health < player.MaximumHealth;
    }

    protected override void Apply(PlayerController player)
    {
        player.RestoreHealth(Amount);
    }
}
