using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string woffInputPath = "samples/Montserrat-Regular.woff";
            string otfInputPath = "samples/SourceCodePro-Regular.otf";
            string outputDirectory = "output";
            string woffOutputPath = Path.Combine(outputDirectory, "advance_woff.txt");

            // Verify input files exist
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otfInputPath))
            {
                Console.Error.WriteLine($"File not found: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(woffOutputPath));

            // Load WOFF font
            var woffFileDef = new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath));
            var woffFontDef = new FontDefinition(FontType.TTF, woffFileDef);
            Font woffFont = Font.Open(woffFontDef);

            // Sample text for advance width calculation
            string sampleText = "Hello World!";

            // Get glyph IDs for the sample text
            GlyphId[] glyphIds = woffFont.GetGlyphsForText(sampleText);

            // Calculate total advance width (un‑kerned)
            double totalAdvance = 0;
            foreach (GlyphId gid in glyphIds)
            {
                Glyph glyph = woffFont.GetGlyphById(gid);
                if (glyph != null)
                {
                    // WidthVectorX holds the horizontal advance width
                    totalAdvance += glyph.WidthVectorX;
                }
            }

            // Write the total advance width to the output file
            File.WriteAllText(woffOutputPath, totalAdvance.ToString());

            // Load another local font (OTF) to demonstrate handling missing glyphs
            var otfFileDef = new FontFileDefinition("otf", new FileSystemStreamSource(otfInputPath));
            var otfFontDef = new FontDefinition(FontType.OTF, otfFileDef);
            Font otfFont = Font.Open(otfFontDef);

            // Print short summary
            Console.WriteLine($"{woffFont.FontName} ({woffFont.NumGlyphs} glyphs) - total advance for \"{sampleText}\": {totalAdvance}");
            Console.WriteLine($"{otfFont.FontName} ({otfFont.NumGlyphs} glyphs) loaded. Output written to {woffOutputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
