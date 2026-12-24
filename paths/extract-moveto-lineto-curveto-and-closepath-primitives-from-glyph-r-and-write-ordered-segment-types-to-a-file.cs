using System;
using System.IO;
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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/R_segments.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font (CFF format)
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Obtain glyph id for character 'R'
            GlyphId[] glyphIds = font.GetGlyphsForText("R");
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("Glyph 'R' not found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId gid = glyphIds[0];
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph 'R'.");
                Environment.ExitCode = 1;
                return;
            }

            List<string> segmentLines = new List<string>();

            if (glyph.Path != null && !glyph.IsEmpty)
            {
                foreach (IPathSegment segment in glyph.Path.Segments)
                {
                    if (segment is MoveTo) segmentLines.Add("MoveTo");
                    else if (segment is LineTo) segmentLines.Add("LineTo");
                    else if (segment is CurveTo) segmentLines.Add("CurveTo");
                    else if (segment is ClosePath) segmentLines.Add("ClosePath");
                    else segmentLines.Add("Unknown");
                }
            }
            else
            {
                segmentLines.Add("Empty glyph");
            }

            File.WriteAllLines(outputPath, segmentLines);

            Console.WriteLine($"Glyph 'R' from {font.FontName}: {segmentLines.Count} segments written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
