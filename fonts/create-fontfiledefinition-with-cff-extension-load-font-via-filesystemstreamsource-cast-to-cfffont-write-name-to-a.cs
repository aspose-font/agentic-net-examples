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
            string inputPath = "samples/Montserrat-Regular.cff";
            string outputPath = "output/fontinfo.csv";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a FontFileDefinition with the correct extension
            FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

            // Load the font using a FontDefinition that includes the file extension string
            FontDefinition fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));
            Font font = Font.Open(fontDef);

            if (font == null)
            {
                Console.Error.WriteLine("Failed to open the font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve information
            string fontName = font.FontName;
            int glyphCount = font.NumGlyphs;
            string fileExtension = fileDef.FileExtension;

            // Write CSV
            string csvContent = $"FontName,NumGlyphs,FileExtension{Environment.NewLine}{fontName},{glyphCount},{fileExtension}";
            File.WriteAllText(outputPath, csvContent);

            // Summary output
            Console.WriteLine($"Loaded CFF font: {fontName} ({glyphCount} glyphs). Output CSV: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
