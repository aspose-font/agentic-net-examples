using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Glyphs; // GlyphId and related types are defined here
using Aspose.Font.TtfHelpers; // HelpersFactory is defined in this namespace

class Program
{
    static void Main()
    {
        // Default input and output paths
        string inputPath = "samples/SourceCodePro-Regular.otf";
        string outputPath = "output/fontstyle.txt";

        try
        {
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

            // Retrieve the FontStyle
            FontStyle style = font.FontStyle;
            string styleString = style.ToString();

            // Write the style string to the configuration file
            File.WriteAllText(outputPath, styleString);

            // Summary output
            Console.WriteLine($"Loaded font: {font.FontName}");
            Console.WriteLine($"Font style: {styleString}");
            Console.WriteLine($"Style written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
