using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/NameRecords.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TrueType specific tables
            TtfFont ttf = font as TtfFont;
            if (ttf == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the name table via TtfTables repository
            TtfNameTable nameTable = ttf.TtfTables?.NameTable;
            if (nameTable == null)
            {
                Console.Error.WriteLine("Name table not available.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV header
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("ID,Platform,Language,Value");

                // Iterate over a reasonable range of name IDs (0‑30)
                for (ushort id = 0; id <= 30; id++)
                {
                    var nameIdEnum = (TtfNameTable.NameId)id;

                    // Iterate over known platforms
                    foreach (TtfNameTable.PlatformId platform in Enum.GetValues(typeof(TtfNameTable.PlatformId)))
                    {
                        // Retrieve the multilingual string for this name ID and platform
                        MultiLanguageString mlString = nameTable.GetMultiLanguageNameById(nameIdEnum, platform);
                        if (mlString == null) continue;

                        bool hasAny = false;
                        foreach (ushort langId in mlString.GetAllLanguageIds())
                        {
                            hasAny = true;
                            string value = mlString.GetStringForLanguageId(langId) ?? "(null)";
                            string escaped = value.Replace("\"", "\"\"");
                            writer.WriteLine($"{id},{platform},{langId},\"{escaped}\"");
                        }

                        if (!hasAny)
                        {
                            writer.WriteLine($"{id},{platform},,\"(empty)\"");
                        }
                    }
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – name records saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
