public class DamageHazard : Interactable
{
    public override string Describe()
    {
        return "Trap: " + base.Describe();
    }

    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(Amount);
    }
}
