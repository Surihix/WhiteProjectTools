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

        public static Dictionary<string, int> ZoneIDMappingDictBatch = new();
        private static Dictionary<string, int> LoadZoneIDMapping(GenerationType generationType, GameID gameID, string virtualPath)
        {
            Dictionary<string, int> zoneMappingDict;

            if (generationType == GenerationType.single)
            {
                zoneMappingDict = PathGenMethods.DeserializeZoneIDMapping(gameID, virtualPath);
            }
            else
            {
                zoneMappingDict = ZoneIDMappingDictBatch;
            }

            return zoneMappingDict;
        }

        public static FileCodeOutput ProcessPath(string virtualPath, GameID gameID, GenerationType generationType, int fileID)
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
                    zoneMappingDict = LoadZoneIDMapping(generationType, gameID, virtualPath);

                    if (virtualPathData.Length < 5)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteAcDir.ProcessAcPath(virtualPathData, virtualPath, gameID, zoneMappingDict);
                    break;

                case "bg":
                    if (virtualPathData.Length < 5)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteBgDir.ProcessBgPath(virtualPathData, virtualPath, gameID);
                    break;

                case "btscene":
                    if (virtualPathData.Length < 4)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteBtsceneDir.ProcessBtscenePath(virtualPathData, virtualPath, gameID);
                    break;

                case "chr":
                    if (virtualPathData.Length < 3)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteChrDir.ProcessChrPath(virtualPathData, virtualPath, gameID);
                    break;

                case "db":
                    if (virtualPathData.Length < 3)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteDbDir.ProcessDbPath(virtualPathData, virtualPath, gameID);
                    break;

                case "event":
                    zoneMappingDict = LoadZoneIDMapping(generationType, gameID, virtualPath);

                    if (virtualPathData.Length < 5)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteEventDir.ProcessEventPath(virtualPathData, virtualPath, gameID, zoneMappingDict);
                    break;

                case "gui":
                    if (virtualPathData.Length < 3)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteGuiDir.ProcessGuiPath(virtualPathData, virtualPath, gameID);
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

                case "scene":
                    if (virtualPathData.Length < 2)
                    {
                        PathGenMethods.InvalidMinimumPathLength(virtualPath);
                    }

                    fileCodeOutput = WhiteSceneDir.ProcessScenePath(virtualPathData, virtualPath, gameID);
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
                    zoneMappingDict = LoadZoneIDMapping(generationType, gameID, virtualPath);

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

            if (fileCodeOutput.FileCode == 0)
            {
                SharedMethods.ErrorInTask($"Failed to generate filecode for the specified virtual path!\nSpecified Path:\n{virtualPath}");
            }

            return fileCodeOutput;
        }
    }
}