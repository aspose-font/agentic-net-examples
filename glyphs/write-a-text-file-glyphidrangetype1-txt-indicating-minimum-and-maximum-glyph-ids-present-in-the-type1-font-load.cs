using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/GlyphIdRangeType1.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font (used for glyph ID range)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            uint minId = uint.MaxValue;
            uint maxId = 0;
            bool anyParsed = false;

            foreach (var gid in glyphIds)
            {
                if (gid == null) continue;

                // GlyphId may be numeric or string; try to parse its string representation as uint
                string gidStr = gid.ToString();
                if (uint.TryParse(gidStr, out uint value))
                {
                    anyParsed = true;
                    if (value < minId) minId = value;
                    if (value > maxId) maxId = value;
                }
            }

            if (!anyParsed)
            {
                minId = 0;
                maxId = 0;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Write range to file
            File.WriteAllText(outputPath, $"{minId}-{maxId}");

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs). Glyph ID range: {minId}-{maxId}. Output written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
