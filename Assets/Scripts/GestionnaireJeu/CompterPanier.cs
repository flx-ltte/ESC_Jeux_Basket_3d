using TMPro;
using UnityEngine;

public class CompterPanier : MonoBehaviour
{
    [Header("Paramètres Panier")]
    public int multiplicateurPanier = 5;
    public TextMeshProUGUI texteMultiplicateur;

    private void Start()
    {
        texteMultiplicateur.text = "X" + multiplicateurPanier.ToString();
    }


    private void OnTriggerEnter(Collider other)
    {
        GestionJeu gestionJeu = Object.FindFirstObjectByType<GestionJeu>();

        int argent = 0;
        
        if (other.CompareTag("ballon"))
        {
            argent = gestionJeu.valeurBallonBase * multiplicateurPanier;
            gestionJeu.nbBallonsBase--;
        }
        else if (other.CompareTag("BallonSuper"))
        {
            argent = gestionJeu.valeurBallonSuper * multiplicateurPanier;
            gestionJeu.nbBallonsSuper--;
        }
        else if (other.CompareTag("BallonMega"))
        {
            argent = gestionJeu.valeurBallonMega * multiplicateurPanier;
            gestionJeu.nbBallonsMega--;
        }

        gestionJeu.AjouterArgent(argent);

    }
}

