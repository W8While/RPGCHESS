using TMPro;
using Unity.Netcode;
using UnityEngine;

public class KiddingButton : NetworkBehaviour
{
    private bool _isActive = false;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private SoundFx soundFx;
    public void SetMusic()
    {
        if (!_isActive)
        {
            if (inputField.text == "Vovan322")
            {
                _isActive = true;
                inputField.gameObject.SetActive(false);
            }
            return;
        }
        int a = UnityEngine.Random.Range(0, SoundFx.AllKiddingSoundFx.Count);
        SetMusicRpc(a);
    }

    [Rpc(SendTo.Server)]
    private void SetMusicRpc(int musicIndex)
    {
        SetClientMusicRpc(musicIndex);
    }

    [Rpc(SendTo.Everyone)]
    private void SetClientMusicRpc(int musicIndex)
    {
        soundFx.SpawnKiddingSoundEffectByIndex(musicIndex);
    }
}
