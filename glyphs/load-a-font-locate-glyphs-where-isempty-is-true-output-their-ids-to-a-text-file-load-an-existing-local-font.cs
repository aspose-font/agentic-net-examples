using System;
using System.IO;
using System.Collections.Generic;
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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/empty_glyphs.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font using a FontDefinition with correct extension
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Get all glyph IDs
            GlyphId[] allGlyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            var emptyGlyphIds = new List<string>();
            foreach (GlyphId gid in allGlyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph != null && glyph.IsEmpty)
                {
                    emptyGlyphIds.Add(gid.ToString());
                }
            }

            // Write empty glyph IDs to the output file
            File.WriteAllLines(outputPath, emptyGlyphIds);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Empty glyphs: {emptyGlyphIds.Count}");
            Console.WriteLine($"Empty glyph IDs written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
