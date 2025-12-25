using UnityEngine;

public class CollisionJoueurManager : MonoBehaviour
{
    public static CollisionJoueurManager collisionMgr { get; private set; }

    [Header("Matériau appliqué sur le checkpoint atteint")]
    public Material checkpointMaterial;

    [Header("Force appliquée par l'ennemi (via Trigger)")]
    public float pushForce = 10f;
    private Vector3 knockbackVelocity;
    public float knockbackDecay = 6f;

    private Vector3 lastPoint;

    private void Awake()
    {
        collisionMgr = this;
    }

    void Start()
    {
        lastPoint = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger détecté avec: " + other.gameObject.name);

        if (other.CompareTag("Respawn"))
        {
            Respawn();
            return;
        }

        if (other.CompareTag("Checkpoint"))
        {
            lastPoint = transform.position;
            lastPoint.y += 2;

            other.GetComponent<Collider>().enabled = false;
            ApplyCheckpointMaterial(other.gameObject);
            return;
        }

        if (other.CompareTag("Ennemi"))
        {
            AjouterPoussee(other);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // On ignore complètement les ennemis ici
        if (collision.gameObject.CompareTag("Respawn"))
            Respawn();
    }

    public void Respawn()
    {
        transform.position = lastPoint;
    }

    private void ApplyCheckpointMaterial(GameObject checkpoint)
    {
        if (checkpointMaterial == null)
        {
            Debug.LogWarning("Aucun matériau assigné pour les checkpoints");
            return;
        }

        Renderer rend = checkpoint.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material = checkpointMaterial;
            return;
        }

        Debug.LogWarning($"Impossible d'appliquer le matériau: Aucun Renderer trouvé sur {checkpoint.name}");
    }

    private void AjouterPoussee(Collider collision)
    {
        Debug.Log("Poussée appliquée via knockback FPS Controller");

        Vector3 direction = (transform.position - collision.transform.position).normalized;

        // Stocke la poussée initiale
        knockbackVelocity = direction * pushForce;
    }

    private void Update()
    {
        // Applique progressivement la poussée
        if (knockbackVelocity.magnitude > 0.05f)
        {
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.Move(knockbackVelocity * Time.deltaTime);
            }

            // On réduit la poussée progressivement
            knockbackVelocity = Vector3.Lerp(
                knockbackVelocity,
                Vector3.zero,
                knockbackDecay * Time.deltaTime
            );
        }
    }

    public Vector3 GetKnockback()
    {
        return knockbackVelocity;
    }

    public void DecayKnockback()
    {
        knockbackVelocity = Vector3.Lerp(
            knockbackVelocity,
            Vector3.zero,
            knockbackDecay * Time.deltaTime
        );
    }
}
