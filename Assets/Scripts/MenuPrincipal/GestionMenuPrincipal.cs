using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionMenuPrincipal : MonoBehaviour
{
    [Header("Nom de la scène à charger")]
    public string nomSceneJeu = "NomDeTaScene";

    public void Jouer()
    {
        if (string.IsNullOrEmpty(nomSceneJeu))
        {
            Debug.LogError("Le nom de la scène n'est pas défini !");
            return;
        }

        SceneManager.LoadScene(nomSceneJeu);
    }
}
