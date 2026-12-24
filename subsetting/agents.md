---
name: subsetting
description: C# examples for Subsetting using Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Subsetting

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET,
within the **Subsetting** category.
Each `.cs` file in this folder is a standalone console program.

## Running an example

- Use it as the `Program.cs` of a `net10.0` console project that references the
  `Aspose.Font` 26.10.0 and `System.Drawing.Common` 8.0.10 NuGet packages.
- Input fonts are read from `samples/` in the working directory, for example
  `samples/Montserrat-Regular.ttf`; put your own fonts there or change the path.
- Files are written to `output/`.

## Required Namespaces

- `using Aspose.Font;` (39/39 files)
- `using Aspose.Font.Sources;` (39/39 files)
- `using Aspose.Font.Ttf;` (39/39 files)
- `using System;` (39/39 files)
- `using System.IO;` (39/39 files)
- `using Aspose.Font.TtfHelpers;` (33/39 files)
- `using Aspose.Font.Glyphs;` (31/39 files)
- `using System.Collections.Generic;` (16/39 files)
- `using System.Linq;` (12/39 files)
- `using System.Drawing.Drawing2D;` (5/39 files)
- `using Aspose.Font.Renderers;` (4/39 files)
- `using System.Text;` (3/39 files)

## Key API Surface

- `FileSystemStreamSource` (39/39 files)
- `TtfFont` (38/39 files)
- `FontDefinition` (37/39 files)
- `HelpersFactory` (32/39 files)
- `GlyphId` (26/39 files)
- `FontFileDefinition` (21/39 files)
- `FontSavingFormats` (5/39 files)

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [subset-a-woff-font-to-characters-abc123-using-the-truetype-character-merger-helper-and-save-subset-woff-ttf.cs](./subset-a-woff-font-to-characters-abc123-using-the-truetype-character-merger-helper-and-save-subset-woff-ttf.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Subset a WOFF font to characters ABC123 using the TrueType character-merger helper, and save subset_... |
| [subset-a-type-1-font-to-characters-xyz789-using-the-truetype-character-merger-helper-and-save-subset-type1-ttf.cs](./subset-a-type-1-font-to-characters-xyz789-using-the-truetype-character-merger-helper-and-save-subset-type1-ttf.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Subset a Type-1 font to characters xyz789 using the TrueType character-merger helper, and save subse... |
| [load-a-woff-font-subset-to-alphanumeric-characters-using-the-truetype-character-merger-helper-and-save-alnum-woff.cs](./load-a-woff-font-subset-to-alphanumeric-characters-using-the-truetype-character-merger-helper-and-save-alnum-woff.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a WOFF font, subset to alphanumeric characters using the TrueType character-merger helper, and... |
| [load-a-type-1-font-subset-to-alphanumeric-characters-using-the-truetype-character-merger-helper-and-save-alnum.cs](./load-a-type-1-font-subset-to-alphanumeric-characters-using-the-truetype-character-merger-helper-and-save-alnum.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a Type-1 font, subset to alphanumeric characters using the TrueType character-merger helper, an... |
| [load-a-woff-font-subset-to-characters-sample-convert-subset-to-ttf-and-save-sample-subset-ttf-convert-the-source.cs](./load-a-woff-font-subset-to-characters-sample-convert-subset-to-ttf-and-save-sample-subset-ttf-convert-the-source.cs) | `FontSavingFormats`, `TtfFont`, `HelpersFactory` | Load a WOFF font, subset to characters "Sample", convert subset to TTF, and save sample_subset.ttf.... |
| [load-a-type-1-font-subset-to-characters-example-convert-subset-to-ttf-and-save-example-subset-ttf-convert-the.cs](./load-a-type-1-font-subset-to-characters-example-convert-subset-to-ttf-and-save-example-subset-ttf-convert-the.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a Type-1 font, subset to characters "Example", convert subset to TTF, and save example_subset.t... |
| [load-a-woff-font-subset-to-characters-abc-convert-subset-to-svg-and-save-abc-subset-svg-convert-the-source-in.cs](./load-a-woff-font-subset-to-characters-abc-convert-subset-to-svg-and-save-abc-subset-svg-convert-the-source-in.cs) | `FontSavingFormats`, `TtfFont`, `HelpersFactory` | Load a WOFF font, subset to characters "ABC", convert subset to SVG, and save abc_subset.svg. Conver... |
| [load-a-type-1-font-subset-to-characters-xyz-convert-subset-to-svg-and-save-xyz-subset-svg-convert-the-source-in.cs](./load-a-type-1-font-subset-to-characters-xyz-convert-subset-to-svg-and-save-xyz-subset-svg-convert-the-source-in.cs) | `FontSavingFormats`, `GlyphId`, `FontDefinition` | Load a Type-1 font, subset to characters "xyz", convert subset to SVG, and save xyz_subset.svg. Conv... |
| [load-a-woff-font-subset-to-characters-hello-convert-subset-to-ttf-and-save-hello-subset-ttf-convert-the-source-in.cs](./load-a-woff-font-subset-to-characters-hello-convert-subset-to-ttf-and-save-hello-subset-ttf-convert-the-source-in.cs) | `FontSavingFormats`, `TtfFont`, `HelpersFactory` | Load a WOFF font, subset to characters "Hello", convert subset to TTF, and save hello_subset.ttf. Co... |
| [load-a-type-1-font-subset-to-characters-world-convert-subset-to-ttf-and-save-world-subset-ttf-convert-the-source.cs](./load-a-type-1-font-subset-to-characters-world-convert-subset-to-ttf-and-save-world-subset-ttf-convert-the-source.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a Type-1 font, subset to characters "World", convert subset to TTF, and save world_subset.ttf.... |
| [load-a-woff-font-subset-to-characters-123-convert-subset-to-ttf-and-save-numeric-subset-ttf-convert-the-source-in.cs](./load-a-woff-font-subset-to-characters-123-convert-subset-to-ttf-and-save-numeric-subset-ttf-convert-the-source-in.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Load a WOFF font, subset to characters "123", convert subset to TTF, and save numeric_subset.ttf. Co... |
| [load-a-type-1-font-subset-to-characters-456-convert-subset-to-ttf-and-save-numeric-type1-subset-ttf-convert-the.cs](./load-a-type-1-font-subset-to-characters-456-convert-subset-to-ttf-and-save-numeric-type1-subset-ttf-convert-the.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Load a Type-1 font, subset to characters "456", convert subset to TTF, and save numeric_type1_subset... |
| [open-a-ttf-font-create-a-subset-containing-uppercase-a-z-glyphs-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-containing-uppercase-a-z-glyphs-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Open a TTF font, create a subset containing uppercase A-Z glyphs, and save as TTF. Use HelpersFactor... |
| [open-a-ttf-font-create-a-subset-containing-lowercase-a-z-glyphs-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-containing-lowercase-a-z-glyphs-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Open a TTF font, create a subset containing lowercase a-z glyphs, and save as TTF. Use HelpersFactor... |
| [open-a-ttf-font-create-a-subset-of-numeric-digits-0-9-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-numeric-digits-0-9-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of numeric digits 0-9, and save as TTF. Use HelpersFactory.GetFontC... |
| [open-a-ttf-font-create-a-subset-of-punctuation-characters-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-punctuation-characters-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of punctuation characters, and save as TTF. Use HelpersFactory.GetF... |
| [open-a-ttf-font-create-a-subset-of-common-symbols-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-common-symbols-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of common symbols @ # $ %, and save as TTF. Use HelpersFactory.GetF... |
| [open-a-ttf-font-create-a-subset-of-cyrillic-alphabet-characters-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-cyrillic-alphabet-characters-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Open a TTF font, create a subset of Cyrillic alphabet characters, and save as TTF. Use HelpersFactor... |
| [open-a-ttf-font-create-a-subset-of-arabic-script-characters-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-arabic-script-characters-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of Arabic script characters, and save as TTF. Use HelpersFactory.Ge... |
| [open-a-ttf-font-create-a-subset-of-emoji-glyphs-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger-source.cs](./open-a-ttf-font-create-a-subset-of-emoji-glyphs-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger-source.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of emoji glyphs, and save as TTF. Use HelpersFactory.GetFontCharact... |
| [open-a-ttf-font-create-a-subset-of-greek-letters-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-greek-letters-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of Greek letters, and save as TTF. Use HelpersFactory.GetFontCharac... |
| [open-a-ttf-font-create-a-subset-of-mathematical-symbols-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-mathematical-symbols-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of mathematical symbols, and save as TTF. Use HelpersFactory.GetFon... |
| [open-a-ttf-font-create-a-subset-of-currency-symbols-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-currency-symbols-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of currency symbols, and save as TTF. Use HelpersFactory.GetFontCha... |
| [open-a-ttf-font-create-a-subset-of-diacritic-marks-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-diacritic-marks-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of diacritic marks, and save as TTF. Use HelpersFactory.GetFontChar... |
| [open-a-ttf-font-create-a-subset-of-ligature-glyphs-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs](./open-a-ttf-font-create-a-subset-of-ligature-glyphs-and-save-as-ttf-use-helpersfactory-getfontcharactersmerger.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Open a TTF font, create a subset of ligature glyphs, and save as TTF. Use HelpersFactory.GetFontChar... |
| [open-a-ttf-font-create-a-subset-of-all-latin-characters-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-all-latin-characters-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Open a TTF font, create a subset of all Latin characters, and save as TTF. Use HelpersFactory.GetFon... |
| [open-a-ttf-font-create-a-subset-of-all-unicode-bmp-characters-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-all-unicode-bmp-characters-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of all Unicode BMP characters, and save as TTF. Use HelpersFactory.... |
| [open-a-ttf-font-create-a-subset-of-characters-from-a-sample-text-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-characters-from-a-sample-text-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of characters from a sample text, and save as TTF. Use HelpersFacto... |
| [open-a-ttf-font-create-a-subset-of-characters-required-for-a-specific-ui-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-characters-required-for-a-specific-ui-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of characters required for a specific UI, and save as TTF. Use Help... |
| [open-a-ttf-font-create-a-subset-while-preserving-original-metrics-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-while-preserving-original-metrics-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Open a TTF font, create a subset while preserving original metrics, and save as TTF. Use HelpersFact... |
| [open-a-ttf-font-create-a-subset-of-selected-glyphs-save-the-subset-with-savetoformat-and-fontsavingformats-ttf.cs](./open-a-ttf-font-create-a-subset-of-selected-glyphs-save-the-subset-with-savetoformat-and-fontsavingformats-ttf.cs) | `FontSavingFormats`, `TtfFont`, `FontDefinition` | Open a TTF font, create a subset of selected glyphs, save the subset with SaveToFormat and FontSavin... |
| [open-a-ttf-font-subset-glyphs-then-subset-again-to-reduce-size-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-subset-glyphs-then-subset-again-to-reduce-size-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, subset glyphs, then subset again to reduce size, and save as TTF. Use HelpersFactor... |
| [open-a-ttf-font-create-a-subset-of-glyphs-verify-size-reduction-and-save-as-ttf.cs](./open-a-ttf-font-create-a-subset-of-glyphs-verify-size-reduction-and-save-as-ttf.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Open a TTF font, create a subset of glyphs, verify size reduction, and save as TTF. |
| [open-a-ttf-font-create-a-subset-of-glyphs-with-non-zero-advance-width-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-glyphs-with-non-zero-advance-width-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of glyphs with non-zero advance width, and save as TTF. Use Helpers... |
| [open-a-ttf-font-create-a-subset-excluding-non-essential-glyphs-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-excluding-non-essential-glyphs-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Open a TTF font, create a subset excluding non-essential glyphs, and save as TTF. Use HelpersFactory... |
| [open-a-ttf-font-create-a-subset-using-the-verified-merger-workflow-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-using-the-verified-merger-workflow-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `FontDefinition`, `FontFileDefinition` | Open a TTF font, create a subset using the verified merger workflow, and save as TTF. Use HelpersFac... |
| [open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-0400-u-04ff-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-0400-u-04ff-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `FontDefinition` | Open a TTF font, create a subset of glyphs in Unicode range U+0400-U+04FF, and save as TTF. Use Help... |
| [open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-0600-u-06ff-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-0600-u-06ff-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of glyphs in Unicode range U+0600-U+06FF, and save as TTF. Use Help... |
| [open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-1f600-u-1f64f-and-save-as-ttf-use-helpersfactory.cs](./open-a-ttf-font-create-a-subset-of-glyphs-in-unicode-range-u-1f600-u-1f64f-and-save-as-ttf-use-helpersfactory.cs) | `TtfFont`, `HelpersFactory`, `GlyphId` | Open a TTF font, create a subset of glyphs in Unicode range U+1F600-U+1F64F, and save as TTF. Use He... |

## Category Statistics

- Total examples: 39
- Built and run with: Aspose.Font 26.10.0
- Last generated: 2026-12-02
