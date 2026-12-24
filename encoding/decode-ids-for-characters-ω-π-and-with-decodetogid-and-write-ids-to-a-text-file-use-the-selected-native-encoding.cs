using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyph_ids.txt";

            // Input file existence check
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Load the font
            var fontDef = new FontDefinition(
                FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath))
            );

            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Characters to decode
            char[] characters = new char[] { 'Ω', 'π', '!', '?' };
            var encoding = font.Encoding;

            using (var writer = new StreamWriter(outputPath))
            {
                foreach (char ch in characters)
                {
                    uint codePoint = (uint)ch;
                    GlyphId gid = encoding.DecodeToGid(codePoint);
                    writer.WriteLine($"{ch} (U+{codePoint:X4}) => {gid}");
                }
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - IDs written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
