using UnityEngine;

[RequireComponent(typeof(ItemData))]
public class FlashlightItem : MonoBehaviour
{
    public void Interact()
    {
        ItemData itemData = GetComponent<ItemData>();
        
        if (PlayerEquipSystem.Instance != null)
        {
            PlayerEquipSystem.Instance.EquipFlashlight(itemData);
        }
    }
}