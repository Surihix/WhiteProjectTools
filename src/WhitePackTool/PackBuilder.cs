using System.Text;
using System.Text.Json;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhitePackTool.Support.Structures;
using static WhiteProjectTools.WhitePackTool.Support.Enumerators;

namespace WhiteProjectTools.WhitePackTool
{
    internal class PackBuilder
    {
        public static void BuildPackFile(string dirSelected, string packName, PackType packType, bool packOrderJsonTxt, string packOrderFile)
        {
            var filesToPack = Directory.GetFiles(dirSelected, "*.*", SearchOption.TopDirectoryOnly);

            if (filesToPack.Length == 0)
            {
                SharedMethods.ErrorInTask("Specified directory is empty!");
            }

            var filesToPackNames = Array.Empty<string>();

            if (packOrderJsonTxt)
            {
                if (Path.GetExtension(packOrderFile) == ".json")
                {
                    var jsonFileData = File.ReadAllBytes(packOrderFile);
                    var packOrderJsonData = JsonSerializer.Deserialize<Support.Structures.JsonStructures.PackOrderJsonData>(jsonFileData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    filesToPackNames = new string[packOrderJsonData.PackedFiles.Length];
                    for (int i = 0; i < packOrderJsonData.PackedFiles.Length; i++)
                    {
                        filesToPackNames[i] = packOrderJsonData.PackedFiles[i];
                    }
                }
                else
                {
                    var txtFileData = File.ReadAllLines(packOrderFile);
                    var dataSplitChar = new string[] { " |-| " };

                    filesToPackNames = new string[txtFileData.Length - 1];
                    var j = 0;

                    for (int i = 0; i < txtFileData.Length; i++)
                    {
                        if (i == 0)
                        {
                            continue;
                        }

                        var currentTxtLineData = txtFileData[i].Split(dataSplitChar, StringSplitOptions.None);

                        filesToPackNames[j] = $"{currentTxtLineData[0]}.{currentTxtLineData[1]}";
                        j++;
                    }
                }
            }
            else
            {
                for (int i = 0; i < filesToPack.Length; i++)
                {
                    filesToPackNames[i] = Path.GetFileName(filesToPack[i]);
                }

                Array.Sort(filesToPackNames);
            }

            var whitePackFile = Path.Combine(Path.GetDirectoryName(dirSelected), $"{packName}.{packType.ToString()}");

            if (File.Exists(whitePackFile))
            {
                File.Delete(whitePackFile);
            }

            var packInfoData = new PackInfo[filesToPackNames.Length];

            using (var whitePackWriter = new BinaryWriter(File.Open(whitePackFile, FileMode.Append, FileAccess.Write)))
            {
                whitePackWriter.Write(Encoding.UTF8.GetBytes("WPD\0"));
                whitePackWriter.WriteBytesUInt32((uint)filesToPackNames.Length, true);
                whitePackWriter.Write(new byte[8]);

                for (int i = 0; i < filesToPackNames.Length; i++)
                {
                    var currentName = Path.GetFileNameWithoutExtension(filesToPackNames[i]);
                    var currentExtension = Path.GetExtension(filesToPackNames[i]).Remove(0, 1);

                    var currentNameData = Encoding.UTF8.GetBytes(currentName);
                    var currentExtnData = Encoding.UTF8.GetBytes(currentExtension);

                    if (currentNameData.Length > 16)
                    {
                        MessageBox.Show($"'{currentName}' name length exceeds 16 bytes!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw new Exception("Error-Handled");
                    }

                    if (currentExtnData.Length > 4)
                    {
                        MessageBox.Show($"'{currentExtension}' extension length exceeds 4 bytes!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw new Exception("Error-Handled");
                    }

                    whitePackWriter.Write(currentNameData);
                    var padding = 16 - currentNameData.Length;

                    if (padding != 0)
                    {
                        whitePackWriter.Write(new byte[padding]);
                    }

                    whitePackWriter.Write(new byte[8]);

                    whitePackWriter.Write(currentExtnData);
                    padding = 4 - currentExtnData.Length;

                    if (padding != 0)
                    {
                        whitePackWriter.Write(new byte[padding]);
                    }

                    whitePackWriter.Write(new byte[4]);
                }

                for (int i = 0; i < filesToPackNames.Length; i++)
                {
                    var currentFile = Path.Combine(dirSelected, filesToPackNames[i]);

                    if (!File.Exists(currentFile))
                    {
                        MessageBox.Show($"Missing file '{filesToPackNames[i]}' in the directory!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw new Exception("Error-Handled");
                    }

                    packInfoData[i] = new PackInfo()
                    {
                        Offset = (uint)whitePackWriter.BaseStream.Position,
                        Size = (uint)new FileInfo(currentFile).Length
                    };

                    var currentFileData = File.ReadAllBytes(currentFile);

                    whitePackWriter.Write(currentFileData);
                    whitePackWriter.BaseStream.PadStream(16);
                }
            }
        }

        private static void ProcessOrderDataToArray(string[] orderFileData, ref string[] filesToPackNames)
        {
            for (int i = 0; i < filesToPackNames.Length; i++)
            {
                filesToPackNames[i] = Path.GetFileName(orderFileData[i]);
            }
        }
    }
}