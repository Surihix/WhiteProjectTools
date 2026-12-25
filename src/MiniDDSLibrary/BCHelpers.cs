namespace WhiteProjectTools.MiniDDSLibrary
{
    internal class BCHelpers
    {
        public static void GetColorIndices(uint colorIndicesVal, ref int[] colorIndicesTable)
        {
            for (int i = 0; i < 16; i++)
            {
                colorIndicesTable[i] = (int)(colorIndicesVal & (1 << 2) - 1);
                colorIndicesVal >>= 2;
            }
        }

        public static byte FloatPixelToBytePixel(float pixelVal)
        {
            return (byte)(pixelVal * 255.0f + 0.5f);
        }
    }
}