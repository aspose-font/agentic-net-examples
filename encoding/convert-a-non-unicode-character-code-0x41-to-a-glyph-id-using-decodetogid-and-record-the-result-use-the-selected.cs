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
            // Input and output paths (hard‑coded)
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/glyph_id.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

            // Open the font
            var fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Convert non‑Unicode character code 0x41 to a glyph ID
            uint charCode = 0x41;
            GlyphId glyphId = font.Encoding.DecodeToGid(charCode);

            string glyphIdString;
            if (glyphId == null)
            {
                glyphIdString = "null";
            }
            else
            {
                // Obtain the numeric identifier (UInt32) if possible
                var uintId = glyphId.ToGlyphUInt32Id();
                glyphIdString = uintId.Value.ToString();
            }

            // Output summary
            Console.WriteLine($"Font: {font.FontName}, Glyph ID for code 0x{charCode:X}: {glyphIdString}");
            Console.WriteLine($"Result saved to: {outputPath}");

            // Save result to file
            File.WriteAllText(outputPath, glyphIdString);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
