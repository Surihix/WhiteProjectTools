using System.Text;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteMovieDir
    {
        public static FileCodeOutput ProcessMoviePath(string virtualPath)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileName = Path.GetFileName(virtualPath).Replace("_us", "");

            if (Path.GetExtension(fileName) != ".bik")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid\nSpecified Path:\n{virtualPath}");
            }

            var fileNameNoExtn = Encoding.UTF8.GetBytes(Path.GetFileNameWithoutExtension(fileName));

            // Get FNV1 hash
            uint hash = 0x811C9DC5;

            for (int s = 0; s < fileNameNoExtn.Length; s++)
            {
                hash *= 0x01000193;
                hash ^= fileNameNoExtn[s];
            }

            // Finalize
            fileCodeOutput.FileCode = hash;
            fileCodeOutput.FileTypeID = 255;

            return fileCodeOutput;
        }
    }
}