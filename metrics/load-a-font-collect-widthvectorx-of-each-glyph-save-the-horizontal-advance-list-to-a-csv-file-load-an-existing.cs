using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main(string[] args)
    {
        // Hardcoded paths
        string inputPath = "samples/Montserrat-Regular.cff";
        string outputPath = "output/advances.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        try
        {
            // Load the font
            var fontDef = new FontDefinition(FontType.CFF,
                new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Collect WidthVectorX for each glyph
            GlyphId[] glyphIds = font.GetAllGlyphIds();
            var lines = new string[glyphIds.Length + 1];
            lines[0] = "GlyphId,WidthVectorX";

            for (int i = 0; i < glyphIds.Length; i++)
            {
                GlyphId gid = glyphIds[i];
                Glyph glyph = font.GetGlyphById(gid);
                // WidthVectorX may be double; use ToString with invariant culture
                string widthStr = glyph.WidthVectorX.ToString(System.Globalization.CultureInfo.InvariantCulture);
                lines[i + 1] = $"{gid},{widthStr}";
            }

            // Write CSV
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) – advances saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
