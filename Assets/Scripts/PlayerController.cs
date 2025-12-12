using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    Vector3 lastSentPos;

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // Move in local space
        transform.localPosition += new Vector3(h, 0, v) * speed * Time.deltaTime;

        if ((transform.localPosition - lastSentPos).sqrMagnitude > 0.0005f)
        {
            SendPosition();
            lastSentPos = transform.localPosition;
        }
    }

    // void SendPosition()
    // {
    //     Vector3 pos = transform.localPosition;
    //     byte[] data = PositionCompressor.Compress(pos);

    //     Debug.Log($"Sent Local Pos: {pos} | Size: {data.Length * 8} bits");

    //     NetworkSimulator.Instance.ReceiveForRemote(data);
    // }

   void SendPosition()
{
   Vector3 pos = transform.localPosition;

   byte[] bx = BitConverter.GetBytes(pos.x);
   byte[] by = BitConverter.GetBytes(pos.y);
   byte[] bz = BitConverter.GetBytes(pos.z);

   byte[] final = new byte[12];
   Buffer.BlockCopy(bx, 0, final, 0, 4);
   Buffer.BlockCopy(by, 0, final, 4, 4);
   Buffer.BlockCopy(bz, 0, final, 8, 4);

   Debug.Log($"Sent: {pos} | Size: {final.Length * 8} bits");

NetworkSimulator.Instance.ReceiveForRemote(final);
}
}
