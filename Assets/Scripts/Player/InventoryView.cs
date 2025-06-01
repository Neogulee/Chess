using TMPro;
using UnityEngine;


public class InventoryView : MonoBehaviour
{
    TextMeshProUGUI text;
    void Awake()
    {
        Locator.inventory.on_balance_changed += on_balance_changed;
        text = GetComponent<TextMeshProUGUI>();
        on_balance_changed();
    }

    void on_balance_changed()
    {
        text.text = Locator.inventory.balance.ToString();
    }
}