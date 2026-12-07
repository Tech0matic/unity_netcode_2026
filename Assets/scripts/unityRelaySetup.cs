using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.UI;

public class unityRelaySetup : MonoBehaviour
{
    [SerializeField]
    Button host;
    [SerializeField]
    Button client;
    [SerializeField]
    TextMeshProUGUI joinCode;
    [SerializeField]
    TextMeshProUGUI HostJoinCode;
    private string joinCodeString = null;

    public async void HostButtonClicked()
    {
        try
        {
                joinCodeString = await StartHostWithRelay(3, "dtls");
                HostJoinCode.text = joinCodeString == null ? "Failed to start host." : joinCodeString;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Could not start Relay host: {e}");
        }
    }
    public async void ClientButtonClicked()
    {
        string code = joinCode.text
            .Replace("\u200B", "")  // zero-width space
            .Trim()
            .ToUpperInvariant();
        try
        {
           await StartClientWithRelay(code, "dtls");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Could not reach host: {e}");
        }
    }
    public async Task<string> StartHostWithRelay(int maxConnections, string connectionType)
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        var allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
        var joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        return NetworkManager.Singleton.StartHost() ? joinCode : null;
    }
    public async Task<bool> StartClientWithRelay(string joinCode, string connectionType)
    {
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode: joinCode);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, connectionType));
        return !string.IsNullOrEmpty(joinCode) && NetworkManager.Singleton.StartClient();
    }
}
