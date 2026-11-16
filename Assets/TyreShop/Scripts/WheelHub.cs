using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class WheelHub : MonoBehaviour
{
    public XRSocketInteractor wheelSocket;
    public XRSocketInteractor nutSocket;
    public InteractionLayerMask lockedLayers;
    public InteractionLayerMask freeLayers;

    void Update()
    {
        nutSocket.socketActive = wheelSocket.hasSelection;

        if (wheelSocket.hasSelection)
        {
            XRBaseInteractable wheel = (XRBaseInteractable)wheelSocket.interactablesSelected[0];

            if (nutSocket.hasSelection)
            {
                wheel.interactionLayers = lockedLayers;
            }
            else
            {
                wheel.interactionLayers = freeLayers;
            }
        }
    }
}
