using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;
using Aspose.Font.Ttf;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input and output paths
            string inputPath = "samples/Montserrat-Regular.cff";
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            string outputPath = "output/fonttype.csv";
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a FontFileDefinition with the correct extension
            FontFileDefinition fileDef = new FontFileDefinition("cff", new FileSystemStreamSource(inputPath));

            // Create a FontDefinition for a CFF font using the required overload
            FontDefinition fontDef = new FontDefinition(FontType.CFF, "cff", new FileSystemStreamSource(inputPath));

            // Open the font via FontDefinition
            Font font = Font.Open(fontDef);
            if (font == null)
            {
                Console.Error.WriteLine("Failed to open font.");
                Environment.ExitCode = 1;
                return;
            }

            // Retrieve the FontType from the opened font's definition
            FontType fontType = font.FontDefinition.FontType;

            // Retrieve the file extension from the original FontFileDefinition
            string fileExtension = fileDef.FileExtension;

            // Write the information to a CSV file
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("FontType,FileExtension");
                writer.WriteLine($"{fontType},{fileExtension}");
            }

            // Summary output
            Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - FontType: {fontType}, FileExtension: {fileExtension}");
            Console.WriteLine($"CSV written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
