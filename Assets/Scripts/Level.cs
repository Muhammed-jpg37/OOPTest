using UnityEngine;

// Lists what is in the level when the game starts.
public class Level : MonoBehaviour
{
    private void Start()
    {
        Interactable[] interactables = FindObjectsByType<Interactable>();
        foreach (Interactable item in interactables)
        {
            Debug.Log(item.Describe());
        }
    }
}
