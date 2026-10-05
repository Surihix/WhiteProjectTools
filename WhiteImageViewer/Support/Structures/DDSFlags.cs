namespace WhiteProjectTools.WhiteImageViewer.Support.Structures
{
    internal class DDSFlags
    {
        public enum SurfaceType
        {
            Classic,
            Cubemap,
            Volumemap
        }

        public enum Format
        {
            BC1,
            BC2,
            BC3,
            R8G8B8A8,
            R8G8B8A8_Mips
        }
    }
}