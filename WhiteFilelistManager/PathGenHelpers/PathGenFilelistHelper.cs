using System.Text;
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

            using (var infoWriter = new StreamWriter(Path.Combine(outUnpackedFilelistDir, "#info.txt"), true))
            {
                var fileCount = mergedFileCodesAndPaths.Keys.Count;
                var chunkCount = chunkDict.Keys.Count;

                if (gameID == GameID.xiii2 || gameID == GameID.xiiilr)
                {
                    infoWriter.WriteLine($"encrypted: false");
                }

                infoWriter.WriteLine($"fileCount: {fileCount}");
                infoWriter.WriteLine($"chunkCount: {chunkCount}");
            }

            var gameCode = gameID == GameID.xiii ? WhiteBinTools_Core.Support.Enumerators.GameCode.ff131 : WhiteBinTools_Core.Support.Enumerators.GameCode.ff132;
            WhiteBinTools_Core.Repack.RepackTypeD.RepackFilelist(gameCode, outUnpackedFilelistDir, false);

            if (shouldEncrypt)
            {
                MessageBox.Show("Encryption unimplemented!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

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