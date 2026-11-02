using WhiteProjectTools.Support;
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

            var validExtensions = new string[7]
            {
                ".bin", ".imgb", ".lyb", ".vinsbin", ".wdb", ".wpb", ".xwp"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateScenePath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPath.StartsWith(PathGenConstants.SceneSPath))
            {
                var mainType = 112;

                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
                bitIndex += 8;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 16;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneAiPath))
            {
                var mainType = 112;

                var categoryVal = 128;

                var sceneAiID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sceneAiID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene_ai file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sceneAiID, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneTalkPath))
            {
                var mainType = 119;

                var categoryVal = 128;

                var talkID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(talkID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified talk file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(talkID, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneCameraScenePath))
            {
                if (virtualPathData.Length < 4)
                {
                    SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
                }

                var mainType = 114;

                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                bitIndex += 8;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 16;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (virtualPathData.Length == 5 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath))
            {
                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".imgb")    // scene#####_##_split_##.win32.imgb file
                {
                    var mainType = 18;

                    var splitName = fileName.Split('_');

                    if (splitName.Length < 4)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var preSplitID = Convert.ToInt32(splitName[1], 16);
                    isValid = PathGenMethods.CheckDerivedNumber(preSplitID, 31);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's prefixed split id '##_split' is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var splitID = Convert.ToInt32(splitName[3].Replace(".win32.imgb", ""), 16);
                    isValid = PathGenMethods.CheckDerivedNumber(splitID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's split id 'split_##' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    splitID = AdjustSplitID(splitID);

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 8;

                    // 6 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 6;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(splitID, bitIndex);
                    bitIndex += 8;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(preSplitID, bitIndex);
                    bitIndex += 5;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
                else
                {
                    var mainType = 0;

                    switch (fileExtn)
                    {
                        case ".bin":
                            mainType = 117;
                            break;

                        case ".lyb":
                            mainType = 113;
                            break;

                        case ".xwp":
                            mainType = 119;
                            break;
                    }

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 8;

                    // 16 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 16;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                }
            }

            if (virtualPathData.Length == 8 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath) && virtualPath.EndsWith(PathGenConstants.VFXVLeafInsBinVleafInstancePath))
            {
                var mainType = 114;

                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                bitIndex += 8;

                // 16 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 16;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2
        private static FileCodeOutput ScenePathXIII2(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new string[7]
            {
                ".bin", ".imgb", ".lyb", ".vinsbin", ".wdb", ".wpb", ".xwp"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateScenePath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPath.StartsWith(PathGenConstants.SceneSPath))
            {
                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
                bitIndex += 12;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 12;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneAiPath))
            {
                var categoryVal = 128;

                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneTalkPath))
            {
                var mainType = 7;

                var categoryVal = 128;

                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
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
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPathData.Length == 5 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath))
            {
                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".imgb")    // scene#####_##_split_##.win32.imgb file
                {
                    var splitName = fileName.Split('_');

                    if (splitName.Length < 4)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var preSplitID = Convert.ToInt32(splitName[1], 16);
                    isValid = PathGenMethods.CheckDerivedNumber(preSplitID, 31);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's prefixed split id '##_split' is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var splitID = Convert.ToInt32(splitName[3].Replace(".win32.imgb", ""), 16);
                    isValid = PathGenMethods.CheckDerivedNumber(splitID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's split id 'split_##' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    splitID = AdjustSplitID(splitID);

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 12;

                    // 2 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 2;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(splitID, bitIndex);
                    bitIndex += 8;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(preSplitID, bitIndex);
                    bitIndex += 5;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 144;
                }
                else
                {
                    var mainType = 0;

                    switch (fileExtn)
                    {
                        case ".bin":
                            mainType = 5;
                            break;

                        case ".lyb":
                            mainType = 1;
                            break;

                        case ".xwp":
                            mainType = 7;
                            break;
                    }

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
                    fileCodeOutput.FileTypeID = 112;
                }
            }

            if (virtualPathData.Length == 8 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath) && virtualPath.EndsWith(PathGenConstants.VFXVLeafInsBinVleafInstancePath))
            {
                var mainType = 4;

                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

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
                fileCodeOutput.FileTypeID = 112;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-LR
        private static FileCodeOutput ScenePathXIIILR(string[] virtualPathData, string virtualPath, GameID gameID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var validExtensions = new string[8]
            {
                ".bin", ".imgb", ".lyb", ".vinsbin", ".wdb", ".wpb", ".wpk", ".xwp"
            };

            var fileExtn = Path.GetExtension(virtualPath);

            if (!validExtensions.Contains(fileExtn))
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            var isValid = ValidateScenePath(virtualPath, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (virtualPath.StartsWith(PathGenConstants.SceneAiPath))
            {
                var categoryVal = 128;

                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
                bitIndex += 12;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                bitIndex += 8;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPath.StartsWith(PathGenConstants.SceneTalkPath))
            {
                var mainType = 7;

                var categoryVal = 128;

                var sID = PathGenMethods.DeriveNumFromString(fileName);
                isValid = PathGenMethods.CheckDerivedNumber(sID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 12 bits
                fileCodeMerged = fileCodeMerged.MergeBits(sID, bitIndex);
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
                fileCodeOutput.FileTypeID = 112;
            }

            if (virtualPathData.Length == 5 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath))
            {
                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                if (fileExtn == ".imgb")    // scene#####_##_split_##.win32.imgb file
                {
                    var splitName = fileName.Split('_');

                    if (splitName.Length < 4)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var preSplitID = Convert.ToInt32(splitName[1], 16);
                    isValid = PathGenMethods.CheckDerivedNumber(preSplitID, 31);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's prefixed split id '##_split' is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var splitID = Convert.ToInt32(splitName[3].Replace(".win32.imgb", ""), 16);
                    isValid = PathGenMethods.CheckDerivedNumber(splitID, 255);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay IMGB filename's split id 'split_##' is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    splitID = AdjustSplitID(splitID);

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);
                    bitIndex += 12;

                    // 2 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                    bitIndex += 2;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(splitID, bitIndex);
                    bitIndex += 8;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(preSplitID, bitIndex);
                    bitIndex += 5;

                    // 5 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 144;
                }
                else if (fileExtn == ".wpk") // scene#####_p###.win32.wpk file
                {
                    var splitName = fileName.Split('_');

                    if (splitName.Length < 2)
                    {
                        SharedMethods.ErrorInTask($"Specified scene/lay wpk filename is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var pID = PathGenMethods.DeriveNumFromString(splitName[1]);
                    isValid = PathGenMethods.CheckDerivedNumber(pID, 999);

                    if (!isValid)
                    {
                        SharedMethods.ErrorInTask($"Specified file ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var categoryVal = 7;

                    long fileCodeMerged = 0;
                    var bitIndex = 0;

                    // 8 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(categoryVal, bitIndex);
                    bitIndex += 8;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(pID, bitIndex);
                    bitIndex += 12;

                    // 12 bits
                    fileCodeMerged = fileCodeMerged.MergeBits(sceneID, bitIndex);

                    fileCodeOutput.FileCode = (uint)fileCodeMerged;
                    fileCodeOutput.FileTypeID = 48;
                }
                else
                {
                    var mainType = 0;

                    switch (fileExtn)
                    {
                        case ".bin":
                            mainType = 5;
                            break;

                        case ".lyb":
                            mainType = 1;
                            break;

                        case ".xwp":
                            mainType = 7;
                            break;
                    }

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
                    fileCodeOutput.FileTypeID = 112;
                }
            }

            if (virtualPathData.Length == 8 && virtualPath.StartsWith(PathGenConstants.SceneLayScenePath) && virtualPath.EndsWith(PathGenConstants.VFXVLeafInsBinVleafInstancePath))
            {
                var mainType = 4;

                var sceneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(sceneID, 998);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified scene ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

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
                fileCodeOutput.FileTypeID = 112;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateScenePath(string virtualPath, GameID gameID)
        {
            var isValid = false;

            if (virtualPath.StartsWith(PathGenConstants.SceneSPath) && gameID == GameID.xiii || gameID == GameID.xiii2)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SceneAiPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SceneTalkPath))
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SceneCameraScenePath) && gameID == GameID.xiii)
            {
                isValid = true;
            }
            else if (virtualPath.StartsWith(PathGenConstants.SceneLayScenePath))
            {
                isValid = true;
            }

            return isValid;
        }


        private static int AdjustSplitID(int splitID)
        {
            var currentSplitID = 0;

            for (int i = 0; i < splitID + 1; i++)
            {
                if (i == splitID)
                {
                    break;
                }
                else
                {
                    currentSplitID += 2;
                }
            }

            return currentSplitID;
        }
    }
}