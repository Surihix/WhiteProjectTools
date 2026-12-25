using static WhiteProjectTools.MiniDDSLibrary.Structures;

namespace WhiteProjectTools.MiniDDSLibrary
{
    public class BC3Decoder
    {
        public static byte[] DecompressPixels(byte[] cmpPixelsData, uint height, uint width)
        {
            var dcmpPixels = new byte[width * height * 4];

            var stride = (int)width * 4;

            int dataIndex = 0;
            var rgbColorTable = new DDSColor[4];
            var colorIndicesTable = new int[16];
            var alphaColorTable = new float[8];
            var alphaColorIndicesTable = new int[16];

            // Iterate total rows
            for (int y = 0; y < height; y += 4)
            {
                var posOffset = y * stride;

                // Iterate over pixels in the row
                for (int x = 0; x < width; x += 4)
                {
                    // Read data from BC block (16 bytes)
                    var alphaEndPointA = cmpPixelsData[dataIndex];
                    var alphaEndPointB = cmpPixelsData[dataIndex + 1];

                    var alphaIndices = new byte[6];
                    Array.ConstrainedCopy(cmpPixelsData, dataIndex + 2, alphaIndices, 0, 6);

                    var endPointA = BitConverter.ToUInt16(cmpPixelsData, dataIndex + 8);
                    var endPointB = BitConverter.ToUInt16(cmpPixelsData, dataIndex + 10);
                    var colorIndicesVal = BitConverter.ToUInt32(cmpPixelsData, dataIndex + 12);
                    dataIndex += 16;

                    // Get color table and indices
                    GetRGBColorTable(endPointA, endPointB, ref rgbColorTable);
                    BCHelpers.GetColorIndices(colorIndicesVal, ref colorIndicesTable);
                    GetAlphaColorTable(alphaEndPointA, alphaEndPointB, ref alphaColorTable);
                    GetAlphaColorIndices(alphaIndices, ref alphaColorIndicesTable);
                    var colorIndexPos = 0;

                    var mainPos = posOffset + (x * 4);
                    var partialBlock = y + 4 > height || x + 4 > width;

                    // Four rows
                    for (int i = 0; i < 4; i++)
                    {
                        var pixelPos = mainPos + (i * stride);

                        if (partialBlock && y + i >= height)
                        {
                            break;
                        }

                        // Four pixels in row
                        for (int j = 0; j < 4; j++)
                        {
                            if (partialBlock && x + j >= width)
                            {
                                colorIndexPos += 4 - j;
                                break;
                            }

                            var pixel = rgbColorTable[colorIndicesTable[colorIndexPos]];

                            dcmpPixels[pixelPos] = BCHelpers.FloatPixelToBytePixel(pixel.R);
                            dcmpPixels[pixelPos + 1] = BCHelpers.FloatPixelToBytePixel(pixel.G);
                            dcmpPixels[pixelPos + 2] = BCHelpers.FloatPixelToBytePixel(pixel.B);
                            dcmpPixels[pixelPos + 3] = (byte)alphaColorTable[alphaColorIndicesTable[colorIndexPos]];

                            pixelPos += 4;
                            colorIndexPos++;
                        }
                    }
                }
            }

            return dcmpPixels;
        }

        private static void GetRGBColorTable(ushort endPointA, ushort endPointB, ref DDSColor[] rgbColorTable)
        {
            uint procEndPointA = endPointA;
            uint procEndPointB = endPointB;

            var bitsRemaining = 16;

            var r = procEndPointA >> (bitsRemaining - 5);
            procEndPointA &= (uint)(1 << (bitsRemaining - 5)) - 1;
            bitsRemaining -= 5;

            var g = procEndPointA >> (bitsRemaining - 6);
            procEndPointA &= (uint)(1 << (bitsRemaining - 6)) - 1;
            bitsRemaining -= 6;

            var b = procEndPointA >> (bitsRemaining - 5);

            bitsRemaining = 16;
            var r2 = procEndPointB >> (bitsRemaining - 5);
            procEndPointB &= (uint)(1 << (bitsRemaining - 5)) - 1;
            bitsRemaining -= 5;

            var g2 = procEndPointB >> (bitsRemaining - 6);
            procEndPointB &= (uint)(1 << (bitsRemaining - 6)) - 1;
            bitsRemaining -= 6;

            var b2 = procEndPointB >> (bitsRemaining - 5);

            rgbColorTable[0] = new DDSColor()
            {
                R = r / 31.0f,
                G = g / 63.0f,
                B = b / 31.0f,
                A = 0
            };

            rgbColorTable[1] = new DDSColor()
            {
                R = r2 / 31.0f,
                G = g2 / 63.0f,
                B = b2 / 31.0f,
                A = 0
            };

            rgbColorTable[2] = new DDSColor()
            {
                R = (float)((2 * rgbColorTable[0].R) + rgbColorTable[1].R) / 3,
                G = (float)((2 * rgbColorTable[0].G) + rgbColorTable[1].G) / 3,
                B = (float)((2 * rgbColorTable[0].B) + rgbColorTable[1].B) / 3,
                A = 0
            };

            rgbColorTable[3] = new DDSColor()
            {
                R = (float)(rgbColorTable[0].R + (2 * rgbColorTable[1].R)) / 3,
                G = (float)(rgbColorTable[0].G + (2 * rgbColorTable[1].G)) / 3,
                B = (float)(rgbColorTable[0].B + (2 * rgbColorTable[1].B)) / 3,
                A = 0
            };
        }

        private static void GetAlphaColorTable(byte alphaEndPointA, byte alphaEndPointB, ref float[] alphaColorTable)
        {
            alphaColorTable[0] = alphaEndPointA;
            alphaColorTable[1] = alphaEndPointB;

            if (alphaEndPointA > alphaEndPointB)
            {
                alphaColorTable[2] = (float)Math.Round((6 * alphaEndPointA + alphaEndPointB) / 7f);
                alphaColorTable[3] = (float)Math.Round((5 * alphaEndPointA + 2 * alphaEndPointB) / 7f);
                alphaColorTable[4] = (float)Math.Round((4 * alphaEndPointA + 3 * alphaEndPointB) / 7f);
                alphaColorTable[5] = (float)Math.Round((3 * alphaEndPointA + 4 * alphaEndPointB) / 7f);
                alphaColorTable[6] = (float)Math.Round((2 * alphaEndPointA + 5 * alphaEndPointB) / 7f);
                alphaColorTable[7] = (float)Math.Round((alphaEndPointA + 6 * alphaEndPointB) / 7f);
            }
            else
            {
                alphaColorTable[2] = (float)Math.Round((4 * alphaEndPointA + alphaEndPointB) / 5f);
                alphaColorTable[3] = (float)Math.Round((3 * alphaEndPointA + 2 * alphaEndPointB) / 5f);
                alphaColorTable[4] = (float)Math.Round((2 * alphaEndPointA + 3 * alphaEndPointB) / 5f);
                alphaColorTable[5] = (float)Math.Round((alphaEndPointA + 4 * alphaEndPointB) / 5f);
                alphaColorTable[6] = 0;
                alphaColorTable[7] = 255;
            }
        }

        private static void GetAlphaColorIndices(byte[] alphaIndices, ref int[] alphaColorIndicesTable)
        {
            var alphaIndicesPadded = new byte[8];

            Array.Reverse(alphaIndices);
            Array.ConstrainedCopy(alphaIndices, 0, alphaIndicesPadded, 0, alphaIndices.Length);
            Array.Reverse(alphaIndicesPadded);

            var alphaIndicesVal = BitConverter.ToUInt64(alphaIndicesPadded, 0);
            alphaIndicesVal >>= 16;

            for (int i = 0; i < alphaColorIndicesTable.Length; i++)
            {
                alphaColorIndicesTable[i] = (int)(alphaIndicesVal & (1 << 3) - 1);
                alphaIndicesVal >>= 3;
            }
        }
    }
}