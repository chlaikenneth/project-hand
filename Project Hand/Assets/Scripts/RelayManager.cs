using System;
using System.Threading.Tasks;
using Unity.Multiplayer.Widgets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class RelayManager : MonoBehaviour
{
    public event Action<string> OnStatusUpdated;
    public event Action<string> OnGameCreated;
    public event Action OnGameJoined;

    [SerializeField] private int maxConnectionCount;

    private UnityTransport unityTransport;

    private async void Start()
    {
        // Get UnityTransport from NetworkManager
        unityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        // Initialize Unity Services
        try
        {
            await UnityServices.InitializeAsync();
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            OnStatusUpdated?.Invoke("Initialized Unity Services.");
        }
        catch (System.Exception e)
        {
            OnStatusUpdated?.Invoke($"Initialization failed: {e.Message}");
            Debug.LogError(e);
        }
    }

    public async void CreateGame()
    {
        try
        {
            OnStatusUpdated?.Invoke("Creating game...");

            // Create Relay allocation (max 4 players, adjust as needed)
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxConnectionCount);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            // Configure UnityTransport for Relay
            unityTransport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "udp"));

            // Start host
            NetworkManager.Singleton.StartHost();
            OnGameCreated?.Invoke(joinCode);
            OnStatusUpdated?.Invoke($"Game created! Join Code: {joinCode}");
        }
        catch (RelayServiceException e)
        {
            OnStatusUpdated?.Invoke($"Failed to create game: {e.Message}");
            Debug.LogError(e);
        }
    }

    public async void JoinGame(string inputCode)
    {
        try
        {
            OnStatusUpdated?.Invoke("Joining game...");

            // Join Relay allocation
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(inputCode);

            // Configure UnityTransport for Relay
            unityTransport.SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "udp"));

            // Start client
            NetworkManager.Singleton.StartClient();
            OnGameJoined?.Invoke();
            OnStatusUpdated?.Invoke("Joined game!");
        }
        catch (RelayServiceException e)
        {
            OnStatusUpdated?.Invoke($"Failed to join: {e.Message}");
            Debug.LogError(e);
        }
    }
}