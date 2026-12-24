using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        // Hardcoded input and output paths
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/glyph_paths.csv";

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
            // Load the font using a FontDefinition that includes the correct extension
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve all glyph identifiers
            GlyphId[] glyphIds = font.GetAllGlyphIds() ?? Array.Empty<GlyphId>();

            using (var writer = new StreamWriter(outputPath))
            {
                // CSV header
                writer.WriteLine("GlyphId,Command,X,Y,X1,Y1,X2,Y2,X3,Y3");

                foreach (GlyphId gid in glyphIds)
                {
                    Glyph glyph = font.GetGlyphById(gid);
                    if (glyph == null)
                    {
                        // Write a placeholder for missing glyph
                        writer.WriteLine($"{gid},Missing,,,,,,,");
                        continue;
                    }

                    // If the glyph has no path, record it as empty
                    if (glyph.IsEmpty || glyph.Path == null)
                    {
                        writer.WriteLine($"{gid},Empty,,,,,,,");
                        continue;
                    }

                    var segments = glyph.Path.Segments;
                    foreach (var segment in segments)
                    {
                        if (segment is MoveTo move)
                        {
                            writer.WriteLine($"{gid},MoveTo,{move.X},{move.Y},,,,,");
                        }
                        else if (segment is LineTo line)
                        {
                            writer.WriteLine($"{gid},LineTo,{line.X},{line.Y},,,,,");
                        }
                        else if (segment is CurveTo curve)
                        {
                            writer.WriteLine($"{gid},CurveTo,,,,{curve.X1},{curve.Y1},{curve.X2},{curve.Y2},{curve.X3},{curve.Y3}");
                        }
                        else if (segment is ClosePath)
                        {
                            writer.WriteLine($"{gid},ClosePath,,,,,,,");
                        }
                        else
                        {
                            // Unknown segment type – record as generic
                            writer.WriteLine($"{gid},Unknown,,,,,,,");
                        }
                    }
                }
            }

            Console.WriteLine($"Processed {glyphIds.Length} glyphs from \"{font.FontName}\". CSV saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
