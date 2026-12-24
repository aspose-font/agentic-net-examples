using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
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
            string outputPath = "output/cmap.csv";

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
            var fontDef = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            TtfFont ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Loaded font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect Unicode code points from cmap table
            var cmapTable = ttfFont.TtfTables.CMapTable;
            var codeSet = new HashSet<uint>();

            // Try to get a Unicode subtable
            var unicodeTable = cmapTable.FindUnicodeTable();
            if (unicodeTable != null)
            {
                var codes = unicodeTable.GetAllCodes();
                if (codes != null)
                {
                    foreach (uint code in codes)
                    {
                        codeSet.Add(code);
                    }
                }
            }

            // Write CSV file (Decimal,Hex)
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Decimal,Hex");
                foreach (uint code in codeSet)
                {
                    writer.WriteLine($"{code},{code:X4}");
                }
            }

            // Summary output
            Console.WriteLine($"Font: {ttfFont.FontName}, Glyphs: {ttfFont.NumGlyphs}, CMap entries: {codeSet.Count}, CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
