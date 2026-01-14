using System;
using UnityEngine;

public static class PositionCompressor
{
    private const float Min = -50f;
    private const float Max = 50f;

    public static byte[] Compress(Vector3 position)
    {
        ushort x = FloatToUShort(position.x);
        ushort y = FloatToUShort(position.y);
        ushort z = FloatToUShort(position.z);

        byte[] data = new byte[6];

        Buffer.BlockCopy(BitConverter.GetBytes(x), 0, data, 0, 2);
        Buffer.BlockCopy(BitConverter.GetBytes(y), 0, data, 2, 2);
        Buffer.BlockCopy(BitConverter.GetBytes(z), 0, data, 4, 2);

        Debug.Log($"[SEND] Pos: {position} | Size: {data.Length * 8} bits");
        return data;
    }

    public static Vector3 Decompress(byte[] data)
    {
        ushort x = BitConverter.ToUInt16(data, 0);
        ushort y = BitConverter.ToUInt16(data, 2);
        ushort z = BitConverter.ToUInt16(data, 4);

        Vector3 pos = new Vector3(
            UShortToFloat(x),
            UShortToFloat(y),
            UShortToFloat(z)
        );

        Debug.Log($"[RECEIVE] Pos: {pos}");
        return pos;
    }

    private static ushort FloatToUShort(float value)
    {
        float t = Mathf.InverseLerp(Min, Max, value);
        return (ushort)Mathf.RoundToInt(t * ushort.MaxValue);
    }

    private static float UShortToFloat(ushort value)
    {
        float t = value / (float)ushort.MaxValue;
        return Mathf.Lerp(Min, Max, t);
    }
}