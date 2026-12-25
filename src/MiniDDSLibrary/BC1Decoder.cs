using static WhiteProjectTools.MiniDDSLibrary.Structures;

namespace WhiteProjectTools.MiniDDSLibrary
{
    public class BC1Decoder
    {
        public static byte[] DecompressPixels(byte[] cmpPixelsData, uint height, uint width)
        {
            var dcmpPixels = new byte[width * height * 4];
            var stride = (int)width * 4;

            int dataIndex = 0;
            var rgbaColorTable = new DDSColor[4];
            var colorIndicesTable = new int[16];

            // Iterate total rows
            for (int y = 0; y < height; y += 4)
            {
                var posOffset = y * stride;

                // Iterate over pixels in the row
                for (int x = 0; x < width; x += 4)
                {
                    // Read data from BC block (8 bytes)
                    var endPointA = BitConverter.ToUInt16(cmpPixelsData, dataIndex);
                    var endPointB = BitConverter.ToUInt16(cmpPixelsData, dataIndex + 2);
                    var colorIndicesVal = BitConverter.ToUInt32(cmpPixelsData, dataIndex + 4);
                    dataIndex += 8;

                    // Get color table and indices
                    GetRGBAColorTable(endPointA, endPointB, ref rgbaColorTable);
                    BCHelpers.GetColorIndices(colorIndicesVal, ref colorIndicesTable);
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

                            var pixel = rgbaColorTable[colorIndicesTable[colorIndexPos]];

                            dcmpPixels[pixelPos] = BCHelpers.FloatPixelToBytePixel(pixel.R);
                            dcmpPixels[pixelPos + 1] = BCHelpers.FloatPixelToBytePixel(pixel.G);
                            dcmpPixels[pixelPos + 2] = BCHelpers.FloatPixelToBytePixel(pixel.B);
                            dcmpPixels[pixelPos + 3] = (byte)pixel.A;

                            pixelPos += 4;
                            colorIndexPos++;
                        }
                    }
                }
            }

            return dcmpPixels;
        }

        private static void GetRGBAColorTable(ushort endPointA, ushort endPointB, ref DDSColor[] rgbaColorTable)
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

            rgbaColorTable[0] = new DDSColor()
            {
                R = r / 31.0f,
                G = g / 63.0f,
                B = b / 31.0f,
                A = 255
            };

            rgbaColorTable[1] = new DDSColor()
            {
                R = r2 / 31.0f,
                G = g2 / 63.0f,
                B = b2 / 31.0f,
                A = 255
            };

            if (endPointA <= endPointB)
            {
                rgbaColorTable[2] = new DDSColor()
                {
                    R = (rgbaColorTable[0].R + rgbaColorTable[1].R) / 2,
                    G = (rgbaColorTable[0].G + rgbaColorTable[1].G) / 2,
                    B = (rgbaColorTable[0].B + rgbaColorTable[1].B) / 2,
                    A = 255
                };

                rgbaColorTable[3] = new DDSColor()
                {
                    R = 0,
                    G = 0,
                    B = 0,
                    A = 0
                };
            }
            else
            {
                rgbaColorTable[2] = new DDSColor()
                {
                    R = (float)((2 * rgbaColorTable[0].R) + rgbaColorTable[1].R) / 3,
                    G = (float)((2 * rgbaColorTable[0].G) + rgbaColorTable[1].G) / 3,
                    B = (float)((2 * rgbaColorTable[0].B) + rgbaColorTable[1].B) / 3,
                    A = 255
                };

                rgbaColorTable[3] = new DDSColor()
                {
                    R = (float)(rgbaColorTable[0].R + (2 * rgbaColorTable[1].R)) / 3,
                    G = (float)(rgbaColorTable[0].G + (2 * rgbaColorTable[1].G)) / 3,
                    B = (float)(rgbaColorTable[0].B + (2 * rgbaColorTable[1].B)) / 3,
                    A = 255
                };
            }
        }
    }
}