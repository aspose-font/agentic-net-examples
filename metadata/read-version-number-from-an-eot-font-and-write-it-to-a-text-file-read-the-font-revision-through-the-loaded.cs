using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;

try
{
    // Hardcoded input and output paths
    string inputPath = "samples/Montserrat-Regular.ttf";
    string outputPath = "output/font_revision.txt";

    // Verify input file exists
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    // Ensure output directory exists
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

    // Load the font using the verified pattern
    var fd = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath)));
    Font font = Font.Open(fd);

    // Cast to TtfFont to access the head table
    TtfFont ttfFont = font as TtfFont;
    float revision = 0f;
    if (ttfFont != null && ttfFont.TtfTables?.HeadTable != null)
    {
        revision = ttfFont.TtfTables.HeadTable.FontRevision;
    }
    else
    {
        Console.Error.WriteLine("Unable to read FontRevision from the head table.");
        Environment.ExitCode = 1;
        return;
    }

    // Write the revision to the output text file
    File.WriteAllText(outputPath, $"FontRevision: {revision}");

    // Print summary
    Console.WriteLine($"Processed font \"{font.FontName}\". Revision {revision} written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
