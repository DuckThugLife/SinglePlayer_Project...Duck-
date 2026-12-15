using System;
using UnityEngine;

public class PickupCube : MonoBehaviour, IInteractable
{

    private bool currentlyHeld = false;
    [field: SerializeField] public Transform leftHandPlacement;
    [field: SerializeField] public Transform rightHandPlacement;

    Transform IInteractable.leftHandPlacement => leftHandPlacement;
    Transform IInteractable.rightHandPlacement => rightHandPlacement;

    public bool Pickupable => true;

    public void Interact()
    {
        currentlyHeld = true;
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
