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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyph_segments.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character to extract its glyph
            char character = 'A';
            GlyphId glyphId = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for character '{character}'.");
                Environment.ExitCode = 1;
                return;
            }

            // Build segment description
            string segmentInfo;
            if (glyph.IsEmpty || glyph.Path == null)
            {
                segmentInfo = "Empty";
            }
            else
            {
                var segments = glyph.Path.Segments;
                var parts = new List<string>();
                foreach (var seg in segments)
                {
                    switch (seg)
                    {
                        case MoveTo m:
                            parts.Add($"MoveTo({m.X},{m.Y})");
                            break;
                        case LineTo l:
                            parts.Add($"LineTo({l.X},{l.Y})");
                            break;
                        case CurveTo c:
                            parts.Add($"CurveTo({c.X1},{c.Y1},{c.X2},{c.Y2},{c.X3},{c.Y3})");
                            break;
                        case ClosePath _:
                            parts.Add("ClosePath");
                            break;
                        default:
                            parts.Add(seg.GetType().Name);
                            break;
                    }
                }
                segmentInfo = string.Join(";", parts);
            }

            // Ensure output directory exists and write result
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            File.WriteAllText(outputPath, segmentInfo);

            // Summary output
            Console.WriteLine($"Font: {font.FontName}, Character: '{character}', GlyphId: {glyphId}, Segments: {segmentInfo.Length}, Output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
