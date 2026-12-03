using System.Collections.Generic;
using UnityEngine;

public class DisablerList : MonoBehaviour
{
    [SerializeField] private List<GameObject> disablees;
    private bool active;
    [SerializeField] private List<GameObject> disablers;
    
    private void SetActiveDisablees(bool active)
    {
        this.active = active;
        foreach (var disablee in disablees)
        {
            disablee.SetActive(active);
        }
    }

    private void CheckForDisablers()
    {
        if (active)
        {
            foreach (var disabler in disablers)
            {
                if (disabler.activeSelf)
                {
                    SetActiveDisablees(false);
                    return;
                }
            }
        }
        else
        {
            foreach (var disabler in disablers)
            {
                if (disabler.activeSelf) return;
            }
            SetActiveDisablees(true);
        }
    }

    void Update()
    {
        CheckForDisablers();
    }
}
