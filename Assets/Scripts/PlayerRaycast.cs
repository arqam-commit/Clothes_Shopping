using UnityEngine;

/// <summary>
/// Attach to the Player's Camera (or a child of the Player that faces forward).
/// Raycasts every frame; triggers ClothRack hover callbacks.
/// </summary>
public class PlayerRaycast : MonoBehaviour
{
    [Header("Ray Settings")]
    public float rayDistance    = 4f;          // max reach distance (metres)
    public LayerMask rackLayer  = ~0;          // set to your "ClothRack" layer in Inspector
    public bool  debugRay       = true;        // draws ray in Scene view

    private ClothRack _currentRack;
    private ClothRackUIManager _uiManager;

    void Start()
    {
        _uiManager = FindAnyObjectByType<ClothRackUIManager>();
    }

    void Update()
    {
        // Don't raycast while the info panel is open
        if (_uiManager != null && _uiManager.IsInfoPanelOpen)
            return;

        // Create the ray from camera forward
        Ray ray = new Ray(transform.position, transform.forward);

        if (debugRay)
            Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.cyan);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, rackLayer))
        {
            ClothRack rack = hit.collider.GetComponentInParent<ClothRack>();

            if (rack != null)
            {
                if (rack != _currentRack)
                {
                    // Left old rack
                    if (_currentRack != null)
                    {
                        // Optional: add hover exit logic here
                    }

                    // Enter new rack
                    _currentRack = rack;
                    // Optional: add hover enter logic here
                }
                // same rack – nothing to do
                return;
            }
        }

        // Nothing hit (or non-rack object)
        if (_currentRack != null)
        {
            // Optional: add hover exit logic here
            _currentRack = null;
        }
    }
}