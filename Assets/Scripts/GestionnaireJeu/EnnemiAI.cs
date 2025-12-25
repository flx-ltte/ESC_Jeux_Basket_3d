using UnityEngine;
using UnityEngine.AI;

public class EnnemiAI : MonoBehaviour
{
    public Transform victime;
    [SerializeField]
    private int distancePoursuite = 10;
    private NavMeshAgent navMeshAgent;
    [SerializeField]
    private Transform[] points;
    int destinationIndex = 0;

    void Start()
    {
        //victime = GameObject.FindGameObjectWithTag("Player").transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.destination = points[destinationIndex].position;
    }

    public void EvaluerDestination()
    {
        //Distance entre la position de l'agent et la destination actuelle
        float dist = navMeshAgent.remainingDistance;
        if (dist <= 0.05f)
        {
            destinationIndex = (destinationIndex + 1) % points.Length;
            navMeshAgent.destination = points[destinationIndex].position;
        }
    }

    public void RechercheJoueur()
    {
        if (victime == null && GameObject.FindGameObjectWithTag("Player") != null)
        {
            victime = GameObject.FindGameObjectWithTag("Player").transform;
        }
        if (victime != null)
        {
            //Distance entre le monstre et le joueur
            float distanceVictime = 0;
            distanceVictime = Vector3.Distance(victime.transform.position, transform.position);
            if (distanceVictime <= distancePoursuite && victime != null)
            {
                //Le joueur est détecté
                navMeshAgent.destination = victime.position;
            }
            else
            {
                navMeshAgent.destination = points[destinationIndex].position;
            }
        }
    }

    private void Update()
    {
        EvaluerDestination();
        RechercheJoueur();
    }

}
