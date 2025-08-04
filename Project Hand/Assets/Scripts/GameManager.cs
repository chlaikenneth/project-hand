using System;
using Unity.Netcode;
using Unity.Services.Qos.V2.Models;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int requiredConnectionCount;

    private void OnEnable()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogWarning("NetworkManager is null. Ensure a NetworkManager is present in the scene.");
            return;
        }

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    private void OnClientConnected(ulong obj)
    {
        if (NetworkManager.Singleton.IsServer && NetworkManager.Singleton.ConnectedClients.Count >= requiredConnectionCount)
        {
            FindFirstObjectByType<SceneLoader>().LoadScene("GameScene");
        }
    }

    private void OnClientDisconnected(ulong obj)
    {
        Debug.Log($"Client {obj} disconnected");
        if (NetworkManager.Singleton.IsServer && NetworkManager.Singleton.ConnectedClients.Count < requiredConnectionCount)
        {
            Debug.Log("Not enough players");
        }
    }
}
