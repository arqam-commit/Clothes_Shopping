using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ClothRackUIManager : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private GameObject infoPanelRoot;
    [SerializeField] private TextMeshProUGUI panelTitle;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button viewClothesButton;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject itemRowPrefab;

    private ClothRack currentRack;
    private bool isInfoPanelOpen = false;
    private MonoBehaviour playerMovement;
    private MonoBehaviour playerInput;

    public bool IsInfoPanelOpen => isInfoPanelOpen;

    private void Start()
    {
        // Hide panels at start
        if (promptRoot != null)
            promptRoot.SetActive(false);
        if (infoPanelRoot != null)
            infoPanelRoot.SetActive(false);

        // Setup close button with EventTrigger
        SetupButton(closeButton, OnClosePanel);

        // Setup view clothes button with EventTrigger
        SetupButton(viewClothesButton, OnViewClothes);

        // Find player scripts
        FindPlayerScripts();
    }

    private void SetupButton(Button button, System.Action action)
    {
        if (button == null) return;

        // Clear and add onClick listener
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => action());

        // Add EventTrigger as backup
        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();

        trigger.triggers.Clear();

        EventTrigger.Entry clickEntry = new EventTrigger.Entry();
        clickEntry.eventID = EventTriggerType.PointerClick;
        clickEntry.callback.AddListener((data) => { action(); });
        trigger.triggers.Add(clickEntry);

        Debug.Log($"Button setup complete: {button.gameObject.name}");
    }

    private void FindPlayerScripts()
    {
        MonoBehaviour[] allScripts = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (var script in allScripts)
        {
            if (script.GetType().Name == "ThirdPersonController")
                playerMovement = script;
            if (script.GetType().Name == "StarterAssetsInputs")
                playerInput = script;
        }

        Debug.Log($"Player movement found: {playerMovement != null}");
        Debug.Log($"Player input found: {playerInput != null}");
    }

    private void Update()
    {
        if (!isInfoPanelOpen) return;

        // R key to view clothes
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("R key pressed - viewing clothes");
            OnViewClothes();
            return;
        }

        // Escape key to close
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape pressed - closing panel");
            OnClosePanel();
            return;
        }

        // Manual mouse click detection
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log($"Mouse clicked at: {Input.mousePosition}");

            // Check Close button
            if (closeButton != null)
            {
                RectTransform rt = closeButton.GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                {
                    Debug.Log("Close button area clicked!");
                    OnClosePanel();
                    return;
                }
            }

            // Check View Clothes button
            if (viewClothesButton != null)
            {
                RectTransform rt = viewClothesButton.GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                {
                    Debug.Log("View Clothes button area clicked!");
                    OnViewClothes();
                    return;
                }
            }
        }
    }

    private void OnViewClothes()
    {
        if (currentRack == null)
        {
            Debug.LogError("No rack assigned!");
            return;
        }

        Debug.Log($"Viewing clothes on: {currentRack.RackLabel}");

        // Clear and repopulate items
        ClearItemList();
        PopulateItemList(currentRack);
    }

    public void ShowPrompt(ClothRack rack)
    {
        currentRack = rack;
        if (promptRoot != null)
            promptRoot.SetActive(true);
        if (promptText != null && rack != null)
            promptText.text = $"Press F to view {rack.RackLabel}";
    }

    public void HidePrompt()
    {
        if (promptRoot != null)
            promptRoot.SetActive(false);
    }

    public void ShowInfoPanel(ClothRack rack)
    {
        currentRack = rack;
        isInfoPanelOpen = true;

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable player scripts
        if (playerMovement != null)
            playerMovement.enabled = false;
        if (playerInput != null)
            playerInput.enabled = false;

        if (infoPanelRoot != null)
            infoPanelRoot.SetActive(true);

        if (panelTitle != null && rack != null)
            panelTitle.text = rack.RackLabel;

        // Auto-populate when panel opens
        ClearItemList();
        PopulateItemList(rack);

        Debug.Log("InfoPanel opened!");
    }

    private void PopulateItemList(ClothRack rack)
    {
        if (rack == null || itemRowPrefab == null || itemContainer == null)
        {
            Debug.LogError("Missing rack, prefab or container!");
            return;
        }

        var clothes = rack.GetClothes();
        if (clothes == null || clothes.Count == 0)
        {
            Debug.LogWarning("No clothes found!");
            return;
        }

        foreach (var clothing in clothes)
        {
            GameObject rowInstance = Instantiate(itemRowPrefab, itemContainer);
            TextMeshProUGUI[] textFields = rowInstance.GetComponentsInChildren<TextMeshProUGUI>();

            if (textFields.Length >= 5)
            {
                textFields[0].text = clothing.Name ?? "N/A";
                textFields[1].text = clothing.Brand ?? "N/A";
                textFields[2].text = clothing.Category ?? "N/A";
                textFields[3].text = clothing.SizeColor ?? "N/A";
                textFields[4].text = "$" + clothing.Price.ToString("F2");
            }
        }

        Debug.Log($"Populated {clothes.Count} items!");
    }

    private void ClearItemList()
    {
        if (itemContainer == null) return;

        for (int i = itemContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(itemContainer.GetChild(i).gameObject);
        }
    }

    public void OnClosePanel()
    {
        isInfoPanelOpen = false;

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Re-enable player scripts
        if (playerMovement != null)
            playerMovement.enabled = true;
        if (playerInput != null)
            playerInput.enabled = true;

        if (infoPanelRoot != null)
            infoPanelRoot.SetActive(false);

        Debug.Log("InfoPanel closed!");
    }
}