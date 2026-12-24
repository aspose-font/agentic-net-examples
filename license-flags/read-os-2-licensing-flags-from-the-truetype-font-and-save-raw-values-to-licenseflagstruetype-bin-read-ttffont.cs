using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/LicenseFlagsTrueType.bin";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using FontDefinition and FileSystemStreamSource
    var fd = new FontDefinition(
        FontType.TTF,
        new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath))
    );
    Font font = Font.Open(fd);

    // Cast to TtfFont to access OS/2 table
    TtfFont ttfFont = font as TtfFont;
    if (ttfFont == null)
    {
        Console.Error.WriteLine("The loaded font is not a TrueType font.");
        Environment.ExitCode = 1;
        return;
    }

    // Retrieve licensing flags
    var licenseFlagsObj = ttfFont.TtfTables.Os2Table.GetLicenseFlags();

    using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    using (var bw = new BinaryWriter(fs))
    {
        if (licenseFlagsObj == null)
        {
            // Indicate absence
            bw.Write((byte)0);
        }
        else
        {
            // Indicate presence
            bw.Write((byte)1);

            // Try to obtain the raw integer value via reflection
            int rawValue = 0;
            var prop = licenseFlagsObj.GetType().GetProperty("Value");
            if (prop != null && (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(uint)))
            {
                rawValue = Convert.ToInt32(prop.GetValue(licenseFlagsObj));
            }
            else
            {
                // Fallback: attempt to use ToString and parse if possible
                if (int.TryParse(licenseFlagsObj.ToString(), out int parsed))
                {
                    rawValue = parsed;
                }
            }

            bw.Write(rawValue);
        }
    }

    // Summary output
    Console.WriteLine($"{font.FontName} ({font.NumGlyphs} glyphs) - License flags saved to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
