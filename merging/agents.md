---
name: merging
description: C# examples for Merging using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Merging

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **Merging** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using Aspose.Font;` (14/14 files)
- `using Aspose.Font.Sources;` (14/14 files)
- `using System;` (14/14 files)
- `using System.IO;` (14/14 files)
- `using Aspose.Font.Ttf;` (12/14 files)
- `using Aspose.Font.Glyphs;` (11/14 files)
- `using Aspose.Font.TtfHelpers;` (11/14 files)
- `using System.Collections.Generic;` (7/14 files)
- `using Aspose.Font.Renderers;` (3/14 files)
- `using System.Drawing.Drawing2D;` (2/14 files)
- `using Aspose.Font.Cff;` (1/14 files)
- `using Aspose.Font.Type1;` (1/14 files)
- `using System.Linq;` (1/14 files)
- `using System.Security.Cryptography;` (1/14 files)
- `using System.Xml.Linq;` (1/14 files)

## Key API Surface

- `FileSystemStreamSource` (14/14 files)
- `FontDefinition` (13/14 files)
- `HelpersFactory` (12/14 files)
- `TtfFont` (12/14 files)
- `FontFileDefinition` (10/14 files)
- `GlyphId` (8/14 files)
- `FontSavingFormats` (2/14 files)
- `ByteContentStreamSource` (1/14 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [merge-two-woff-fonts-with-the-truetype-character-merger-helper-and-save-merged-woff-ttf-convert-both-sources-in.cs](./merge-two-woff-fonts-with-the-truetype-character-merger-helper-and-save-merged-woff-ttf-convert-both-sources-in.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Merge two WOFF fonts with the TrueType character-merger helper, and save merged_woff.ttf. Convert bo... |
| [merge-two-type-1-fonts-using-the-truetype-character-merger-helper-and-save-merged-type1-ttf-convert-both-sources.cs](./merge-two-type-1-fonts-using-the-truetype-character-merger-helper-and-save-merged-type1-ttf-convert-both-sources.cs) | `TtfFont`, `HelpersFactory`, `FileSystemStreamSource` | Merge two Type-1 fonts using the TrueType character-merger helper, and save merged_type1.ttf. Conver... |
| [load-a-woff-font-convert-to-ttf-merge-with-another-ttf-font-and-save-merged-final-woff-ttf-convert-both-sources.cs](./load-a-woff-font-convert-to-ttf-merge-with-another-ttf-font-and-save-merged-final-woff-ttf-convert-both-sources.cs) | `FontSavingFormats`, `TtfFont`, `HelpersFactory` | Load a WOFF font, convert to TTF, merge with another TTF font, and save merged_final_woff.ttf. Conve... |
| [load-a-type-1-font-convert-to-ttf-merge-with-another-ttf-font-and-save-merged-final-type1-ttf-convert-both.cs](./load-a-type-1-font-convert-to-ttf-merge-with-another-ttf-font-and-save-merged-final-type1-ttf-convert-both.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Load a Type-1 font, convert to TTF, merge with another TTF font, and save merged_final_type1.ttf. Co... |
| [load-a-woff-font-convert-to-ttf-merge-with-another-woff-font-and-save-final-merged-woff-ttf-convert-both-sources.cs](./load-a-woff-font-convert-to-ttf-merge-with-another-woff-font-and-save-final-merged-woff-ttf-convert-both-sources.cs) | `FontSavingFormats`, `TtfFont`, `HelpersFactory` | Load a WOFF font, convert to TTF, merge with another WOFF font, and save final_merged_woff.ttf. Conv... |
| [load-a-type-1-font-convert-to-ttf-merge-with-another-type-1-font-and-save-final-merged-type1-ttf-convert-both.cs](./load-a-type-1-font-convert-to-ttf-merge-with-another-type-1-font-and-save-final-merged-type1-ttf-convert-both.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a Type-1 font, convert to TTF, merge with another Type-1 font, and save final_merged_type1.ttf.... |
| [load-two-truetype-fonts-from-disk-merge-them-and-save-the-combined-font-as-a-new-ttf-file-use-helpersfactory.cs](./load-two-truetype-fonts-from-disk-merge-them-and-save-the-combined-font-as-a-new-ttf-file-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load two TrueType fonts from disk, merge them, and save the combined font as a new TTF file. Use Hel... |
| [load-a-truetype-font-from-a-memory-stream-merge-it-with-a-second-ttf-from-disk-and-save-use-helpersfactory.cs](./load-a-truetype-font-from-a-memory-stream-merge-it-with-a-second-ttf-from-disk-and-save-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a TrueType font from a memory stream, merge it with a second TTF from disk, and save. Use Helpe... |
| [load-two-truetype-fonts-merge-them-preserving-primary-metrics-from-the-first-font-and-save-the-merged-font-use.cs](./load-two-truetype-fonts-merge-them-preserving-primary-metrics-from-the-first-font-and-save-the-merged-font-use.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load two TrueType fonts, merge them preserving primary metrics from the first font, and save the mer... |
| [load-two-truetype-fonts-merge-them-and-generate-a-font-inspection-report-saved-as-an-xml-file-keep-the-merged.cs](./load-two-truetype-fonts-merge-them-and-generate-a-font-inspection-report-saved-as-an-xml-file-keep-the-merged.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Load two TrueType fonts, merge them, and generate a font inspection report saved as an XML file. Kee... |
| [load-two-truetype-fonts-merge-them-and-create-a-report-listing-glyph-counts-contributed-by-each-source-font.cs](./load-two-truetype-fonts-merge-them-and-create-a-report-listing-glyph-counts-contributed-by-each-source-font.cs) | `FontDefinition`, `FontFileDefinition`, `FileSystemStreamSource` | Load two TrueType fonts, merge them, and create a report listing glyph counts contributed by each so... |
| [load-two-truetype-fonts-merge-them-and-generate-a-text-file-containing-the-checksum-of-the-merged-font.cs](./load-two-truetype-fonts-merge-them-and-generate-a-text-file-containing-the-checksum-of-the-merged-font.cs) | `FontDefinition`, `FontFileDefinition`, `FileSystemStreamSource` | Load two TrueType fonts, merge them, and generate a text file containing the checksum of the merged... |
| [load-two-truetype-fonts-merge-them-preserving-the-first-font-s-encoding-and-save-the-merged-font-use.cs](./load-two-truetype-fonts-merge-them-preserving-the-first-font-s-encoding-and-save-the-merged-font-use.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load two TrueType fonts, merge them preserving the first font's encoding, and save the merged font.... |
| [open-a-ttf-font-subset-glyphs-merge-with-a-second-ttf-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-subset-glyphs-merge-with-a-second-ttf-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, subset glyphs, merge with a second TTF, and save as TTF. Use HelpersFactory.GetFont... |

## Category Statistics

- Total examples: 14
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
