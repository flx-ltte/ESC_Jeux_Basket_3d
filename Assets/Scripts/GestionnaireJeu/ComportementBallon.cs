using UnityEngine;

public class ComportementBallon : MonoBehaviour
{
    [Header("Paramètres du Ballon")]
    public int TempsDeVie = 5;

    void Start()
    {
        Destroy(gameObject, TempsDeVie);
    }
}
