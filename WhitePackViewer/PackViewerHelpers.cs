using System.Text.Json;
using WhiteProjectTools.Support;
using WhiteProjectTools.WhitePackViewer.Support.Structures;

namespace WhiteProjectTools.WhitePackViewer
{
    internal class PackViewerHelpers
    {
        public static WPDData LoadWPDData(string wpdFile)
        {
            var wpdData = new WPDData()
            {
                WPDFile = wpdFile
            };

            using (var wpdReader = new BinaryReader(new FileStream(wpdFile, FileMode.Open, FileAccess.Read, FileShare.Read)))
            {
                var wpdMagic = wpdReader.ReadBytesString(4, false);

                if (wpdMagic != "WPD")
                {
                    SharedMethods.ErrorInTask("Specified WPD file is invalid!");
                }

                wpdData.WPDItemCount = wpdReader.ReadBytesInt32(true);

                if (wpdData.WPDItemCount < 1)
                {
                    SharedMethods.ErrorInTask("Specified WPD file has no items!");
                }

                wpdData.WPDItems = new WPDItem[wpdData.WPDItemCount];

                var entryInfoPos = 16;

                for (int i = 0; i < wpdData.WPDItemCount; i++)
                {
                    _ = wpdReader.BaseStream.Position = entryInfoPos;

                    wpdData.WPDItems[i] = new WPDItem
                    {
                        Name = wpdReader.ReadBytesString(16, false),
                        Offset = wpdReader.ReadBytesInt32(true),
                        Size = wpdReader.ReadBytesInt32(true),
                        Extn = wpdReader.ReadBytesString(4, false),
                    };

                    entryInfoPos += 32;
                }
            }

            return wpdData;
        }

        public static void UnpackWPDItem(string unpackDir, WPDItem wpdItem, BinaryReader wpdReader)
        {
            var currentFile = Path.Combine(unpackDir, $"{wpdItem.Name}.{wpdItem.Extn}");
            SharedMethods.IfFileExistsDel(currentFile);

            _ = wpdReader.BaseStream.Position = wpdItem.Offset;
            File.WriteAllBytes(currentFile, wpdReader.ReadBytes(wpdItem.Size));
        }

        public static void GenerateTXTData(WPDData wpdData, string txtFile)
        {
            if (File.Exists(txtFile))
            {
                File.Delete(txtFile);
            }

            using (var txtWriter = new StreamWriter(txtFile, true, System.Text.Encoding.UTF8))
            {
                txtWriter.WriteLine(wpdData.WPDItems.Length);

                foreach (var item in wpdData.WPDItems)
                {
                    if (string.IsNullOrEmpty(item.Extn))
                    {
                        txtWriter.WriteLine($"{item.Name} |-| null");
                    }
                    else
                    {
                        txtWriter.WriteLine($"{item.Name} |-| {item.Extn}");
                    }
                }
            }
        }

        public static void GenerateJSONData(WPDData wpdData, string jsonFile)
        {
            if (File.Exists(jsonFile))
            {
                File.Delete(jsonFile);
            }

            using (var jsonStream = new MemoryStream())
            {
                var jsonWriterOptions = new JsonWriterOptions()
                {
                    Indented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                using (var jsonWriter = new Utf8JsonWriter(jsonStream, jsonWriterOptions))
                {
                    jsonWriter.WriteStartObject();
                    jsonWriter.WriteStartArray("packedFiles");

                    foreach (var item in wpdData.WPDItems)
                    {
                        var itemName = item.Name;

                        if (!string.IsNullOrEmpty(item.Extn))
                        {
                            itemName += item.Extn;
                        }

                        jsonWriter.WriteStringValue(itemName);
                    }

                    jsonWriter.WriteEndArray();
                    jsonWriter.WriteEndObject();
                }

                jsonStream.Position = 0;
                var jsonData = jsonStream.ToArray();

                File.WriteAllBytes(jsonFile, jsonData);
            }
        }
    }
}