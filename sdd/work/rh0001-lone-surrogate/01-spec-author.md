Role: spec author
Commit: 72136de
Verdict: shape question

The RH0001 requirement this run adds takes one of two different shapes, depending on whether a lone surrogate escape counts as a malformed file (RH0001-003) or as a problem with one setting (RH0001-002, -004 to -007). If it counts as a malformed file, the requirement also needs a boundary: does it cover only the text RH0001 decodes, or the whole file? Both answers change visible diagnostics, so they are output questions. The full draft (change doc, spec diff, examples) waits for the answers.

## Premise checked

Probed with `System.Text.Json` on the .NET 11 SDK (file-based app outside the repository):

- `Utf8JsonReader.Read()` and `JsonDocument.Parse` accept `"\uD800"`, `"\uDC00\uD800"`, and a lone surrogate in a property name without an exception. Syntactically, the reader treats the file as valid JSON.
- `Utf8JsonReader.GetString()` on such a token throws `InvalidOperationException`: "Cannot read incomplete UTF-16 JSON text as string with missing low surrogate." for `\uD800`, and "Cannot read invalid UTF-16 JSON text as string. Invalid surrogate value: '0xDC00'." for `\uDC00\uD800`. `ConfigurationManager.GetConfiguration` catches only `JsonException`, so the issue's crash is real.
- A correctly paired escape `"😀"` decodes without an error.
- `ConfigurationManager` calls `GetString()` only on property names in the root object and in the `copyright`, `design`, and `naming` objects, and on string values of `copyright.copyrightText`, the copyright placeholders, and the `naming.allowedNamespaceDeclarations` entries. Values it skips (unknown sections, ignored repeated occurrences, a value reported as the wrong type, names inside an unknown section) and `design` string values, which `ParseLimit` reports without decoding, do not crash today.
- Reachability: any user's `reihitsu.json` that is an `AdditionalFiles` item reaches it through RH0001, RH2008, RH4009, and RH8402 (and RH2009 and RH2111, which share the loader).

## Changed requirements

_Not yet written. Waiting on the shape question._

## Examples for the tests

_Not yet written._

## Examples checked

_None yet._ Only the reader behavior above was probed.

## Output questions

**1 · RH0001 · Configuration file must be valid — a lone surrogate escape in a string RH0001 reads**

Input, `reihitsu.json` (the file holds the six characters `\uD800`):

```json
{ "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }
```

and any source file:

```csharp
namespace A;

class C
{
}
```

Before (`main`): AD0001 from RH0001, RH2008, RH4009, and RH8402 (InvalidOperationException). No RH0001 diagnostic, and none of the four rules runs.

After, A (recommended): one diagnostic, "The reihitsu.json configuration is invalid: The configuration file contains invalid JSON syntax.", in `reihitsu.json` at the `\` of `\uD800`. The file is not validated further, and RH2008, RH4009, and RH8402 use their defaults, as for any malformed file. Same for `{ "naming": { "x\uD800": 1 } }` (at the `\` in the name) and `{ "copyright": { "copyrightText": "// \uD800" } }`.

```csharp
// RH4009 compares namespace A with no list of allowed namespaces (its default).
namespace A;

class C
{
}
```

After, B: RH0001 reports the setting or entry that holds the escape with that place's usual text, and validates the rest of the file:

- `["\uD800"]` reports "Entries in 'naming.allowedNamespaceDeclarations' must be strings." on the entry.
- `{ "naming": { "x\uD800": 1 } }` reports "Unknown configuration setting 'naming.x\uD800'." on the name. The name has to be shown as written, because it cannot be printed as text.
- `{ "copyright": { "copyrightText": "// \uD800" } }`: no existing text fits a string value that cannot be decoded. A new message would be needed (a follow-up output question).

Valid settings elsewhere in the file still take effect for RH2008, RH4009, and RH8402.

Why A: such a string cannot be turned into text. A gives that the same single diagnostic as every other file the reader cannot turn into strings, and needs no new message. B reports a misleading "must be strings" for something that is a string, and needs new texts for values.

**2 · RH0001 · Configuration file must be valid — a lone surrogate escape in text RH0001 does not read (only if 1A)**

Inputs, each a whole `reihitsu.json`:

```json
{ "Copyright": "\uD800" }
```

```json
{ "design": { "maximumMethodLines": 40, "maximumMethodLines": "\uD800" } }
```

```json
{ "design": { "maximumMethodLines": "\uD800" } }
```

The other side of the boundary, a correctly paired escape, holds in both options:

```json
{ "Copyright": "😀" }
```

Before (`main`), no crash:

- first input: "Unknown configuration section 'Copyright'." on `"Copyright"`;
- second: "The 'design.maximumMethodLines' setting appears more than once." on the second name;
- third: "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647." on the value;
- paired escape: the unknown section only.

After, A (recommended): a lone surrogate escape anywhere in the file is invalid JSON syntax. Each of the three inputs reports only "The configuration file contains invalid JSON syntax." at the `\` of `\uD800`, and RH2008 uses its default of 60. The paired escape still reports only the unknown section.

After, B: only a string RH0001 decodes is affected, so the three inputs keep today's output, and RH2008 uses 40 in the second input and 60 in the third. The paired escape is unchanged.

Why A: one rule the user can predict, so the same escape gives the same diagnostic wherever it stands, regardless of whether the surrounding section happens to be known, repeated, or of the wrong type.

## Internal choices

- Location under 1A: a zero-length span at the `\` of the first escape in the file that is not part of a high/low surrogate pair (a high surrogate not directly followed by a low-surrogate escape, or a low surrogate not directly preceded by one). The alternative is the opening quote of the string token. The issue says "at the escape", and RH0001-003 reports at a point. This location is visible, so it is written into option 1A above and the maintainer's pick of 1A confirms it.

## Follow-up candidates

_None._
