using System.Collections.Generic;
using UnityEngine;

public class RammasserArgent : MonoBehaviour
{
    [Header("Paramètres Rammasser Argent")]
    public int valeurpileArgent = 30;

    private GestionJeu gestionJeu;
    void Start()
    {
        gestionJeu = Object.FindFirstObjectByType<GestionJeu>();
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        gestionJeu.AjouterArgent(valeurpileArgent);
    //        Destroy(gameObject);
    //    }
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    // Vérifie si c’est le joueur (avec son nom exact "PlayerCapsule")
    //    if (other.transform.name == "Player")
    //    {
    //        gestionJeuAfficherIndications("Appuyez sur la touche x pour rammasser l'argent");
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.transform.name == "Player")
    //    {
    //        gestionJeu.CacherIndications();
    //    }
    //}



  
    //public void PickupItemsWithinRange()
    //{
    //    foreach (PickUpItem item in itemsInRange)
    //        item.PickUp();
    //    itemsInRange.Clear();
    //}
    //public void AddItemInRange(PickUpItem item)
    //{
    //    if (!itemsInRange.Contains(item))
    //        itemsInRange.Add(item);
    //}
    //public void RemoveItemInRange(PickUpItem item)
    //{
    //    if (itemsInRange.Contains(item))
    //        itemsInRange.Remove(item);
    //}

    //public void Pickup()
    //{
    //    gestionJeu.AjouterArgent(valeurpileArgent);
    //    sonGuerir.Play();
    //    Destroy(gameObject, 0.3f);
    //    pickup.SetPickupAllowed(false);
    //}


}
