# Module 3: String Manipulation

## Sections Covered

| Folder | Student Guide Section | Slide Topics |
| --- | --- | --- |
| [section-3-1-working-with-strings](section-3-1-working-with-strings/) | Section 3-1: Working with Strings | Unicode strings, immutability proof (`ReferenceEquals`), escape sequences, verbatim literals `@"..."`, raw string literals, `Encoding.Default` |
| [section-3-2-common-string-features](section-3-2-common-string-features/) | Section 3-2: Common String Features | `Length`/`Chars`/`Empty`, `==`/`Compare`/`CompareOrdinal`, `StartsWith`/`EndsWith`/`IndexOf`/`Substring`, `Insert`/`Replace`/`Trim`/`PadLeft`/`Split`/`Join`, `NumberStyles` & `DateTime` parsing |
| [section-3-3-formatting-output](section-3-3-formatting-output/) | Section 3-3: Formatting Output | Composite formatting `{0,width:spec}`, standard & custom numeric specifiers, 3-section formats, tabular `StreamWriter` output, standard & custom `DateTime` formats, `.ToString(format)`, string interpolation |
| [section-3-4-using-stringbuilder](section-3-4-using-stringbuilder/) | Section 3-4: Using StringBuilder | Constructors (`Capacity`/`MaxCapacity`), `Append`/`AppendFormat`/`Insert`/`Remove`/`Replace`, indexer `sb[i]`, `Stopwatch` benchmark (`string +=` vs. `StringBuilder`) |
| [section-3-5-working-with-cultures](section-3-5-working-with-cultures/) | Section 3-5: Working with Cultures | `CultureInfo`, `GetCultures`, `NumberFormatInfo`, `DateTimeFormatInfo`, `IFormatProvider`, parsing German numbers/dates, formatting across `en-US`/`de-DE`/`fr-FR`/`ja-JP` |
| [section-3-6-regular-expressions](section-3-6-regular-expressions/) | Section 3-6: Regular Expressions | `Regex.IsMatch` (SSN, ZIP, email), `Regex.Replace` & back-references (`$1`, `$2`, `$3`), `Regex.Split`, `MatchCollection`/`Matches`, `[GeneratedRegex]` |

## .NET Framework 4.x -> .NET 10 Callouts

- **`Encoding.Default` is UTF-8**: Unlike .NET Framework 4.x (OS ANSI code page), `Encoding.Default` is always UTF-8 in .NET 10.
- **String Interpolation & Raw String Literals**: `$"..."` and `"""..."""` are demonstrated alongside `string.Format` and verbatim `@"..."` literals, including zero-allocation `StringBuilder.Append($"...")` interpolated handlers.
- **ICU Globalization**: .NET 10 uses ICU across Windows, macOS, and Linux instead of legacy Windows NLS tables.
- **`[GeneratedRegex]` & Timeouts**: Section 3-6 showcases compile-time regex source generation (`[GeneratedRegex]`) and explicit `matchTimeout` values to protect against catastrophic backtracking (ReDoS).

## Demo vs. Lab Comparison

| Topic | Instructor Demo | Course Lab |
| --- | --- | --- |
| `StringBuilder` benchmark | Building 5,000 CSV log lines (`section-3-4`) | Lab 3.1 (`StopwatchTest`): building `"*"` string |
| Culture formatting/parsing | `en-US`, `de-DE`, `fr-FR`, `ja-JP` (`section-3-5`) | Lab 3.2 (`Conversion`): `es-ES` / `ru-RU` currency conversion |
| Regular Expressions | US SSN, US ZIP, email, US phone formatting (`section-3-6`) | Lab 3.3 (`MCValidator`): MasterCard / AMEX card validation |
| String parsing | Part numbers (`PS-127:86:32`) & street addresses (`section-3-2`) | Lab 3.4 (`NameParsing`): full-name prefix/suffix parsing |

## Running the Demos

```bash
dotnet run --project section-3-1-working-with-strings/WorkingWithStrings.csproj
dotnet run --project section-3-2-common-string-features/CommonStringFeatures.csproj
dotnet run --project section-3-3-formatting-output/FormattingOutput.csproj
dotnet run --project section-3-4-using-stringbuilder/UsingStringBuilder.csproj
dotnet run --project section-3-5-working-with-cultures/WorkingWithCultures.csproj
dotnet run --project section-3-6-regular-expressions/RegularExpressions.csproj
```
