using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/PlatformsUsed.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the TrueType font using the verified loading pattern
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access the name table via TtfTables
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine($"Font is not a TrueType font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            TtfNameTable nameTable = ttfFont.TtfTables.NameTable;

            // Collect distinct PlatformId values present in the name records
            var platforms = new HashSet<TtfNameTable.PlatformId>();

            var platformValues = Enum.GetValues(typeof(TtfNameTable.PlatformId)).Cast<TtfNameTable.PlatformId>();
            for (int id = 0; id <= 20; id++)
            {
                var nameId = (TtfNameTable.NameId)id;
                foreach (var platform in platformValues)
                {
                    MultiLanguageString mlString = nameTable.GetMultiLanguageNameById(nameId, platform);
                    if (mlString != null && !mlString.IsEmpty)
                    {
                        platforms.Add(platform);
                    }
                }
            }

            // Write the platform IDs to the output file
            var lines = platforms.Select(p => p.ToString()).OrderBy(s => s);
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Platforms saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
