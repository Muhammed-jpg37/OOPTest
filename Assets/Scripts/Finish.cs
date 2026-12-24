using UnityEngine;

public class Finish : Interactable
{
    [SerializeField] private Level level;

    public override string Describe()
    {
        return "Finish: " + name;
    }

    protected override bool CanApply(PlayerController player)
    {
        return player.IsAlive;
    }

    protected override void Apply(PlayerController player)
    {
        level.End("You win!");
    }
}
