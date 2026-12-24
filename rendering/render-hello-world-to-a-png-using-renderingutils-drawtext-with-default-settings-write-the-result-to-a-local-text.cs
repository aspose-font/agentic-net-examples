using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Renderers;

try
{
    string inputPath = "samples/SourceCodePro-Regular.otf";
    if (!File.Exists(inputPath))
    {
        Console.Error.WriteLine($"File not found: {inputPath}");
        Environment.ExitCode = 1;
        return;
    }

    string outputImagePath = "output/hello.png";
    string outputReportPath = "output/report.txt";

    Directory.CreateDirectory(Path.GetDirectoryName(outputImagePath));
    Directory.CreateDirectory(Path.GetDirectoryName(outputReportPath));

    var fd = new FontDefinition(FontType.OTF, "otf", new FileSystemStreamSource(inputPath));
    Font font = Font.Open(fd);

    using (Stream imageStream = RenderingUtils.DrawText(font, "Hello World", 48))
    {
        using (FileStream fileStream = File.Create(outputImagePath))
        {
            imageStream.CopyTo(fileStream);
        }
    }

    string report = $"{font.FontName} ({font.NumGlyphs} glyphs) rendered to {outputImagePath}";
    File.WriteAllText(outputReportPath, report);

    Console.WriteLine(report);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
