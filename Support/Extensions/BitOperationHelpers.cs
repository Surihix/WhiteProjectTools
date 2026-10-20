
/// <summary>
/// Provides few methods for bit related operations.
/// </summary>
public static class BitOperationHelpers
{
    /// <summary>
    /// Gets an unsigned integer value from LSB (least significant bit) postion onwards.
    /// </summary>
    /// <returns>
    /// An uint value derived from specific amount of bits from the LSB position.
    /// For example, 98 (01100010) with bitAmount set to 4 would return 2 (0010). 
    /// </returns>
    /// <param name="bitAmount">Indicates the number of bits to derive a value from.</param>
    public static uint GetUnsignedIntegerValue(this uint val, int bitAmount)
    {
        if (bitAmount <= 0)
        {
            return 0;
        }

        if (bitAmount >= 32)
        {
            return val;
        }

        return (uint)(val & (1 << bitAmount) - 1);
    }


    /// <summary>
    /// Masks out bits from a unsigned integer value from MSB (most significant bit) position 
    /// onwards.
    /// </summary>
    /// <returns>
    /// An uint value without the masked out bits.
    /// For example, 1861152494 (01101110111011101110111011101110) with a mask of 4 
    /// would return  250539758 (1110111011101110111011101110).
    /// </returns>
    public static uint MaskBitsInUnsignedInteger(this uint val, int bitsRemaining, int maskAmount)
    {
        if (maskAmount <= 0)
        {
            return val;
        }

        return val &= (uint)(1 << (bitsRemaining - maskAmount)) - 1;
    }


    /// <summary>
    /// Gets an signed integer value from LSB (least significant bit) postion onwards.
    /// </summary>
    /// <returns>
    /// An int value derived from specific amount of bits from the LSB position.
    /// For example, 203 (11001011) with bitAmount set to 4 
    /// would return -5 (11111111111111111111111111111011). 
    /// </returns>
    /// <param name="bitAmount">Indicates the number of bits to derive a value from.</param>
    public static int GetSingedIntegerValue(this int val, int bitAmount)
    {
        if (bitAmount < 2)
        {
            return 0;
        }
        
        if (bitAmount >= 32)
        {
            return val;
        }

        int derivedVal = (val & (1 << bitAmount) - 1);
        
        if (derivedVal >> (bitAmount - 1) == 1)
        {
            derivedVal -= (1 << bitAmount);
        }

        return derivedVal;
    }


    /// <summary>
    /// Merges a value to an long value
    /// </summary>
    /// <returns>
    /// The Merged long value.
    /// For example, if passed value is 63 (111111), merge value is 2 (10), and index is 6 (from LSB position), it would return 191 (10111111). 
    /// </returns>
    /// <param name="mergeVal">Value to merge</param>
    /// <param name="mergeIndex"> Index at which the merging should begin from</param>
    public static long MergeBits(this long val, long mergeVal, int mergeIndex)
    {
        return val | (mergeVal << mergeIndex);
    }
}