# Aspose.Font for .NET — Agentic C# Examples

794 standalone C# examples for [Aspose.Font for .NET](https://products.aspose.com/font/net/): convert, subset, merge
and render fonts, and read their glyphs, metrics, encodings and metadata. An AI agent writes every example, and
only code that compiles and runs is published.

| Examples | Categories | Aspose.Font | Framework |
|----------|------------|-------------|-----------|
| 794 | 13 | 26.10.0 | net10.0 |

## Categories

Each folder has an `agents.md` that lists its files with a description and the main types they use.

| Category | Examples | What the examples do |
|----------|----------|----------------------|
| [Conversion](./conversion/) | 73 | Convert fonts between TTF, WOFF and WOFF2, or export them to SVG |
| [Encoding](./encoding/) | 84 | Map characters and character codes to glyph ids and back |
| [Fonts](./fonts/) | 77 | Open fonts from files, streams and byte arrays, inspect them and save copies |
| [Glyphs](./glyphs/) | 65 | List glyphs, look them up by id or text, and read their properties |
| [License Flags](./license-flags/) | 15 | Read a font's embedding permissions |
| [Merging](./merging/) | 14 | Combine characters from two fonts into one |
| [Metadata](./metadata/) | 98 | Read names, families and styles, and write them to reports |
| [Metrics](./metrics/) | 134 | Read glyph widths, kerning, ascender, descender and units per em |
| [Morse Code](./morse-code/) | 25 | Work with Morse text as glyph ids, files and PNG images |
| [Paths](./paths/) | 46 | Read glyph outlines as path segments and export them |
| [Rendering](./rendering/) | 97 | Draw text and glyphs to PNG and BMP images |
| [Subsetting](./subsetting/) | 39 | Keep only the characters you need in a font |
| [Tables](./tables/) | 27 | Read TrueType tables such as cmap, name, OS/2 and cvt |

## How to Use

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). Create a console project and use an example as its
`Program.cs`:

```bash
git clone https://github.com/aspose-font/agentic-net-examples.git
dotnet new console -n FontExample --framework net10.0
cd FontExample
dotnet add package Aspose.Font --version 26.10.0
dotnet add package System.Drawing.Common --version 8.0.10
cp ../agentic-net-examples/<category>/<example>.cs Program.cs
mkdir samples    # put your font files here
dotnet run
```

- **Input**: examples read fonts from `samples/`, for example `samples/Montserrat-Regular.ttf`. The fonts are not included;
  add your own and change the path in the code.
- **Output**: results are written to `output/`.

## Limits

- **Evaluation mode**: without a license, Aspose.Font opens only a few fonts, such as Montserrat and Source Code Pro.
  A [free temporary license](https://purchase.aspose.com/temporary-license) removes the limit.
- **Windows**: rendering uses `System.Drawing.Common`, which works only on Windows.
- **Type 1, TTC and EOT**: the agent had no sample font in these formats. Most examples that name one open a TTF, OTF
  or CFF font instead, or report that no sample was available.

## How the Examples Are Made

For each task the agent makes up to three attempts, and every attempt has to compile and run:

1. Write the program from the task and the Aspose.Font API documentation.
2. If that fails, write it again with rules learned from earlier errors.
3. If that fails, fix the code from the compiler or runtime error.

If all three fail, the agent proposes a new rule from the error and tries again. It keeps the rule only if the run
proves it.

## Validation

GitHub Actions ([validate-pr.yml](./.github/workflows/validate-pr.yml)) checks every pull request into `main`. It
compiles each added or changed example, and the check fails if one does not build. It also runs them, for information
only, because the sample fonts are not in this repository.

## Versioning

Examples are generated for one Aspose.Font release on a branch named after it (`26.10.0`), and that branch is then
merged into `main`.

## FAQ

**How do I convert a TTF font to WOFF2 in C#?**
Open it with `Font.Open` and call `SaveToFormat(stream, FontSavingFormats.WOFF2)`. See [conversion](./conversion/).

**How do I keep only some characters of a font?**
Cast the font to `TtfFont` and pass the character codes to `Convert`. See [subsetting](./subsetting/).

**How do I render text with a font file that is not installed?**
Open the file and call `RenderingUtils.DrawText`, which returns the image as a stream. See [rendering](./rendering/).

**How do I check whether a font may be embedded?**
Read the license flags from its OS/2 table with `GetLicenseFlags`. See [license-flags](./license-flags/).

## Resources

| Resource | Link |
|----------|------|
| Documentation | [docs.aspose.com/font/net](https://docs.aspose.com/font/net/) |
| API reference | [reference.aspose.com/font/net](https://reference.aspose.com/font/net/) |
| NuGet package | [nuget.org/packages/Aspose.Font](https://www.nuget.org/packages/Aspose.Font) |
| Release notes | [releases.aspose.com/font/net](https://releases.aspose.com/font/net/) |
| Online apps | [products.aspose.app/font](https://products.aspose.app/font/family) |
| Support forum | [forum.aspose.com/c/font](https://forum.aspose.com/c/font/41) |
| Consulting | [consulting.aspose.com](https://consulting.aspose.com/) |

## Related Repositories

| Repository | Product |
|------------|---------|
| [aspose-pdf/agentic-net-examples](https://github.com/aspose-pdf/agentic-net-examples) | Aspose.PDF for .NET |
| [aspose-words/agentic-net-examples](https://github.com/aspose-words/agentic-net-examples) | Aspose.Words for .NET |
| [aspose-cells/agentic-net-examples](https://github.com/aspose-cells/agentic-net-examples) | Aspose.Cells for .NET |
| [aspose-slides/agentic-net-examples](https://github.com/aspose-slides/agentic-net-examples) | Aspose.Slides for .NET |
| [aspose-email/agentic-net-examples](https://github.com/aspose-email/agentic-net-examples) | Aspose.Email for .NET |
| [aspose-barcode/agentic-net-examples](https://github.com/aspose-barcode/agentic-net-examples) | Aspose.BarCode for .NET |
| [aspose-imaging/agentic-net-examples](https://github.com/aspose-imaging/agentic-net-examples) | Aspose.Imaging for .NET |
| [aspose-html/agentic-net-examples](https://github.com/aspose-html/agentic-net-examples) | Aspose.HTML for .NET |

---
*Maintained by an [agentic example generation workflow](https://metrics.aspose.com/agents/product-families/font/).
Coding agents: start with [agents.md](./agents.md).*
