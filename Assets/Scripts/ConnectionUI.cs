using FishNet;
using FishNet.Managing;
using FishNet.Transporting; 
using TMPro;
using UnityEngine;
using System.Collections;

public class ConnectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private TMP_InputField _ipInput;
    [SerializeField] private GameObject _menuPanel;

    public static string PlayerNickname { get; private set; } = "Player";

    private void Start()
    {
        if (InstanceFinder.ClientManager != null)
        {
            InstanceFinder.ClientManager.OnClientConnectionState += OnClientConnectionState;
        }
    }

    private void OnDestroy()
    {
        if (InstanceFinder.ClientManager != null)
        {
            InstanceFinder.ClientManager.OnClientConnectionState -= OnClientConnectionState;
        }
    }

    private void OnClientConnectionState(ClientConnectionStateArgs args)
    {
        if (args.ConnectionState == LocalConnectionState.Stopped)
        {
            if (_menuPanel != null) _menuPanel.SetActive(true);
        }
    }

    public void StartAsHost()
    {
        SaveNickname();

        if (InstanceFinder.ServerManager != null && InstanceFinder.ServerManager.Started)
            InstanceFinder.ServerManager.StopConnection(true);

        if (InstanceFinder.ClientManager != null && InstanceFinder.ClientManager.Started)
            InstanceFinder.ClientManager.StopConnection();

        StartCoroutine(StartHostDelayed());
    }

    private IEnumerator StartHostDelayed()
    {
        yield return new WaitForSeconds(0.1f);

        if (InstanceFinder.ServerManager != null)
            InstanceFinder.ServerManager.StartConnection();

        if (InstanceFinder.ClientManager != null)
            InstanceFinder.ClientManager.StartConnection();

        HideMenu();
    }

    public void StartAsClient()
    {
        SaveNickname();

        if (InstanceFinder.ClientManager != null && InstanceFinder.ClientManager.Started)
            InstanceFinder.ClientManager.StopConnection();

        string ip = string.IsNullOrWhiteSpace(_ipInput.text) ? "127.0.0.1" : _ipInput.text.Trim();

        if (InstanceFinder.NetworkManager != null)
        {
            InstanceFinder.NetworkManager.TransportManager.Transport.SetClientAddress(ip);
        }

        InstanceFinder.ClientManager.StartConnection();
        HideMenu();
    }

    private void HideMenu()
    {
        if (_menuPanel != null) _menuPanel.SetActive(false);
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;
        PlayerNickname = string.IsNullOrWhiteSpace(rawValue) ? "Player" : rawValue.Trim();
    }
}