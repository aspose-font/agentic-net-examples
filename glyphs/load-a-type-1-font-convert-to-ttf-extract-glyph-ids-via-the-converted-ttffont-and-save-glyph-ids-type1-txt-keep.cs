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
            // Default input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/glyph_ids_type1.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF (treated as Type‑1 source) font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font sourceFont = Font.Open(fontDef);
            if (sourceFont == null)
            {
                Console.Error.WriteLine("Failed to open the source font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert to TrueType (TTF)
            Font ttfFont = sourceFont.Convert(FontType.TTF);
            if (ttfFont == null)
            {
                Console.Error.WriteLine("Font conversion to TTF failed.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract all glyph IDs from the converted TTF font
            GlyphId[] glyphIds = ttfFont.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            // Write glyph IDs to the output text file
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var gid in glyphIds)
                {
                    // Convert GlyphId to its numeric UInt32 representation
                    uint numericId = gid.ToGlyphUInt32Id().Value;
                    writer.WriteLine(numericId);
                }
            }

            // Summary output
            Console.WriteLine($"{sourceFont.FontName} ({sourceFont.FontType}) converted to {ttfFont.FontType} with {glyphIds.Length} glyphs. IDs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
