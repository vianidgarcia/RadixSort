namespace RadixSort.Core;

// Positivos: se enciende el bit de signo para que queden después de los negativos.
// Negativos: se invierten todos los bits, porque entre más negativo, mayor es su magnitud.
public static class KeyEncoder
{
    private const uint SignBit32 = 0x8000_0000;
    private const ulong SignBit64 = 0x8000_0000_0000_0000;

    public static ulong Encode(float value)
    {
        if (float.IsNaN(value))
            return uint.MaxValue;

        uint bits = BitConverter.SingleToUInt32Bits(value);
        bool isNegative = (bits & SignBit32) != 0;
        if (isNegative)
            return ~bits;
        return bits | SignBit32;
    }

    public static ulong Encode(double value)
    {
        if (double.IsNaN(value))
            return ulong.MaxValue;

        ulong bits = BitConverter.DoubleToUInt64Bits(value);
        bool isNegative = (bits & SignBit64) != 0;
        if (isNegative)
            return ~bits;
        return bits | SignBit64;
    }
}
