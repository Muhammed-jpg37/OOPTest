using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int startingHealth = 100;
    [SerializeField] private int minimumHealth = 0;
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private string startingWeaponName = "Starter Sword";
    [SerializeField] private int startingWeaponDamage = 10;

    private int health;
    private Weapon equippedWeapon;

    public int Health
    {
        get { return health; }
        set { health = Mathf.Clamp(value, minimumHealth, maximumHealth); }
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
    }

    private void OnValidate()
    {
        maximumHealth = Mathf.Max(minimumHealth, maximumHealth);
        startingHealth = Mathf.Clamp(startingHealth, minimumHealth, maximumHealth);
    }

    private void Start()
    {
        Health = startingHealth;
        equippedWeapon = new Weapon(startingWeaponName, startingWeaponDamage);
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 movement = new Vector3(horizontal, 0f, vertical).normalized;

        transform.Translate(movement * speed * Time.deltaTime, Space.World);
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
