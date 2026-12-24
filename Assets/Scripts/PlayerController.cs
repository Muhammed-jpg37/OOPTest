using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 12f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.8f;
    [SerializeField] private int startingHealth = 100;
    [SerializeField] private int minimumHealth = 0;
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private string startingWeaponName = "Starter Sword";
    [SerializeField] private int startingWeaponDamage = 10;

    private int health;
    private Weapon equippedWeapon;
    private Rigidbody2D body;
    private ContactFilter2D groundFilter;
    private int facingDirection = 1;
    private float dashEndTime;
    private float nextDashTime;

    public int Health
    {
        get { return health; }
        set { health = Mathf.Clamp(value, minimumHealth, maximumHealth); }
    }

    // 1 is right, -1 is left.
    public int FacingDirection
    {
        get { return facingDirection; }
    }

    public int MaximumHealth
    {
        get { return maximumHealth; }
    }

    public bool IsAlive
    {
        get { return Health > minimumHealth; }
    }

    public Weapon EquippedWeapon
    {
        get { return equippedWeapon; }
        set
        {
            if (value != null)
            {
                equippedWeapon = value;
            }
        }
    }

    private void OnValidate()
    {
        maximumHealth = Mathf.Max(minimumHealth, maximumHealth);
        startingHealth = Mathf.Clamp(startingHealth, minimumHealth, maximumHealth);
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        // Only surfaces under the feet count as ground, not walls.
        groundFilter.SetNormalAngle(45f, 135f);

        Health = startingHealth;
        EquippedWeapon = new Weapon(startingWeaponName, startingWeaponDamage);
    }

    private void Update()
    {
        if (Time.time < dashEndTime)
        {
            body.linearVelocity = new Vector2(facingDirection * dashSpeed, 0f);
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        body.linearVelocityX = horizontal * speed;
        if (horizontal != 0f)
        {
            facingDirection = horizontal > 0f ? 1 : -1;
        }

        if (Input.GetButtonDown("Jump") && body.IsTouching(groundFilter))
        {
            body.linearVelocityY = jumpSpeed;
        }

        bool dashPressed = Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.LeftShift);
        if (dashPressed && Time.time >= nextDashTime)
        {
            Dash();
        }
    }

    private void Dash()
    {
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
    }

    private void OnDisable()
    {
        body.linearVelocityX = 0f;
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0 && IsAlive)
        {
            Health -= amount;
            Debug.Log("Health: " + Health);
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount > 0 && IsAlive)
        {
            Health += amount;
            Debug.Log("Health: " + Health);
        }
    }
}
