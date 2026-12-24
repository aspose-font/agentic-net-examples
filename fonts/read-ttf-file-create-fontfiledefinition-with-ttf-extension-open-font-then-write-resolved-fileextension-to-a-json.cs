using System;
using System.IO;
using System.Text.Json;
using Aspose.Font;
using Aspose.Font.Sources;

string inputPath = "samples/Montserrat-Regular.ttf";
string outputPath = "output/fontinfo.json";

if (!File.Exists(inputPath))
{
    Console.Error.WriteLine($"File not found: {inputPath}");
    Environment.ExitCode = 1;
    return;
}

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

try
{
    var streamSource = new FileSystemStreamSource(inputPath);
    var fileDef = new FontFileDefinition("ttf", streamSource);
    var fontDef = new FontDefinition(FontType.TTF, fileDef);
    Font font = Font.Open(fontDef);
    string ext = fileDef.FileExtension;
    var jsonObj = new { FileExtension = ext };
    string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(outputPath, json);
    Console.WriteLine($"Font '{font.FontName}' opened. FileExtension: {ext}. JSON written to {outputPath}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
