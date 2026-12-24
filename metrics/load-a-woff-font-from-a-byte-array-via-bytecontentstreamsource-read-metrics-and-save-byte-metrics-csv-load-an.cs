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
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string csvOutputPath = "output/byte_metrics.csv";
            string localInputPath = "samples/Montserrat-Regular.cff";

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(localInputPath))
            {
                Console.Error.WriteLine($"File not found: {localInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // -----------------------------------------------------------------
            // Load WOFF font from a byte array via ByteContentStreamSource
            // -----------------------------------------------------------------
            byte[] woffData = File.ReadAllBytes(woffInputPath);
            var woffSource = new ByteContentStreamSource(woffData);
            var woffDef = new FontDefinition(FontType.TTF, "woff", woffSource);
            Font woffFont = Font.Open(woffDef);

            // Extract simple metrics for each glyph
            GlyphId[] allGlyphIds = woffFont.GetAllGlyphIds();
            var csvLines = new System.Collections.Generic.List<string>();
            csvLines.Add("GlyphId,WidthVectorX,LeftSidebearingX");
            foreach (var gid in allGlyphIds)
            {
                Glyph glyph = woffFont.GetGlyphById(gid);
                // Project plain values; use ToString() for GlyphId
                string line = $"{gid},{glyph.WidthVectorX},{glyph.LeftSidebearingX}";
                csvLines.Add(line);
            }

            // Ensure output directory exists and write CSV
            Directory.CreateDirectory(Path.GetDirectoryName(csvOutputPath));
            File.WriteAllLines(csvOutputPath, csvLines);

            // -----------------------------------------------------------------
            // Load a local CFF font, handle missing glyphs, and project values
            // -----------------------------------------------------------------
            var localDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(localInputPath));
            Font localFont = Font.Open(localDef);

            // Example text – any missing glyphs will simply be omitted from the result array
            string sampleText = "Hello World!";
            GlyphId[] textGlyphIds = localFont.GetGlyphsForText(sampleText);

            // Summarize work
            Console.WriteLine($"Loaded WOFF font \"{woffFont.FontName}\" ({woffFont.NumGlyphs} glyphs). Metrics saved to: {csvOutputPath}");
            Console.WriteLine($"Loaded local CFF font \"{localFont.FontName}\" ({localFont.NumGlyphs} glyphs). Sample text \"{sampleText}\" produced {textGlyphIds.Length} glyph IDs.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
