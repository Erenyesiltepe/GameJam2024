using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    private Animator anim;
    private bool dead;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public void TakeDamage()
    {
            anim.SetBool("grounded", true);
            anim.SetTrigger("die");
            //GetComponent<PlayerMovement>().enabled = false;
    }
}