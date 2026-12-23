using UnityEngine;

// Base class for everything in the level that affects the player on touch.
public abstract class Interactable : MonoBehaviour, IDescribable
{
    [SerializeField] protected int amount = 20;

    public int Amount
    {
        get { return amount; }
        set { amount = Mathf.Max(0, value); }
    }

    private void OnValidate()
    {
        Amount = amount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || !CanApply(player))
        {
            return;
        }

        Debug.Log("Touched: " + Describe());
        Apply(player);
        Destroy(gameObject);
    }

    public virtual string Describe()
    {
        return name + " (" + Amount + ")";
    }

    // Returning false leaves the object in the level.
    protected virtual bool CanApply(PlayerController player)
    {
        return true;
    }

    protected abstract void Apply(PlayerController player);
}
