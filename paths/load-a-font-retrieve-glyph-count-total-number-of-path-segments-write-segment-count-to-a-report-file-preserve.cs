using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/segment_report.txt";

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
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Choose a character to examine
            char character = 'A';
            GlyphId gid = font.Encoding.DecodeToGid(character);
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph not found for character '{character}'");
                Environment.ExitCode = 1;
                return;
            }

            // Count path segments, handling null/empty paths
            int segmentCount = 0;
            if (glyph.Path != null && !glyph.IsEmpty && glyph.Path.Segments != null)
            {
                segmentCount = glyph.Path.Segments.Count;
            }

            // Write report
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine($"Character: '{character}' (U+{((int)character):X4})");
                writer.WriteLine($"Glyph ID: {gid}");
                writer.WriteLine($"Path segment count: {segmentCount}");
                writer.WriteLine("Segments:");
                if (glyph.Path != null && glyph.Path.Segments != null)
                {
                    foreach (var segment in glyph.Path.Segments)
                    {
                        writer.WriteLine($"- {segment.GetType().Name}");
                    }
                }
                else
                {
                    writer.WriteLine("(no path data)");
                }
            }

            // Summary output
            Console.WriteLine($"Processed font \"{font.FontName}\", glyph '{character}' has {segmentCount} path segments. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
