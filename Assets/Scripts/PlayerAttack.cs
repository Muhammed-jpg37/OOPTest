using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sword;
    [SerializeField] private float reach = 1.2f;
    [SerializeField] private Vector2 hitSize = new Vector2(1.5f, 1.6f);
    [SerializeField] private float swingTime = 0.15f;
    [SerializeField] private float cooldown = 0.4f;

    private PlayerController player;
    private float lastSwingTime = float.NegativeInfinity;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        bool pressed = Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0);
        if (pressed && player.enabled && Time.time >= lastSwingTime + cooldown)
        {
            Swing();
        }

        sword.enabled = Time.time < lastSwingTime + swingTime;
    }

    private void Swing()
    {
        lastSwingTime = Time.time;
        Vector3 offset = Vector3.right * (player.FacingDirection * reach);
        sword.transform.localPosition = offset;

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position + offset, hitSize, 0f);
        foreach (Collider2D hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();
            if (target != null && !ReferenceEquals(target, player))
            {
                target.TakeDamage(player.EquippedWeapon.Damage);
            }
        }
    }
}
