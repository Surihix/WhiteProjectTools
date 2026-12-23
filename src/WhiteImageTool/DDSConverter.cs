using IMGBlibrary_Core.Repack;
using System.Text;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteImageTool.Support.Structures;

namespace WhiteProjectTools.WhiteImageTool
{
    internal class DDSConverter
    {
        public static void ConverterMain(DDSData ddsDataLoaded, ConverterOptions converterOptions)
        {
            if (!File.Exists(ddsDataLoaded.Path))
            {
                SharedMethods.ErrorInTask($"Failed to locate file '{ddsDataLoaded.Path}'\nPlease ensure that the file exists in the proper location prior to previewing!");
            }

            var ddsDir = Path.GetDirectoryName(ddsDataLoaded.Path);
            var headerBlockFile = Path.Combine(ddsDir, converterOptions.OutFileName);

            switch (converterOptions.BlockType)
            {
                case ConverterFlags.BlockType.TXB:
                    headerBlockFile += ".txb";

                    if (File.Exists(headerBlockFile))
                    {
                        File.Delete(headerBlockFile);
                    }

                    ConvertToTXB(headerBlockFile, ddsDataLoaded);
                    break;

                case ConverterFlags.BlockType.VTEX:
                    headerBlockFile += ".vtex";

                    if (converterOptions.OutFileName.Length > 15)
                    {
                        SharedMethods.ErrorInTask($"DDS filename '{converterOptions.OutFileName}' is too long\nPlease ensure that the name is less than or equal to 15bytes!");
                    }

                    if (File.Exists(headerBlockFile))
                    {
                        File.Delete(headerBlockFile);
                    }

                    ConvertToVTEX(headerBlockFile, ddsDataLoaded);
                    break;
            }

            WriteGTEXChunk(headerBlockFile, converterOptions, ddsDataLoaded);

            if (converterOptions.IsNewIMGB)
            {
                converterOptions.IMGBPath = Path.Combine(ddsDir, converterOptions.OutFileName) + ".imgb";

                if (File.Exists(converterOptions.IMGBPath))
                {
                    File.Delete(converterOptions.IMGBPath);
                }
            }

            IMGBRepack2.RepackIMGBType2(headerBlockFile, converterOptions.IMGBPath, ddsDir);

            if (converterOptions.BlockType == ConverterFlags.BlockType.VTEX)
            {
                using (var vtexWriter = new BinaryWriter(new FileStream(headerBlockFile, FileMode.Open, FileAccess.Write)))
                {
                    var updatedLength = vtexWriter.BaseStream.Length;
                    updatedLength += ddsDataLoaded.CmpPixelsData.Length;

                    vtexWriter.BaseStream.Position = 16;
                    vtexWriter.WriteBytesUInt32((uint)updatedLength, false);
                }
            }
        }

        private static void ConvertToTXB(string headerBlockFile, DDSData ddsDataLoaded)
        {
            using (var headerBlockWriter = new BinaryWriter(new FileStream(headerBlockFile, FileMode.Append, FileAccess.Write)))
            {
                headerBlockWriter.Write(Encoding.ASCII.GetBytes("SEDB"), 0, 4);
                headerBlockWriter.Write(Encoding.ASCII.GetBytes("txb\0"), 0, 4);
                headerBlockWriter.WriteBytesUInt32(1, false);
                headerBlockWriter.Write((byte)0);
                headerBlockWriter.Write((byte)2);
                headerBlockWriter.WriteBytesUInt16(64, false);

                var mipInfoTableSize = ddsDataLoaded.SurfaceType == DDSFlags.SurfaceType.Cubemap ? (ddsDataLoaded.MipCount * 8) * 6 : ddsDataLoaded.MipCount * 8;
                var totalSize = 88 + mipInfoTableSize;

                headerBlockWriter.WriteBytesUInt32(totalSize, false);

                headerBlockWriter.Write(new byte[28], 0, 28);
                headerBlockWriter.WriteBytesUInt32(64, false);
                headerBlockWriter.Write(new byte[12], 0, 12);
            }
        }

        private static void ConvertToVTEX(string headerBlockFile, DDSData ddsDataLoaded)
        {
            using (var headerBlockWriter = new BinaryWriter(new FileStream(headerBlockFile, FileMode.Append, FileAccess.Write)))
            {
                headerBlockWriter.Write(Encoding.ASCII.GetBytes("SEDB"), 0, 4);
                headerBlockWriter.Write(Encoding.ASCII.GetBytes("vtex"), 0, 4);
                headerBlockWriter.Write(0);
                headerBlockWriter.Write((byte)0);
                headerBlockWriter.Write((byte)4);
                headerBlockWriter.WriteBytesUInt16(48, false);

                var mipInfoTableSize = ddsDataLoaded.SurfaceType == DDSFlags.SurfaceType.Cubemap ? (ddsDataLoaded.MipCount * 8) * 6 : ddsDataLoaded.MipCount * 8;
                var totalSize = 148 + mipInfoTableSize + (uint)ddsDataLoaded.CmpPixelsData.Length;
                headerBlockWriter.WriteBytesUInt32(totalSize, false);

                headerBlockWriter.Write(0);
                headerBlockWriter.WriteBytesUInt32(2288914432, false);
                headerBlockWriter.WriteBytesUInt32(4294967281, false);

                headerBlockWriter.Write(new byte[20], 0, 20);
                headerBlockWriter.WriteBytesUInt32(totalSize, false);
                headerBlockWriter.WriteBytesUInt16(1, false);
                headerBlockWriter.WriteBytesUInt16(1, false);
                headerBlockWriter.WriteBytesUInt16(2, false);
                headerBlockWriter.WriteBytesUInt16(2, false);
                headerBlockWriter.WriteBytesUInt32(28, false);
                headerBlockWriter.WriteBytesUInt32(24, false);
                headerBlockWriter.WriteBytesUInt32(60, false);
                headerBlockWriter.WriteBytesUInt32(48, false);
                headerBlockWriter.WriteBytesUInt32(44, false);
                headerBlockWriter.WriteBytesUInt32(1, false);
                headerBlockWriter.WriteBytesUInt32(1, false);
                headerBlockWriter.WriteBytesUInt32(28, false);
                headerBlockWriter.WriteBytesUInt32(60, false);
                headerBlockWriter.WriteBytesUInt32(1, false);
                headerBlockWriter.WriteBytesUInt32(40, false);

                var vtexNameData = new byte[16];
                var nameData = Encoding.ASCII.GetBytes(Path.GetFileNameWithoutExtension(headerBlockFile));
                Array.Copy(nameData, vtexNameData, nameData.Length);
                headerBlockWriter.Write(vtexNameData, 0, 16);

                var vtexExtnData = new byte[4];
                Array.Copy(Encoding.ASCII.GetBytes("xetv"), vtexExtnData, 4);
                headerBlockWriter.Write(vtexExtnData, 0, 4);

                headerBlockWriter.Write(0);
                headerBlockWriter.WriteBytesUInt32(1, false);
                headerBlockWriter.WriteBytesUInt32(100, false);

                var totalSizeNoVtexHeader = 24 + mipInfoTableSize + (uint)ddsDataLoaded.CmpPixelsData.Length;
                headerBlockWriter.WriteBytesUInt32(totalSizeNoVtexHeader, false);

                headerBlockWriter.Write(0);
            }
        }

        private static void WriteGTEXChunk(string headerBlockFile, ConverterOptions converterOptions, DDSData ddsDataLoaded)
        {
            using (var gtexWriter = new BinaryWriter(new FileStream(headerBlockFile, FileMode.Append, FileAccess.Write)))
            {
                gtexWriter.Write(Encoding.ASCII.GetBytes("GTEX"), 0, 4);
                gtexWriter.Write(converterOptions.GTEXVersion);
                gtexWriter.Write((byte)1);

                switch (ddsDataLoaded.Format)
                {
                    case DDSFlags.Format.BC1:
                        gtexWriter.Write((byte)24);
                        break;

                    case DDSFlags.Format.BC2:
                        gtexWriter.Write((byte)25);
                        break;

                    case DDSFlags.Format.BC3:
                        gtexWriter.Write((byte)26);
                        break;

                    case DDSFlags.Format.R8G8B8A8:
                        if (converterOptions.R8G8B8A8Type == "Type3")
                        {
                            gtexWriter.Write((byte)3);
                        }
                        else
                        {
                            gtexWriter.Write((byte)4);
                        }                   
                        break;

                    case DDSFlags.Format.R8:
                        gtexWriter.Write((byte)5);
                        break;
                }

                gtexWriter.Write((byte)ddsDataLoaded.MipCount);
                gtexWriter.Write((byte)2);

                var mipInfoTableSize = 0;

                switch (ddsDataLoaded.SurfaceType)
                {
                    case DDSFlags.SurfaceType.Classic:
                        gtexWriter.Write((byte)0);
                        mipInfoTableSize = (int)ddsDataLoaded.MipCount * 8;
                        break;

                    case DDSFlags.SurfaceType.Cubemap:
                        gtexWriter.Write((byte)1);
                        mipInfoTableSize = (int)(ddsDataLoaded.MipCount * 8) * 6;
                        break;

                    case DDSFlags.SurfaceType.Volumemap:
                        gtexWriter.Write((byte)2);
                        mipInfoTableSize = (int)ddsDataLoaded.MipCount * 8;
                        break;
                }

                gtexWriter.WriteBytesUInt16((ushort)ddsDataLoaded.Width, true);
                gtexWriter.WriteBytesUInt16((ushort)ddsDataLoaded.Height, true);

                if (ddsDataLoaded.SurfaceType == DDSFlags.SurfaceType.Volumemap)
                {
                    gtexWriter.WriteBytesUInt16((ushort)ddsDataLoaded.Depth, true);
                }
                else
                {
                    gtexWriter.WriteBytesUInt16(1, true);
                }

                gtexWriter.WriteBytesUInt32(24, true);
                gtexWriter.Write(0);
                gtexWriter.Write(new byte[mipInfoTableSize], 0, mipInfoTableSize);
            }
        }
    }
}