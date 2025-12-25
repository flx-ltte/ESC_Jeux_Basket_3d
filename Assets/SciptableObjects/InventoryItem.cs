using UnityEngine;

[CreateAssetMenu]
public class InventoryItem : ScriptableObject
{
        public string itemName;
        [field: TextArea]
        public string description;
        public GameObject model;
        public Sprite icon;
        public bool canBeStored;
}
