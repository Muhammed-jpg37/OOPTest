using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int restoreAmount = 25;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || !player.IsAlive)
        {
            return;
        }

        int previousHealth = player.Health;
        player.RestoreHealth(restoreAmount);

        if (player.Health > previousHealth)
        {
            Destroy(gameObject);
        }
    }
}
