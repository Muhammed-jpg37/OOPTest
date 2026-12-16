public class DamageHazard : Interactable
{
    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
        player.TakeDamage(amount);
    }
}
