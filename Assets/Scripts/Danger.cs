using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Danger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage();
                GameObject uiCanvas = GameObject.Find("UICanvas");
                PauseMenu pauseMenu = uiCanvas.GetComponent<PauseMenu>();
                pauseMenu.PauseGame();
            }
            else
            {
                Debug.LogWarning("Player does not have a Health component!");
            }
        }
    }

}
