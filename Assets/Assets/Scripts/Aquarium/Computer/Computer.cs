using Assets.Scripts.Audio.SFX;
using UnityEngine;

public class Computer : MonoBehaviour, IInteractable
{
    public bool CanInteract() => true;

    public void Interact()
    {
        SFXManager.Instance.Play(SFXId.ButtonClick);
        ComputerUIController.Instance.Open();
    }
}