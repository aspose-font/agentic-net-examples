using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        const string inputPath = "samples/Montserrat-Regular.ttf";
        const string outputPath = "output/GlyphIdRangeTrueType.txt";

        try
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fontDef = new FontDefinition(FontType.TTF,
                new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            GlyphId[] glyphIds = font.GetAllGlyphIds();
            if (glyphIds == null || glyphIds.Length == 0)
            {
                Console.Error.WriteLine("No glyph IDs found in the font.");
                Environment.ExitCode = 1;
                return;
            }

            uint minId = uint.MaxValue;
            uint maxId = uint.MinValue;

            foreach (var gid in glyphIds)
            {
                uint id = gid.ToGlyphUInt32Id().Value;
                if (id < minId) minId = id;
                if (id > maxId) maxId = id;
            }

            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"MinGlyphId: {minId}");
                writer.WriteLine($"MaxGlyphId: {maxId}");
            }

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Glyph ID range written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
