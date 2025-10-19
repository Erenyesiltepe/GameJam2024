using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;
    public AudioClip Jump;
    public AudioClip Dash;
    public AudioClip Walk;
    public AudioClip bgm;
    public AudioClip elevator;

    private void Start()
    {
        musicSource.clip = bgm;
        musicSource.Play();
    }

    public void PlaySFW(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}
