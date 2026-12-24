using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.RenderingPath;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/ß_glyph.txt";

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

            // Map Unicode character 'ß' (U+00DF) to a glyph ID
            GlyphId gid = null;
            uint unicode = (uint)'ß';
            if (font.Encoding != null)
            {
                gid = font.Encoding.UnicodeToGid(unicode);
            }
            else
            {
                GlyphId[] gids = font.GetGlyphsForText("ß");
                if (gids != null && gids.Length > 0)
                    gid = gids[0];
            }

            if (gid == null)
            {
                Console.Error.WriteLine("Glyph not found for character 'ß'.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Failed to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract outline commands
            var sb = new StringBuilder();
            int segmentCount = 0;

            if (glyph.Path != null && glyph.Path.Segments != null)
            {
                foreach (var segment in glyph.Path.Segments)
                {
                    switch (segment)
                    {
                        case MoveTo move:
                            sb.AppendLine($"MoveTo {move.X} {move.Y}");
                            break;
                        case LineTo line:
                            sb.AppendLine($"LineTo {line.X} {line.Y}");
                            break;
                        case CurveTo curve:
                            sb.AppendLine($"CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                            break;
                        case ClosePath:
                            sb.AppendLine("ClosePath");
                            break;
                        default:
                            // Unknown segment type; ignore
                            break;
                    }
                    segmentCount++;
                }
            }
            else
            {
                sb.AppendLine("Empty path");
            }

            // Write to output file
            File.WriteAllText(outputPath, sb.ToString());

            // Summary
            Console.WriteLine($"Font: {font.FontName}, Glyph ID: {gid}, Segments: {segmentCount}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
