using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteGuiDir
    {
        public static FileCodeOutput ProcessGuiPath(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            if (gameID == GameID.xiii)
            {
                return GuiPathXIII(virtualPathData, virtualPath, gameID);
            }
            else
            {
                return GuiPathXIII2LR(virtualPathData, virtualPath, gameID);
            }
        }

        private static readonly string[] _validExtensions = new string[2]
        {
            ".imgb", ".xgr"
        };

        #region XIII
        private static FileCodeOutput GuiPathXIII(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2 and XIII-LR
        private static FileCodeOutput GuiPathXIII2LR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var fileExtn = Path.GetExtension(virtualPath);

            if (!_validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidatedGuiPath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath.StartsWith(PathGenConstants.GuiScenePath) && gameID == GameID.xiii || gameID == GameID.xiii2)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentAutoclipPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentClipbgPath) && gameID == GameID.xiii)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentFacePath) && gameID == GameID.xiii2 || gameID == GameID.xiiilr)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentFacebookPath) && gameID == GameID.xiiilr)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentMissionPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentMonsterPath) && gameID == GameID.xiii)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentPackPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentReviewPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentShopPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentStatusPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentTutorialPath))
            {
                isValid = true;
            }

            return isValid;
        }
    }
}