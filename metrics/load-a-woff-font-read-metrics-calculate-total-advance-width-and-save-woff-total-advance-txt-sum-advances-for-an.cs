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
            // ---------- Load WOFF font ----------
            string woffInputPath = "samples/Montserrat-Regular.woff";
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var woffFileDef = new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath));
            var woffDef = new FontDefinition(FontType.TTF, woffFileDef);
            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine("Failed to open WOFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text to measure
            string sampleText = "Hello, World!";
            GlyphId[] glyphIds = woffFont.GetGlyphsForText(sampleText);
            double totalAdvance = 0.0;

            foreach (var gid in glyphIds)
            {
                Glyph glyph = woffFont.GetGlyphById(gid);
                if (glyph == null)
                {
                    // Missing glyph, skip
                    continue;
                }

                // Use WidthVectorX as the advance width (horizontal)
                totalAdvance += glyph.WidthVectorX;
            }

            // Save result to text file
            string woffOutputPath = "output/woff_total_advance.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(woffOutputPath));
            File.WriteAllText(woffOutputPath, $"Total advance width for \"{sampleText}\": {totalAdvance}");

            // ---------- Load another local font (CFF) ----------
            string cffInputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(cffInputPath))
            {
                Console.Error.WriteLine($"File not found: {cffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            var cffFileDef = new FontFileDefinition("cff", new FileSystemStreamSource(cffInputPath));
            var cffDef = new FontDefinition(FontType.CFF, cffFileDef);
            Font cffFont = Font.Open(cffDef);
            if (cffFont == null)
            {
                Console.Error.WriteLine("Failed to open CFF font.");
                Environment.ExitCode = 1;
                return;
            }

            // Save some basic info about the CFF font
            string cffOutputPath = "output/cff_info.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(cffOutputPath));
            string cffInfo = $"Font Name: {cffFont.FontName}{Environment.NewLine}Glyph Count: {cffFont.NumGlyphs}";
            File.WriteAllText(cffOutputPath, cffInfo);

            // Summary output
            Console.WriteLine($"WOFF font \"{woffFont.FontName}\" processed. Total advance for \"{sampleText}\": {totalAdvance}");
            Console.WriteLine($"CFF font \"{cffFont.FontName}\" has {cffFont.NumGlyphs} glyphs.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
