using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Type1;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded paths
            string type1InputPath = "samples/Montserrat-Regular.cff";
            string otherInputPath = "samples/SourceCodePro-Regular.otf";
            string type1OutputPath = "output/advance_type1.txt";
            string otherOutputPath = "output/advance_other.txt";

            // Verify input files exist
            if (!File.Exists(type1InputPath))
            {
                Console.Error.WriteLine($"File not found: {type1InputPath}");
                Environment.ExitCode = 1;
                return;
            }
            if (!File.Exists(otherInputPath))
            {
                Console.Error.WriteLine($"File not found: {otherInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(type1OutputPath) ?? ".");
            Directory.CreateDirectory(Path.GetDirectoryName(otherOutputPath) ?? ".");

            // Sample text to measure
            const string sampleText = "Hello World";

            // ---------- Load Type‑1 (CFF) font ----------
            var type1FileDef = new FontFileDefinition("cff", new FileSystemStreamSource(type1InputPath));
            var type1Def = new FontDefinition(FontType.CFF, type1FileDef);
            Font type1Font = Font.Open(type1Def);

            double type1TotalAdvance = 0.0;
            foreach (char ch in sampleText)
            {
                uint code = ch;
                GlyphId gid = type1Font.Encoding.UnicodeToGid(code);
                if (gid == null) continue; // missing glyph id
                Glyph glyph = type1Font.GetGlyphById(gid);
                if (glyph == null) continue; // missing glyph
                // WidthVectorX holds the horizontal advance width
                type1TotalAdvance += glyph.WidthVectorX;
            }

            // Write result for Type‑1 font
            File.WriteAllText(type1OutputPath, type1TotalAdvance.ToString("F4"));

            // ---------- Load another local font ----------
            var otherFileDef = new FontFileDefinition("otf", new FileSystemStreamSource(otherInputPath));
            var otherDef = new FontDefinition(FontType.OTF, otherFileDef);
            Font otherFont = Font.Open(otherDef);

            double otherTotalAdvance = 0.0;
            foreach (char ch in sampleText)
            {
                uint code = ch;
                GlyphId gid = otherFont.Encoding.UnicodeToGid(code);
                if (gid == null) continue; // missing glyph id
                Glyph glyph = otherFont.GetGlyphById(gid);
                if (glyph == null) continue; // missing glyph
                otherTotalAdvance += glyph.WidthVectorX;
            }

            // Write result for the other font
            File.WriteAllText(otherOutputPath, otherTotalAdvance.ToString("F4"));

            // Summary output
            Console.WriteLine($"Type‑1 font \"{type1Font.FontName}\" total advance for \"{sampleText}\": {type1TotalAdvance:F4}");
            Console.WriteLine($"Other font \"{otherFont.FontName}\" total advance for \"{sampleText}\": {otherTotalAdvance:F4}");
            Console.WriteLine($"Results saved to \"{type1OutputPath}\" and \"{otherOutputPath}\"");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
