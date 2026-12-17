using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInputHandler playerInputHandler;
    [SerializeField] private float interactionDistance = 5f;
    [SerializeField] private Transform interactionRaycastOrigin;
    [SerializeField] private Transform playerHoldPoint;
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
        Debug.Log(currentInteractable.currentlyHeld);
        if (currentInteractable != null && currentInteractable.pickupable && !currentInteractable.currentlyHeld)
        {
            currentInteractable.HandsOnObject();

            // Wtf am i doing, i should not parent the players hand even for a prototype, i gotta play a animation and then parent the object to the players hand, but for now this is fine
            currentInteractable.interactableObject.transform.SetParent(playerHoldPoint, false);
            
            playerHoldPoint.gameObject.GetComponent<FixedJoint>().connectedBody = currentInteractable.interactableObject.GetComponent<Rigidbody>();
            playerController.leftHand.gameObject.transform.SetParent(currentInteractable.leftHandPlacement, false);
            playerController.rightHand.gameObject.transform.SetParent(currentInteractable.rightHandPlacement, false);

            playerController.leftHand.gameObject.transform.localPosition = Vector3.zero;
            playerController.rightHand.gameObject.transform.localPosition = Vector3.zero;

        }
        else
        {
            Debug.Log($"cannot pick up the object. {currentInteractable.interactableObject.name}");
        }
    }
}
