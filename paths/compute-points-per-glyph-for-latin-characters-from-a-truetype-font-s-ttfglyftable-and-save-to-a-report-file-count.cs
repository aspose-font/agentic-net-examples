using System;
using System.IO;
using System.Text;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;
using Aspose.Font.RenderingPath;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.ttf";
            string outputPath = "output/points_report.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the TrueType font
            var fontDef = new FontDefinition(FontType.TTF, "ttf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Prepare report builder
            var sb = new StringBuilder();
            int processedGlyphs = 0;

            // Latin characters range U+0020 .. U+007E
            for (int code = 0x20; code <= 0x7E; code++)
            {
                char ch = (char)code;
                GlyphId gid = font.Encoding?.DecodeToGid(ch);
                if (gid == null)
                {
                    // No glyph for this character
                    continue;
                }

                Glyph glyph = font.GetGlyphById(gid);
                if (glyph == null)
                {
                    continue;
                }

                processedGlyphs++;

                sb.AppendLine($"Char: '{ch}' (U+{code:X4}) GlyphId: {gid}");
                int pointsCount = 0;

                if (glyph.IsEmpty || glyph.Path == null || glyph.Path.Segments == null)
                {
                    sb.AppendLine("  <Empty glyph>");
                }
                else
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        switch (segment)
                        {
                            case MoveTo move:
                                sb.AppendLine($"  MoveTo {move.X} {move.Y}");
                                pointsCount += 1;
                                break;
                            case LineTo line:
                                sb.AppendLine($"  LineTo {line.X} {line.Y}");
                                pointsCount += 1;
                                break;
                            case CurveTo curve:
                                sb.AppendLine($"  CurveTo {curve.X1} {curve.Y1} {curve.X2} {curve.Y2} {curve.X3} {curve.Y3}");
                                pointsCount += 3;
                                break;
                            case ClosePath _:
                                sb.AppendLine("  ClosePath");
                                // No points added for ClosePath
                                break;
                            default:
                                // Unknown segment type – ignore
                                break;
                        }
                    }
                }

                sb.AppendLine($"  PointsCount: {pointsCount}");
                sb.AppendLine(); // Blank line between glyphs
            }

            // Write report
            File.WriteAllText(outputPath, sb.ToString());

            // Summary
            Console.WriteLine($"Processed {processedGlyphs} glyphs. Report saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
