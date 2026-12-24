using System;
using System.IO;
using System.Text;
using Aspose.Font;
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
            // Hardcoded input and output paths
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

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Sample text to process
            string sampleText = "Hello, World! 123";

            var sb = new StringBuilder();
            sb.AppendLine("Character,Unicode,GlyphId");

            // Iterate over Unicode runes to correctly handle surrogate pairs
            foreach (var rune in sampleText.EnumerateRunes())
            {
                uint codePoint = (uint)rune.Value;
                GlyphId gid = font.Encoding.UnicodeToGid(codePoint);
                string glyphIdStr = gid == null ? "notdef" : gid.ToGlyphUInt32Id().Value.ToString();

                // Escape character for CSV if needed
                string charDisplay = rune.ToString().Replace("\"", "\"\"");
                sb.AppendLine($"\"{charDisplay}\",{codePoint:X4},{glyphIdStr}");
            }

            // Write CSV to output file
            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);

            // Summary
            Console.WriteLine($"Font: {font.FontName} ({font.NumGlyphs} glyphs)");
            Console.WriteLine($"Processed {sampleText.Length} characters, output saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
