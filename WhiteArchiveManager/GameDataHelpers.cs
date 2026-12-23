using WhiteBinTools_Core.Unpack;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteArchiveManager.Support;
using static WhiteBinTools_Core.Support.Enumerators;
using static WhiteProjectTools.WhiteArchiveManager.Support.Structures.ManagerFlags;

namespace WhiteProjectTools.WhiteArchiveManager
{
    internal class GameDataHelpers
    {
        public static void InitiateUnpack(ArchivePlatform archivePlatform, GameID gameID, string gameDataDir, Voiceover voiceover, bool isJpnRegionFiles)
        {
            string platformSuffix;

            switch (archivePlatform)
            {
                case ArchivePlatform.ps3:
                    platformSuffix = "ps3";
                    break;

                case ArchivePlatform.x360:
                    platformSuffix = "x360";
                    break;

                case ArchivePlatform.win32:
                default:
                    platformSuffix = "win32";
                    break;
            }

            GameCode gameCode;

            if (gameID == GameID.xiii)
            {
                gameCode = GameCode.ff131;
            }
            else
            {
                gameCode = GameCode.ff132;
            }

            var voSuffix = GetVOSuffix(archivePlatform, gameID, voiceover, isJpnRegionFiles);

            switch (gameID)
            {
                case GameID.xiii:
                    XIIIUnpack(gameDataDir, platformSuffix, voSuffix, gameCode);
                    break;

                case GameID.xiii2:
                    XIII2Unpack(gameDataDir, platformSuffix, voSuffix, gameCode);
                    break;

                case GameID.xiiilr:
                    XIIILRUnpack(gameDataDir, platformSuffix, voSuffix, gameCode);
                    break;
            }
        }

        private static string GetVOSuffix(ArchivePlatform archivePlatform, GameID gameID, Voiceover voiceover, bool isJpnRegionFiles)
        {
            var voSuffix = string.Empty;

            switch (gameID)
            {
                case GameID.xiii:
                    if (!isJpnRegionFiles)
                    {
                        voSuffix = voiceover == Voiceover.english ? "u" : "c";
                    }
                    break;

                case GameID.xiii2:
                    if (archivePlatform == ArchivePlatform.x360)
                    {
                        voSuffix = voiceover == Voiceover.english ? "e" : "";
                    }
                    else
                    {
                        voSuffix = voiceover == Voiceover.english ? "u" : "c";
                    }
                    break;

                case GameID.xiiilr:
                    if (archivePlatform == ArchivePlatform.win32)
                    {
                        if (!isJpnRegionFiles)
                        {
                            voSuffix = voiceover == Voiceover.english ? "a" : "v";
                        }
                    }
                    else if (archivePlatform == ArchivePlatform.x360)
                    {
                        voSuffix = voiceover == Voiceover.english ? "e" : "";
                    }
                    else
                    {
                        voSuffix = voiceover == Voiceover.english ? "u" : "c";
                    }
                    break;
            }

            return voSuffix;
        }

        private static void XIIIUnpack(string gameDataDir, string platformSuffix, string voSuffix, GameCode gameCode)
        {
            var coreFiles = new string[ArchiveConstants.XIIICoreFiles.Length];

            for (int i = 0; i < ArchiveConstants.XIIICoreFiles.Length; i++)
            {
                var currentCoreFile = Path.Combine(gameDataDir, $"{ArchiveConstants.XIIICoreFiles[i].Replace("/", "\\")}{voSuffix}.{platformSuffix}.bin");
                coreFiles[i] = currentCoreFile;

                if (!File.Exists(currentCoreFile))
                {
                    SharedMethods.ErrorInTask($"Missing core file:\n{currentCoreFile}");
                }
            }

            var unpackedDir = Path.Combine(gameDataDir, "game_unpacked");
            SharedMethods.IfDirExistsDel(unpackedDir);
            Directory.CreateDirectory(unpackedDir);

            for (int i = 0; i < coreFiles.Length; i++)
            {
                LoggingMethods.LogStatus($"Unpacking {Path.GetFileName(coreFiles[i + 1])}...");
                UnpackTypeA.UnpackFull(gameCode, coreFiles[i], coreFiles[i + 1]);
                i++;
            }

            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_img{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_scr{voSuffix}.{platformSuffix}.bin"), unpackedDir);

            var zoneDir = Path.Combine(unpackedDir, "zone");
            var zoneFilelists = Directory.GetFiles(zoneDir, "filelist_*.bin", SearchOption.TopDirectoryOnly);

            foreach (var zoneFilelist in zoneFilelists)
            {
                var zoneFilelistFileData = Path.GetFileName(zoneFilelist).Split('_');
                var zoneID = zoneFilelistFileData[1].Replace($".{platformSuffix}.bin", "");
                var zoneWhiteBinFile = Path.Combine(gameDataDir, "zone", $"white_{zoneID}_img.{platformSuffix}.bin");

                if (File.Exists(zoneWhiteBinFile))
                {
                    var zoneWhiteBinName = Path.GetFileName(zoneWhiteBinFile);

                    LoggingMethods.LogStatus($"Unpacking {zoneWhiteBinName}...");
                    UnpackTypeA.UnpackFull(gameCode, zoneFilelist, zoneWhiteBinFile);

                    MoveDirectory(Path.Combine(Path.GetDirectoryName(zoneWhiteBinFile), $"_{zoneWhiteBinName}"), unpackedDir);
                }
            }

            XIIIUnpackMovies(gameDataDir, voSuffix, platformSuffix, unpackedDir);
        }

        private static void XIIIUnpackMovies(string gameDataDir, string voSuffix, string platformSuffix, string unpackedDir)
        {
            var movieDir = Path.Combine(gameDataDir, "movie");
            var movieSuffix = voSuffix == "u" ? "_us" : "";
            var movieExtn = platformSuffix == "ps3" ? "pam" : "bik";
            var unpackedMovieDir = Path.Combine(unpackedDir, "movie");

            SharedMethods.IfDirExistsDel(unpackedMovieDir);
            Directory.CreateDirectory(unpackedMovieDir);

            var movieItemsDbFile = Path.Combine(unpackedDir, "db", "resident", $"movie_items{movieSuffix}.{platformSuffix}.wdb");

            using (var movieItemsDbReader = new BinaryReader(File.Open(movieItemsDbFile, FileMode.Open, FileAccess.Read)))
            {
                movieItemsDbReader.BaseStream.Position = 4;
                var moviesCount = movieItemsDbReader.ReadBytesUInt32(true) - 4;

                movieItemsDbReader.BaseStream.Position += 24;
                uint wmpNamesSectionPos = movieItemsDbReader.ReadBytesUInt32(true);
                uint wmpNamesSectionSize = movieItemsDbReader.ReadBytesUInt32(true);

                var wmpNamesDict = new Dictionary<uint, string>();
                _ = movieItemsDbReader.BaseStream.Position = wmpNamesSectionPos;

                var bytesProcessed = wmpNamesSectionSize;
                var stringPos = uint.MinValue;

                while (bytesProcessed != 0)
                {
                    var currentWMPName = movieItemsDbReader.ReadStringTillNull();
                    wmpNamesDict.Add(stringPos, currentWMPName);

                    var currentWMPNameSize = (uint)System.Text.Encoding.ASCII.GetByteCount(currentWMPName) + 1;
                    stringPos += currentWMPNameSize;
                    bytesProcessed -= currentWMPNameSize;
                }

                long entriesReadPos = 144;

                for (int i = 0; i < moviesCount; i++)
                {
                    _ = movieItemsDbReader.BaseStream.Position = entriesReadPos;
                    var currentMovieName = movieItemsDbReader.ReadBytesString(16, false);
                    var entryDataPos = movieItemsDbReader.ReadBytesUInt32(true);

                    _ = movieItemsDbReader.BaseStream.Position = entryDataPos;
                    var currentWMPName = wmpNamesDict[movieItemsDbReader.ReadBytesUInt32(true)];
                    var currentMovieSize = movieItemsDbReader.ReadBytesUInt32(true);
                    var currentMoviePos = movieItemsDbReader.ReadBytesInt64(true);

                    var currentWMPFile = Path.Combine(movieDir, $"{currentWMPName}{movieSuffix}.{platformSuffix}.wmp");
                    var currentMovieFile = Path.Combine(unpackedMovieDir, $"{currentMovieName}{movieSuffix}.{movieExtn}");

                    if (File.Exists(currentWMPFile))
                    {
                        using (var wmpStream = new FileStream(currentWMPFile, FileMode.Open, FileAccess.Read))
                        {
                            using (var movieStream = new FileStream(currentMovieFile, FileMode.OpenOrCreate, FileAccess.Write))
                            {
                                _ = wmpStream.Position = currentMoviePos;
                                wmpStream.CopyStreamTo(movieStream, currentMovieSize, false);

                                LoggingMethods.LogStatus($"Unpacked {Path.GetFileName(currentMovieFile)}");
                            }
                        }
                    }

                    entriesReadPos += 32;
                }
            }
        }

        private static void XIII2Unpack(string gameDataDir, string platformSuffix, string voSuffix, GameCode gameCode)
        {
            var coreFiles = new List<string>();

            for (int i = 0; i < ArchiveConstants.XIII2CoreFiles.Length; i++)
            {
                var currentCoreFile = Path.Combine(gameDataDir, $"{ArchiveConstants.XIII2CoreFiles[i].Replace("/", "\\")}{voSuffix}.{platformSuffix}.bin");
                coreFiles.Add(currentCoreFile);

                if (!File.Exists(currentCoreFile))
                {
                    SharedMethods.ErrorInTask($"Missing core file:\n{currentCoreFile}");
                }
            }

            if (platformSuffix == "win32")
            {
                for (int i = 0; i < ArchiveConstants.XIII2PCFiles.Length; i++)
                {
                    var currentCoreFile = Path.Combine(gameDataDir, $"{ArchiveConstants.XIII2PCFiles[i].Replace("/", "\\")}{voSuffix}.{platformSuffix}.bin");
                    coreFiles.Add(currentCoreFile);

                    if (!File.Exists(currentCoreFile))
                    {
                        SharedMethods.ErrorInTask($"Missing core file:\n{currentCoreFile}");
                    }
                }
            }

            var unpackedDir = Path.Combine(gameDataDir, "game_unpacked");
            SharedMethods.IfDirExistsDel(unpackedDir);
            Directory.CreateDirectory(unpackedDir);

            for (int i = 0; i < coreFiles.Count; i++)
            {
                LoggingMethods.LogStatus($"Unpacking {Path.GetFileName(coreFiles[i + 1])}...");
                UnpackTypeA.UnpackFull(gameCode, coreFiles[i], coreFiles[i + 1]);
                i++;
            }

            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_img{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_scr{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "movie", $"_movie{voSuffix}.{platformSuffix}.bin"), unpackedDir);

            if (platformSuffix == "win32")
            {
                MoveDirectory(Path.Combine(gameDataDir, "udp", $"_white_patch_{voSuffix}.{platformSuffix}.bin"), unpackedDir);
                MoveDirectory(Path.Combine(gameDataDir, "udp", $"_white_patch_scr_{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            }

            var zoneDir = Path.Combine(unpackedDir, "zone");
            var zoneFilelists = Directory.GetFiles(zoneDir, "filelist_*.bin", SearchOption.TopDirectoryOnly);

            foreach (var zoneFilelist in zoneFilelists)
            {
                var zoneFilelistFileData = Path.GetFileName(zoneFilelist).Split('_');
                var zoneID = zoneFilelistFileData[1].Replace($".{platformSuffix}.bin", "");
                var zoneWhiteBinFile = Path.Combine(gameDataDir, "zone", $"white_{zoneID}_img.{platformSuffix}.bin");

                if (File.Exists(zoneWhiteBinFile))
                {
                    var zoneWhiteBinName = Path.GetFileName(zoneWhiteBinFile);

                    LoggingMethods.LogStatus($"Unpacking {zoneWhiteBinName}...");
                    UnpackTypeA.UnpackFull(gameCode, zoneFilelist, zoneWhiteBinFile);

                    MoveDirectory(Path.Combine(Path.GetDirectoryName(zoneWhiteBinFile), $"_{zoneWhiteBinName}"), unpackedDir);
                }
            }
        }

        private static void XIIILRUnpack(string gameDataDir, string platformSuffix, string voSuffix, GameCode gameCode)
        {
            var coreFiles = new List<string>();

            for (int i = 0; i < ArchiveConstants.XIIILRCoreFiles.Length; i++)
            {
                var currentCoreFile = Path.Combine(gameDataDir, $"{ArchiveConstants.XIIILRCoreFiles[i].Replace("/", "\\")}{voSuffix}.{platformSuffix}.bin");
                coreFiles.Add(currentCoreFile);

                if (!File.Exists(currentCoreFile))
                {
                    SharedMethods.ErrorInTask($"Missing core file:\n{currentCoreFile}");
                }

                if (Path.GetFileName(currentCoreFile).StartsWith("filelist2"))
                {
                    CheckLRFilelistPaths(gameCode, currentCoreFile);
                    continue;
                }

                if (Path.GetFileName(currentCoreFile).StartsWith("movielist"))
                {
                    CheckLRFilelistPaths(gameCode, currentCoreFile);
                }
            }

            var unpackedDir = Path.Combine(gameDataDir, "game_unpacked");
            SharedMethods.IfDirExistsDel(unpackedDir);
            Directory.CreateDirectory(unpackedDir);

            for (int i = 0; i < coreFiles.Count; i++)
            {
                LoggingMethods.LogStatus($"Unpacking {Path.GetFileName(coreFiles[i + 1])}...");
                UnpackTypeA.UnpackFull(gameCode, coreFiles[i], coreFiles[i + 1]);
                i++;
            }

            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_img{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_img2{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "sys", $"_white_scr{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "movie", $"_movie{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "movie", $"_movie2{voSuffix}.{platformSuffix}.bin"), unpackedDir);
            MoveDirectory(Path.Combine(gameDataDir, "movie", $"_movie3{voSuffix}.{platformSuffix}.bin"), unpackedDir);

            var zoneDir = Path.Combine(unpackedDir, "zone");
            var zoneFilelists = Directory.GetFiles(zoneDir, "filelist_*.bin", SearchOption.TopDirectoryOnly);

            foreach (var zoneFilelist in zoneFilelists)
            {
                var zoneFilelistFileData = Path.GetFileName(zoneFilelist).Split('_');
                var zoneID = zoneFilelistFileData[1].Replace($".{platformSuffix}.bin", "");
                var zoneWhiteBinFile = Path.Combine(gameDataDir, "zone", $"white_{zoneID}_img.{platformSuffix}.bin");

                if (File.Exists(zoneWhiteBinFile))
                {
                    var zoneWhiteBinName = Path.GetFileName(zoneWhiteBinFile);

                    LoggingMethods.LogStatus($"Unpacking {zoneWhiteBinName}...");
                    UnpackTypeA.UnpackFull(gameCode, zoneFilelist, zoneWhiteBinFile);

                    MoveDirectory(Path.Combine(Path.GetDirectoryName(zoneWhiteBinFile), $"_{zoneWhiteBinName}"), unpackedDir);
                }
            }

            if (platformSuffix == "win32")
            {
                var dlcDir = Path.Combine(gameDataDir, "dlc");
                var dlcFilelists = Directory.GetFiles(dlcDir, $"filelist_p*img_{voSuffix}.{platformSuffix}.bin", SearchOption.AllDirectories);
                var dlcFilelistsCount = dlcFilelists.Length;

                for (int i = 0; i < dlcFilelistsCount; i++)
                {
                    var dlcFilelist = dlcFilelists[i];
                    var dlcFilelistNameData = Path.GetFileName(dlcFilelist).Split('_');
                    var currentDLCwhiteBinFile = Path.Combine(Path.GetDirectoryName(dlcFilelist), $"white_{dlcFilelistNameData[1]}_{dlcFilelistNameData[2]}");

                    if (File.Exists(currentDLCwhiteBinFile))
                    {
                        var currentDLCwhiteBinName = Path.GetFileName(currentDLCwhiteBinFile);

                        LoggingMethods.LogStatus($"Unpacking {currentDLCwhiteBinName}...");
                        UnpackTypeA.UnpackFull(gameCode, dlcFilelist, currentDLCwhiteBinFile);

                        MoveDirectory(Path.Combine(Path.GetDirectoryName(currentDLCwhiteBinFile), $"_{currentDLCwhiteBinName}"), unpackedDir);
                    }
                }
            }
        }

        private static void CheckLRFilelistPaths(GameCode gameCode, string currentCoreFile)
        {
            UnpackTypePaths.UnpackFilelistPaths(gameCode, currentCoreFile);
            var unpackedPathsTxt = Path.Combine(Path.GetDirectoryName(currentCoreFile), $"{Path.GetFileName(currentCoreFile)}.txt");

            using (var pathsReader = new StreamReader(unpackedPathsTxt))
            {
                while (!pathsReader.EndOfStream)
                {
                    var currentPathData = pathsReader.ReadLine().Split(':');

                    if (currentPathData[0] == "end")
                    {
                        break;
                    }

                    if (currentPathData[3].StartsWith("../"))
                    {
                        SharedMethods.ErrorInTask($"Detected invalid path '{currentPathData[3]}' in core file:\n{currentCoreFile}");
                    }
                }
            }

            SharedMethods.IfFileExistsDel(unpackedPathsTxt);
        }

        private static void MoveDirectory(string srcDirToMove, string destDir)
        {
            var srcDirFiles = Directory.GetFiles(srcDirToMove, "*", SearchOption.AllDirectories);

            foreach (var file in srcDirFiles)
            {
                var virtualPath = file.Remove(0, srcDirToMove.Length);

                if (virtualPath.StartsWith("\\") || virtualPath.StartsWith("/"))
                {
                    virtualPath = virtualPath.Remove(0, 1);
                }

                var virtualFileName = Path.GetFileName(virtualPath);
                var virtualFileDir = Path.GetDirectoryName(virtualPath);

                var destFileDir = Path.Combine(destDir, virtualFileDir);
                var destFilePath = Path.Combine(destFileDir, virtualFileName);

                if (!Directory.Exists(destFileDir))
                {
                    Directory.CreateDirectory(destFileDir);
                }

                if (!File.Exists(destFilePath))
                {
                    File.Move(file, destFilePath);
                }
            }

            Directory.Delete(srcDirToMove, true);
        }
    }
}