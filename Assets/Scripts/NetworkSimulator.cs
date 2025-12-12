using UnityEngine;

public class NetworkSimulator : MonoBehaviour
{
    public static NetworkSimulator Instance;
    public RemotePlayer remote;

    void Awake() => Instance = this;

    public void ReceiveForRemote(byte[] data)
    {
        remote.Receive(data);
    }
}
