using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private TMP_InputField inputFieldAddres;
    [SerializeField] public TMP_InputField _inputFieldName;
    [SerializeField] private GameObject _rollPanel; 
    [SerializeField] private GameObject GameCanvas;
    private string newAddres;
    public void StartHost()
    {
        GameCanvas.SetActive(true);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetConnectionData("0.0.0.0", 7777);
        NetworkManager.Singleton.StartHost();
        gameObject.SetActive(false);
        _rollPanel.SetActive(true);
    }

    public void StartServer()
    {
        NetworkManager.Singleton.StartServer();
    }

    public void StartClient()
    {
        newAddres = inputFieldAddres.text;
        GameCanvas.SetActive(true);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetConnectionData(newAddres, 7777);
        NetworkManager.Singleton.StartClient();
        gameObject.SetActive(false);
        _rollPanel.SetActive(true);
    }
}
