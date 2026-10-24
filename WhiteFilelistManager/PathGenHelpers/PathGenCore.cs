using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteFilelistManager.PathGenHelpers.WhiteDirectories;
using WhiteProjectTools.WhiteFilelistManager.Support.Structures;
using static WhiteProjectTools.WhiteFilelistManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteFilelistManager.PathGenHelpers
{
    internal class PathGenCore
    {
        public static string GetJSONOutput(string virtualPath, GameID gameID, int fileID)
        {
            var fileCodeOutput = ProcessPath(virtualPath, gameID, GenerationType.single, fileID);

            var jsonOutput = "{\r\n     ";

            if (gameID == GameID.xiii)
            {
                jsonOutput += $"\"fileCode\": {fileCodeOutput.FileCode},\r\n     ";
                jsonOutput += $"\"fileInfo\": \"0:0:0:{virtualPath}\"\r\n";
                jsonOutput += "}\r\n";
            }
            else
            {
                jsonOutput += $"\"fileCode\": {fileCodeOutput.FileCode},\r\n     ";
                jsonOutput += $"\"fileTypeID\": {fileCodeOutput.FileTypeID},\r\n     ";
                jsonOutput += $"\"filePath\": \"0:0:0:{virtualPath}\"\r\n";
                jsonOutput += "}\r\n";
            }

            return jsonOutput;
        }

        public static string GetTxtOutput(string virtualPath, GameID gameID, int fileID)
        {
            var fileCodeOutput = ProcessPath(virtualPath, gameID, GenerationType.single, fileID);

            string txtOutput;

            if (gameID == GameID.xiii)
            {
                txtOutput = $"{fileCodeOutput.FileCode}|0:0:0:{virtualPath}";
            }
            else
            {
                txtOutput = $"{fileCodeOutput.FileCode}|{fileCodeOutput.FileTypeID}|0:0:0:{virtualPath}";
            }

            return txtOutput;
        }

        public static void GenerateJSONForDir(string dirToGeneratePaths, GameID gameID)
        {
            var adjustedPaths = PathGenMethods.AdjustPathsForBatchMode(dirToGeneratePaths);
            LoadZoneIDMappingDictBatchMode(adjustedPaths, gameID);
            SharedMethods.ErrorInTask("Unimplemented!");
        }

        public static void GenerateTxtForDir(string dirToGeneratePaths, GameID gameID)
        {
            var adjustedPaths = PathGenMethods.AdjustPathsForBatchMode(dirToGeneratePaths);
            LoadZoneIDMappingDictBatchMode(adjustedPaths, gameID);
            SharedMethods.ErrorInTask("Unimplemented!");
        }

        private static Dictionary<string, int> _ZoneIDMappingDictBatch = new();
        private static void LoadZoneIDMappingDictBatchMode(string[] adjustedPaths, GameID gameID)
        {
            var hasLoadedZoneMappingDict = false;

            foreach (var adjustedPath in adjustedPaths)
            {
                if (!hasLoadedZoneMappingDict && adjustedPath.StartsWith("ac") || adjustedPath.StartsWith("event") || adjustedPath.StartsWith("txtres"))
                {
                    _ZoneIDMappingDictBatch.Clear();
                    _ZoneIDMappingDictBatch = PathGenMethods.DeserializeZoneIDMapping(gameID, adjustedPath);
                    hasLoadedZoneMappingDict = true;
                }
            }
        }

        private static FileCodeOutput ProcessPath(string virtualPath, GameID gameID, GenerationType generationType, int fileID)
        {
            var fileCodeOutput = new FileCodeOutput();

            var virtualPathData = virtualPath.Split('/');

            if (virtualPathData.Length < 2)
            {
                SharedMethods.ErrorInTask($"Path is invalid!\nSpecified Path:\n{virtualPath}");
            }

            Dictionary<string, int> zoneMappingDict;

            switch (virtualPathData[0])
            {
                case "ac":
                    if (generationType == GenerationType.single)
                    {
                        zoneMappingDict = PathGenMethods.DeserializeZoneIDMapping(gameID, virtualPath);
                    }
                    else
                    {
                        zoneMappingDict = _ZoneIDMappingDictBatch;
                    }

                    if (virtualPathData.Length < 5)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteAcDir.ProcessAcPath(virtualPathData, virtualPath, gameID, zoneMappingDict);
                    break;

                case "chr":
                    if (virtualPathData.Length < 3)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteChrDir.ProcessChrPath(virtualPathData, virtualPath, gameID);
                    break;

                case "event":
                    if (generationType == GenerationType.single)
                    {
                        zoneMappingDict = PathGenMethods.DeserializeZoneIDMapping(gameID, virtualPath);
                    }
                    else
                    {
                        zoneMappingDict = _ZoneIDMappingDictBatch;
                    }

                    if (virtualPathData.Length < 5)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteEventDir.ProcessEventPath(virtualPathData, virtualPath, gameID, zoneMappingDict);
                    break;

                case "mot":
                    if (virtualPathData.Length < 4)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteMotDir.ProcessMotPath(virtualPathData, virtualPath, gameID);
                    break;

                case "movie":
                case "movie_win":
                    if (virtualPathData[0] == "movie" && gameID != GameID.xiiilr)
                    {
                        PathGenMethods.InvalidRootDirectory(virtualPath);
                    }

                    if (virtualPathData[0] == "movie_win" && gameID == GameID.xiii2)
                    {
                        PathGenMethods.InvalidRootDirectory(virtualPath);
                    }

                    fileCodeOutput = WhiteMovieDir.ProcessMoviePath(virtualPath);
                    break;

                case "railcam":
                    if (virtualPathData.Length < 3)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteRailcamDir.ProcessRailcamPath(virtualPathData, virtualPath, gameID);
                    break;

                case "sound":
                    fileCodeOutput = WhiteSoundDir.ProcessSoundPath(virtualPathData, virtualPath, gameID, fileID);
                    break;

                case "sys":
                    if (virtualPathData.Length < 4)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteSysDir.ProcessSysPath(virtualPathData, virtualPath, gameID);
                    break;

                case "txtres":
                    if (generationType == GenerationType.single)
                    {
                        zoneMappingDict = PathGenMethods.DeserializeZoneIDMapping(gameID, virtualPath);
                    }
                    else
                    {
                        zoneMappingDict = _ZoneIDMappingDictBatch;
                    }

                    if (virtualPathData.Length < 2)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteTxtresDir.ProcessTxtresPath(virtualPathData, virtualPath, gameID, zoneMappingDict);
                    break;

                case "vfx":
                    if (virtualPathData.Length < 4)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteVfxDir.ProcessVfxPath(virtualPathData, virtualPath, gameID, fileID);
                    break;

                case "zone":
                    if (virtualPathData.Length < 2)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteZoneDir.ProcessZonePath(virtualPathData, virtualPath, gameID);
                    break;

                default:
                    SharedMethods.ErrorInTask($"Valid root directory is not specified!\nSpecified Path:\n{virtualPath}");
                    break;

            }

            return fileCodeOutput;
        }
    }
}