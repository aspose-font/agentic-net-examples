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
            string type1InputPath = "samples/Montserrat-Regular.cff";
            string type1OutputPath = "output/type1_glyph_count.txt";

            string fontInputPath = "samples/SourceCodePro-Regular.otf";
            string glyphInfoOutputPath = "output/glyphs.txt";

            // Verify input files exist
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }

            if (!File.Exists(fontInputPath))
            {
                Console.Error.WriteLine($"File not found: {fontInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(type1OutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(glyphInfoOutputPath));

            // ---------- Load CFF font (used here as the Type1 example) ----------
            var type1Def = new FontDefinition(
                FontType.CFF,
                "cff",
                new FileSystemStreamSource(type1InputPath)
            );

            Font type1Font = Font.Open(type1Def);
            if (type1Font == null)
            {
                Console.Error.WriteLine("Failed to open the CFF font used for the Type1 example.");
                Environment.ExitCode = 1;
                return;
            }

            int type1GlyphCount = type1Font.NumGlyphs;
            File.WriteAllText(type1OutputPath, type1GlyphCount.ToString());

            // ---------- Load regular OTF font ----------
            Font regularFont = Font.Open(FontType.OTF, new FileSystemStreamSource(fontInputPath));
            if (regularFont == null)
            {
                Console.Error.WriteLine("Failed to open regular OTF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Example text to map to glyphs
            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = regularFont.GetGlyphsForText(sampleText);
            if (glyphIds == null)
                glyphIds = Array.Empty<GlyphId>();

            int missingCount = 0;
            using (var writer = new StreamWriter(glyphInfoOutputPath))
            {
                writer.WriteLine($"Text: {sampleText}");
                writer.WriteLine("Glyph IDs (numeric):");
                foreach (var gid in glyphIds)
                {
                    if (gid == null)
                    {
                        missingCount++;
                        writer.WriteLine("Missing");
                    }
                    else
                    {
                        uint numericId = gid.ToGlyphUInt32Id().Value;
                        writer.WriteLine(numericId);
                    }
                }
                writer.WriteLine($"Missing glyphs: {missingCount}");
            }

            // Summary output
            Console.WriteLine($"CFF (Type1 example) glyph count: {type1GlyphCount} (saved to {type1OutputPath})");
            Console.WriteLine($"Loaded OTF font '{regularFont.FontName}' with {regularFont.NumGlyphs} glyphs; processed text with {missingCount} missing glyphs (saved to {glyphInfoOutputPath})");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
