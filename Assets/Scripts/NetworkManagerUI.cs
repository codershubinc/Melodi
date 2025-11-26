using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class NetworkManagerUI : MonoBehaviour
{
    private string _ipAddress = "127.0.0.1";
    private string _username = "PlayerHost";
    private int _characterIndex = 0; // 0 = Me, 1 = Mo

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 400));
        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            StartButtons();
        }
        else
        {
            StatusLabels();
        }
        GUILayout.EndArea();
    }

    private void StartButtons()
    {
        GUILayout.Label("Settings");
        _username = GUILayout.TextField(_username, 20);
        _ipAddress = GUILayout.TextField(_ipAddress, 20);

        GUILayout.Label("Choose Character:");
        GUILayout.BeginHorizontal();
        if (GUILayout.Toggle(_characterIndex == 0, " Me (0)")) _characterIndex = 0;
        if (GUILayout.Toggle(_characterIndex == 1, " Mo (1)")) _characterIndex = 1;
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Host"))
        {
            PlayerNameStorage.Username = _username;
            PlayerNameStorage.CharacterIndex = _characterIndex;
            // Host always uses localhost for itself, but we set it anyway
            NetworkManager.Singleton.GetComponent<UnityTransport>().ConnectionData.Address = "127.0.0.1";
            NetworkManager.Singleton.StartHost();
        }
        if (GUILayout.Button("Client"))
        {
            PlayerNameStorage.Username = _username;
            PlayerNameStorage.CharacterIndex = _characterIndex;
            NetworkManager.Singleton.GetComponent<UnityTransport>().ConnectionData.Address = _ipAddress;
            NetworkManager.Singleton.StartClient();
        }
        if (GUILayout.Button("Server"))
        {
            NetworkManager.Singleton.GetComponent<UnityTransport>().ConnectionData.Address = "0.0.0.0"; // Listen on all
            NetworkManager.Singleton.StartServer();
        }
    }

    private void StatusLabels()
    {
        var mode = NetworkManager.Singleton.IsHost ? "Host" : NetworkManager.Singleton.IsServer ? "Server" : "Client";
        GUILayout.Label("Transport: " + NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetType().Name);
        GUILayout.Label("Mode: " + mode);
        GUILayout.Label("IP: " + _ipAddress);
    }
}
