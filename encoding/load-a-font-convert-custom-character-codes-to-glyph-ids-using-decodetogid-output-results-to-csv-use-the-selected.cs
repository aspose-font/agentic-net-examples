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
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/glyphs.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load the font
            var fontDef = new FontDefinition(FontType.OTF,
                new FontFileDefinition("otf", new FileSystemStreamSource(inputPath)));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Summary of loaded font
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) loaded.");

            // Text to convert – defined as a literal
            string text = "Hello, World! 123";

            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Character,CodePoint,GlyphId");
                foreach (char ch in text)
                {
                    uint codePoint = ch;
                    GlyphId gid = font.Encoding.DecodeToGid(codePoint);
                    string glyphIdStr = gid == null ? "NotDef" : gid.ToGlyphUInt32Id().Value.ToString();
                    writer.WriteLine($"{ch},{codePoint},{glyphIdStr}");
                }
            }

            Console.WriteLine($"Processed {text.Length} characters. CSV written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
