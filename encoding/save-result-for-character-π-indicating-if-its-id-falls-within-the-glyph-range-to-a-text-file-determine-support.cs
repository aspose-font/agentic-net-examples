using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Glyphs;
using Aspose.Font.Sources;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/SourceCodePro-Regular.otf";
            string outputPath = "output/pi_glyph.txt";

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

            // Character to test
            string testChar = "π";

            // Get glyph IDs for the character
            GlyphId[] glyphIds = font.GetGlyphsForText(testChar);
            if (glyphIds == null) glyphIds = Array.Empty<GlyphId>();

            bool supported = false;
            uint glyphIdValue = 0;
            if (glyphIds.Length > 0)
            {
                GlyphId glyphId = glyphIds[0];
                // Obtain numeric glyph identifier
                glyphIdValue = glyphId.ToGlyphUInt32Id().Value;

                // Determine if mapping leads to .notdef (unicode 0) or missing encoding
                if (font.Encoding != null)
                {
                    uint unicode = font.Encoding.GidToUnicode(glyphId);
                    supported = unicode != 0;
                }
            }

            // Prepare result text
            string result = $"Character: {testChar} (U+{((int)'\u03C0'):X4}){Environment.NewLine}" +
                            $"Glyph ID: {glyphIdValue}{Environment.NewLine}" +
                            $"Supported: {(supported ? "Yes" : "No (maps to .notdef)")}";

            // Write result to file
            File.WriteAllText(outputPath, result);

            // Print summary
            Console.WriteLine($"Processed character π. Glyph ID = {glyphIdValue}. Supported = {supported}.");
            Console.WriteLine($"Result written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
