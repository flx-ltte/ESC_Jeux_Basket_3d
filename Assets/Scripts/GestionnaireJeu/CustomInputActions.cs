using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class CustomInputActions : MonoBehaviour
{
    [SerializeField]
    private UnityEvent onPickup;

    [Header("Gestionnaire")]
    public GestionJeu gestionJeu;
    public MenuPause gererUi; 
    public void OnPickup(InputValue value)
    {
        PickipInput(value.isPressed);
    }

    private void PickipInput(bool isPressed)
    {
        if (isPressed)
        {
            onPickup.Invoke();
        }
    }

    public void OnSwitchBall(InputValue value)
    {
        SwitchBallInput(value.isPressed);
    }

    private void SwitchBallInput(bool isPressed)
    {
        if (isPressed)
        {
            gestionJeu.ChangerBallonSelectionne();
        }
    }

    public void OnUpPower(InputValue value)
    {
        UpPowerInput(value.isPressed);
    }

    private void UpPowerInput(bool isPressed)
    {
        if (isPressed)
        {
            gestionJeu.AugmenterPuissance();
        }
    }

    public void OnDownPower(InputValue value)
    {
        DownPowerInput(value.isPressed);
    }

    private void DownPowerInput(bool isPressed)
    {
        if (isPressed)
        {
            gestionJeu.DiminuerPuissance();
        }
    }

    public void OnShoot(InputValue value)
    {
        ShootInput(value.isPressed);
    }

    private void ShootInput(bool isPressed)
    {
        if (isPressed)
        {
            gestionJeu.LancerBallon();
        }
    }

    private void OnOpenAndCloseMenu(InputValue value)
    {
        OpenAndCloseMenuInput(value.isPressed);
    }

    private void OpenAndCloseMenuInput(bool isPressed)
    {
        if (isPressed)
        {
            gererUi.OuvrirEtFermerMenuPause();
        }
    }

    private void OnQuitGame(InputValue value)
    {
        Quit(value.isPressed);
    }

    private void Quit(bool isPressed)
    {
        if (isPressed)
        {
            gererUi.QuitterJeu();
        }
    }

}
