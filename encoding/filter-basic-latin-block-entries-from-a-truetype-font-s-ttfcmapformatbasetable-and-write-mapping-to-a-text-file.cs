using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Renderers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/basic_latin_mapping.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont to access TTF‑specific tables
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access cmap table and find a Unicode subtable
            var cmapTable = ttfFont.TtfTables.CMapTable;
            if (cmapTable == null)
            {
                Console.Error.WriteLine("CMap table not found.");
                Environment.ExitCode = 1;
                return;
            }

            var subTable = cmapTable.FindUnicodeTable();
            if (subTable == null)
            {
                Console.Error.WriteLine("Unicode cmap subtable not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all Unicode codes from the subtable
            IList<uint> allCodes = subTable.GetAllCodes();
            if (allCodes == null)
                allCodes = new List<uint>();

            var mappingLines = new List<string>();
            foreach (uint code in allCodes)
            {
                if (code > 0x7F) continue; // Basic Latin block only

                uint glyphIndex = subTable.GetGlyphIndex(code);
                string line = glyphIndex == 0
                    ? $"U+{code:X4} -> GID 0 (missing/notdef)"
                    : $"U+{code:X4} -> GID {glyphIndex}";
                mappingLines.Add(line);
            }

            // Write mapping to file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var line in mappingLines)
                {
                    writer.WriteLine(line);
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - mapping written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
