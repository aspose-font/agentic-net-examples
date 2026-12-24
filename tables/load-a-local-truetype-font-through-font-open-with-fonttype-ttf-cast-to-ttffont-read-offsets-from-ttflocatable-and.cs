using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Input TrueType font path (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.ttf";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the font using FontDefinition
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Cast to TtfFont
            var ttfFont = font as TtfFont;
            if (ttfFont == null)
            {
                Console.Error.WriteLine("The opened font is not a TrueType font.");
                Environment.ExitCode = 1;
                return;
            }

            // Access the Loca table
            var locaTable = ttfFont.TtfTables?.LocaTable;
            if (locaTable == null)
            {
                Console.Error.WriteLine("Loca table not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare output path
            string outputPath = "output/loca_offsets.bin";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

            // Write offsets to binary file
            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                for (int i = 0; i < locaTable.Offsets.Count; i++)
                {
                    // Offsets are stored as uint values
                    uint offset = locaTable.Offsets[i];
                    bw.Write(offset);
                }
            }

            // Summary output
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Loca offsets count: {locaTable.Offsets.Count}");
            Console.WriteLine($"Offsets saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
