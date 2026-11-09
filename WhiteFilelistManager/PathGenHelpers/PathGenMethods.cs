using WhiteProjectTools.Support;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenMethods
    {
        public static int DeriveNumFromString(string numberedString)
        {
            var foundNumsList = new List<int>();

            for (int i = 0; i < numberedString.Length; i++)
            {
                if (numberedString[i] == '.')
                {
                    break;
                }

                if (numberedString[i] == ' ')
                {
                    SharedMethods.ErrorInTask("Number contains spaces");
                    break;
                }

                if (char.IsDigit(numberedString[i]))
                {
                    foundNumsList.Add(int.Parse(Convert.ToString(numberedString[i])));
                }
            }

            var foundNumStr = "";
            foreach (var n in foundNumsList)
            {
                foundNumStr += n;
            }

            var hasParsed = int.TryParse(foundNumStr, out int foundNum);

            if (hasParsed)
            {
                return foundNum;
            }
            else
            {
                return -1;
            }
        }

        public static bool CheckDerivedNumber(int derivedNum, int limit)
        {
            if (derivedNum == -1)
            {
                return false;
            }

            if (derivedNum <= limit)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private static void LoadMappingDataToDict(StreamReader zoneMappingReader, Dictionary<string, int> zoneMappingDict)
        {
            while (true)
            {
                var readline = zoneMappingReader.ReadLine();

                if (string.IsNullOrEmpty(readline) || readline == "\r\n" || readline == "\n")
                {
                    break;
                }

                var readLineData = readline.Split('|');
                zoneMappingDict.Add(readLineData[0].Trim(), int.Parse(readLineData[1].Trim()));
            }
        }

        public static string[] AdjustPathsForBatchMode(string dirToGeneratePaths)
        {
            var filesInDir = new DirectoryInfo(dirToGeneratePaths).GetFiles("*.*", SearchOption.AllDirectories);

            if (filesInDir.Length == 0)
            {
                SharedMethods.ErrorInTask("Specified directory is empty!");
            }

            var adjustPathStringLength = dirToGeneratePaths.Length + 1;
            var adjustedPaths = new List<string>();

            for (int i = 0; i < filesInDir.Length; i++)
            {
                if (filesInDir[i].Attributes.HasFlag(FileAttributes.Hidden))
                {
                    continue;
                }

                var currentFilePath = filesInDir[i].FullName;

                if (Path.GetFileName(currentFilePath) == "#id_based_paths.txt")
                {
                    continue;
                }

                currentFilePath = currentFilePath.Remove(0, adjustPathStringLength).Replace("\\", "/");
                adjustedPaths.Add(currentFilePath);
            }

            return adjustedPaths.ToArray();
        }

        public static Dictionary<string, int> DeserializeZoneIDMapping(GameID gameID, string virtualPath)
        {
            var zoneMappingDict = new Dictionary<string, int>();

            if (!File.Exists("ZoneIDMapping.txt"))
            {
                SharedMethods.ErrorInTask($"The path requires 'ZoneIDMapping.txt' file, which is missing next to the program!\nSpecified Path:\n{virtualPath}");
            }

            using (var zoneMappingReader = new StreamReader("ZoneIDMapping.txt"))
            {
                while (true)
                {
                    var readline = zoneMappingReader.ReadLine();

                    if (readline == "[XIII-1]")
                    {
                        if (gameID == GameID.xiii)
                        {
                            LoadMappingDataToDict(zoneMappingReader, zoneMappingDict);
                            break;
                        }
                    }
                    else if (readline == "[XIII-2]")
                    {
                        if (gameID == GameID.xiii2)
                        {
                            LoadMappingDataToDict(zoneMappingReader, zoneMappingDict);
                            break;
                        }
                    }
                    else if (readline == "[XIII-LR]")
                    {
                        if (gameID == GameID.xiiilr)
                        {
                            LoadMappingDataToDict(zoneMappingReader, zoneMappingDict);
                            break;
                        }
                    }

                    if (zoneMappingReader.EndOfStream)
                    {
                        break;
                    }
                }
            }

            if (zoneMappingDict.Count == 0)
            {
                SharedMethods.ErrorInTask($"Failed to load ZoneIDMapping data!\nSpecified Path:\n{virtualPath}");
            }

            return zoneMappingDict;
        }

        public static int GetDataSetID(string fileName, string virtualPath)
        {
            if (!PathGenConstants.LettersList.Contains(fileName[0]))
            {
                SharedMethods.ErrorInTask($"Unable to get letter from filename!\nSpecified Path:\n{virtualPath}");
            }

            var numInFileName = PathGenMethods.DeriveNumFromString(fileName);

            if (numInFileName == -1)
            {
                SharedMethods.ErrorInTask($"Unable to get letter from filename!\nSpecified Path:\n{virtualPath}");
            }

            return (Array.IndexOf(PathGenConstants.LettersList, fileName[0]) * 100) + numInFileName + 2;
        }

        public static int GetZoneID(Dictionary<string, int> zoneMappingDict, string zoneName, string virtualPath)
        {
            if (!zoneMappingDict.ContainsKey(zoneName))
            {
                SharedMethods.ErrorInTask($"Unable to get zone ID. Please check if the specified zone name, exists in the ZoneIDMapping.txt file!\nSpecified Path:\n{virtualPath}");
            }

            var zoneID = zoneMappingDict[zoneName];

            return zoneID;
        }

        public static void InvalidRootDirectory(string virtualPath)
        {
            SharedMethods.ErrorInTask($"Valid root directory is not specified for the specified game id.\nSpecified Path:\n{virtualPath}");
        }

        public static void InvalidMinimumPathLength(string virtualPath)
        {
            SharedMethods.ErrorInTask($"Specified root directory does not contain sufficient subdirectories.\nSpecified Path:\n{virtualPath}");
        }
    }
}