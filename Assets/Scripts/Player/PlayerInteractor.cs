using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInputHandler playerInputHandler;
    [SerializeField] private float interactionDistance = 5f;
    [SerializeField] private Transform interactionRaycastOrigin;
    private IInteractable currentInteractable;

    private void Update()
    {
        if (playerInputHandler != null && playerInputHandler.InteractPressed)
        {
            playerInputHandler.ResetInteract(); // Reset the InteractPressed flag
            Debug.Log("Player hit interact button " + playerInputHandler.InteractPressed);

            if (RaycastForInteractable())
            {
                Debug.Log("Interactable object detected. :" + currentInteractable);
                currentInteractable.Interact();
                PutHandsOnObject();
            }
        }
    }

    private bool RaycastForInteractable()
    {
       if (Physics.Raycast(interactionRaycastOrigin.position, interactionRaycastOrigin.forward, out RaycastHit hit, interactionDistance))
        {
            if (hit.collider.gameObject.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                Debug.Log("Hit object: " + hit.collider.gameObject.name);
                currentInteractable = interactable;
                return true;
            }
           
        }
        return false;
    } 

    private void PutHandsOnObject()
    {
        if (currentInteractable != null && currentInteractable.Pickupable)
        {
            currentInteractable.HandsOnObject();

            playerController.leftHand.gameObject.transform.SetParent(currentInteractable.leftHandPlacement, false);
            playerController.rightHand.gameObject.transform.SetParent(currentInteractable.rightHandPlacement, false);

            playerController.leftHand.gameObject.transform.Translate(currentInteractable.leftHandPlacement.position);
            playerController.rightHand.gameObject.transform.Translate(currentInteractable.rightHandPlacement.position);
        }
    }
}
