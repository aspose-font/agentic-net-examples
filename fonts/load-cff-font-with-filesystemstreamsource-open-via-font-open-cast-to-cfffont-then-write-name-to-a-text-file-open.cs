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
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/fontinfo.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create FontDefinition for CFF font using the correct overload
            FontDefinition fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve font information
            string fontName = font.FontName;
            int glyphCount = font.NumGlyphs;

            // Retrieve the retained FontFileDefinition and its extension
            FontFileDefinition retainedFileDef = font.FontDefinition.FileDefinitions[0];
            string fileExtension = retainedFileDef.FileExtension;

            // Write information to output file
            string content = $"FontName: {fontName}{Environment.NewLine}GlyphCount: {glyphCount}{Environment.NewLine}FileExtension: {fileExtension}";
            File.WriteAllText(outputPath, content);

            // Print summary
            Console.WriteLine($"Processed {fontName} ({glyphCount} glyphs). Info written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
