using UnityEngine;
using UnityEngine.InputSystem;

public class GererCinematique : MonoBehaviour
{
    public GameObject cinematique;
    public GameObject inventaire;
    public PlayerInput inputActionJoueur;
    public GameObject cameraPrincipal;

    private bool cinematiqueEnCours = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !cinematiqueEnCours)
        {
            cinematiqueEnCours = true;
            cinematique.SetActive(true);
            inventaire.SetActive(false);
            inputActionJoueur.enabled = false;
            cameraPrincipal.SetActive(false);

            StartCoroutine(FinCinematiqueApresTemps(29f));
        }
    }

    private System.Collections.IEnumerator FinCinematiqueApresTemps(float temps)
    {
        yield return new WaitForSeconds(temps);

        cinematique.SetActive(false);
        inventaire.SetActive(true);
        inputActionJoueur.enabled = true;
        cinematiqueEnCours = false;
        cameraPrincipal.SetActive(true);
    }
}