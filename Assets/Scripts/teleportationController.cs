using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections;

public class teleportationController : MonoBehaviour
{
    public InputActionProperty teleActivationAction;
    public XRRayInteractor teleportInteractor;

    private void Start()
    {
        teleportInteractor.gameObject.SetActive(false);
        teleActivationAction.action.Enable();
        teleActivationAction.action.performed += Action_performed;
        teleActivationAction.action.canceled += Action_canceled;

    }

    private void Action_canceled(InputAction.CallbackContext obj)
    {
        StartCoroutine(WaitAndDisable());
    }

    private void Action_performed(InputAction.CallbackContext obj)
    {
        if (teleportInteractor)
            teleportInteractor.gameObject.SetActive(true);
        else
        {
            Debug.LogWarning("teleportInteractor not found");
            return;
        }
    }

    IEnumerator WaitAndDisable()
    {
        yield return null;
        teleportInteractor.gameObject.SetActive(false);
    }
}
