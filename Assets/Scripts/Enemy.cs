using UnityEngine;

public class Enemy : Interactable, IDamageable
{
    [SerializeField] private int startingHealth = 20;

    private int health;

    public int Health
    {
        get { return health; }
        set { health = Mathf.Max(0, value); }
    }

    private void Reset()
    {
        Amount = 30;
    }

    private void Awake()
    {
        Health = startingHealth;
    }

    public override string Describe()
    {
        return "Enemy: " + base.Describe();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Health -= amount;
        Debug.Log(name + " health: " + Health);

        if (Health == 0)
        {
            Destroy(gameObject);
            return;
        }

        // A hurt enemy looks faded.
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Color color = sprite.color;
        color.a = (float)Health / startingHealth;
        sprite.color = color;
    }

    // The player's weapon blocks part of the attack.
    protected override void Apply(PlayerController player)
    {
        player.TakeDamage(Amount - player.EquippedWeapon.Damage);
    }
}
