using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteImageViewer.Support.Structures;

namespace WhiteProjectTools.WhiteImageViewer
{
    internal class TRBHelpers
    {
        public static List<ImageHeaderBlockData> GetImgHeaderBlocks(string trbFile)
        {
            var imgHeaderBlocks = new List<ImageHeaderBlockData>();

            using (var trbReader = new BinaryReader(new FileStream(trbFile, FileMode.Open, FileAccess.Read, FileShare.Read)))
            {
                if (trbReader.ReadBytesString(8, false) != "SEDBRES ")
                {
                    SharedMethods.ErrorInTask("TRB file is invalid!");
                }

                _ = trbReader.BaseStream.Position = 48;
                var resourceIDsCount = trbReader.ReadUInt32();
                var idsStartOffset = trbReader.ReadUInt32();

                _ = trbReader.BaseStream.Position = 64;
                var resInfoTable = new TRBResourceInfo[resourceIDsCount];

                for (int i = 0; i < resourceIDsCount; i++)
                {
                    var trbResInfo = new TRBResourceInfo()
                    {
                        Index = trbReader.ReadUInt32(),
                        Offset = trbReader.ReadUInt32(),
                        Size = trbReader.ReadUInt32(),
                        Type = trbReader.ReadUInt32(),
                    };

                    resInfoTable[i] = trbResInfo;
                }

                var dataStartOffset = trbReader.BaseStream.Position;
                var resTypeTableOffset = dataStartOffset + resInfoTable[resourceIDsCount - 2].Offset;
                var idsTableOffset = dataStartOffset + idsStartOffset;
                var resourceCount = resourceIDsCount - 2;

                _ = trbReader.BaseStream.Position = resTypeTableOffset;
                var resTypeTable = new string[resourceCount];

                for (int i = 0; i < resourceCount; i++)
                {
                    resTypeTable[i] = trbReader.ReadBytesString(4, true);
                }

                if (!resTypeTable.Contains("txb"))
                {
                    SharedMethods.ErrorInTask("Unable to find image header blocks in the selected TRB file!");
                }

                _ = trbReader.BaseStream.Position = idsTableOffset;
                var idsTable = new string[resourceCount];

                for (int i = 0; i < resourceCount; i++)
                {
                    idsTable[i] = $"{trbReader.ReadStringTillNull()}.{resTypeTable[i]}";
                }

                for (int i = 0; i < resourceCount; i++)
                {
                    if (resTypeTable[i] != "txb")
                    {
                        continue;
                    }

                    _ = trbReader.BaseStream.Position = dataStartOffset + resInfoTable[i].Offset;

                    var currentHeaderBlockData = new byte[resInfoTable[i].Size];
                    _ = trbReader.BaseStream.Read(currentHeaderBlockData, 0, (int)resInfoTable[i].Size);

                    imgHeaderBlocks.Add(new ImageHeaderBlockData() { Name = Path.GetFileName(idsTable[i]), Data = currentHeaderBlockData });
                }
            }

            return imgHeaderBlocks;
        }
    }
}