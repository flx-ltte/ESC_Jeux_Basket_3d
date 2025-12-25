using UnityEngine;

public class Teleportation : MonoBehaviour
{
    [Header("Paramètres")]
    public GameObject joueur;                 // <- référence du joueur complet
    public Transform pointDeTeleportation;    // destination

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // On désactive un éventuel CharacterController
            CharacterController cc = joueur.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            // Téléportation du joueur
            joueur.transform.SetPositionAndRotation(
                pointDeTeleportation.position,
                pointDeTeleportation.rotation
            );

            // On réactive le CharacterController
            if (cc != null) cc.enabled = true;
        }
    }
}
