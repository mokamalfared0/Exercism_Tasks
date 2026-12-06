using System;

public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        byte prefix;
        byte[] bytes;

        if (reading >= 0 && reading <= ushort.MaxValue)
        {
            prefix = 2;
            bytes = BitConverter.GetBytes((ushort)reading);
        }
        else if (reading >= short.MinValue && reading < 0)
        {
            prefix = 254;
            bytes = BitConverter.GetBytes((short)reading);
        }
        else if ((reading > ushort.MaxValue && reading <= int.MaxValue) ||
                 (reading >= int.MinValue && reading < short.MinValue))
        {
            prefix = 252;
            bytes = BitConverter.GetBytes((int)reading);
        }
        else if (reading > int.MaxValue && reading <= uint.MaxValue)
        {
            prefix = 4;
            bytes = BitConverter.GetBytes((uint)reading);
        }
        else
        {
            prefix = 248;
            bytes = BitConverter.GetBytes(reading);
        }

        byte[] buffer = new byte[9];
        buffer[0] = prefix;
        Array.Copy(bytes, 0, buffer, 1, bytes.Length);
        return buffer;
    }

    public static long FromBuffer(byte[] buffer) => buffer[0] switch
    {
        2 => BitConverter.ToUInt16(buffer, 1),
        254 => BitConverter.ToInt16(buffer, 1),
        252 => BitConverter.ToInt32(buffer, 1),
        4 => BitConverter.ToUInt32(buffer, 1),
        248 => BitConverter.ToInt64(buffer, 1),
        _ => 0
    };
}
