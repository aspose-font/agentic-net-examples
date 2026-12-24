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
            string outputPath = "output/glyph_names.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the CFF font (the closest to a Type1 font in the provided samples)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = font.GetAllGlyphIds();
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Project glyph identifiers to their string representations (names)
            var glyphNames = new string[glyphIds.Length];
            for (int i = 0; i < glyphIds.Length; i++)
            {
                glyphNames[i] = glyphIds[i]?.ToString() ?? string.Empty;
            }

            // Write glyph names to the output text file
            File.WriteAllLines(outputPath, glyphNames);

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Saved {glyphNames.Length} glyph names to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
