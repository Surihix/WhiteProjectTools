using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteImageViewer.Support.Structures;

namespace WhiteProjectTools.WhiteImageViewer
{
    internal class WPDHelpers
    {
        public static List<ImageHeaderBlockData> GetImgHeaderBlocks(string wpdTypeFile)
        {
            var imgHeaderBlocks = new List<ImageHeaderBlockData>();

            using (var wpdReader = new BinaryReader(new FileStream(wpdTypeFile, FileMode.Open, FileAccess.Read, FileShare.Read)))
            {
                if (wpdReader.ReadBytesString(4, false) != "WPD")
                {
                    SharedMethods.ErrorInTask("WPD file is invalid!");
                }

                var fileCount = wpdReader.ReadBytesUInt32(true);

                _ = wpdReader.BaseStream.Position = 16;

                for (int i = 0; i < fileCount; i++)
                {
                    var fileName = wpdReader.ReadBytesString(16, false);
                    var fileOffset = wpdReader.ReadBytesUInt32(true);
                    var fileSize = wpdReader.ReadBytesUInt32(true);
                    var fileType = wpdReader.ReadBytesString(4, false);

                    var currentPos = wpdReader.BaseStream.Position + 4;

                    if (fileType == "txbh" || fileType == "txb" || fileType == "vtex")
                    {
                        _ = wpdReader.BaseStream.Position = fileOffset;

                        var currentHeaderBlockData = new byte[(int)fileSize];
                        _ = wpdReader.BaseStream.Read(currentHeaderBlockData, 0, (int)fileSize);

                        imgHeaderBlocks.Add(new ImageHeaderBlockData() { Name = fileName, Data = currentHeaderBlockData });
                    }

                    _ = wpdReader.BaseStream.Position = currentPos;
                }

                if (imgHeaderBlocks.Count == 0)
                {
                    SharedMethods.ErrorInTask("Unable to find image header blocks in the selected pack file!");
                }
            }

            return imgHeaderBlocks;
        }
    }
}