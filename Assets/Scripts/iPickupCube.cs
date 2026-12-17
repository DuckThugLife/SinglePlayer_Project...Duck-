using System;
using UnityEngine;

public class PickupCube : MonoBehaviour, IInteractable
{


    [field: SerializeField] public Transform leftHandPlacement;
    [field: SerializeField] public Transform rightHandPlacement;

    Transform IInteractable.leftHandPlacement => leftHandPlacement;
    Transform IInteractable.rightHandPlacement => rightHandPlacement;

    public bool pickupable => true;
    private bool currentlyHeld = false;


    bool IInteractable.currentlyHeld => currentlyHeld;

    public GameObject interactableObject => gameObject;

    public void Interact()
    {
        Debug.Log("I should be picked up!!");

    }

    public void OnHover()
    {
        Debug.Log("Hovering over the pickup cube!");
    }

    public void OnUnhover()
    {
        Debug.Log("Stopped hovering over the pickup cube!");
    }
    public void HandsOnObject()
    {
        currentlyHeld = true;
        Debug.Log("This object should be picked up!");
    }


}
