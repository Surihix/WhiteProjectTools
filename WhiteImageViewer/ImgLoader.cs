using IMGBlibrary_Core.Load;
using IMGBlibrary_Core.Support;
using MiniDDSLibrary;
using System.Drawing.Imaging;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteImageViewer.Support.Structures;

namespace WhiteProjectTools.WhiteImageViewer
{
    internal class ImgLoader
    {
        public static DDSData LoadImageFile(byte[] imgHeaderBlockData, string imgHeaderBlockName, string imgbFile)
        {
            var ddsData = new DDSData()
            {
                Name = Path.GetFileNameWithoutExtension(imgHeaderBlockName)
            };

            var ddsImgData = IMGBLoad.LoadIMGB(imgHeaderBlockData, imgHeaderBlockName, File.ReadAllBytes(imgbFile), false);

            if (ddsImgData.Length == 0)
            {
                SharedMethods.ErrorInTask($"Failed to load image {ddsData.Name}!");
            }

            ddsData.ImageFileData = ddsImgData;

            using (var ddsReader = new BinaryReader(new MemoryStream(ddsImgData)))
            {
                var ddsMagic = ddsReader.ReadBytesString(4, false);

                if (ddsMagic != "DDS ")
                {
                    SharedMethods.ErrorInTask("Specified DDS file is invalid!");
                }

                _ = ddsReader.BaseStream.Position = 12;
                ddsData.Height = ddsReader.ReadUInt32();
                ddsData.Width = ddsReader.ReadUInt32();

                _ = ddsReader.BaseStream.Position = 24;
                ddsData.Depth = ddsReader.ReadUInt32();
                ddsData.MipCount = ddsReader.ReadUInt32();

                _ = ddsReader.BaseStream.Position = 84;
                var formatVal = ddsReader.ReadBytesString(4, false);

                switch (formatVal)
                {
                    case "DXT1":
                        ddsData.Format = DDSFlags.Format.BC1;
                        break;

                    case "DXT3":
                        ddsData.Format = DDSFlags.Format.BC2;
                        break;

                    case "DXT5":
                        ddsData.Format = DDSFlags.Format.BC3;
                        break;

                    default:
                        if (ddsReader.ReadByte() == 8)
                        {
                            ddsData.Format = DDSFlags.Format.R8;
                        }
                        else
                        {
                            ddsData.Format = DDSFlags.Format.R8G8B8A8;
                        }
                        break;
                }

                _ = ddsReader.BaseStream.Position = 112;
                var caps2 = ddsReader.ReadUInt32();

                switch (caps2)
                {
                    case 0:
                        ddsData.SurfaceType = DDSFlags.SurfaceType.Classic;
                        break;

                    case 65024:
                        ddsData.SurfaceType = DDSFlags.SurfaceType.Cubemap;
                        ddsData.Name = $"{Path.GetFileNameWithoutExtension(imgHeaderBlockName)}_cbmap";
                        break;

                    case 2097152:
                        ddsData.SurfaceType = DDSFlags.SurfaceType.Volumemap;
                        ddsData.Name = $"{Path.GetFileNameWithoutExtension(imgHeaderBlockName)}_volume";
                        break;
                }

                _ = ddsReader.BaseStream.Position = 128;
                var readLength = ddsReader.BaseStream.Length - 128;
                ddsData.CmpPixelsData = ddsReader.ReadBytes((int)readLength);

                switch (ddsData.SurfaceType)
                {
                    case DDSFlags.SurfaceType.Classic:
                        LoadCLassicTxtr(ddsData);
                        break;

                    case DDSFlags.SurfaceType.Cubemap:
                        LoadCubemapTxtr(ddsData);
                        break;

                    case DDSFlags.SurfaceType.Volumemap:
                        LoadVolumeMapTxtr(ddsData);
                        break;
                }
            }

            return ddsData;
        }

        private static void LoadCLassicTxtr(DDSData ddsData)
        {
            ddsData.DcmpPixelsPngDataList = new List<byte[]>();

            var dcmpPixelsData = Array.Empty<byte>();

            switch (ddsData.Format)
            {
                case DDSFlags.Format.BC1:
                    dcmpPixelsData = BC1Decoder.DecompressPixels(ddsData.CmpPixelsData, ddsData.Height, ddsData.Width);
                    break;

                case DDSFlags.Format.BC2:
                    dcmpPixelsData = BC2Decoder.DecompressPixels(ddsData.CmpPixelsData, ddsData.Height, ddsData.Width);
                    break;

                case DDSFlags.Format.BC3:
                    dcmpPixelsData = BC3Decoder.DecompressPixels(ddsData.CmpPixelsData, ddsData.Height, ddsData.Width);
                    break;

                case DDSFlags.Format.R8:
                case DDSFlags.Format.R8G8B8A8:
                    dcmpPixelsData = ddsData.CmpPixelsData;
                    break;
            }

            ddsData.DcmpPixelsPngDataList.Add(GetPNGData(dcmpPixelsData, ddsData));
        }

        private static void LoadCubemapTxtr(DDSData ddsData)
        {
            ddsData.DcmpPixelsPngDataList = new List<byte[]>();

            var dcmpPixelsDataList = new List<byte[]>();

            var copyIndex = 0;

            for (int i = 0; i < 6; i++)
            {
                var ddsDataProc = new DDSData()
                {
                    Width = ddsData.Width,
                    Height = ddsData.Height,
                    Format = ddsData.Format
                };

                for (int j = 0; j < ddsData.MipCount; j++)
                {
                    var currentMipSize = ComputeMipSize(ddsDataProc);

                    if (j == 0)
                    {
                        var processArray = new byte[currentMipSize];
                        Array.ConstrainedCopy(ddsData.CmpPixelsData, copyIndex, processArray, 0, currentMipSize);

                        var dcmpPixelsData = Array.Empty<byte>();

                        switch (ddsData.Format)
                        {
                            case DDSFlags.Format.BC1:
                                dcmpPixelsData = BC1Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                                break;

                            case DDSFlags.Format.BC2:
                                dcmpPixelsData = BC2Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                                break;

                            case DDSFlags.Format.BC3:
                                dcmpPixelsData = BC3Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                                break;

                            case DDSFlags.Format.R8:
                            case DDSFlags.Format.R8G8B8A8:
                                dcmpPixelsData = processArray;
                                break;
                        }

                        dcmpPixelsDataList.Add(dcmpPixelsData);
                    }

                    copyIndex += currentMipSize;
                    NextMipHeightWidth(ddsDataProc);
                }
            }

            if (dcmpPixelsDataList.Count > 1)
            {
                ddsData.DcmpPixelsPngDataList = new List<byte[]>()
                {
                    GetCubemapPNGData(ddsData, dcmpPixelsDataList)
                };
            }
        }

        private static void LoadVolumeMapTxtr(DDSData ddsData)
        {
            ddsData.DcmpPixelsPngDataList = new List<byte[]>();

            var copyIndex = 0;

            for (int i = 0; i < ddsData.Depth; i++)
            {
                var ddsDataProc = new DDSData()
                {
                    Width = ddsData.Width,
                    Height = ddsData.Height,
                    Format = ddsData.Format
                };

                var currentMipSize = ComputeMipSize(ddsDataProc);
                var processArray = new byte[currentMipSize];
                Array.ConstrainedCopy(ddsData.CmpPixelsData, copyIndex, processArray, 0, currentMipSize);

                var dcmpPixelsData = Array.Empty<byte>();

                switch (ddsData.Format)
                {
                    case DDSFlags.Format.BC1:
                        dcmpPixelsData = BC1Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                        break;

                    case DDSFlags.Format.BC2:
                        dcmpPixelsData = BC2Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                        break;

                    case DDSFlags.Format.BC3:
                        dcmpPixelsData = BC3Decoder.DecompressPixels(processArray, ddsDataProc.Height, ddsDataProc.Width);
                        break;

                    case DDSFlags.Format.R8:
                    case DDSFlags.Format.R8G8B8A8:
                        dcmpPixelsData = processArray;
                        break;
                }

                ddsData.DcmpPixelsPngDataList.Add(GetPNGData(dcmpPixelsData, ddsData));

                copyIndex += currentMipSize;
            }
        }

        private static int ComputeMipSize(DDSData ddsDataProc)
        {
            int mipSize = 0;

            switch (ddsDataProc.Format)
            {
                case DDSFlags.Format.R8:
                    mipSize = (int)ddsDataProc.Height * (int)ddsDataProc.Width;
                    break;

                case DDSFlags.Format.R8G8B8A8:
                    mipSize = (int)ddsDataProc.Height * (int)ddsDataProc.Width * 4;
                    break;

                case DDSFlags.Format.BC1:
                    ddsDataProc.Height += (4 - ddsDataProc.Height % 4) % 4;
                    ddsDataProc.Width += (4 - ddsDataProc.Width % 4) % 4;
                    mipSize = (int)ddsDataProc.Height * (int)ddsDataProc.Width * 4 / 8;
                    break;

                case DDSFlags.Format.BC2:
                case DDSFlags.Format.BC3:
                    ddsDataProc.Height += (4 - ddsDataProc.Height % 4) % 4;
                    ddsDataProc.Width += (4 - ddsDataProc.Width % 4) % 4;
                    mipSize = (int)ddsDataProc.Height * (int)ddsDataProc.Width * 4 / 4;
                    break;
            }

            return mipSize;
        }

        private static void NextMipHeightWidth(DDSData ddsDataProc)
        {
            switch (ddsDataProc.Format)
            {
                case DDSFlags.Format.BC1:
                case DDSFlags.Format.BC2:
                case DDSFlags.Format.BC3:
                    ddsDataProc.Height /= 2;

                    if (ddsDataProc.Height < 4)
                    {
                        ddsDataProc.Height = 4;
                    }

                    ddsDataProc.Width /= 2;

                    if (ddsDataProc.Width < 4)
                    {
                        ddsDataProc.Width = 4;
                    }
                    break;

                case DDSFlags.Format.R8:
                case DDSFlags.Format.R8G8B8A8:
                    if (ddsDataProc.Height != 1)
                    {
                        ddsDataProc.Height /= 2;
                    }

                    if (ddsDataProc.Width != 1)
                    {
                        ddsDataProc.Width /= 2;
                    }
                    break;
            }
        }

        private static byte[] GetPNGData(byte[] dcmpPixelsData, DDSData ddsData)
        {
            var pngData = Array.Empty<byte>();

            using (var pixelsData = new MemoryStream(dcmpPixelsData))
            {
                using (var pixelReader = new BinaryReader(pixelsData))
                {
                    int currentPixel;
                    byte red = 0;
                    byte green = 0;
                    byte blue = 0;
                    byte alpha = 0;
                    Color pixelColor;

                    using (var finalImg = new Bitmap((int)ddsData.Width, (int)ddsData.Height))
                    {
                        using (var pngStream = new MemoryStream())
                        {
                            for (int y = 0; y < ddsData.Height; y++)
                            {
                                for (int x = 0; x < ddsData.Width; x++)
                                {
                                    currentPixel = (y * (int)ddsData.Width) + x;

                                    switch (ddsData.Format)
                                    {
                                        case DDSFlags.Format.R8G8B8A8:
                                            pixelReader.BaseStream.Position = currentPixel * 4;
                                            blue = pixelReader.ReadByte();
                                            green = pixelReader.ReadByte();
                                            red = pixelReader.ReadByte();
                                            alpha = pixelReader.ReadByte();
                                            break;

                                        case DDSFlags.Format.R8:
                                            pixelReader.BaseStream.Position = currentPixel;
                                            var rgbaCol = pixelReader.ReadByte();
                                            blue = rgbaCol;
                                            green = rgbaCol;
                                            red = rgbaCol;
                                            alpha = rgbaCol;
                                            break;

                                        default:
                                            pixelReader.BaseStream.Position = currentPixel * 4;
                                            red = pixelReader.ReadByte();
                                            green = pixelReader.ReadByte();
                                            blue = pixelReader.ReadByte();
                                            alpha = pixelReader.ReadByte();
                                            break;
                                    }

                                    pixelColor = Color.FromArgb(alpha, red, green, blue);
                                    finalImg.SetPixel(x, y, pixelColor);
                                }
                            }

                            finalImg.Save(pngStream, ImageFormat.Png);

                            _ = pngStream.Position = 0;
                            pngData = pngStream.ToArray();
                        }
                    }
                }
            }

            return pngData;
        }

        private static byte[] GetCubemapPNGData(DDSData ddsData, List<byte[]> pngDataList)
        {
            var cubemapPngData = Array.Empty<byte>();

            Color pixelColor;

            var baseCanvasWidth = ddsData.Width * 4;
            var baseCanvasHeight = ddsData.Height * 3;

            using (var finalImg = new Bitmap((int)baseCanvasWidth, (int)baseCanvasHeight))
            {
                using (var pngStream = new MemoryStream())
                {
                    // Base Canvas
                    for (int y = 0; y < baseCanvasHeight; y++)
                    {
                        for (int x = 0; x < baseCanvasWidth; x++)
                        {
                            pixelColor = Color.FromArgb(0, 0, 0);
                            finalImg.SetPixel(x, y, pixelColor);
                        }
                    }

                    var faceIndex = 0;

                    for (int y = 0; y < baseCanvasHeight; y++)
                    {
                        if (faceIndex == 6)
                        {
                            break;
                        }

                        for (int x = 0; x < baseCanvasWidth; x++)
                        {
                            if (faceIndex == 6)
                            {
                                break;
                            }

                            var xOffset = 0;
                            var yOffset = 0;
                            var dcmpPixelsData = pngDataList[faceIndex];

                            using (var pixelReader = new BinaryReader(new MemoryStream(dcmpPixelsData)))
                            {
                                switch (faceIndex)
                                {
                                    case 0: // center 3
                                        xOffset = (int)(baseCanvasWidth / 2);
                                        yOffset = (int)(baseCanvasHeight / 3);
                                        x = xOffset;
                                        y = yOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;

                                    case 1: // center 1
                                        xOffset = 0;
                                        yOffset = (int)(baseCanvasHeight / 3);
                                        y = yOffset;
                                        x = xOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;

                                    case 2: // top
                                        xOffset = (int)(baseCanvasWidth / 4);
                                        yOffset = 0;
                                        x = xOffset;
                                        y = yOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;

                                    case 3: // bottom
                                        xOffset = (int)(baseCanvasWidth / 4);
                                        yOffset = (int)(baseCanvasWidth / 2);
                                        x = xOffset;
                                        y = yOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;

                                    case 4: // center 2
                                        xOffset = (int)(baseCanvasWidth / 4);
                                        yOffset = (int)(baseCanvasHeight / 3);
                                        x = xOffset;
                                        y = yOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;

                                    case 5: // center 4
                                        xOffset = (int)(baseCanvasWidth - ddsData.Width);
                                        yOffset = (int)(baseCanvasHeight / 3);
                                        x = xOffset;
                                        y = yOffset;
                                        DrawCubemapFace(ddsData, x, xOffset, pixelReader, finalImg, y);
                                        break;
                                }
                              
                                faceIndex++;
                            }
                        }
                    }

                    finalImg.Save(pngStream, ImageFormat.Png);

                    _ = pngStream.Position = 0;
                    cubemapPngData = pngStream.ToArray();
                }
            }

            return cubemapPngData;
        }

        private static void DrawCubemapFace(DDSData ddsData, int x, int xOffset, BinaryReader pixelReader, Bitmap finalImg, int y)
        {
            int currentPixel;
            byte red;
            byte green;
            byte blue;
            byte alpha;
            Color pixelColor;

            for (int j = 0; j < ddsData.Height; j++)
            {
                x = xOffset;

                for (int k = 0; k < ddsData.Width; k++)
                {
                    currentPixel = (j * (int)ddsData.Width) + k;

                    switch (ddsData.Format)
                    {
                        case DDSFlags.Format.R8G8B8A8:
                            pixelReader.BaseStream.Position = currentPixel * 4;
                            blue = pixelReader.ReadByte();
                            green = pixelReader.ReadByte();
                            red = pixelReader.ReadByte();
                            alpha = pixelReader.ReadByte();
                            break;

                        case DDSFlags.Format.R8:
                            pixelReader.BaseStream.Position = currentPixel;
                            var rgbaCol = pixelReader.ReadByte();
                            blue = rgbaCol;
                            green = rgbaCol;
                            red = rgbaCol;
                            alpha = rgbaCol;
                            break;

                        default:
                            pixelReader.BaseStream.Position = currentPixel * 4;
                            red = pixelReader.ReadByte();
                            green = pixelReader.ReadByte();
                            blue = pixelReader.ReadByte();
                            alpha = pixelReader.ReadByte();
                            break;
                    }

                    pixelColor = Color.FromArgb(alpha, red, green, blue);
                    finalImg.SetPixel(x, y, pixelColor);
                    x++;
                }
                y++;
            }
        }

        public static List<DDSData> LoadImageDataBatch(List<ImageHeaderBlockData> imgHeaderBlocks, string imgbFile)
        {
            var ddsDataList = new List<DDSData>();

            for (int i = 0; i < imgHeaderBlocks.Count; i++)
            {
                var ddsData = LoadImageFile(imgHeaderBlocks[i].Data, imgHeaderBlocks[i].Name, imgbFile);
                ddsDataList.Add(ddsData);
            }

            IMGBLibraryHandler.EndCurrentLibrarySession();

            return ddsDataList;
        }
    }
}