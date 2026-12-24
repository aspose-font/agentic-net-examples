using System;
using System.IO;
using System.Reflection;
using Aspose.Font;
using Aspose.Font.Sources;
using Aspose.Font.Ttf;
using Aspose.Font.Glyphs;
using Aspose.Font.TtfHelpers;

class Program
{
    static void Main()
    {
        try
        {
            // Hardcoded input and output paths
            string inputPath = "samples/Montserrat-Regular.woff";
            string outputPath = "output/byte_license.txt";

            // Verify input file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                Environment.ExitCode = 1;
                return;
            }

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Load font bytes
            byte[] fontBytes = File.ReadAllBytes(inputPath);
            var streamSource = new ByteContentStreamSource(fontBytes);

            // Create FontDefinition for WOFF (treated as TTF with "woff" extension)
            var fontDef = new FontDefinition(FontType.TTF, "woff", streamSource);

            // Open the font
            Font font = Font.Open(fontDef);

            // Prepare placeholders for licensing records
            string licenseDescription = null;
            string licenseInfoUrl = null;

            // Attempt to read name table via reflection
            PropertyInfo nameTableProp = font.GetType().GetProperty("NameTable", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (nameTableProp != null)
            {
                object nameTable = nameTableProp.GetValue(font);
                if (nameTable != null)
                {
                    MethodInfo getRecordMethod = nameTable.GetType().GetMethod("GetRecord", new[] { typeof(ushort) });
                    if (getRecordMethod != null)
                    {
                        // LicenseDescription (Name ID 13)
                        object recDesc = getRecordMethod.Invoke(nameTable, new object[] { (ushort)13 });
                        if (recDesc != null)
                        {
                            PropertyInfo valueProp = recDesc.GetType().GetProperty("Value");
                            if (valueProp != null)
                            {
                                licenseDescription = valueProp.GetValue(recDesc) as string;
                            }
                        }

                        // LicenseInfoUrl (Name ID 14)
                        object recUrl = getRecordMethod.Invoke(nameTable, new object[] { (ushort)14 });
                        if (recUrl != null)
                        {
                            PropertyInfo valueProp = recUrl.GetType().GetProperty("Value");
                            if (valueProp != null)
                            {
                                licenseInfoUrl = valueProp.GetValue(recUrl) as string;
                            }
                        }
                    }
                }
            }

            // Write results to output file
            string outputContent = $"LicenseDescription: {licenseDescription ?? "Not found"}{Environment.NewLine}" +
                                   $"LicenseInfoUrl: {licenseInfoUrl ?? "Not found"}";
            File.WriteAllText(outputPath, outputContent);

            // Print short summary
            Console.WriteLine($"Processed font: {font.FontName}");
            Console.WriteLine($"LicenseDescription: {licenseDescription ?? "N/A"}");
            Console.WriteLine($"LicenseInfoUrl: {licenseInfoUrl ?? "N/A"}");
            Console.WriteLine($"Output written to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
