using UnityEngine;

public interface IInteractable
{
    void Interact();
    void OnHover();
    void OnUnhover();

    public GameObject interactableObject { get; }
    public bool pickupable { get; }
    public bool currentlyHeld { get; }
    public void HandsOnObject();
    Transform leftHandPlacement { get; }
    Transform rightHandPlacement { get; }
}
