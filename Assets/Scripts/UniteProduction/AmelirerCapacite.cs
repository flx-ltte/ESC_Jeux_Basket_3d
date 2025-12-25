using System;
using TMPro;
using UnityEngine;

public class AmelirerCapacite : MonoBehaviour
{
    [Header("Paramètres d'amélioration")]
    public GestionUniteProduction gestionUniteProduction;
    public GestionJeu gestionJeu;
    public int prixAmelioration = 10;
    public TextMeshProUGUI textPrix;

    void Start()
    {
        if (textPrix != null)
        {
            textPrix.text = prixAmelioration.ToString() + "$";
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (gestionUniteProduction != null)
            {
                if (traiterArgent())
                {
                    gestionUniteProduction.nbBallonMax += 10;
                    prixAmelioration *= 2;
                    textPrix.text = prixAmelioration.ToString() + "$";
                }
            }
        }
    }

    private bool traiterArgent()
    {
        bool estPayee = false;
        if (gestionJeu.argent >= prixAmelioration)
        {
            if(gestionUniteProduction.nbBallonMax <= 120)
            {
                gestionJeu.argent -= prixAmelioration;
                estPayee = true;
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
        return estPayee;
    }
}
