using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount = 20;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || !CanApply(player))
        {
            return;
        }

        Apply(player);
        Destroy(gameObject);
    }

    protected virtual bool CanApply(PlayerController player)
    {
        return true;
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log("Touched: " + name);
    }
}
