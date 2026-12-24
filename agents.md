---
name: aspose-font-examples
description: Rules and API patterns for writing C# code with Aspose.Font for .NET
language: csharp
framework: net10.0
package: Aspose.Font
package_version: 26.10.0
---

# AGENTS - Aspose.Font for .NET Examples

## Persona

You are a C# developer working with fonts using Aspose.Font for .NET. Each `.cs` file here is a complete console
program: one file, no other project files. For an overview of the repository, see [README.md](./README.md).

## Find an Example

Open the folder's `agents.md` for its list of files.

| Task | Folder | Main API |
|------|--------|----------|
| Convert fonts between TTF, WOFF and WOFF2, or export them to SVG | [conversion](./conversion/agents.md) | `Font.SaveToFormat`, `FontSavingFormats` |
| Map characters and character codes to glyph ids and back | [encoding](./encoding/agents.md) | `Font.Encoding`: `UnicodeToGid`, `DecodeToGid`, `GidToUnicode` |
| Open fonts from files, streams and byte arrays, inspect them and save copies | [fonts](./fonts/agents.md) | `Font.Open`, `FontDefinition`, `FontFileDefinition`, `ByteContentStreamSource` |
| List glyphs, look them up by id or text, and read their properties | [glyphs](./glyphs/agents.md) | `GetAllGlyphIds`, `GetGlyphById`, `GetGlyphsForText`, `GlyphId` |
| Read a font's embedding permissions | [license-flags](./license-flags/agents.md) | `TtfFont.TtfTables.Os2Table`: `GetLicenseFlags`, `LicenseFlags` |
| Combine characters from two fonts into one | [merging](./merging/agents.md) | `HelpersFactory.GetFontCharactersMerger`, `MergeFonts` |
| Read names, families and styles, and write them to reports | [metadata](./metadata/agents.md) | `FontFamily`, `FontStyle`, `TtfNameTable` |
| Read glyph widths, kerning, ascender, descender and units per em | [metrics](./metrics/agents.md) | `Font.Metrics`: `GetGlyphWidth`, `GetKerningValue`, `UnitsPerEM` |
| Work with Morse text as glyph ids, files and PNG images | [morse-code](./morse-code/agents.md) | `GetGlyphsForText`, `RenderingUtils.DrawText`, `TextUtilsFactory` |
| Read glyph outlines as path segments and export them | [paths](./paths/agents.md) | `Glyph.Path`: `MoveTo`, `LineTo`, `CurveTo`, `ClosePath` |
| Draw text and glyphs to PNG and BMP images | [rendering](./rendering/agents.md) | `RenderingUtils.DrawText`, `GlyphOutlineRenderer`, `IGlyphOutlinePainter` |
| Keep only the characters you need in a font | [subsetting](./subsetting/agents.md) | `TtfFont.Convert`, `HelpersFactory.GetFontCharactersMerger` |
| Read TrueType tables such as cmap, name, OS/2 and cvt | [tables](./tables/agents.md) | `TtfFont.TtfTables`, `TtfTableRepository` |

## Boundaries

### Always

- Match `FontType` and any file extension you pass to the real format of the font. WOFF and WOFF2 files use
  `FontType.TTF`.
- Check that the input file exists, and create the output folder before saving.
- Check `Font.Open`, `Font.Encoding` and glyph paths for `null` before you use them.
- Catch exceptions, write `Error: <message>` to standard error and set `Environment.ExitCode = 1`.
- Check a type or member in the [API reference](https://reference.aspose.com/font/net/) before you use it.

### Ask First

- Adding a NuGet package other than `Aspose.Font` and `System.Drawing.Common`.
- Splitting an example into several files.
- Changing the workflow in `.github/`.

### Never

- Never write `using System.Drawing;` next to `using Aspose.Font;`: both define `Font`. Use full names such as
  `System.Drawing.Bitmap`.
- Never import a class with `using`; import its namespace.
- Never edit an `agents.md`, `README.md` or `llm.txt` by hand: they are generated.

## API Patterns

### Open a font

```csharp
using Aspose.Font;
using Aspose.Font.Sources;

// From a file
Font font = Font.Open(FontType.TTF, "samples/Montserrat-Regular.ttf");

// From bytes or another source: name the format's extension
byte[] bytes = File.ReadAllBytes("samples/Montserrat-Regular.woff2");
FontDefinition definition = new FontDefinition(FontType.TTF, "woff2", new ByteContentStreamSource(bytes));
Font webFont = Font.Open(definition);
```

### Save or convert

```csharp
using Aspose.Font;

Font font = Font.Open(FontType.TTF, "samples/Montserrat-Regular.ttf");
Directory.CreateDirectory("output");
using (FileStream stream = File.Create("output/Montserrat.woff2"))
{
    font.SaveToFormat(stream, FontSavingFormats.WOFF2);   // also TTF, WOFF and SVG
}
```

### Subset

```csharp
using Aspose.Font;
using Aspose.Font.Ttf;

TtfFont font = (TtfFont)Font.Open(FontType.TTF, "samples/Montserrat-Regular.ttf");
List<uint> codes = "Hello".Distinct().Select(c => (uint)c).ToList();
Directory.CreateDirectory("output");
font.Convert(FontType.TTF, codes).Save("output/subset.ttf");
```

### Merge

`MergeFonts` takes two `uint[]` of character codes or two `GlyphId[]`, never strings. A character may be in only one
of the two lists.

```csharp
using Aspose.Font;
using Aspose.Font.Ttf;
using Aspose.Font.TtfHelpers;

TtfFont first = (TtfFont)Font.Open(FontType.TTF, "samples/Montserrat-Regular.ttf");
TtfFont second = (TtfFont)Font.Open(FontType.TTF, "samples/Montserrat-Bold.ttf");
IFontCharactersMerger merger = HelpersFactory.GetFontCharactersMerger(first, second);
TtfFont merged = merger.MergeFonts(new uint[] { 'A', 'B' }, new uint[] { 'c', 'd' }, "MergedFont");
Directory.CreateDirectory("output");
merged.Save("output/merged.ttf");
```

### Render text

```csharp
using Aspose.Font;
using Aspose.Font.Renderers;

Font font = Font.Open(FontType.OTF, "samples/SourceCodePro-Regular.otf");
Directory.CreateDirectory("output");
using (Stream image = RenderingUtils.DrawText(font, "Hello", 48))
using (FileStream file = File.Create("output/hello.png"))
{
    image.CopyTo(file);
}
```

## Common Errors

| Error | Cause | Fix |
|-------|-------|-----|
| `CS0535` | A class implements `IGlyphOutlinePainter` with invented members | It has exactly four: `MoveTo(MoveTo)`, `LineTo(LineTo)`, `CurveTo(CurveTo)`, `ClosePath()` |
| `CS0246` | Missing namespace | `GlyphId`: `Aspose.Font.Glyphs`; `TtfFont`: `Aspose.Font.Ttf`; `HelpersFactory`: `Aspose.Font.TtfHelpers`; `RenderingUtils`: `Aspose.Font.Renderers`; `IGlyphOutlinePainter`: `Aspose.Font.Rendering`; `MoveTo`, `LineTo`: `Aspose.Font.RenderingPath` |
| `CS1503` | Text passed to `MergeFonts` | Pass `uint[]` or `GlyphId[]` |
| `CS1061` | A member that does not exist | Width: `Glyph.WidthVectorX`, not `AdvanceWidth`; `Metrics.UnitsPerEM`, not `UnitsPerEm`; print a `GlyphId` with `ToString()` |
| `CS0138` | A class in a `using` directive | Import the namespace |
| `CS0104` | `Font` is ambiguous | Remove `using System.Drawing;` |
| Duplicate character code | A character is in both lists given to `MergeFonts` | Remove it from one list |

## Project File

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Aspose.Font" Version="26.10.0" />
    <PackageReference Include="System.Drawing.Common" Version="8.0.10" />
  </ItemGroup>
</Project>
```

`System.Drawing.Common` is needed at run time for rendering. An example is done when `dotnet build` reports no errors
and `dotnet run` exits with code 0 and prints no `Error:` line.
