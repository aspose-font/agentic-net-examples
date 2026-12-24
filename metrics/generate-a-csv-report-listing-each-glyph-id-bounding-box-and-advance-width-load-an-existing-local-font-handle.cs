using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/SourceCodePro-Regular.otf";
    string outputPath = "output/glyph_report.csv";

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
    var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fontDef);

    // Prepare CSV writer
    using var writer = new StreamWriter(outputPath);
    writer.WriteLine("GlyphId,BoundingBox,AdvanceWidth");

    // Iterate over all glyph IDs
    GlyphId[] glyphIds = font.GetAllGlyphIds();
    foreach (GlyphId gid in glyphIds)
    {
        try
        {
            Glyph glyph = font.GetGlyphById(gid);
            if (glyph == null)
                continue; // skip missing glyphs

            // Bounding box (if available)
            string bboxStr = "";
            var bbox = glyph.GlyphBBox; // Assuming GlyphBBox property exists
            if (bbox != null)
            {
                // Assuming properties XMin, YMin, XMax, YMax
                bboxStr = $"{bbox.XMin},{bbox.YMin},{bbox.XMax},{bbox.YMax}";
            }

            // Advance width (using WidthVectorX)
            double advanceWidth = glyph.WidthVectorX;

            // Write CSV line
            writer.WriteLine($"{gid},{bboxStr},{advanceWidth}");
        }
        catch (Exception exGlyph)
        {
            // Skip problematic glyph but continue processing others
            Console.Error.WriteLine($"Warning: could not process glyph {gid}: {exGlyph.Message}");
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) report saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
