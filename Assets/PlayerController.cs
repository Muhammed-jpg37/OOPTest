using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private int startingHealth = 100;
    [SerializeField] private int minimumHealth = 0;
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private InputActionReference moveAction;

    private int health;

    public int Health
    {
        get { return health; }
        set
        {
            health = Mathf.Clamp(value, minimumHealth, maximumHealth);
        }
    }

    public bool IsAlive
    {
        get { return Health > minimumHealth; }
    }

    private void OnEnable()
    {
        if (moveAction == null || moveAction.action == null)
        {
            Debug.LogError("Assign the Player/Move input action to Player Controller.", this);
            return;
        }

        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Disable();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = startingHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (moveAction == null || moveAction.action == null)
        {
            return;
        }

        Vector2 input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
        Vector3 movement = new Vector3(input.x, 0f, input.y);

        transform.Translate(movement * speed * Time.deltaTime, Space.World);
    }
}
