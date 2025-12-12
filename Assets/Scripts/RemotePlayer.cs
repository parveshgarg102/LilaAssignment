using UnityEngine;

public class RemotePlayer : MonoBehaviour
{
    Vector3 targetPos;

    void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * 10f);
    }

   public void Receive(byte[] data)
    {
        float x = System.BitConverter.ToSingle(data, 0);
        float y = System.BitConverter.ToSingle(data, 4);
        float z = System.BitConverter.ToSingle(data, 8);

        Vector3 pos = new Vector3(x, y, z);
        targetPos= pos;
        Debug.Log($"Received Local Pos: {pos}");
    }
}
