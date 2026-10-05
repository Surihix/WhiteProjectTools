using static WhiteProjectTools.WhiteImageViewer.Support.Structures.DDSFlags;

namespace WhiteProjectTools.WhiteImageViewer.Support.Structures
{
    internal class DDSData
    {
        public string Path;
        public string Name;
        public SurfaceType SurfaceType;
        public uint Width;
        public uint Height;
        public uint Depth;
        public Format Format;
        public uint MipCount;
        public byte[] ImageFileData;
        public byte[] CmpPixelsData;
        public List<byte[]> DcmpPixelsPngDataList;
    }
}