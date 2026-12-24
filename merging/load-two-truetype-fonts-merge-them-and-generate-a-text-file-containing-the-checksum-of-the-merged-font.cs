using System;
using System.IO;
using System.Security.Cryptography;
using Aspose.Font;
using Aspose.Font.Sources;

try
{
    string inputPath1 = "samples/Montserrat-Regular.ttf";
    string inputPath2 = "samples/Montserrat-Regular.woff2";
    string outputPath = "output/merged_checksum.txt";

    if (!File.Exists(inputPath1))
    {
        Console.Error.WriteLine($"File not found: {inputPath1}");
        Environment.ExitCode = 1;
        return;
    }
    if (!File.Exists(inputPath2))
    {
        Console.Error.WriteLine($"File not found: {inputPath2}");
        Environment.ExitCode = 1;
        return;
    }

    var fd1 = new FontDefinition(FontType.TTF, new FontFileDefinition("ttf", new FileSystemStreamSource(inputPath1)));
    var fd2 = new FontDefinition(FontType.TTF, new FontFileDefinition("woff2", new FileSystemStreamSource(inputPath2)));

    Font font1 = Font.Open(fd1);
    Font font2 = Font.Open(fd2);

    var mergedDef = new FontDefinition(FontType.TTF, new FontFileDefinition[] { fd1.FileDefinitions[0], fd2.FileDefinitions[0] });
    Font mergedFont = Font.Open(mergedDef);

    using var ms = new MemoryStream();
    mergedFont.Save(ms);
    byte[] fontBytes = ms.ToArray();

    using var sha256 = SHA256.Create();
    byte[] hash = sha256.ComputeHash(fontBytes);
    string checksum = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
    File.WriteAllText(outputPath, checksum);

    Console.WriteLine($"Merged font: {mergedFont.FontName} ({mergedFont.NumGlyphs} glyphs)");
    Console.WriteLine($"Checksum written to: {outputPath}");
    Console.WriteLine($"SHA256: {checksum}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
