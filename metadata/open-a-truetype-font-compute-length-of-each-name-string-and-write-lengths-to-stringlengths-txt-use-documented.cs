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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/StringLengths.txt";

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
            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access name table via TtfTables
            var ttf = font as TtfFont;
            if (ttf == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            var nameTable = ttf.TtfTables?.NameTable;
            if (nameTable == null)
            {
                Console.Error.WriteLine("Name table not available.");
                Environment.ExitCode = 1;
                return;
            }

            // List of name IDs to inspect (TrueType spec)
            ushort[] nameIds = new ushort[]
            {
                0,  // Copyright
                1,  // Font Family
                2,  // Font Subfamily
                3,  // Unique identifier
                4,  // Full font name
                5,  // Version string
                6,  // Postscript name
                7,  // Trademark
                8,  // Manufacturer
                9,  // Designer
                10, // Description
                11, // Vendor URL
                12, // Designer URL
                13, // License Description
                14, // License Info URL
                16, // Typographic family
                17, // Typographic subfamily
                18  // Compatible full (Mac)
            };

            var lines = new List<string>();

            foreach (ushort id in nameIds)
            {
                MultiLanguageString mlString = null;
                try
                {
                    mlString = nameTable.GetMultiLanguageNameById((TtfNameTable.NameId)id);
                }
                catch
                {
                    // Treat exceptions as absent entry
                    mlString = null;
                }

                if (mlString != null && !mlString.IsEmpty)
                {
                    string english = mlString.GetEnglishString() ?? string.Empty;
                    int length = english.Length;
                    lines.Add($"NameID {id}: length {length}");
                }
                else
                {
                    lines.Add($"NameID {id}: N/A");
                }
            }

            // Write results to file
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed.");
            Console.WriteLine($"Name string lengths written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
