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
        const string inputPath = "samples/Montserrat-Regular.cff";
        const string outputPath = "output/mapping.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        try
        {
            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.CFF, new FontFileDefinition("cff", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var lines = new List<string> { "Character,Unicode,GlyphId,Note" };
            int mappedCount = 0;

            // Process uppercase A-Z
            for (char ch = 'A'; ch <= 'Z'; ch++)
            {
                uint code = ch;
                GlyphId gid = font.Encoding.DecodeToGid(code);
                string glyphIdStr = gid?.ToString() ?? "";
                string note = gid == null ? "NotDef" : "";
                if (gid != null) mappedCount++;
                lines.Add($"{ch},{code},{glyphIdStr},{note}");
            }

            // Process lowercase a-z
            for (char ch = 'a'; ch <= 'z'; ch++)
            {
                uint code = ch;
                GlyphId gid = font.Encoding.DecodeToGid(code);
                string glyphIdStr = gid?.ToString() ?? "";
                string note = gid == null ? "NotDef" : "";
                if (gid != null) mappedCount++;
                lines.Add($"{ch},{code},{glyphIdStr},{note}");
            }

            // Write CSV
            File.WriteAllLines(outputPath, lines);

            // Summary
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - Mapped {mappedCount} letters, output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
