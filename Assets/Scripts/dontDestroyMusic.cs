using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dontDestroyMusic : MonoBehaviour
{
    private static dontDestroyMusic instance;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(transform.gameObject);
        }
    }
}
