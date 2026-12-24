using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyphs.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Open the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare CSV writer
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("GlyphId,SegmentIndex,Command,Param1,Param2,Param3,Param4,Param5,Param6");

            // Get all glyph IDs
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    continue;
                }

                var path = glyph.Path;
                if (path == null || glyph.IsEmpty)
                {
                    // Record empty glyph
                    writer.WriteLine($"{gid},,Empty");
                    continue;
                }

                var segments = path.Segments;
                int segIndex = 0;
                foreach (var seg in segments)
                {
                    string command = seg.GetType().Name; // MoveTo, LineTo, CurveTo, ClosePath
                    string line = $"{gid},{segIndex},{command}";

                    switch (seg)
                    {
                        case MoveTo m:
                            line += $",{m.X},{m.Y}";
                            break;
                        case LineTo l:
                            line += $",{l.X},{l.Y}";
                            break;
                        case CurveTo c:
                            line += $",{c.X1},{c.Y1},{c.X2},{c.Y2},{c.X3},{c.Y3}";
                            break;
                        case ClosePath _:
                            // No parameters
                            break;
                    }

                    writer.WriteLine(line);
                    segIndex++;
                }
            }

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) processed. CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
