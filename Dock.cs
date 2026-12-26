
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Dock : MonoBehaviour
{
    public string sceneToLoad;

    private bool isTransitioning = false;
    private bool objectInRange = false;

    [SerializeField] private GameObject interactionIcon;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (IsValidObject(collision))
        {
            objectInRange = true;

            if (interactionIcon != null)
                interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (IsValidObject(collision))
        {
            objectInRange = false;

            if (interactionIcon != null)
                interactionIcon.SetActive(false);
        }
    }

    private bool IsValidObject(Collider2D collision)
    {
        return collision.CompareTag("Player") ||
               collision.CompareTag("Boat") ||
               collision.transform.root.CompareTag("Player") ||
               collision.transform.root.CompareTag("Boat");
    }

    private void Update()
    {
        if (!objectInRange || isTransitioning)
            return;

        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (SaveController.Instance == null)
        {
            Debug.LogError("SaveController not found!");
            return;
        }

        isTransitioning = true;

        Debug.Log("Dock interaction triggered!");

        if (sceneToLoad == "IslandGenoa")
        {
            Debug.Log("Returning to island and restoring island state...");

            SaveController.Instance.ReturnToIsland();
        }
       else
{
    Debug.Log("Saving island state and loading boat...");

    SaveController.Instance.SaveGame();

    PlayerPrefs.SetInt("SpawnBoatAtDock", 1);
    SceneManager.LoadScene(sceneToLoad);
}
    }
}