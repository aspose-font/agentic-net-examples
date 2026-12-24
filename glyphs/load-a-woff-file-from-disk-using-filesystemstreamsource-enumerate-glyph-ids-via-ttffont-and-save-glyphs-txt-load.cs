using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Part 1: Load WOFF, enumerate glyph IDs, save to glyphs.txt
            string woffInputPath = "samples/Montserrat-Regular.woff";
            if (!File.Exists(woffInputPath))
            {
                Console.Error.WriteLine($"File not found: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string glyphsOutputPath = "output/glyphs.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(glyphsOutputPath));

            var woffDef = new FontDefinition(
                FontType.TTF,
                new FontFileDefinition("woff", new FileSystemStreamSource(woffInputPath))
            );

            Font woffFont = Font.Open(woffDef);
            if (woffFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            if (woffFont is TtfFont woffTtf)
            {
                GlyphId[] glyphIds = woffTtf.GetAllGlyphIds() ?? Array.Empty<GlyphId>();
                string[] lines = new string[glyphIds.Length];
                for (int i = 0; i < glyphIds.Length; i++)
                {
                    lines[i] = glyphIds[i].ToString();
                }
                File.WriteAllLines(glyphsOutputPath, lines);
                Console.WriteLine($"WOFF processed: {woffTtf.FontName} ({woffTtf.NumGlyphs} glyphs) -> {glyphsOutputPath}");
            }
            else
            {
                Console.Error.WriteLine($"Loaded font is not a TTF font: {woffInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Part 2: Load OTF, handle missing glyphs, write plain info
            string otfInputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(otfInputPath))
            {
                Console.Error.WriteLine($"File not found: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string infoOutputPath = "output/fontinfo.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(infoOutputPath));

            var otfDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(otfInputPath))
            );

            Font otfFont = Font.Open(otfDef);
            if (otfFont == null)
            {
                Console.Error.WriteLine($"Failed to open font: {otfInputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string fontName = otfFont.FontName ?? "Unnamed";
            string fontFamily = otfFont.FontFamily ?? "UnknownFamily";
            int numGlyphs = otfFont.NumGlyphs;

            string sampleText = "Hello, World!";
            GlyphId[] textGlyphIds = otfFont.GetGlyphsForText(sampleText) ?? Array.Empty<GlyphId>();
            int missingGlyphCount = 0;
            foreach (var gid in textGlyphIds)
            {
                if (gid == null)
                    missingGlyphCount++;
            }

            using (var writer = new StreamWriter(infoOutputPath))
            {
                writer.WriteLine($"FontName: {fontName}");
                writer.WriteLine($"FontFamily: {fontFamily}");
                writer.WriteLine($"NumGlyphs: {numGlyphs}");
                writer.WriteLine($"SampleText: {sampleText}");
                writer.WriteLine($"GlyphIdsForText: {string.Join(", ", Array.ConvertAll(textGlyphIds, g => g?.ToString() ?? "null"))}");
                writer.WriteLine($"MissingGlyphsInText: {missingGlyphCount}");
            }

            Console.WriteLine($"OTF processed: {fontName} ({numGlyphs} glyphs) -> {infoOutputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
