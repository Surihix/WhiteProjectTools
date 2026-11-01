using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenBatch
    {
        public static void GenerateJSONForDir(string dirToGeneratePaths, GameID gameID)
        {
            var adjustedPathsData = PathGenMethods.AdjustPathsForBatchMode(dirToGeneratePaths);
            LoadZoneIDMappingDict(adjustedPathsData, gameID);

            var idBasedPathsDict = DeserializeIDBasedPaths(dirToGeneratePaths);
            var fileCodeOutputCollected = GeneratePathsForDir(adjustedPathsData, idBasedPathsDict, gameID);

            var mergedFileCodesAndPaths = MergeFileCodesAndPaths(fileCodeOutputCollected, adjustedPathsData, gameID);
        }

        public static void GenerateTxtForDir(string dirToGeneratePaths, GameID gameID)
        {
            var adjustedPathsData = PathGenMethods.AdjustPathsForBatchMode(dirToGeneratePaths);
            LoadZoneIDMappingDict(adjustedPathsData, gameID);

            var idBasedPathsDict = DeserializeIDBasedPaths(dirToGeneratePaths);
            var fileCodeOutputCollected = GeneratePathsForDir(adjustedPathsData, idBasedPathsDict, gameID);

            var mergedFileCodesAndPaths = MergeFileCodesAndPaths(fileCodeOutputCollected, adjustedPathsData, gameID);
        }

        private static void LoadZoneIDMappingDict(string[] adjustedPaths, GameID gameID)
        {
            var hasLoadedZoneMappingDict = false;

            foreach (var adjustedPath in adjustedPaths)
            {
                if (!hasLoadedZoneMappingDict && adjustedPath.StartsWith("ac") || adjustedPath.StartsWith("event") || adjustedPath.StartsWith("txtres"))
                {
                    PathGenCore.ZoneIDMappingDictBatch.Clear();
                    PathGenCore.ZoneIDMappingDictBatch = PathGenMethods.DeserializeZoneIDMapping(gameID, adjustedPath);
                    hasLoadedZoneMappingDict = true;
                }
            }
        }

        private static Dictionary<string, int> DeserializeIDBasedPaths(string dirToGeneratePaths)
        {
            var idBasedPathsTxtFile = Path.Combine(dirToGeneratePaths, "#id_based_paths.txt");

            var idBasedPathsDict = new Dictionary<string, int>();

            if (File.Exists(idBasedPathsTxtFile))
            {
                using (var pathsReader = new StreamReader(idBasedPathsTxtFile))
                {
                    while (!pathsReader.EndOfStream)
                    {
                        var lineRead = pathsReader.ReadLine();
                        var lineReadData = lineRead.Split('|');

                        if (lineReadData.Length < 2)
                        {
                            continue;
                        }

                        var vPath = lineReadData[1];

                        if (int.TryParse(vPath, out int id))
                        {
                            if (!idBasedPathsDict.ContainsKey(lineReadData[1]))
                            {
                                idBasedPathsDict.Add(vPath, id);
                            }
                        }
                    }
                }
            }

            return idBasedPathsDict;
        }

        private static FileCodeOutput[] GeneratePathsForDir(string[] adjustedPathsData, Dictionary<string, int> idBasedPathsDict, GameID gameID)
        {
            var fileCodeOutputCollected = new FileCodeOutput[adjustedPathsData.Length];

            for (int i = 0; i < adjustedPathsData.Length; i++)
            {
                var vPath = adjustedPathsData[i];

                var id = 0;

                if (idBasedPathsDict.ContainsKey(vPath))
                {
                    id = idBasedPathsDict[vPath];
                }

                var fileCodeOutput = PathGenCore.ProcessPath(vPath, gameID, GenerationType.batch, id);
                fileCodeOutputCollected[i] = fileCodeOutput;
            }

            return fileCodeOutputCollected;
        }

        private static Dictionary<string, FileCodeOutput> MergeFileCodesAndPaths(FileCodeOutput[] fileCodeOutputCollected, string[] adjustedPaths, GameID gameID)
        {
            var fileCodeAndPathsDict = new Dictionary<string, FileCodeOutput>();

            if (gameID == GameID.xiii)
            {
                var fileCodes = new uint[fileCodeOutputCollected.Length];

                for (int i = 0; i < fileCodeOutputCollected.Length; i++)
                {
                    fileCodes[i] = fileCodeOutputCollected[i].FileCode;
                }

                Array.Sort(fileCodes);

                foreach (var fileCode in fileCodes)
                {
                    for (int i = 0; i < fileCodeOutputCollected.Length; i++)
                    {
                        if (fileCodeOutputCollected[i].FileCode == fileCode)
                        {
                            var adjustedPath = adjustedPaths[i];

                            if (fileCodeAndPathsDict.ContainsKey(adjustedPath))
                            {

                            }
                            else
                            {
                                fileCodeAndPathsDict.Add(adjustedPath, fileCodeOutputCollected[i]);
                            }

                            break;
                        }
                    }
                }

                return fileCodeAndPathsDict;
            }
            else
            {
                var fileTypeIDsDict = new Dictionary<byte, List<uint>>();
                var fileTypeIDs = new byte[fileCodeOutputCollected.Length];

                for (int i = 0; i < fileCodeOutputCollected.Length; i++)
                {
                    var fileCodeOutput = fileCodeOutputCollected[i];
                    var currentFileTypeID = fileCodeOutput.FileTypeID;

                    if (!fileTypeIDsDict.ContainsKey(currentFileTypeID))
                    {
                        fileTypeIDsDict.Add(fileCodeOutput.FileTypeID, new List<uint>());
                    }

                    fileTypeIDsDict[currentFileTypeID].Add(fileCodeOutput.FileCode);
                    fileTypeIDs[i] = currentFileTypeID;
                }

                Array.Sort(fileTypeIDs);

                foreach (var fileTypeID in fileTypeIDs)
                {
                    fileTypeIDsDict[fileTypeID].Sort();
                }

                foreach (var fileTypeID in fileTypeIDs)
                {
                    var fileCodeGroup = fileTypeIDsDict[fileTypeID];

                    foreach (var fileCode in fileCodeGroup)
                    {
                        var fileCodeOutput = new FileCodeOutput() { FileCode = fileCode, FileTypeID = fileTypeID };
                        var fileCodeOutputIndex = Array.IndexOf(fileCodeOutputCollected, fileCodeOutput);

                        fileCodeAndPathsDict.Add(adjustedPaths[fileCodeOutputIndex], fileCodeOutput);
                    }
                }

                return fileCodeAndPathsDict;
            }
        }
    }
}