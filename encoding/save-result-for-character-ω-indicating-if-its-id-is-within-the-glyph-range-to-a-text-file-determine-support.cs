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
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/omega_mapping.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Open the font
            Font font = Font.Open(FontType.OTF, inputPath);
            if (font == null)
            {
                Console.Error.WriteLine($"Failed to open font: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Character to test
            string testChar = "Ω"; // Greek capital omega
            uint unicodeCode = 0x03A9; // U+03A9

            // Get glyph IDs for the character
            GlyphId[] glyphIds = font.GetGlyphsForText(testChar);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            bool supported = false;
            uint glyphIdValue = 0;
            if (glyphIds.Length > 0 && glyphIds[0] != null)
            {
                glyphIdValue = glyphIds[0].ToGlyphUInt32Id().Value;
                // Glyph ID 0 is typically .notdef
                supported = glyphIdValue != 0;
            }

            // Prepare result text
            string result = $"Character: {testChar} (U+{unicodeCode:X4}){Environment.NewLine}" +
                            $"Supported: {supported}{Environment.NewLine}" +
                            $"Glyph ID: {glyphIdValue}{Environment.NewLine}";

            // Write result to file
            File.WriteAllText(outputPath, result);

            // Summary output
            Console.WriteLine($"Processed font: {font.FontName}");
            Console.WriteLine($"Output written to: {outputPath}");
            Console.WriteLine($"Supported: {supported}, Glyph ID: {glyphIdValue}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
