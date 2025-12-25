using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    private List<PickUpItem> itemsInRange = new List<PickUpItem>();
    public void PickupItemsWithinRange()
    {
        foreach (PickUpItem item in itemsInRange)
            item.PickUp();
        itemsInRange.Clear();
    }
    public void AddItemInRange(PickUpItem item)
    {
        if (!itemsInRange.Contains(item))
            itemsInRange.Add(item);
    }
    public void RemoveItemInRange(PickUpItem item)
    {
        if (itemsInRange.Contains(item))
            itemsInRange.Remove(item);
    }
 }

