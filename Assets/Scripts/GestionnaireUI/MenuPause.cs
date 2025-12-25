using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuPause : MonoBehaviour
{
    public GameObject panelPause;
    public GameObject inventaire;
    public bool estEnPause = false;

    public void OuvrirPause()
    {
        panelPause.SetActive(true);
        inventaire.SetActive(false);
    }

    public void FermerPause()
    {
        panelPause.SetActive(false);
        inventaire.SetActive(true);
    }

    public void OuvrirEtFermerMenuPause()
    {
        estEnPause = !estEnPause;
        if (estEnPause)
        {
            OuvrirPause();
            Time.timeScale = 0f; // Met le jeu en pause
        }
        else
        {
            FermerPause();
            Time.timeScale = 1f; // Reprend le jeu
        }
    }

    public void QuitterJeu()
    {
        Debug.Log("Quitter le jeu" + estEnPause);
        if (estEnPause)
        {
            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
            #else
		            Application.Quit();
            #endif
        }
    }
}
