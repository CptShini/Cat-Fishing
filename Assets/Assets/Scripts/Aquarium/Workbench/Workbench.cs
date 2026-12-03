using UnityEngine;

public class Workbench : MonoBehaviour, IInteractable
{
    public bool CanInteract() => true;

    public void Interact() => WorkbenchUIController.Instance.Open();
}
