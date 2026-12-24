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
            // Input font (CFF) for glyph extraction
            string cffFontPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(cffFontPath))
            {
                Console.Error.WriteLine($"File not found: {cffFontPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Load the CFF font
            var cffFontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(cffFontPath));
            Font cffFont = Font.Open(cffFontDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Text to map to glyph IDs
            string sampleText = "Hello World!";
            GlyphId[] glyphIds = cffFont.GetGlyphsForText(sampleText);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            // Prepare output for glyph IDs
            string glyphIdsOutputPath = "output/glyph_ids.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(glyphIdsOutputPath));
            using (var writer = new StreamWriter(glyphIdsOutputPath))
            {
                writer.WriteLine($"Text: {sampleText}");
                writer.WriteLine("Glyph IDs:");
                foreach (var gid in glyphIds)
                {
                    writer.WriteLine(gid.ToString());
                }
            }

            // Attempt to demonstrate Type1 font handling
            // No Type1 (.pfa/.pfb) sample is available, so this part is omitted.
            // If a Type1 font were present, it would be loaded like this:
            // string type1Path = "samples/YourFont.pfa";
            // var type1Def = new FontDefinition(FontType.Type1, "pfa", new FileSystemStreamSource(type1Path));
            // Font type1Font = Font.Open(type1Def);
            // // Enumerate glyph names via PostscriptNames collection, etc.

            // Summary output
            Console.WriteLine($"Loaded font: {cffFont.FontName} ({cffFont.NumGlyphs} glyphs)");
            Console.WriteLine($"Glyph IDs written to: {glyphIdsOutputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
