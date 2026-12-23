using System.Text;
using WhiteBinTools_Core.Repack;
using WhiteBinTools_Core.Unpack;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenFilelistHelper
    {
        public static void BuildFilelist(string dirToGeneratePaths, Dictionary<string, FileCodeOutput> mergedFileCodesAndInfoDict, GameID gameID, bool shouldEncrypt)
        {
            var outFilelistFileDir = Path.GetDirectoryName(dirToGeneratePaths);

            var outFilelistFile = Path.Combine(outFilelistFileDir, $"filelist_{Path.GetFileName(dirToGeneratePaths)}.bin");
            SharedMethods.IfFileExistsDel(outFilelistFile);

            var outUnpackedFilelistDir = Path.Combine(outFilelistFileDir, $"_{Path.GetFileName(outFilelistFile)}");
            SharedMethods.IfDirExistsDel(outUnpackedFilelistDir);
            Directory.CreateDirectory(outUnpackedFilelistDir);

            long position = 0;
            var currentChunkSize = 0;
            var chunkCounter = 0;
            var chunkDict = new Dictionary<int, List<string>>();

            foreach (var mergedFileCodeAndInfo in mergedFileCodesAndInfoDict)
            {
                var currentVPath = mergedFileCodeAndInfo.Key;
                var currentFile = Path.Combine(dirToGeneratePaths, currentVPath.Replace("/", "\\"));

                if (!File.Exists(currentFile))
                {
                    SharedMethods.ErrorInTask($"Unable to locate this file!\n{currentVPath}");
                }

                var shouldCompress = !PathGenConstants.UncompressedExtensions.Contains(Path.GetExtension(currentFile));
                var fileSize = new FileInfo(currentFile).Length;

                var fileInfoStringBuilder = new StringBuilder();
                fileInfoStringBuilder.Append((position / 2048).ToString("x")).Append(":");

                var unCmpSize = fileSize.ToString("x");
                var cmpSize = string.Empty;

                if (shouldCompress)
                {
                    var cmpData = ZlibFunctions.ZlibCompressBuffer(File.ReadAllBytes(currentFile));

                    if (cmpData.Length == 0)
                    {
                        cmpSize = "8";
                        position += 8;
                    }
                    else
                    {
                        cmpSize = cmpData.Length.ToString("x");
                        position += cmpData.Length;
                    }
                }

                if (!shouldCompress)
                {
                    cmpSize = fileSize.ToString("x");
                    position += fileSize;
                }

                position = AdjustValueForPadding(position, 2048);

                fileInfoStringBuilder.Append(unCmpSize).Append(":").Append(cmpSize).Append(":").Append(currentVPath);

                var currentFileInfo = fileInfoStringBuilder.ToString();
                currentChunkSize += Encoding.UTF8.GetByteCount(currentFileInfo + "\0");

                if (currentChunkSize > PathGenConstants.MaxFilelistChunkLimit)
                {
                    chunkCounter++;
                    currentChunkSize = 0;
                }

                if (!chunkDict.ContainsKey(chunkCounter))
                {
                    chunkDict.Add(chunkCounter, new List<string>());
                }

                if (gameID == GameID.xiii)
                {
                    chunkDict[chunkCounter].Add($"{mergedFileCodeAndInfo.Value.FileCode}|{currentFileInfo}");
                }

                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    chunkDict[chunkCounter].Add($"{mergedFileCodeAndInfo.Value.FileCode}|{mergedFileCodeAndInfo.Value.FileTypeID}|{currentFileInfo}");
                }
            }

            FinalizeFilelist(chunkDict, outUnpackedFilelistDir, mergedFileCodesAndInfoDict.Keys.Count, gameID, shouldEncrypt, outFilelistFile);
        }

        public static void PatchBuildFilelist(string filelistFileToPatch, GameID gameID, Dictionary<string, FileCodeOutput> mergedFileCodesAndInfoDict, string dirToGeneratePaths)
        {
            var gameCode = gameID == GameID.xiii ? WhiteBinTools_Core.Support.Enumerators.GameCode.ff131 : WhiteBinTools_Core.Support.Enumerators.GameCode.ff132;
            UnpackTypeD.UnpackFilelist(gameCode, filelistFileToPatch);

            var outUnpackedFilelistDir = Path.Combine(Path.GetDirectoryName(filelistFileToPatch), $"_{Path.GetFileName(filelistFileToPatch)}");

            var infoTxtFile = Path.Combine(outUnpackedFilelistDir, "#info.txt");
            var chunkCount = 0;

            var shouldEncrypt = false;

            using (var infoReader = new StreamReader(infoTxtFile))
            {
                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    var encryptedState = infoReader.ReadLine();

                    if (encryptedState == "encrypted: true")
                    {
                        shouldEncrypt = true;
                        _ = infoReader.ReadLine();
                        _ = infoReader.ReadLine();
                        _ = infoReader.ReadLine();
                    }
                }

                _ = infoReader.ReadLine();
                chunkCount = int.Parse(infoReader.ReadLine().Split(':')[1].Trim());
            }

            var baseFilelistCodesAndInfoList = new List<FileCodeOutputAndInfoObject>();

            for (int i = 0; i < chunkCount; i++)
            {
                var chunkFile = Path.Combine(outUnpackedFilelistDir, $"Chunk_{i}.txt");

                using (var chunkReader = new StreamReader(chunkFile))
                {
                    while (!chunkReader.EndOfStream)
                    {
                        var fileInfoReadData = chunkReader.ReadLine().Split('|');

                        var fileInfoString = string.Empty;
                        var fileCodeOutput = new FileCodeOutput();

                        if (gameID == GameID.xiii)
                        {
                            fileCodeOutput.FileCode = uint.Parse(fileInfoReadData[0]);
                            fileInfoString = fileInfoReadData[1];
                        }
                        else
                        {
                            fileCodeOutput.FileCode = uint.Parse(fileInfoReadData[0]);
                            fileCodeOutput.FileTypeID = byte.Parse(fileInfoReadData[1]);
                            fileInfoString = fileInfoReadData[2];
                        }

                        baseFilelistCodesAndInfoList.Add(new FileCodeOutputAndInfoObject() { FileCodeOutput = fileCodeOutput, FileInfo = fileInfoString });
                    }
                }
            }

            var fileCodesAndInfoToPatchList = new List<FileCodeOutputAndInfoObject>();

            foreach (var codeAndInfo in mergedFileCodesAndInfoDict)
            {
                var currentInfoInDict = codeAndInfo.Key;

                var filePath = Path.Combine(dirToGeneratePaths, currentInfoInDict);
                var fileSize = (uint)new FileInfo(filePath).Length;

                string currentInfo;

                if (PathGenConstants.UncompressedExtensions.Contains(Path.GetExtension(currentInfoInDict)))
                {
                    currentInfo = $"fffff:{fileSize.ToString("x")}:{fileSize.ToString("x")}:{currentInfoInDict}";
                }
                else
                {
                    var cmpSize = ZlibFunctions.ZlibCompressBuffer(File.ReadAllBytes(filePath)).Length;
                    currentInfo = $"fffff:{fileSize.ToString("x")}:{cmpSize.ToString("x")}:{currentInfoInDict}";
                }

                fileCodesAndInfoToPatchList.Add(new FileCodeOutputAndInfoObject() { FileCodeOutput = codeAndInfo.Value, FileInfo = currentInfo });
            }

            var finalizedCodesAndInfoList = new List<FileCodeOutputAndInfoObject>();

            if (gameID == GameID.xiii)
            {
                finalizedCodesAndInfoList = CombineXIIICodesAndPaths(baseFilelistCodesAndInfoList, fileCodesAndInfoToPatchList);
            }
            else
            {
                finalizedCodesAndInfoList = CombineXIII2LRCodesAndPaths(baseFilelistCodesAndInfoList, fileCodesAndInfoToPatchList);
            }

            var fileCount = finalizedCodesAndInfoList.Count;

            var currentChunkSize = 0;
            var chunkCounter = 0;
            var chunkDict = new Dictionary<int, List<string>>();

            foreach (var codeAndInfo in finalizedCodesAndInfoList)
            {
                var currentFileInfo = codeAndInfo.FileInfo;
                currentChunkSize += Encoding.UTF8.GetByteCount(currentFileInfo + "\0");

                if (currentChunkSize > PathGenConstants.MaxFilelistChunkLimit)
                {
                    chunkCounter++;
                    currentChunkSize = 0;
                }

                if (!chunkDict.ContainsKey(chunkCounter))
                {
                    chunkDict.Add(chunkCounter, new List<string>());
                }

                if (gameID == GameID.xiii)
                {
                    chunkDict[chunkCounter].Add($"{codeAndInfo.FileCodeOutput.FileCode}|{currentFileInfo}");
                }

                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    chunkDict[chunkCounter].Add($"{codeAndInfo.FileCodeOutput.FileCode}|{codeAndInfo.FileCodeOutput.FileTypeID}|{currentFileInfo}");
                }
            }

            SharedMethods.IfDirExistsDel(outUnpackedFilelistDir);
            Directory.CreateDirectory(outUnpackedFilelistDir);
            FinalizeFilelist(chunkDict, outUnpackedFilelistDir, fileCount, gameID, shouldEncrypt, filelistFileToPatch);
        }

        private static List<FileCodeOutputAndInfoObject> CombineXIIICodesAndPaths(List<FileCodeOutputAndInfoObject> baseFilelistCodesAndInfoList, List<FileCodeOutputAndInfoObject> fileCodesAndInfoToPatchList)
        {
            var finalizedCodesAndInfoList = new List<FileCodeOutputAndInfoObject>();

            var fileCodes = new List<uint>();

            var collectedFileCodeAndInfo = new List<FileCodeOutputAndInfoObject>();

            foreach (var codeAndInfo in baseFilelistCodesAndInfoList)
            {
                var currentFileCode = codeAndInfo.FileCodeOutput.FileCode;

                if (!fileCodes.Contains(currentFileCode))
                {
                    fileCodes.Add(currentFileCode);
                    collectedFileCodeAndInfo.Add(codeAndInfo);
                }
            }

            foreach (var codeAndInfo in fileCodesAndInfoToPatchList)
            {
                var currentFileCode = codeAndInfo.FileCodeOutput.FileCode;

                if (!fileCodes.Contains(currentFileCode))
                {
                    fileCodes.Add(currentFileCode);
                    collectedFileCodeAndInfo.Add(codeAndInfo);
                }
            }

            fileCodes.Sort();

            collectedFileCodeAndInfo.AddRange(baseFilelistCodesAndInfoList);
            collectedFileCodeAndInfo.AddRange(fileCodesAndInfoToPatchList);

            foreach (var fileCode in fileCodes)
            {
                for (int j = 0; j < collectedFileCodeAndInfo.Count; j++)
                {
                    if (collectedFileCodeAndInfo[j].FileCodeOutput.FileCode == fileCode)
                    {
                        var currentCodeAndInfo = collectedFileCodeAndInfo[j];
                        finalizedCodesAndInfoList.Add(currentCodeAndInfo);
                        break;
                    }
                }
            }

            return finalizedCodesAndInfoList;
        }

        private static List<FileCodeOutputAndInfoObject> CombineXIII2LRCodesAndPaths(List<FileCodeOutputAndInfoObject> baseFilelistCodesAndInfoList, List<FileCodeOutputAndInfoObject> fileCodesAndInfoToPatchList)
        {
            var finalizedCodesAndInfoList = new List<FileCodeOutputAndInfoObject>();

            var fileTypeIDsDict = new Dictionary<byte, List<uint>>();
            var fileTypeIDs = new List<byte>();

            var collectedFileCodeAndInfo = new List<FileCodeOutputAndInfoObject>();

            foreach (var codeAndInfo in baseFilelistCodesAndInfoList)
            {
                var currentFileCode = codeAndInfo.FileCodeOutput.FileCode;
                var currentFileTypeID = codeAndInfo.FileCodeOutput.FileTypeID;

                if (!fileTypeIDsDict.ContainsKey(currentFileTypeID))
                {
                    fileTypeIDsDict.Add(currentFileTypeID, new List<uint>());
                    fileTypeIDs.Add(currentFileTypeID);
                }

                if (!fileTypeIDsDict[currentFileTypeID].Contains(currentFileCode))
                {
                    fileTypeIDsDict[currentFileTypeID].Add(currentFileCode);
                    collectedFileCodeAndInfo.Add(codeAndInfo);
                }
            }

            foreach (var codeAndInfo in fileCodesAndInfoToPatchList)
            {
                var currentFileCode = codeAndInfo.FileCodeOutput.FileCode;
                var currentFileTypeID = codeAndInfo.FileCodeOutput.FileTypeID;

                if (!fileTypeIDsDict.ContainsKey(currentFileTypeID))
                {
                    fileTypeIDsDict.Add(currentFileTypeID, new List<uint>());
                    fileTypeIDs.Add(currentFileTypeID);
                }

                if (!fileTypeIDsDict[currentFileTypeID].Contains(currentFileCode))
                {
                    fileTypeIDsDict[currentFileTypeID].Add(currentFileCode);
                    collectedFileCodeAndInfo.Add(codeAndInfo);
                }
            }

            fileTypeIDs.Sort();

            foreach (var fileTypeID in fileTypeIDs)
            {
                fileTypeIDsDict[fileTypeID].Sort();
            }

            foreach (var fileTypeID in fileTypeIDs)
            {
                var fileCodes = fileTypeIDsDict[fileTypeID];

                foreach (var fileCode in fileCodes)
                {
                    for (int j = 0; j < collectedFileCodeAndInfo.Count; j++)
                    {
                        var currentCodeOutput = collectedFileCodeAndInfo[j].FileCodeOutput;

                        if (currentCodeOutput.FileCode == fileCode && currentCodeOutput.FileTypeID == fileTypeID)
                        {
                            finalizedCodesAndInfoList.Add(collectedFileCodeAndInfo[j]);
                        }
                    }
                }
            }

            return finalizedCodesAndInfoList;
        }

        private static long AdjustValueForPadding(long valToAdjust, long paddingVal)
        {
            var adjustedVal = valToAdjust;
            var moduloCheck = valToAdjust % paddingVal;

            if (moduloCheck != 0)
            {
                var increaseBytes = paddingVal - moduloCheck;
                adjustedVal += increaseBytes;
            }

            return adjustedVal;
        }

        private static void FinalizeFilelist(Dictionary<int, List<string>> chunkDict, string outUnpackedFilelistDir, int fileCount, GameID gameID, bool shouldEncrypt, string outFilelistFile)
        {
            foreach (var chunk in chunkDict)
            {
                var chunkData = chunk.Value;

                using (var chunkWriter = new StreamWriter(Path.Combine(outUnpackedFilelistDir, $"Chunk_{chunk.Key}.txt"), true))
                {
                    foreach (var fileInfoData in chunkData)
                    {
                        chunkWriter.WriteLine(fileInfoData);
                    }
                }
            }

            var infoTxtFile = Path.Combine(outUnpackedFilelistDir, "#info.txt");
            SharedMethods.IfFileExistsDel(infoTxtFile);

            var chunkCount = chunkDict.Keys.Count;

            using (var infoWriter = new StreamWriter(infoTxtFile, true))
            {
                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    infoWriter.WriteLine("encrypted: false");
                }

                infoWriter.WriteLine($"fileCount: {fileCount}");
                infoWriter.WriteLine($"chunkCount: {chunkCount}");
            }

            var gameCode = gameID == GameID.xiii ? WhiteBinTools_Core.Support.Enumerators.GameCode.ff131 : WhiteBinTools_Core.Support.Enumerators.GameCode.ff132;
            RepackTypeD.RepackFilelist(gameCode, outUnpackedFilelistDir, false);

            if (shouldEncrypt)
            {
                ulong seedA = 0;
                ulong seedB = 0;

                using (var md5 = System.Security.Cryptography.MD5.Create())
                {
                    var hashBuffer = md5.ComputeHash(File.ReadAllBytes(outFilelistFile));
                    seedA = BitConverter.ToUInt64(hashBuffer, 0);
                    seedB = BitConverter.ToUInt64(hashBuffer, 8);
                }

                SharedMethods.IfFileExistsDel(infoTxtFile);

                using (var updatedInfoWriter = new StreamWriter(infoTxtFile, true))
                {
                    updatedInfoWriter.WriteLine("encrypted: true");
                    updatedInfoWriter.WriteLine($"seedA: {seedA}");
                    updatedInfoWriter.WriteLine($"seedB: {seedB}");
                    updatedInfoWriter.WriteLine("encryptionTag(DO_NOT_CHANGE): 501232760");
                    updatedInfoWriter.WriteLine($"fileCount: {fileCount}");
                    updatedInfoWriter.WriteLine($"chunkCount: {chunkCount}");
                }

                SharedMethods.IfFileExistsDel(outFilelistFile);
                RepackTypeD.RepackFilelist(gameCode, outUnpackedFilelistDir, false);
            }

            SharedMethods.IfDirExistsDel(outUnpackedFilelistDir);
        }
    }
}