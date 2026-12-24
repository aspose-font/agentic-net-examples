using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/example_glyph.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            // Load the font
            var fd = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Find glyph by name "example"
            GlyphId[] allIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
            GlyphId targetId = null;
            foreach (var gid in allIds)
            {
                var gsid = gid.ToGlyphStringId();
                if (gsid != null && gsid.Value == "example")
                {
                    targetId = gid;
                    break;
                }
            }

            if (targetId == null)
            {
                Console.WriteLine("Glyph not found: example");
                Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}");
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(targetId);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Serialize path segments
            using (var writer = new StreamWriter(outputPath))
            {
                var path = glyph.Path;
                if (path?.Segments == null || path.Segments.Count == 0)
                {
                    writer.WriteLine("Path is empty.");
                }
                else
                {
                    foreach (var segment in path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo moveTo:
                                writer.WriteLine($"MoveTo {moveTo.X} {moveTo.Y}");
                                break;
                            case LineTo lineTo:
                                writer.WriteLine($"LineTo {lineTo.X} {lineTo.Y}");
                                break;
                            case CurveTo curveTo:
                                writer.WriteLine($"CurveTo {curveTo.X1} {curveTo.Y1} {curveTo.X2} {curveTo.Y2} {curveTo.X3} {curveTo.Y3}");
                                break;
                            case ClosePath _:
                                writer.WriteLine("ClosePath");
                                break;
                            default:
                                writer.WriteLine("Unknown segment type");
                                break;
                        }
                    }
                }
            }

            Console.WriteLine($"Font: {font.FontName}, Glyphs: {font.NumGlyphs}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
