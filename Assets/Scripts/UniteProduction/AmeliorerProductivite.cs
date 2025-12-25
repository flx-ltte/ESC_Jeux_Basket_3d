using TMPro;
using UnityEngine;

public class AmeliorerProductivite : MonoBehaviour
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

                    gestionUniteProduction.tempsParSpawn -= 0.2f;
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
            if (gestionUniteProduction.tempsParSpawn > 0.6f)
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
