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
            string outputPath = "output/bbox.txt";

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
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Decode glyph id for character code 65 ('A')
            GlyphId gid = font.Encoding.DecodeToGid(65u);
            if (gid == null)
            {
                Console.Error.WriteLine("Glyph not found for code 65.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the glyph
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
            {
                Console.Error.WriteLine("Unable to retrieve glyph.");
                Environment.ExitCode = 1;
                return;
            }

            // Get bounding box
            var bbox = glyph.GlyphBBox;
            if (bbox == null)
            {
                Console.Error.WriteLine("Glyph has no bounding box.");
                Environment.ExitCode = 1;
                return;
            }

            // Write plain values to output file
            string result = $"FontName: {font.FontName}{Environment.NewLine}" +
                            $"GlyphId: {gid}{Environment.NewLine}" +
                            $"BoundingBox: XMin={bbox.XMin}, YMin={bbox.YMin}, XMax={bbox.XMax}, YMax={bbox.YMax}";
            File.WriteAllText(outputPath, result);

            // Summary
            Console.WriteLine($"Processed font \"{font.FontName}\", glyph id {gid}, bounding box saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
