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
            // Input and output paths (hard‑coded)
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/glyph_report.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Create a GlyphUInt32Id for index 42
            var glyphId = new GlyphUInt32Id(42);

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(glyphId);
            if (glyph == null)
            {
                Console.Error.WriteLine($"Glyph with ID {glyphId} not found.");
                Environment.ExitCode = 1;
                return;
            }

            // Extract metrics
            double widthX = glyph.WidthVectorX;
            double widthY = glyph.WidthVectorY;

            // Extract bounding box if available
            double bboxXMin = 0, bboxYMin = 0, bboxXMax = 0, bboxYMax = 0;
            bool hasBbox = false;
            var bbox = glyph.GlyphBBox;
            if (bbox != null)
            {
                // Property names are based on Aspose.Font documentation
                bboxXMin = bbox.XMin;
                bboxYMin = bbox.YMin;
                bboxXMax = bbox.XMax;
                bboxYMax = bbox.YMax;
                hasBbox = true;
            }

            // Write report
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Font Name: {font.FontName}");
                writer.WriteLine($"Glyph ID: {glyphId}");
                writer.WriteLine($"WidthVectorX: {widthX}");
                writer.WriteLine($"WidthVectorY: {widthY}");
                if (hasBbox)
                {
                    writer.WriteLine("Bounding Box:");
                    writer.WriteLine($"  XMin: {bboxXMin}");
                    writer.WriteLine($"  YMin: {bboxYMin}");
                    writer.WriteLine($"  XMax: {bboxXMax}");
                    writer.WriteLine($"  YMax: {bboxYMax}");
                }
                else
                {
                    writer.WriteLine("Bounding Box: not available");
                }
            }

            // Summary to console
            Console.WriteLine($"Processed font \"{font.FontName}\". Glyph ID {glyphId} metrics written to {outputPath}.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
