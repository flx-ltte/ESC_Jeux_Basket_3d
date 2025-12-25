using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GestionJeu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("PossesionJeu")]
    public int argent = 10;
    public int nbBallonsBase = 0;
    public int nbBallonsSuper = 0;
    public int nbBallonsMega = 0;

    [Header("Valeurs monétaires")]
    public int valeurBallonBase = 1;
    public int valeurBallonSuper = 12;
    public int valeurBallonMega = 25;

    private GererUI gererUI;

    [Header("Ballons Prefabs")]
    public GameObject prefabBallonBase;
    public GameObject prefabBallonSuper;
    public GameObject prefabBallonMega;

    [Header("Organisation")]
    public Transform ballonsLancesParent;

    [Header("Autres")]
    public AudioSource sonArgent;

    private int _puissanceTir = 50;
    private int _maxPuissanceTir = 100;
    private int _minPuissanceTir = 10;

    private int _ballonsSelectionnes = 1;
    private GameObject _ballonLanceSelectionne;



    void Start()
    {
        _ballonLanceSelectionne = prefabBallonBase;
        gererUI = Object.FindFirstObjectByType<GererUI>();
        UpdateUI();
    }

    public void LateUpdate()
    {
        UpdateUI();
    }

    public void AugmenterPuissance()
    {
        if (_puissanceTir < _maxPuissanceTir)
        {
            _puissanceTir += 10;
            UpdateUI();
        }
    }

    public void DiminuerPuissance()
    {
        if (_puissanceTir > _minPuissanceTir)
        {
            _puissanceTir -= 10;
            UpdateUI();
        }
    }

    public void LancerBallon()
    {
        switch (_ballonsSelectionnes)
        {
            case 1:
                if (nbBallonsBase <= 0)
                {
                    nbBallonsBase = 0;
                    return;
                }

                nbBallonsBase--;
                break;

            case 2:
                if (nbBallonsSuper <= 0)
                {
                    nbBallonsSuper = 0;
                    return;
                }

                nbBallonsSuper--;
                break;

            case 3:
                if (nbBallonsMega <= 0)
                {
                    nbBallonsMega = 0;
                    return;
                }

                nbBallonsMega--;
                break;
        }
        UpdateUI();

        if (_ballonLanceSelectionne == null)
        {
            Debug.LogError("Le prefabBallonBase n'est pas assigné !");
            return;
        }

        // Position et rotation de la caméra
        Transform cam = Camera.main.transform;

        GameObject ballon = Instantiate(
            _ballonLanceSelectionne,
            cam.position + cam.forward * 0.5f,  // spawn juste devant la caméra
            cam.rotation,
            ballonsLancesParent
        );

        Rigidbody rb = ballon.GetComponent<Rigidbody>();
        if (rb == null)
            rb = ballon.AddComponent<Rigidbody>();

        float pourcentage = (float)_puissanceTir / (float)_maxPuissanceTir;
        float forceTir = 20f * pourcentage;

        Vector3 directionTir = cam.forward;

        rb.AddForce(directionTir * forceTir, ForceMode.Impulse);
    }

    public void AjouterArgent(int montant)
    {
        argent += montant;
        UpdateUI();
        sonArgent.Play();
    }

    public void EnleverArgent(int montant)
    {
        argent -= montant;
        if (argent < 0)
            argent = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        gererUI.UpdateUI(nbBallonsBase, nbBallonsSuper, nbBallonsMega ,_puissanceTir, argent);
        gererUI.UpdateBallonSelectionne(_ballonsSelectionnes);
    }

    public void AmeliorerBallon(int typeBallon)
    {
        switch (typeBallon)
        {
            case 1:
                valeurBallonBase *= 2;
                break;
            case 2:
                valeurBallonSuper *= 2;
                break;
            case 3:
                valeurBallonMega *= 2;
                break;
        }
    }

    public void ChangerBallonSelectionne()
    {
               _ballonsSelectionnes++;
        if (_ballonsSelectionnes > 3)
        {
            _ballonsSelectionnes = 1;
        }
        switch(_ballonsSelectionnes)
        {
            case 1:
                _ballonLanceSelectionne = prefabBallonBase;
                break;
            case 2:
                _ballonLanceSelectionne = prefabBallonSuper;
                break;
            case 3:
                _ballonLanceSelectionne = prefabBallonMega;
                break;
        }
        UpdateUI();
    }
}
