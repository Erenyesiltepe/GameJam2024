using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class newLevel : MonoBehaviour
{
    private Animator anim1;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Start()
    {
        anim1 = GetComponent<Animator>();
    }
    IEnumerator Delay()
    {
        print(Time.time);
        audioManager.PlaySFW(audioManager.elevator);
        anim1.SetBool("isTriggered", true);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1, LoadSceneMode.Single);
        
        print(Time.time);
    }
        
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
            StartCoroutine(Delay());
            
        }
    }
}
