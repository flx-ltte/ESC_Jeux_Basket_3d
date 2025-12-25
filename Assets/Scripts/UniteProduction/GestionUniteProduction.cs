using System.Collections.Generic;
using UnityEngine;

public class GestionUniteProduction : MonoBehaviour
{
    [Header("Paramètres de spawn")]
    public GameObject prefabBallon;
    public float tempsParSpawn = 2f;
    public Transform spawner;
    public int nbBallonMax = 30;
    public int compteurBallon = 0;
    public bool estPlein = false;
    public int typeBallon = 1; // 1 = Base, 2 = Super, 3 = Mega

    [Header("Force de propulsion")]
    public Vector3 direction = Vector3.forward;
    public float force = 500f;

    private float timer = 0f;

    [Header("Animation")]
    public Animator animatorLevier;
    public Animator animatorRotation;

    [Header("Organisation dans la scène")]
    public Transform parentDesBallons;
    private readonly Queue<GameObject> ballonsActifs = new Queue<GameObject>();

    [Header("Particules")]
    public GameObject systemeParticules;

    [Header("Son")]
    public AudioSource audioSource;

    [Header("Récupération")]
    private RecuperBallons _recuperateur;
    public GestionJeu gestionJeu;

    private void Start()
    {
        _recuperateur = GetComponentInChildren<RecuperBallons>();
    }
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tempsParSpawn && compteurBallon < nbBallonMax)
        {
            SpawnBallon();
            timer = 0f;
        }

        if (_recuperateur.recuperationActive)
        {
            RecuperBallons();
        }


        gererAnimation();
    }


    void SpawnBallon()
    {
        // Instantiation + placement dans le parent
        GameObject ballon = Instantiate(prefabBallon, spawner.position, spawner.rotation, parentDesBallons);
        audioSource.Play();

        // Force
        Rigidbody rb = ballon.GetComponent<Rigidbody>();
        Vector3 finalDirection = spawner.TransformDirection(direction.normalized);
        rb.AddForce(finalDirection * force);

        // Ajoute à la file
        ballonsActifs.Enqueue(ballon);

        compteurBallon++;
        Debug.Log("Nombre de ballons: " + compteurBallon);
        if (compteurBallon >= nbBallonMax)
        {
            Debug.Log("Nombre maximum de ballons atteint!");
            estPlein = true;
        } else
        {
            estPlein = false;
        }
    }

    private void gererAnimation()
    {
        animatorLevier.SetBool("EstPlein", estPlein);
        animatorRotation.SetBool("EstPlein", estPlein);

        if (estPlein)
        {
            if (systemeParticules.activeInHierarchy)
            {
                systemeParticules.SetActive(false);
            }
        }
        else
        {
            if (!systemeParticules.activeInHierarchy)
            {
                systemeParticules.SetActive(true);
            }
        }
    }

    private void RecuperBallons()
    {
        switch(typeBallon)
        {
            case 1:
                gestionJeu.nbBallonsBase += compteurBallon;
                break;
            case 2:
                gestionJeu.nbBallonsSuper += compteurBallon;
                break;
            case 3:
                gestionJeu.nbBallonsMega += compteurBallon;
                break;
        }

        gestionJeu.LateUpdate();

        foreach (GameObject ballon in ballonsActifs)
        {
            Destroy(ballon.gameObject);
        }

        ballonsActifs.Clear();

        compteurBallon = 0;
        estPlein = false;

        Debug.Log("Tous les ballons ont été récupérés !");
    }
}
