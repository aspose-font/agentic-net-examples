using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/B_ClosePathIndices.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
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

            // Obtain GlyphId for character 'B'
            GlyphId glyphId = null;
            if (font.Encoding != null)
            {
                glyphId = font.Encoding.DecodeToGid('B');
            }
            else
            {
                GlyphId[] ids = font.GetGlyphsForText("B");
                if (ids != null && ids.Length > 0)
                    glyphId = ids[0];
            }

            if (glyphId == null)
            {
                Console.Error.WriteLine("Glyph 'B' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph 'B'.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract ClosePath segment indices
            List<int> closePathIndices = new List<int>();
            var path = glyph.Path;
            if (path != null && path.Segments != null)
            {
                int index = 0;
                foreach (var segment in path.Segments)
                {
                    if (segment is ClosePath)
                    {
                        closePathIndices.Add(index);
                    }
                    index++;
                }
            }

            // Write indices to output file
            var lines = closePathIndices.Select(i => i.ToString()).ToArray();
            File.WriteAllLines(outputPath, lines);

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Glyph 'B' ClosePath count: {closePathIndices.Count}, saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
