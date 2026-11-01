using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteSceneDir
    {
        private static readonly string[] _validExtensions = new string[7]
        {
            ".bin", ".imgb", ".lyb", ".vinsbin", ".wdb", ".wpb", ".xwp"
        };

        public static FileCodeOutput ProcessScenePath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return ScenePathXIII(virtualPathData, virtualPath, gameID);
            }
            else if (gameID == GameID.xiii2)
            {
                return ScenePathXIII2(virtualPathData, virtualPath, gameID);
            }
            else
            {
                return ScenePathXIIILR(virtualPathData, virtualPath, gameID);
            }
        }

        #region XIII
        private static FileCodeOutput ScenePathXIII(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput ScenePathXIII2(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput ScenePathXIIILR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            return fileCodeOutput;
        }
        #endregion
    }
}