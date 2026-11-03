using System.Text;
using WhiteBinTools_Core.Repack;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenFilelistHelper
    {
        public static void BuildFilelist(Dictionary<string, FileCodeOutput> mergedFileCodesAndPaths, string dirToGeneratePaths, GameID gameID, bool shouldEncrypt)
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

            foreach (var mergedFileCodeAndPath in mergedFileCodesAndPaths)
            {
                var currentVPath = mergedFileCodeAndPath.Key;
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
                    chunkDict[chunkCounter].Add($"{mergedFileCodeAndPath.Value.FileCode}|{currentFileInfo}");
                }

                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    chunkDict[chunkCounter].Add($"{mergedFileCodeAndPath.Value.FileCode}|{mergedFileCodeAndPath.Value.FileTypeID}|{currentFileInfo}");
                }
            }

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

            var fileCount = mergedFileCodesAndPaths.Keys.Count;
            var chunkCount = chunkDict.Keys.Count;

            using (var infoWriter = new StreamWriter(infoTxtFile, true))
            {
                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    infoWriter.WriteLine($"encrypted: false");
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
            }

            RepackTypeD.RepackFilelist(gameCode, outUnpackedFilelistDir, false);
            SharedMethods.IfDirExistsDel(outUnpackedFilelistDir);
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
    }
}