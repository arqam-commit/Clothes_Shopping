using TMPro;
using UnityEngine;

public class ShopNameController : MonoBehaviour
{
    public TMP_Text shopNameText;

    public void SetShopName(string newName)
    {
        shopNameText.text = newName;
    }
}