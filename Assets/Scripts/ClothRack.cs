using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ClothingItem
{
    public string Name = "Item";
    public string Brand = "Brand";
    public string Category = "Category";
    public string SizeColor = "Size";
    public float Price = 0f;
}

public class ClothRack : MonoBehaviour
{
    [SerializeField] private string rackLabel = "Clothing Rack";
    [SerializeField] private List<Renderer> glowRenderers = new List<Renderer>();
    [SerializeField] private List<ClothingItem> clothes = new List<ClothingItem>();

    private ClothRackUIManager uiManager;

    private void Start()
    {
        // Auto-detect glow renderers if empty
        if (glowRenderers.Count == 0)
        {
            glowRenderers.AddRange(GetComponentsInChildren<Renderer>());
        }

        // Find the UI manager in the scene
        uiManager = FindAnyObjectByType<ClothRackUIManager>();

        // Debug: Log the clothes count
        Debug.Log($"ClothRack '{rackLabel}' initialized with {clothes.Count} items");
        foreach (var item in clothes)
        {
            Debug.Log($"  - {item.Name} | {item.Brand} | {item.Category} | {item.SizeColor} | ${item.Price}");
        }
    }

    public string RackLabel
    {
        get { return rackLabel; }
    }

    public List<ClothingItem> GetClothes()
    {
        Debug.Log($"GetClothes called, returning {clothes.Count} items");
        return clothes;
    }

    public void OnRackInteracted()
    {
        Debug.Log($"OnRackInteracted called for {rackLabel}");

        if (uiManager != null)
        {
            uiManager.ShowInfoPanel(this);
        }
        else
        {
            Debug.LogError("ClothRack: UIManager is null!");
        }
    }

    // For glow effect when hovering
    public void SetGlowActive(bool active)
    {
        foreach (var renderer in glowRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = active;
            }
        }
    }

#if UNITY_EDITOR
    // Editor helper to add sample clothes
    [ContextMenu("Add Sample Clothes")]
    public void AddSampleClothes()
    {
        clothes.Clear();

        clothes.Add(new ClothingItem
        {
            Name = "Classic Tee",
            Brand = "Nike",
            Category = "Tops",
            SizeColor = "White-M",
            Price = 29.99f
        });

        clothes.Add(new ClothingItem
        {
            Name = "Slim Jeans",
            Brand = "Levi's",
            Category = "Denim",
            SizeColor = "Blue-32",
            Price = 79.99f
        });

        clothes.Add(new ClothingItem
        {
            Name = "Floral Dress",
            Brand = "Zara",
            Category = "Dresses",
            SizeColor = "Multi-S",
            Price = 89.99f
        });

        clothes.Add(new ClothingItem
        {
            Name = "Hoodie Basic",
            Brand = "Uniqlo",
            Category = "Hoodies",
            SizeColor = "Gray-L",
            Price = 49.99f
        });

        clothes.Add(new ClothingItem
        {
            Name = "Chino Pants",
            Brand = "Gap",
            Category = "Pants",
            SizeColor = "Khaki-34",
            Price = 59.99f
        });

        Debug.Log($"[ClothRack] Sample clothes added. Total: {clothes.Count} items");
    }
#endif
}