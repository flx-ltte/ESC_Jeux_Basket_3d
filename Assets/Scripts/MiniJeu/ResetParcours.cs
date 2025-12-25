using UnityEngine;

public class ResetParcours : MonoBehaviour
{
    [Header("Objet racine contenant la hierarchie")]
    public GameObject targetRoot;

    [Header("Materiau a appliquer sur les objets tag 'Checkpoint'")]
    public Material checkpointMaterial;

    [Tooltip("Active aussi l'objet root si coche")]
    public bool includeRoot = false;

    private void OnTriggerEnter(Collider other)
    {
        // Modifie cette condition si tu veux limiter a un tag specifique
        ActiverHierarchie();
    }

    public void ActiverHierarchie()
    {
        if (targetRoot == null)
        {
            Debug.LogWarning("Aucun objet racine assigne.");
            return;
        }

        Transform[] allChildren = targetRoot.GetComponentsInChildren<Transform>(true);

        foreach (Transform t in allChildren)
        {
            if (!includeRoot && t == targetRoot.transform)
                continue;

            GameObject go = t.gameObject;

            go.SetActive(true);

            if (go.CompareTag("Checkpoint"))
            {
                AppliquerCheckpoint(go);
            }
        }

        Debug.Log("Activation de la hierarchie terminee. Les checkpoints ont ete traites.");
    }

    private void AppliquerCheckpoint(GameObject checkpoint)
    {
        if (checkpointMaterial != null)
        {
            Renderer rend = checkpoint.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material = checkpointMaterial;
            }
            else
            {
                Debug.LogWarning("Renderer manquant sur le checkpoint: " + checkpoint.name);
            }
        }
        else
        {
            Debug.LogWarning("Aucun materiau assigne pour les checkpoints.");
        }

        Collider col = checkpoint.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
        }
        else
        {
            Debug.LogWarning("Aucun collider trouve sur le checkpoint: " + checkpoint.name);
        }
    }
}
