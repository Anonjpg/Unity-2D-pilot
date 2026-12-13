using UnityEngine;
using System;

public class PlayerEquipment : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private GameObject ammoUI;

    public bool HasPistol {get; private set;}

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (ammoUI != null)
            ammoUI.SetActive(false);
    }

    public void EquipPistol()
    {
        HasPistol = true;
        animator.SetBool("hasPistol", true);

        if (ammoUI != null)
            ammoUI.SetActive(true);
        
    }

    public void UnequipPistol()
    {
        HasPistol = false;
        animator.SetBool("hasPistol", false);

        if (ammoUI != null)
            ammoUI.SetActive(false);
    }
}
