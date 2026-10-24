using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories
{
    internal class WhiteTxtresDir
    {
        public static FileCodeOutput ProcessTxtresPath(string[] virtualPathData, string virtualPath, GameID gameID, Dictionary<string, int> zoneMappingDict)
        {
            if (Path.GetExtension(virtualPath) != ".ztr")
            {
                SharedMethods.ErrorInTask($"Specified file type for this path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            if (gameID == GameID.xiii)
            {
                return TxtresPathXIII(virtualPathData, virtualPath, gameID, zoneMappingDict);
            }
            else
            {
                return TxtresPathXIII2LR(virtualPathData, virtualPath, gameID, zoneMappingDict);
            }
        }

        #region XIII
        private static FileCodeOutput TxtresPathXIII(string[] virtualPathData, string virtualPath, GameID gameID, Dictionary<string, int> zoneMappingDict)
        {
            var fileCodeOutput = new FileCodeOutput();

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            var isValid = ValidateTxtresPath(startingPortion, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (startingPortion == PathGenConstants.TxtresAcPath)
            {
                var mainType = 228;

                var langID = GetLanguageID(fileName, virtualPath);

                var zoneID = 0;

                if (virtualPathData[2].StartsWith("ac_comn"))
                {
                    zoneID = 0;
                }
                else
                {
                    var acEventIDData = virtualPathData[2].Split("_");

                    if (acEventIDData.Length < 2)
                    {
                        SharedMethods.ErrorInTask($"Specified ac event id is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var zoneName = acEventIDData[1];
                    zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
                }

                var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(acID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified event ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(acID, bitIndex);
                bitIndex += 10;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (startingPortion == PathGenConstants.TxtresEventPath)
            {
                var mainType = 227;

                var langID = GetLanguageID(fileName, virtualPath);

                var zoneID = 0;

                if (virtualPathData[2].StartsWith("ev_comn"))
                {
                    zoneID = 0;
                }
                else
                {
                    var evEventIDData = virtualPathData[2].Split("_");

                    if (evEventIDData.Length < 2)
                    {
                        SharedMethods.ErrorInTask($"Specified ev event id is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var zoneName = evEventIDData[1];
                    zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
                }

                var evID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(evID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified event ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(evID, bitIndex);
                bitIndex += 10;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            if (startingPortion == PathGenConstants.TxtresZonePath)
            {
                var mainType = 229;

                var langID = GetLanguageID(fileName, virtualPath);

                var zoneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(zoneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified zone ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 10;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);
                bitIndex += 4;

                // 8 bits
                fileCodeMerged = fileCodeMerged.MergeBits(mainType, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
            }

            return fileCodeOutput;
        }
        #endregion

        #region XIII-2 and XIII-LR
        private static FileCodeOutput TxtresPathXIII2LR(string[] virtualPathData, string virtualPath, GameID gameID, Dictionary<string, int> zoneMappingDict)
        {
            var fileCodeOutput = new FileCodeOutput();

            var startingPortion = virtualPathData[0] + "/" + virtualPathData[1];

            var isValid = ValidateTxtresPath(startingPortion, gameID);

            if (!isValid)
            {
                SharedMethods.ErrorInTask($"Specified virtual path is unsupported or invalid!\nSpecified Path:\n{virtualPath}");
            }

            var fileName = Path.GetFileName(virtualPath);

            if (startingPortion == PathGenConstants.TxtresAcPath)
            {
                var langID = GetLanguageID(fileName, virtualPath);

                var groupVal = 4;

                var zoneID = 0;

                if (virtualPathData[2].StartsWith("ac_comn"))
                {
                    zoneID = 0;
                }
                else
                {
                    var acEventIDData = virtualPathData[2].Split("_");

                    if (acEventIDData.Length < 2)
                    {
                        SharedMethods.ErrorInTask($"Specified ac event id is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var zoneName = acEventIDData[1];
                    zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
                }

                var acID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(acID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified event ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(acID, bitIndex);
                bitIndex += 10;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(groupVal, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 224;
            }

            if (startingPortion == PathGenConstants.TxtresEventPath)
            {
                var langID = GetLanguageID(fileName, virtualPath);

                var groupVal = 3;

                var zoneID = 0;

                if (virtualPathData[2].StartsWith("ev_comn"))
                {
                    zoneID = 0;
                }
                else
                {
                    var evEventIDData = virtualPathData[2].Split("_");

                    if (evEventIDData.Length < 2)
                    {
                        SharedMethods.ErrorInTask($"Specified ev event id is invalid!\nSpecified Path:\n{virtualPath}");
                    }

                    var zoneName = evEventIDData[1];
                    zoneID = PathGenMethods.GetZoneID(zoneMappingDict, zoneName, virtualPath);
                }

                var evID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(evID, 999);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified event ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(evID, bitIndex);
                bitIndex += 10;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(groupVal, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 224;
            }

            if (startingPortion == PathGenConstants.TxtresZonePath)
            {
                var langID = GetLanguageID(fileName, virtualPath);

                var groupVal = 5;

                var zoneID = PathGenMethods.DeriveNumFromString(virtualPathData[2]);
                isValid = PathGenMethods.CheckDerivedNumber(zoneID, 255);

                if (!isValid)
                {
                    SharedMethods.ErrorInTask($"Specified zone ID is too large or invalid!\nSpecified Path:\n{virtualPath}");
                }

                long fileCodeMerged = 0;
                var bitIndex = 0;

                // 10 bits
                fileCodeMerged = fileCodeMerged.MergeBits(zoneID, bitIndex);
                bitIndex += 10;

                // 14 bits
                fileCodeMerged = fileCodeMerged.MergeBits(0, bitIndex);
                bitIndex += 14;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(groupVal, bitIndex);
                bitIndex += 4;

                // 4 bits
                fileCodeMerged = fileCodeMerged.MergeBits(langID, bitIndex);

                fileCodeOutput.FileCode = (uint)fileCodeMerged;
                fileCodeOutput.FileTypeID = 224;
            }

            return fileCodeOutput;
        }
        #endregion

        private static bool ValidateTxtresPath(string startingPortion, GameID gameID)
        {
            var isValid = false;

            if (startingPortion == PathGenConstants.TxtresAcPath)
            {
                if (gameID == GameID.xiii || gameID == GameID.xiii2)
                {
                    isValid = true;
                }
            }
            else if (startingPortion == PathGenConstants.TxtresEventPath)
            {
                isValid = true;
            }
            else if (startingPortion == PathGenConstants.TxtresZonePath)
            {
                isValid = true;
            }

            return isValid;
        }

        private static readonly Dictionary<string, int> LangIDsDict = new()
        {
            { "txtres_jp.ztr", 0 },
            { "txtres_us.ztr", 1 },
            { "txtres_uk.ztr", 2 },
            { "txtres_it.ztr", 3 },
            { "txtres_gr.ztr", 4 },
            { "txtres_fr.ztr", 5 },
            { "txtres_sp.ztr", 6 },
            { "txtres_ru.ztr", 7 },
            { "txtres_kr.ztr", 8 },
            { "txtres_ck.ztr", 9 },
            { "txtres_ch.ztr", 10 }
        };

        private static int GetLanguageID(string fileName, string virtualPath)
        {
            if (!LangIDsDict.ContainsKey(fileName))
            {
                SharedMethods.ErrorInTask($"Specified ztr filename is invalid!\nSpecified Path:\n{virtualPath}");
            }

            return LangIDsDict[fileName];
        }
    }
}