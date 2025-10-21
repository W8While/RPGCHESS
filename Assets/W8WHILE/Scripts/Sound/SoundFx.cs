using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AllSoundFxType {PiecesMove}

public class SoundFx : MonoBehaviour
{
    [SerializeField] private List<GameObject> _allSoundFx;
    static public  List<GameObject> AllSoundFx = new List<GameObject>();
    [SerializeField] private List<GameObject> _allKiddingSoundFx;
    static public  List<GameObject> AllKiddingSoundFx = new List<GameObject>();

    private void Awake()
    {
        AllSoundFx = _allSoundFx;
        AllKiddingSoundFx = _allKiddingSoundFx;
    }


    static public GameObject GetSoundByType(AllSoundFxType type)
    {
        foreach (GameObject allSoundFx in AllSoundFx)
            if (allSoundFx.GetComponent<SoundObjectTrigger>().Type == type)
                return allSoundFx;
        return null;
    }

    public void SpawnKiddingSoundEffectByIndex(int index)
    {
        GameObject sound = Instantiate(AllKiddingSoundFx[index], new Vector3(0,0,0), Quaternion.identity);
        StartCoroutine(StopSoundAfterEnd(sound));
    }

    static public IEnumerator StopSoundAfterEnd(GameObject obj)
    {
        AudioSource audio = obj.GetComponent<AudioSource>();
        audio.Play();
        while (audio.isPlaying)
            yield return null;
        audio.Stop();
        Destroy(audio.gameObject);
        yield break;
    }
}
