using UnityEngine;

public class InteractionZone : MonoBehaviour
{
    [SerializeField] private GameObject promptUI;
    [SerializeField] private KeyCode interactionKey = KeyCode.F;
    [SerializeField] private ClothRack associatedRack;

    private bool playerInZone = false;
    private ClothRackUIManager uiManager;

    private void Start()
    {
        uiManager = FindAnyObjectByType<ClothRackUIManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            ShowPrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            HidePrompt();
        }
    }

    private void Update()
    {
        // If player is in zone and presses F, show the info panel
        if (playerInZone && Input.GetKeyDown(interactionKey))
        {
            OnInteract();
        }
    }

    private void ShowPrompt()
    {
        if (promptUI != null)
        {
            promptUI.SetActive(true);
        }
    }

    private void HidePrompt()
    {
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void OnInteract()
    {
        Debug.Log("Player pressed F near rack: " + associatedRack.gameObject.name);

        if (uiManager != null && associatedRack != null)
        {
            uiManager.ShowInfoPanel(associatedRack);
        }
        else
        {
            Debug.LogError("UIManager or Rack is null!");
        }
    }
}