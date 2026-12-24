using System;
using System.IO;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.TtfTables;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hard‑coded input font paths (existing files)
            string[] inputPaths = new string[]
            {
                "samples/Montserrat-Regular.ttf",
                "samples/SourceCodePro-Regular.otf"
            };

            // Verify each input file exists
            foreach (var path in inputPaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    Environment.ExitCode = 1;
                    return;
                }
            }

            // Hard‑coded output path
            string outputPath = "output/face_names.txt";

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Build FontFileDefinition array for the TTC‑like collection
            FontFileDefinition[] fileDefs = new FontFileDefinition[inputPaths.Length];
            for (int i = 0; i < inputPaths.Length; i++)
            {
                string ext = Path.GetExtension(inputPaths[i]).TrimStart('.').ToLowerInvariant();
                // Use the appropriate extension; fallback to "ttf" if unknown
                if (string.IsNullOrEmpty(ext)) ext = "ttf";
                fileDefs[i] = new FontFileDefinition(ext, new FileSystemStreamSource(inputPaths[i]));
            }

            // Create a TTC‑style FontDefinition (multiple file definitions)
            var ttcDefinition = new FontDefinition(FontType.TTF, fileDefs);
            Font ttcFont = Font.Open(ttcDefinition);

            // Prepare writer for combined text file
            using var writer = new StreamWriter(outputPath);

            // Enumerate faces
            var faces = ttcFont.FontDefinition.FileDefinitions;
            int faceIndex = 0;
            foreach (var fd in faces)
            {
                var faceDef = new FontDefinition(FontType.TTF, fd);
                Font faceFont = Font.Open(faceDef);
                string faceName = faceFont.FontName ?? "(no name)";
                writer.WriteLine($"Face {faceIndex}: {faceName}");
                Console.WriteLine($"Exported Face {faceIndex}: {faceName}");
                faceIndex++;
            }

            writer.Flush();
            Console.WriteLine($"Names written to: {outputPath}");
            Console.WriteLine($"Total faces exported: {faceIndex}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
