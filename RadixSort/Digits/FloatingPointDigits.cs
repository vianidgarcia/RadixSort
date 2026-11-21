namespace RadixSort;

public static class KeyEncoder
{
    // Positivos: se enciende el bit de signo para que queden después de los negativos.
    // Negativos: se invierten todos los bits, porque entre más negativo, mayor es su magnitud.
    public static ulong Encode(float value)
    {
        if (float.IsNaN(value))
            return uint.MaxValue;

        uint bits = BitConverter.SingleToUInt32Bits(value);
        return (bits & 0x8000_0000) != 0 ? ~bits : bits | 0x8000_0000;
    }

    public static ulong Encode(double value)
    {
        if (double.IsNaN(value))
            return ulong.MaxValue;

        ulong bits = BitConverter.DoubleToUInt64Bits(value);
        return (bits & 0x8000_0000_0000_0000) != 0 ? ~bits : bits | 0x8000_0000_0000_0000;
    }
}
