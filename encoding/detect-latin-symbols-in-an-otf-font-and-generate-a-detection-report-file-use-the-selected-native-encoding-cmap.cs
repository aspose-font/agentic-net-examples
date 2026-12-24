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
        const string inputPath = "samples/SourceCodePro-Regular.otf";
        const string outputPath = "output/latin_detection_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            Environment.ExitCode = 1;
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");

        try
        {
            var fontDef = new FontDefinition(FontType.OTF, new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            var encoding = font.Encoding;
            var present = new List<char>();
            var missing = new List<char>();

            // Uppercase A-Z
            for (uint code = 0x0041; code <= 0x005A; code++)
            {
                var gid = encoding.DecodeToGid(code);
                bool hasGlyph = gid != null && gid.ToGlyphUInt32Id().Value != 0;
                char ch = (char)code;
                if (hasGlyph) present.Add(ch);
                else missing.Add(ch);
            }

            // Lowercase a-z
            for (uint code = 0x0061; code <= 0x007A; code++)
            {
                var gid = encoding.DecodeToGid(code);
                bool hasGlyph = gid != null && gid.ToGlyphUInt32Id().Value != 0;
                char ch = (char)code;
                if (hasGlyph) present.Add(ch);
                else missing.Add(ch);
            }

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Latin Symbol Detection Report");
                writer.WriteLine($"Font: {font.FontName}");
                writer.WriteLine();
                writer.WriteLine("Present characters:");
                writer.WriteLine(string.Join(", ", present));
                writer.WriteLine();
                writer.WriteLine("Missing characters:");
                writer.WriteLine(string.Join(", ", missing));
            }

            Console.WriteLine($"Processed font \"{font.FontName}\". Present: {present.Count}, Missing: {missing.Count}. Report saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
