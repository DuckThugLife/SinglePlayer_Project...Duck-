using UnityEngine;

public interface IInteractable
{
    void Interact();
    void OnHover();
    void OnUnhover();

    public bool Pickupable { get; }
    public void HandsOnObject();
    Transform leftHandPlacement { get; }
    Transform rightHandPlacement { get; }
}
