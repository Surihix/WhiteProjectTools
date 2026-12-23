using static WhiteProjectTools.WhiteImageTool.Support.Structures.ConverterFlags;

namespace WhiteProjectTools.WhiteImageTool.Support.Structures
{
    internal class ConverterOptions
    {
        public string OutFileName;
        public BlockType BlockType;
        public byte GTEXVersion;
        public string R8G8B8A8Type;
        public bool IsNewIMGB;
        public string IMGBPath;
    }
}