using UnityEngine;
using UnityEngine.Events;

public class PickUpItem : MonoBehaviour
{
    public AudioSource sonArgent;
    private GererUI _gererUI;
    private GestionJeu _gestionJeu;
    private GameObject _joueur;
    private Pickup _pickup;
    [SerializeField] UnityEvent onPickUp;
    [SerializeField] InventoryItem inviItem;
    void Start()
    {
        _gererUI = Object.FindFirstObjectByType< GererUI>();
        _gestionJeu = Object.FindFirstObjectByType<GestionJeu>();
        _joueur = GameObject.FindGameObjectWithTag("Player");
        _pickup = _joueur.GetComponent<Pickup>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _gererUI.AfficherInfo($"Appuyez sur la touche X pour ramasser l'objet : {inviItem.itemName}");
            _pickup.AddItemInRange(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _gererUI.CacherInfo();
            _pickup.RemoveItemInRange(this);
        }
    }

    public void PickUp()
    {
        if (inviItem.canBeStored)
        {
            //Ajouter a l'inventaire
        }
        else
        {
            onPickUp.Invoke();
        }
        _gererUI.AfficherInfo($"{inviItem.description}", 2);
        gameObject.SetActive(false);
    }
}
