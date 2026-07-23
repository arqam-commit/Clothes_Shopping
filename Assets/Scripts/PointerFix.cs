using UnityEngine;
using UnityEngine.UI;

public class PointerFix : MonoBehaviour
{
    private void Start()
    {
        // Fix 1: Disable raycast on non-interactive images
        Image[] allImages = FindObjectsByType<Image>(FindObjectsSortMode.None);
        foreach (Image img in allImages)
        {
            // Only keep raycast on actual buttons
            Button btn = img.GetComponent<Button>();
            ScrollRect scroll = img.GetComponent<ScrollRect>();
            if (btn == null && scroll == null)
            {
                img.raycastTarget = false;
            }
        }

        Debug.Log("PointerFix: Disabled raycast targets on non-interactive images.");
    }
}