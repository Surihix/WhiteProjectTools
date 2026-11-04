using System.Text.Json;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenBatch
    {
        public static void GenerateJSONForDir(string dirToGeneratePaths, GameID gameID)
        {
            var mergedFileCodesAndPathsDict = BuildFileCodesAndPaths(dirToGeneratePaths, gameID);

            var outJsonFile = Path.Combine(Path.GetDirectoryName(dirToGeneratePaths), $"{Path.GetFileName(dirToGeneratePaths)}.json");

            using (var jsonStream = new MemoryStream())
            {
                using (var jsonWriter = new Utf8JsonWriter(jsonStream, new JsonWriterOptions { Indented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
                {
                    jsonWriter.WriteStartObject();
                    jsonWriter.WriteNumber("fileCount", mergedFileCodesAndPathsDict.Count);

                    jsonWriter.WriteStartArray("data");

                    foreach (var mergedFileCodesAndPath in mergedFileCodesAndPathsDict)
                    {
                        jsonWriter.WriteStartObject();
                        jsonWriter.WriteNumber("fileCode", mergedFileCodesAndPath.Value.FileCode);

                        if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                        {
                            jsonWriter.WriteNumber("fileTypeID", mergedFileCodesAndPath.Value.FileTypeID);
                        }

                        jsonWriter.WriteString("fileInfo", $"0:0:0:{mergedFileCodesAndPath.Key}");
                        jsonWriter.WriteEndObject();
                    }

                    jsonWriter.WriteEndArray();
                    jsonWriter.WriteEndObject();
                }

                jsonStream.Seek(0, SeekOrigin.Begin);
                SharedMethods.IfFileExistsDel(outJsonFile);

                File.WriteAllBytes(outJsonFile, jsonStream.ToArray());
            }
        }

        public static void GenerateTxtForDir(string dirToGeneratePaths, GameID gameID)
        {
            var mergedFileCodesAndPathsDict = BuildFileCodesAndPaths(dirToGeneratePaths, gameID);

            var outTxtFile = Path.Combine(Path.GetDirectoryName(dirToGeneratePaths), $"{Path.GetFileName(dirToGeneratePaths)}.txt");
            SharedMethods.IfFileExistsDel(outTxtFile);

            using (var txtWriter = new StreamWriter(outTxtFile, true))
            {
                foreach (var mergedFileCodesAndPath in mergedFileCodesAndPathsDict)
                {
                    txtWriter.Write(mergedFileCodesAndPath.Value.FileCode);

                    if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                    {
                        txtWriter.Write(mergedFileCodesAndPath.Value.FileTypeID);
                    }

                    txtWriter.WriteLine($"0:0:0:{mergedFileCodesAndPath.Key}");
                }
            }
        }

        public static void GenerateFilelistForDir(string dirToGeneratePaths, GameID gameID, bool shouldEncrypt)
        {
            var mergedFileCodesAndPathsDict = BuildFileCodesAndPaths(dirToGeneratePaths, gameID);
            PathGenFilelistHelper.BuildFilelist(dirToGeneratePaths, mergedFileCodesAndPathsDict, gameID, shouldEncrypt);
        }

        public static void PatchFilelist(string dirToGeneratePaths, GameID gameID, string filelistFileToPatch, bool shouldBckup)
        {
            var mergedFileCodesAndPathsDict = BuildFileCodesAndPaths(dirToGeneratePaths, gameID);

            if (shouldBckup)
            {
                SharedMethods.IfFileExistsDel($"{filelistFileToPatch}.bak");
                File.Copy(filelistFileToPatch, $"{filelistFileToPatch}.bak");
            }

            PathGenFilelistHelper.PatchBuildFilelist(filelistFileToPatch, dirToGeneratePaths, mergedFileCodesAndPathsDict, gameID);
        }

        private static Dictionary<string, FileCodeOutput> BuildFileCodesAndPaths(string dirToGeneratePaths, GameID gameID)
        {
            var adjustedPathsData = PathGenMethods.AdjustPathsForBatchMode(dirToGeneratePaths);
            LoadZoneIDMappingDict(adjustedPathsData, gameID);

            var idBasedPathsDict = DeserializeIDBasedPaths(dirToGeneratePaths);
            var fileCodeOutputCollected = GeneratePathsForDir(adjustedPathsData, idBasedPathsDict, gameID);

            var mergedFileCodesAndPathsDict = MergeFileCodesAndPaths(fileCodeOutputCollected, adjustedPathsData, gameID);

            return mergedFileCodesAndPathsDict;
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

            for (int i = 0; i < fileCodeOutputCollected.Length; i++)
            {
                fileCodeAndPathsDict.Add(adjustedPaths[i], fileCodeOutputCollected[i]);
            }

            if (gameID == GameID.xiii)
            {
                return MergeXIIIFileCodeAndPaths(fileCodeOutputCollected, adjustedPaths, fileCodeAndPathsDict);
            }
            else
            {
                return MergeXIII2LRFileCodeAndPaths(fileCodeOutputCollected, adjustedPaths, fileCodeAndPathsDict);
            }
        }

        private static Dictionary<string, FileCodeOutput> MergeXIIIFileCodeAndPaths(FileCodeOutput[] fileCodeOutputCollected, string[] adjustedPaths, Dictionary<string, FileCodeOutput> fileCodeAndPathsDict)
        {
            var mergedFileCodeAndPathsDict = new Dictionary<string, FileCodeOutput>();

            var totalFileCount = fileCodeOutputCollected.Length;

            // Pass 1 (sort fileCodes)
            var fileCodes = new uint[totalFileCount];

            for (int i = 0; i < totalFileCount; i++)
            {
                fileCodes[i] = fileCodeOutputCollected[i].FileCode;
            }

            Array.Sort(fileCodes);

            // Pass 2 (link fileCodes and paths)
            var fileCodesProcessed = new uint[totalFileCount];
            int index = 0;

            foreach (var fileCode in fileCodes)
            {
                for (int j = 0; j < totalFileCount; j++)
                {
                    if (fileCodeOutputCollected[j].FileCode == fileCode)
                    {
                        var currentCodeOutput = fileCodeOutputCollected[j];
                        var currentAdjustedPath = adjustedPaths[j];

                        if (fileCodesProcessed.Contains(fileCode))
                        {
                            foreach (var fileCodeAndPaths in fileCodeAndPathsDict)
                            {
                                var pathInDict = fileCodeAndPaths.Key;
                                var codeInDict = fileCodeAndPaths.Value.FileCode;

                                if (fileCode == codeInDict && !mergedFileCodeAndPathsDict.ContainsKey(pathInDict))
                                {
                                    currentCodeOutput = fileCodeAndPaths.Value;
                                    currentAdjustedPath = pathInDict;
                                    break;
                                }
                            }
                        }

                        mergedFileCodeAndPathsDict.Add(currentAdjustedPath, currentCodeOutput);
                        fileCodesProcessed[index] = fileCode;
                        index++;
                        break;
                    }
                }
            }

            return mergedFileCodeAndPathsDict;
        }

        private static Dictionary<string, FileCodeOutput> MergeXIII2LRFileCodeAndPaths(FileCodeOutput[] fileCodeOutputCollected, string[] adjustedPaths, Dictionary<string, FileCodeOutput> fileCodeAndPathsDict)
        {
            var mergedFileCodeAndPathsDict = new Dictionary<string, FileCodeOutput>();

            var totalFileCount = fileCodeOutputCollected.Length;

            // Pass 1 (sort fileTypeIDs)
            var fileTypeIDsDict = new Dictionary<byte, List<uint>>();
            var fileTypeIDs = new List<byte>();

            for (int i = 0; i < totalFileCount; i++)
            {
                var fileCodeOutput = fileCodeOutputCollected[i];
                var currentFileTypeID = fileCodeOutput.FileTypeID;

                if (!fileTypeIDsDict.ContainsKey(currentFileTypeID))
                {
                    fileTypeIDsDict.Add(fileCodeOutput.FileTypeID, new List<uint>());
                    fileTypeIDs.Add(currentFileTypeID);
                }

                fileTypeIDsDict[currentFileTypeID].Add(fileCodeOutput.FileCode);
            }

            fileTypeIDs.Sort();

            // Pass 2 (sort fileCodes)
            foreach (var fileTypeID in fileTypeIDs)
            {
                fileTypeIDsDict[fileTypeID].Sort();
            }

            // Pass 3 (link fileTypeIDs, fileCodes and paths)
            foreach (var fileTypeID in fileTypeIDs)
            {
                var fileCodes = fileTypeIDsDict[fileTypeID];

                var fileCodesProcessed = new uint[fileCodes.Count];
                int index = 0;

                foreach (var fileCode in fileCodes)
                {
                    for (int j = 0; j < totalFileCount; j++)
                    {
                        if (fileCodeOutputCollected[j].FileCode == fileCode && fileCodeOutputCollected[j].FileTypeID == fileTypeID)
                        {
                            var currentCodeOutput = fileCodeOutputCollected[j];
                            var currentAdjustedPath = adjustedPaths[j];

                            if (fileCodesProcessed.Contains(fileCode))
                            {
                                foreach (var fileCodeAndPaths in fileCodeAndPathsDict)
                                {
                                    var pathInDict = fileCodeAndPaths.Key;
                                    var codeInDict = fileCodeAndPaths.Value.FileCode;
                                    var typeInDict = fileCodeAndPaths.Value.FileTypeID;

                                    if (fileCode == codeInDict && fileTypeID == typeInDict && !mergedFileCodeAndPathsDict.ContainsKey(pathInDict))
                                    {
                                        currentCodeOutput = fileCodeAndPaths.Value;
                                        currentAdjustedPath = pathInDict;
                                        break;
                                    }
                                }
                            }

                            mergedFileCodeAndPathsDict.Add(currentAdjustedPath, currentCodeOutput);
                            fileCodesProcessed[index] = fileCode;
                            index++;
                            break;
                        }
                    }
                }
            }

            return mergedFileCodeAndPathsDict;
        }
    }
}