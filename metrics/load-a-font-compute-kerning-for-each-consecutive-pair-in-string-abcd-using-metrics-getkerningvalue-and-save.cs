using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "samples/SourceCodePro-Regular.otf";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/kerning.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var fd = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fd);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            string text = "ABCD";
            var lines = new List<string>();
            for (int i = 0; i < text.Length - 1; i++)
            {
                char prev = text[i];
                char next = text[i + 1];
                GlyphId prevId = font.Encoding.UnicodeToGid(prev);
                GlyphId nextId = font.Encoding.UnicodeToGid(next);
                if (prevId == null || nextId == null)
                {
                    lines.Add($"{prev}{next}: missing glyph");
                    continue;
                }
                double kerning = font.Metrics.GetKerningValue(prevId, nextId);
                lines.Add($"{prev}{next}: {kerning}");
            }

            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Kerning results saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
