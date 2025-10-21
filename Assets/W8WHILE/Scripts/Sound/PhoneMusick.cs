using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhoneMusick : MonoBehaviour
{
    [SerializeField] private List<AudioClip> audioClips;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        StartCoroutine(PhoneMusickChange());
    }

    private IEnumerator PhoneMusickChange()
    {
        for (int i = 0; i < audioClips.Count; i++)
        {
            audioSource.clip = audioClips[i];
            audioSource.Play();
            while (audioSource.isPlaying)
                yield return null;
            if (i == audioClips.Count - 1)
                i = -1;
        }
    }
}
