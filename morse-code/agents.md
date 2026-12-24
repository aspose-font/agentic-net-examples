---
name: morse-code
description: C# examples for Morse Code using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Morse Code

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **Morse Code** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using System;` (25/25 files)
- `using System.IO;` (25/25 files)
- `using Aspose.Font;` (22/25 files)
- `using Aspose.Font.Sources;` (22/25 files)
- `using System.Collections.Generic;` (21/25 files)
- `using Aspose.Font.Glyphs;` (12/25 files)
- `using Aspose.Font.Renderers;` (9/25 files)
- `using Aspose.Font.Rendering;` (4/25 files)
- `using System.Text;` (3/25 files)
- `using System.Text.Json;` (3/25 files)
- `using System.Linq;` (2/25 files)
- `using System.Drawing.Drawing2D;` (1/25 files)

## Key API Surface

- `FileSystemStreamSource` (22/25 files)
- `FontDefinition` (20/25 files)
- `GlyphId` (11/25 files)
- `RenderingUtils` (9/25 files)
- `FontFileDefinition` (7/25 files)
- `TextUtilsFactory` (1/25 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [load-a-font-set-inputseparator-to-encode-text-to-morse-glyph-ids-and-write-ids-to-json-instantiate.cs](./load-a-font-set-inputseparator-to-encode-text-to-morse-glyph-ids-and-write-ids-to-json-instantiate.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Load a font, set inputSeparator to '/', encode text to Morse glyph IDs, and write IDs to JSON. Insta... |
| [create-a-textutilsfactory-obtain-an-ifontmorseencoder-encode-a-string-to-png-with-fontsize-24-and-save-the-png.cs](./create-a-textutilsfactory-obtain-an-ifontmorseencoder-encode-a-string-to-png-with-fontsize-24-and-save-the-png.cs) | `RenderingUtils`, `TextUtilsFactory`, `FontDefinition` | Create a TextUtilsFactory, obtain an IFontMorseEncoder, encode a string to PNG with fontSize 24, and... |
| [set-inputseparator-to-outputseparator-to-encode-text-to-morse-glyph-ids-and-save-results-as-csv-instantiate.cs](./set-inputseparator-to-outputseparator-to-encode-text-to-morse-glyph-ids-and-save-results-as-csv-instantiate.cs) | `GlyphId`, `FontDefinition`, `FontFileDefinition` | Set inputSeparator to '\|', outputSeparator to '_', encode text to Morse glyph IDs, and save results... |
| [select-morsealphabets-greek-encode-greek-text-to-morse-png-using-linespacingtype-pixels-and-store-the-png-file.cs](./select-morsealphabets-greek-encode-greek-text-to-morse-png-using-linespacingtype-pixels-and-store-the-png-file.cs) | `FileSystemStreamSource` | Select MorseAlphabets.Greek, encode Greek text to Morse PNG using lineSpacingType Pixels, and store... |
| [enable-automatic-alphabet-detection-encode-a-paragraph-to-morse-glyph-ids-and-write-identifiers-to-a-binary-file.cs](./enable-automatic-alphabet-detection-encode-a-paragraph-to-morse-glyph-ids-and-write-identifiers-to-a-binary-file.cs) | `GlyphId`, `FontDefinition`, `FontFileDefinition` | Enable automatic alphabet detection, encode a paragraph to Morse glyph IDs, and write identifiers to... |
| [obtain-an-imorsedecoder-decode-a-morse-string-with-separators-to-plain-text-and-save-the-result-as-txt.cs](./obtain-an-imorsedecoder-decode-a-morse-string-with-separators-to-plain-text-and-save-the-result-as-txt.cs) | `FontDefinition`, `FontFileDefinition`, `FileSystemStreamSource` | Obtain an IMorseDecoder, decode a Morse string with separators to plain text, and save the result as... |
| [get-an-ifontmorsedecoder-decode-a-morse-string-to-glyph-ids-using-a-font-and-save-the-ids-to-a-json-file.cs](./get-an-ifontmorsedecoder-decode-a-morse-string-to-glyph-ids-using-a-font-and-save-the-ids-to-a-json-file.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Get an IFontMorseDecoder, decode a Morse string to glyph IDs using a font, and save the IDs to a JSO... |
| [encode-a-text-file-to-morse-png-with-linespacingtype-percentoffontheight-set-maxwidth-to-500-and-save-the-image.cs](./encode-a-text-file-to-morse-png-with-linespacingtype-percentoffontheight-set-maxwidth-to-500-and-save-the-image.cs) | `RenderingUtils`, `FontDefinition`, `FontFileDefinition` | Encode a text file to Morse PNG with lineSpacingType PercentOfFontHeight, set maxWidth to 500, and s... |
| [load-a-cff-font-encode-a-message-to-morse-glyph-ids-and-write-the-ids-into-a-file-instantiate-textutilsfactory.cs](./load-a-cff-font-encode-a-message-to-morse-glyph-ids-and-write-the-ids-into-a-file-instantiate-textutilsfactory.cs) | `GlyphId`, `RenderingUtils`, `FontDefinition` | Load a CFF font, encode a message to Morse glyph IDs, and write the IDs into a file. Instantiate Tex... |
| [obtain-a-morse-encoder-via-textutilsfactory-encode-text-to-morse-png-with-fontsize-30-and-store-the-image.cs](./obtain-a-morse-encoder-via-textutilsfactory-encode-text-to-morse-png-with-fontsize-30-and-store-the-image.cs) | `RenderingUtils`, `FontDefinition`, `FileSystemStreamSource` | Obtain a Morse encoder via TextUtilsFactory, encode text to Morse PNG with fontSize 30, and store th... |
| [decode-a-morse-sequence-with-separators-to-text-using-imorsedecoder-and-save-to-a-markdown-file-instantiate.cs](./decode-a-morse-sequence-with-separators-to-text-using-imorsedecoder-and-save-to-a-markdown-file-instantiate.cs) |  | Decode a Morse sequence with '/' separators to text using IMorseDecoder, and save to a markdown file... |
| [decode-a-morse-string-to-glyph-ids-using-ifontmorsedecoder-and-save-ids-as-a-file-instantiate-textutilsfactory.cs](./decode-a-morse-string-to-glyph-ids-using-ifontmorsedecoder-and-save-ids-as-a-file-instantiate-textutilsfactory.cs) | `GlyphId`, `RenderingUtils`, `FontDefinition` | Decode a Morse string to glyph IDs using IFontMorseDecoder, and save IDs as a file. Instantiate Text... |
| [encode-a-string-to-morse-png-with-maxwidth-800-linespacingtype-pixels-linespacingvalue-10-then-save-the-image.cs](./encode-a-string-to-morse-png-with-maxwidth-800-linespacingtype-pixels-linespacingvalue-10-then-save-the-image.cs) | `RenderingUtils`, `FileSystemStreamSource` | Encode a string to Morse PNG with maxWidth 800, lineSpacingType Pixels, lineSpacingValue 10, then sa... |
| [get-a-morse-encoder-via-textutilsfactory-set-outputseparator-to-encode-text-to-morse-png-and-save-png-instantiate.cs](./get-a-morse-encoder-via-textutilsfactory-set-outputseparator-to-encode-text-to-morse-png-and-save-png-instantiate.cs) | `RenderingUtils`, `FontDefinition`, `FileSystemStreamSource` | Get a Morse encoder via TextUtilsFactory, set outputSeparator to '\|', encode text to Morse PNG, and... |
| [encode-a-string-to-morse-png-using-linespacingtype-pixels-linespacingvalue-5-maxwidth-400-and-save-the-image.cs](./encode-a-string-to-morse-png-using-linespacingtype-pixels-linespacingvalue-5-maxwidth-400-and-save-the-image.cs) | `RenderingUtils`, `FontDefinition`, `FileSystemStreamSource` | Encode a string to Morse PNG using lineSpacingType Pixels, lineSpacingValue 5, maxWidth 400, and sav... |
| [decode-a-morse-string-to-glyph-ids-using-ifontmorsedecoder-and-save-the-ids-to-a-csv-file-instantiate.cs](./decode-a-morse-string-to-glyph-ids-using-ifontmorsedecoder-and-save-the-ids-to-a-csv-file-instantiate.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Decode a Morse string to glyph IDs using IFontMorseDecoder, and save the IDs to a CSV file. Instanti... |
| [encode-text-to-morse-png-using-automatic-alphabet-detection-set-maxwidth-to-600-and-store-the-png-file.cs](./encode-text-to-morse-png-using-automatic-alphabet-detection-set-maxwidth-to-600-and-store-the-png-file.cs) | `FontDefinition`, `FileSystemStreamSource` | Encode text to Morse PNG using automatic alphabet detection, set maxWidth to 600, and store the PNG... |
| [load-a-font-encode-text-to-glyph-ids-with-inputseparator-then-serialize-id-array-to-a-file-instantiate.cs](./load-a-font-encode-text-to-glyph-ids-with-inputseparator-then-serialize-id-array-to-a-file-instantiate.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Load a font, encode text to glyph IDs with inputSeparator '/', then serialize ID array to a file. In... |
| [create-a-textutilsfactory-obtain-an-imorsedecoder-decode-a-morse-string-to-text-and-save-to-a-txt-file.cs](./create-a-textutilsfactory-obtain-an-imorsedecoder-decode-a-morse-string-to-text-and-save-to-a-txt-file.cs) |  | Create a TextUtilsFactory, obtain an IMorseDecoder, decode a Morse string to text, and save to a .tx... |
| [use-getfontmorseencoder-encode-a-paragraph-to-morse-png-with-fontsize-18-and-save-the-png-file-instantiate.cs](./use-getfontmorseencoder-encode-a-paragraph-to-morse-png-with-fontsize-18-and-save-the-png-file-instantiate.cs) | `RenderingUtils`, `FontDefinition`, `FontFileDefinition` | Use GetFontMorseEncoder, encode a paragraph to Morse PNG with fontSize 18, and save the PNG file. In... |
| [enable-alphabet-detection-encode-a-paragraph-to-morse-glyph-ids-sort-the-ids-numerically-and-save-as-csv-use.cs](./enable-alphabet-detection-encode-a-paragraph-to-morse-glyph-ids-sort-the-ids-numerically-and-save-as-csv-use.cs) | `GlyphId`, `FontDefinition`, `FontFileDefinition` | Enable alphabet detection, encode a paragraph to Morse glyph IDs, sort the IDs numerically, and save... |
| [retrieve-an-imorsedecoder-decode-a-morse-string-to-plain-text-and-write-the-result-to-a-txt-file-instantiate.cs](./retrieve-an-imorsedecoder-decode-a-morse-string-to-plain-text-and-write-the-result-to-a-txt-file-instantiate.cs) | `FontDefinition`, `FontFileDefinition`, `FileSystemStreamSource` | Retrieve an IMorseDecoder, decode a Morse string to plain text, and write the result to a .txt file.... |
| [use-getmorsedecoder-decode-a-morse-string-with-default-separator-to-text-and-save-the-result-as-json-use.cs](./use-getmorsedecoder-decode-a-morse-string-with-default-separator-to-text-and-save-the-result-as-json-use.cs) |  | Use GetMorseDecoder, decode a Morse string with default '/' separator to text, and save the result a... |
| [load-a-font-encode-text-to-morse-glyph-ids-and-write-the-ids-to-a-text-file-instantiate-textutilsfactory-match.cs](./load-a-font-encode-text-to-morse-glyph-ids-and-write-the-ids-to-a-text-file-instantiate-textutilsfactory-match.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Load a font, encode text to Morse glyph IDs, and write the IDs to a text file. Instantiate TextUtils... |
| [obtain-an-ifontmorseencoder-encode-a-paragraph-to-glyph-ids-and-generate-a-file-listing-characters-with-its.cs](./obtain-an-ifontmorseencoder-encode-a-paragraph-to-glyph-ids-and-generate-a-file-listing-characters-with-its.cs) | `GlyphId`, `FontDefinition`, `FileSystemStreamSource` | Obtain an IFontMorseEncoder, encode a paragraph to glyph IDs, and generate a file listing characters... |

## Category Statistics

- Total examples: 25
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
