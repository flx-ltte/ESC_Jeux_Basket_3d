using TMPro;
using UnityEngine;

public class AmeliorerValeur : MonoBehaviour
{
    [Header("Paramètres d'amélioration")]
    public GestionJeu gestionJeu;
    public int prixAmelioration = 10;
    public TextMeshProUGUI textPrix;
    public int typeBallon; // 1 = Base, 2 = Super, 3 = Mega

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
            if (gestionJeu != null)
            {
                if (traiterArgent())
                {
                    gestionJeu.AmeliorerBallon(typeBallon);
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

            gestionJeu.argent -= prixAmelioration;
            estPayee = true;
        }
        return estPayee;
    }
}
