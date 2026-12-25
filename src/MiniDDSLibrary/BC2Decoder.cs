using static WhiteProjectTools.MiniDDSLibrary.Structures;

namespace WhiteProjectTools.MiniDDSLibrary
{
    public class BC2Decoder
    {
        public static byte[] DecompressPixels(byte[] cmpPixelsData, uint height, uint width)
        {
            var dcmpPixels = new byte[width * height * 4];

            var stride = (int)width * 4;

            int dataIndex = 0;
            var rgbColorTable = new DDSColor[4];
            var colorIndicesTable = new int[16];
            var alphaColorTable = new float[16];

            // Iterate total rows
            for (int y = 0; y < height; y += 4)
            {
                var posOffset = y * stride;

                // Iterate over pixels in the row
                for (int x = 0; x < width; x += 4)
                {
                    // Read data from BC block (16 bytes)
                    var alphaValA = BitConverter.ToUInt32(cmpPixelsData, dataIndex);
                    var alphaValB = BitConverter.ToUInt32(cmpPixelsData, dataIndex + 4);
                    var endPointA = BitConverter.ToUInt16(cmpPixelsData, dataIndex + 8);
                    var endPointB = BitConverter.ToUInt16(cmpPixelsData, dataIndex + 10);
                    var colorIndicesVal = BitConverter.ToUInt32(cmpPixelsData, dataIndex + 12);
                    dataIndex += 16;

                    // Get color table and indices
                    GetRGBColorTable(endPointA, endPointB, ref rgbColorTable);
                    BCHelpers.GetColorIndices(colorIndicesVal, ref colorIndicesTable);
                    GetAlphaColorTable(alphaValA, alphaValB, ref alphaColorTable);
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
                            dcmpPixels[pixelPos + 3] = BCHelpers.FloatPixelToBytePixel(alphaColorTable[colorIndexPos]);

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

        private static void GetAlphaColorTable(uint alphaValA, uint alphaValB, ref float[] alphaColorTable)
        {
            var tableIndex = 0;

            for (int i = 0; i < 8; i++)
            {
                alphaColorTable[tableIndex] = ((int)(alphaValA & (1 << 4) - 1)) / 15.0f;
                alphaValA >>= 4;
                tableIndex++;
            }

            for (int i = 0; i < 8; i++)
            {
                alphaColorTable[tableIndex] = ((int)(alphaValB & (1 << 4) - 1)) / 15.0f;
                alphaValB >>= 4;
                tableIndex++;
            }
        }
    }
}