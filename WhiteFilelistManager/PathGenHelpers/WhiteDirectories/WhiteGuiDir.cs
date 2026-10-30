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

            var isValid = ValidateGuiPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPath.StartsWith(PathGenConstants.GuiScenePath))
            {
                var sceneID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".xgr")
                {
                    var mainType = 120;

                    var categoryVal = 128;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 12;

                    // 4 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 4;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 8;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
                else
                {
                    var mainType = 121;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 12;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 12;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentAutoclipPath))
            {
                var mainType = 128;

                var categoryVal = 3;

                var autoclipID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(autoclipID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified autoclip ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(2, 1, autoclipID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentClipbgPath))
            {
                var mainType = 128;

                var categoryVal = 5;

                var clipbgID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(clipbgID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified clipbg ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, clipbgID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentMissionPath))
            {
                var mainType = 130;

                var missionPictID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(missionPictID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified ms_pict ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var grpIDiterator = 0;
                var grpID = 16;
                var internalID = 0;
                var currentIDinitial = 0;

                for (int i = 0; i < missionPictID + 1; i++)
                {
                    if (i == missionPictID)
                    {
                        internalID = fileExtn == ".xgr" ? internalID + 1 : internalID + 2;
                        break;
                    }

                    currentIDinitial += 256;
                    internalID = currentIDinitial;
                    grpIDiterator++;

                    if (grpIDiterator == 16)
                    {
                        grpIDiterator = 0;
                        grpID++;
                        internalID = 0;
                        currentIDinitial = 0;
                    }
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(grpID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentMonsterPath))
            {
                var mainType = 128;

                var categoryVal = 1;

                var monsterID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(monsterID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified monster ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, monsterID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 7 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentPackPath))
            {
                var mainType = 128;

                var categoryVal = 4;

                var packID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(packID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified pack ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, packID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentReviewPath))
            {
                var mainType = 128;

                var categoryVal = 32;

                var reviewID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(reviewID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified review ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, reviewID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentShopPath))
            {
                var mainType = 128;

                var shopID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(shopID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified shop ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(32, 0, shopID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentStatusPath))
            {
                var mainType = 128;

                var categoryVal = 3;

                var statusID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(statusID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified status ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, statusID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentTutorialPath))
            {
                var mainType = 128;

                var categoryVal = 4;

                var tutorialID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(tutorialID, 127);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified tutorial ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var langID = Path.GetFileNameWithoutExtension(virtualPath).Replace(".win32", "");
                langID = langID.Substring(langID.Length - 2);

                var internalID = GetInternalIDforTutorial(32, tutorialID, langID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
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

            var isValid = ValidateGuiPath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPath.StartsWith(PathGenConstants.GuiScenePath))
            {
                var fileExtnVal = fileExtn == ".xgr" ? 136 : 144;

                var sceneID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(fileExtnVal, bitIndex);
                bitIndex += 8;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentAutoclipPath))
            {
                var autoclipID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(autoclipID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified autoclip ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var rangeTypeV1 = autoclipID > 0 && autoclipID <= 409;

                long fileCodeMerged = 0;
                var bitIndex = 0;

                if (rangeTypeV1)
                {
                    // autoclip number in filename is used in 13-1. Code generation will slightly differ!
                    // Do not confuse this with the file number
                    var categoryVal = 3;
                    var internalID = GetInternalID(2, 1, autoclipID, fileExtn);

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                    bitIndex += 12;

                    // 11 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 11;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 5;
                }
                else
                {
                    var categoryVal = 2;
                    var internalID = GetInternalID(0, 500, autoclipID, fileExtn);

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                    bitIndex += 12;

                    // 11 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 11;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 5;
                }

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentClipbgPath))
            {
                var categoryVal = 5;

                var clipbgID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(clipbgID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified clipbg ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, clipbgID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentFacePath))
            {
                var categoryVal = 129;

                var faceID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(faceID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified face ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, faceID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentFacebookPath))
            {
                var categoryVal = 130;

                var facebookID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(facebookID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified facebook ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, facebookID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentMissionPath))
            {
                var categoryVal = 2;

                var missionPictID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(missionPictID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified ms_pict ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var grpIDiterator = 0;
                var grpID = 16;
                var internalID = 0;
                var currentIDinitial = 0;

                for (int i = 0; i < missionPictID + 1; i++)
                {
                    if (i == missionPictID)
                    {
                        internalID = fileExtn == ".xgr" ? internalID + 1 : internalID + 2;
                        break;
                    }

                    currentIDinitial += 256;
                    internalID = currentIDinitial;
                    grpIDiterator++;

                    if (grpIDiterator == 16)
                    {
                        grpIDiterator = 0;
                        grpID++;
                        internalID = 0;
                        currentIDinitial = 0;
                    }
                }

                long fileCodeMerged = 0;
                int bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(grpID, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentPackPath))
            {
                var categoryVal = 4;

                var packID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(packID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified pack ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, packID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentReviewPath))
            {
                var categoryVal = 32;

                var reviewID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(reviewID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified review ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, reviewID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentShopPath))
            {
                var shopID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(shopID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified shop ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(32, 0, shopID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 11 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 11;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 5;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentStatusPath))
            {
                var categoryVal = 3;

                var statusID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(statusID, 99);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified status ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var internalID = GetInternalID(0, 0, statusID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 8;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            if (virtualPath.StartsWith(PathGenConstants.GuiResidentTutorialPath))
            {
                var categoryVal = 4;

                var tutorialID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(tutorialID, 127);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified tutorial ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var langID = Path.GetFileNameWithoutExtension(virtualPath).Replace(".win32", "");
                langID = langID.Substring(langID.Length - 2);

                var internalID = GetInternalIDforTutorial(32, tutorialID, langID, fileExtn);

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(internalID, bitIndex);
                bitIndex += 12;

                // 11 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 11;

                // 5 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 5;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 128;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateGuiPath(string virtualPath, GameID gameID)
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
            else if (virtualPath.StartsWith(PathGenConstants.GuiResidentClipbgPath))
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

        private static int GetInternalID(int idCounterStart, int counterStart, int numInFileName, string fileExtn)
        {
            var currentFileID = idCounterStart;

            for (int i = counterStart; i < numInFileName + 1; i++)
            {
                if (i == numInFileName)
                {
                    currentFileID = fileExtn == ".xgr" ? currentFileID : currentFileID + 1;
                    break;
                }
                else
                {
                    currentFileID += 2;
                }
            }

            return currentFileID;
        }

        private static int GetInternalIDforTutorial(int internalIDStartCounter, int tutorialID, string langID, string fileExtn)
        {
            var internalID = internalIDStartCounter;

            for (int i = 1; i < tutorialID + 1; i++)
            {
                if (i == tutorialID)
                {
                    if (langID != "jp")
                    {
                        switch (langID)
                        {
                            case "us":
                                internalID += 2;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "uk":
                                internalID += 4;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "it":
                                internalID += 6;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "gr":
                                internalID += 8;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "fr":
                                internalID += 10;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "sp":
                                internalID += 12;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "ru":
                                internalID += 14;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "kr":
                                internalID += 16;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "ck":
                                internalID += 18;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;

                            case "ch":
                                internalID += 20;
                                internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                                break;
                        }
                    }
                    else
                    {
                        internalID = fileExtn == ".xgr" ? internalID : internalID + 1;
                    }

                    break;
                }
                else
                {
                    internalID += 22;
                    internalID += 10;
                }
            }

            return internalID;
        }
    }
}