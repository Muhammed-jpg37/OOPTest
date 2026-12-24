using UnityEngine;
using UnityEngine.SceneManagement;

// Lists what is in the level, and decides when the game is won or lost.
public class Level : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Hud hud;
    [SerializeField] private float fallLimit = -8f;
    [SerializeField] private float restartDelay = 2f;

    private bool ended;

    private void Start()
    {
        Interactable[] interactables = FindObjectsByType<Interactable>();
        foreach (Interactable item in interactables)
        {
            Debug.Log(item.Describe());
        }
    }

    private void Update()
    {
        if (!player.IsAlive || player.transform.position.y < fallLimit)
        {
            End("You died!");
        }
    }

    public void End(string message)
    {
        if (ended)
        {
            return;
        }

        ended = true;
        player.enabled = false;
        hud.ShowMessage(message);
        Invoke(nameof(Restart), restartDelay);
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
