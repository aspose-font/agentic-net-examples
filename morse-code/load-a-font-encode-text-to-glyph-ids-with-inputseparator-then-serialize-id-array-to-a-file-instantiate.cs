using System;
using System.IO;
using System.Linq;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Input font path (hard‑coded)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Output file path (hard‑coded)
            string outputPath = "output/glyphIds.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to encode (example with '/' separator, dots and dashes preserved)
            string text = "Hello/World-Example.Test";

            // Get glyph identifiers for the text
            GlyphId[] glyphIds = font.GetGlyphsForText(text);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Convert GlyphId objects to numeric IDs
            var numericIds = glyphIds.Select(gid => gid.ToGlyphUInt32Id().Value).ToArray();

            // Serialize IDs using '/' as separator
            string serialized = string.Join("/", numericIds);
            File.WriteAllText(outputPath, serialized);

            // Summary output
            Console.WriteLine($"Font \"{font.FontName}\" ({font.NumGlyphs} glyphs) processed. Text glyph count: {numericIds.Length}. IDs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
