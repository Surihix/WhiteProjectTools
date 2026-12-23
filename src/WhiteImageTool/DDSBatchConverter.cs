using IMGBlibrary_Core.Support;
using System.Text.Json;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhiteImageTool.Support.Structures;

namespace WhiteProjectTools.WhiteImageTool
{
    internal class DDSBatchConverter
    {
        public static void ConvertWithInfoFromJSON(string imgDir)
        {
            var batchModeJsonFile = Path.Combine(imgDir, "batch_mode.json");

            if (!File.Exists(batchModeJsonFile))
            {
                SharedMethods.ErrorInTask("Missing 'batch_mode.json' file in the selected image directory!");
            }

            var jsonFileData = File.ReadAllText(batchModeJsonFile);
            var batchJsonData = JsonSerializer.Deserialize<Support.Structures.JsonStructures.BatchJsonData>(jsonFileData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var imageInfoData = batchJsonData.ImageInfo;
            var batchBuiltDir = Path.Combine(imgDir, "batch_built");

            if (Directory.Exists(batchBuiltDir))
            {
                Directory.Delete(batchBuiltDir, true);
            }

            Directory.CreateDirectory(batchBuiltDir);
            var hasBatchIMGB = false;

            foreach (var imageInfo in imageInfoData)
            {
                var currentDDSfile = Path.Combine(imgDir, imageInfo.Name);

                if (!File.Exists(currentDDSfile))
                {
                    SharedMethods.ErrorInTask($"Missing image file '{imageInfo.Name}' in the selected image directory!");
                }

                var ddsDataLoaded = DDSLoader.LoadDDSData(currentDDSfile);

                if (Enum.TryParse(imageInfo.ConvertOptions.BlockType, true, out ConverterFlags.BlockType blockType) == false)
                {
                    SharedMethods.ErrorInTask($"Invalid block type specified for image file '{imageInfo.Name}'!");
                }

                if (imageInfo.ConvertOptions.GTEXVersion > 3)
                {
                    SharedMethods.ErrorInTask($"Invalid GTEX version specified for image file '{imageInfo.Name}'!");
                }

                var converterOption = new ConverterOptions()
                {
                    OutFileName = ddsDataLoaded.Name.Replace("_cbmap", "").Replace("_volume", ""),
                    BlockType = blockType,
                    GTEXVersion = imageInfo.ConvertOptions.GTEXVersion,
                    IsNewIMGB = imageInfo.ConvertOptions.IsSingleIMGB != true,
                    R8G8B8A8Type = imageInfo.ConvertOptions.R8G8B8A8Type
                };

                if (imageInfo.ConvertOptions.IsSingleIMGB)
                {
                    converterOption.IMGBPath = Path.Combine(imgDir, Path.GetFileName(imgDir) + ".imgb");
                    hasBatchIMGB = true;
                }

                DDSConverter.ConverterMain(ddsDataLoaded, converterOption);

                var headerBlockFile = Path.Combine(imgDir, converterOption.OutFileName + "." + converterOption.BlockType.ToString().ToLower());
                File.Move(headerBlockFile, Path.Combine(batchBuiltDir, Path.GetFileName(headerBlockFile)));
            }

            IMGBLibraryHandler.EndCurrentLibrarySession();

            if (hasBatchIMGB)
            {
                File.Move(Path.Combine(imgDir, Path.GetFileName(imgDir) + ".imgb"), Path.Combine(batchBuiltDir, Path.GetFileName(imgDir) + ".imgb"));
            }
        }

        public static void ConvertWithGlobalSettings(string imgDir, BatchGlobalSettings batchGlobalSettings)
        {
            var ddsFiles = Directory.GetFiles(imgDir, "*.dds", SearchOption.TopDirectoryOnly);

            if (ddsFiles.Length == 0)
            {
                SharedMethods.ErrorInTask("Directory does not contain any dds image files!");
            }

            var batchBuiltDir = Path.Combine(imgDir, "batch_built");

            if (Directory.Exists(batchBuiltDir))
            {
                Directory.Delete(batchBuiltDir, true);
            }

            Directory.CreateDirectory(batchBuiltDir);
            var hasBatchIMGB = false;

            foreach (var ddsFile in ddsFiles)
            {
                var ddsDataLoaded = DDSLoader.LoadDDSData(ddsFile);

                var converterOption = new ConverterOptions()
                {
                    OutFileName = ddsDataLoaded.Name.Replace("_cbmap", "").Replace("_volume", ""),
                    BlockType = batchGlobalSettings.BlockType,
                    GTEXVersion = batchGlobalSettings.GTEXVersion,
                    IsNewIMGB = batchGlobalSettings.IsNewIMGB,
                    R8G8B8A8Type = batchGlobalSettings.R8G8B8A8Type
                };

                if (!batchGlobalSettings.IsNewIMGB)
                {
                    converterOption.IMGBPath = Path.Combine(imgDir, Path.GetFileName(imgDir) + ".imgb");
                    hasBatchIMGB = true;
                }

                DDSConverter.ConverterMain(ddsDataLoaded, converterOption);

                var headerBlockFile = Path.Combine(imgDir, converterOption.OutFileName + "." + converterOption.BlockType.ToString().ToLower());
                File.Move(headerBlockFile, Path.Combine(batchBuiltDir, Path.GetFileName(headerBlockFile)));
            }

            IMGBLibraryHandler.EndCurrentLibrarySession();

            if (hasBatchIMGB)
            {
                File.Move(Path.Combine(imgDir, Path.GetFileName(imgDir) + ".imgb"), Path.Combine(batchBuiltDir, Path.GetFileName(imgDir) + ".imgb"));
            }
        }
    }
}