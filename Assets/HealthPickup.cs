public class HealthPickup : Interactable
{
    private void Reset()
    {
        amount = 25;
    }

    protected override bool CanApply(PlayerController player)
    {
        return player.IsAlive && player.Health < player.MaximumHealth;
    }

    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.RestoreHealth(amount);
    }
}
