# An unpaired surrogate escape in reihitsu.json is invalid JSON syntax

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH0001-003 (changed), RH0001-010 (added) |

## What

A `reihitsu.json` that holds a `\u` escape of a UTF-16 surrogate that is not part of a high/low surrogate pair, such as `"\uD800"`, is a file that is not valid JSON (RH0001-003). RH0001 reports "The configuration file contains invalid JSON syntax." once, at the `\` of the first such escape in the file, and does not validate the file further. Every rule that reads the configuration treats the file as one that cannot be parsed, as it treats any malformed file: RH2008, RH2009, and RH2111 use their default limits, RH4009 has no list of allowed namespaces, and RH8402 checks nothing. None of these six analyzers — RH0001, RH2008, RH2009, RH2111, RH4009, and RH8402 — fails with AD0001 on such a file any more. The RH8402 code fix reads the same configuration and is offered only on an RH8402 diagnostic, which such a file does not produce.

This holds wherever the escape stands: in a property name or a string value, in a section or setting RH0001 knows, and in text RH0001 otherwise does not read, such as the value of an unknown section, an occurrence RH0001-009 ignores, or a value reported as having the wrong type. A correctly paired escape, `"\uD83D\uDE00"`, stays valid. So does the text `\uD800` written as an escaped backslash followed by `uD800`, `"\\uD800"`, because that is not an escape.

## Why

The JSON reader accepts such an escape as syntax, but it cannot turn the string into .NET text. `Utf8JsonReader.GetString()` throws `InvalidOperationException` ("Cannot read incomplete UTF-16 JSON text as string with missing low surrogate."; for a lone low surrogate, "Cannot read invalid UTF-16 JSON text as string. Invalid surrogate value: '0xDC00'."). `ConfigurationManager.GetConfiguration` catches only `JsonException`. As a result, RH0001, RH2008, RH2009, RH2111, RH4009, and RH8402 each fail with AD0001 and none of them runs, as long as the escape stands where RH0001 decodes text. This was verified by running the six analyzers over the issue's sample. No spec decided the intended output (issue thoenissen/Reihitsu#2048).

## Visible output changes

The C# source is the same throughout:

```csharp
namespace A;

class C
{
}
```

1. An unpaired escape in a string RH0001 decodes, `reihitsu.json`:

   ```json
   { "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }
   ```

   Before: AD0001 from RH0001, RH2008, RH2009, RH2111, RH4009, and RH8402 (`System.InvalidOperationException`). No RH0001 diagnostic.

   After: one diagnostic, "The reihitsu.json configuration is invalid: The configuration file contains invalid JSON syntax.", zero-length at line 1, column 49, the `\` of `\uD800`. No AD0001. RH2008, RH2009, RH2111, RH4009, and RH8402 run with their defaults.

   The same holds for a property name, `{ "naming": { "x\uD800": 1 } }` (at column 17), and for a copyright value, `{ "copyright": { "copyrightText": "// \uD800" } }` (at column 39).

2. An unpaired escape in text RH0001 does not decode today:

   ```json
   { "Copyright": "\uD800" }
   ```

   Before: "Unknown configuration section 'Copyright'." on `Copyright`.

   After: only "The configuration file contains invalid JSON syntax." at column 17, the `\`.

   ```json
   { "design": { "maximumMethodLines": 40, "maximumMethodLines": "\uD800" } }
   ```

   Before: "The 'design.maximumMethodLines' setting appears more than once." on the second name. RH2008 uses 40.

   After: only invalid JSON syntax at column 64. RH2008 uses its default of 60.

   ```json
   { "design": { "maximumMethodLines": "\uD800" } }
   ```

   Before: "The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647." on the value.

   After: only invalid JSON syntax at column 38.

   ```json
   "\uD800"
   ```

   Before: "The configuration root must be a JSON object." on the string.

   After: only invalid JSON syntax at column 2, the `\`.

   ```json
   { "design": { "maximumMethodLines": 40 }, "Copyright": [ { "a": "\uD800" } ] }
   ```

   Before: "Unknown configuration section 'Copyright'." on `Copyright`. RH2008 uses 40.

   After: only invalid JSON syntax at column 66. RH2008 uses its default of 60: the file cannot be parsed, so the valid setting before the escape does not take effect.

3. Unchanged: `{ "Copyright": "\uD83D\uDE00" }`, a paired escape, and `{ "Copyright": "\\uD800" }`, an escaped backslash followed by `uD800`, report only "Unknown configuration section 'Copyright'.", before and after.

The rule page `documentation/rules/RH0001.md` does not change. It already asks for valid JSON, and this case is a corner of it.

## Decisions

### An unpaired surrogate escape is invalid JSON syntax, not a problem of one setting

Maintainer answer 1A in the run's first batch. The file gets the single diagnostic of RH0001-003 at the escape, with no further validation, and the other rules use their defaults. The alternative, reporting the setting or entry that holds the escape and validating the rest, was rejected (see below).

### Anywhere in the file

Maintainer answer 2A. The escape is reported wherever it stands, also in text RH0001 otherwise skips, so the same escape gives the same output whether its section is known, repeated, or of the wrong type.

### Location: the `\` of the first unpaired escape

The diagnostic is zero-length, like every invalid-JSON-syntax diagnostic of RH0001-003. It sits at the `\` that starts the first escape in the file that is not part of a pair. That is a high-surrogate escape not directly followed by a low-surrogate escape, or a low-surrogate escape not directly preceded by a high-surrogate escape. Positions are character positions (RH0001-002). The maintainer confirmed this location with answer 1A.

### A syntax error comes first, wherever the escape stands

Maintainer answer A in the run's second batch. A file that holds both an unpaired escape and a syntax error is reported at the syntax error, as today, whether the escape stands before or after it: `{ "Copyright": "\uD800",, }` at column 25 and `{ "formatting": 1,, "Copyright": "\uD800" }` at column 19. The alternative, reporting whichever of the two comes first in the file, which would move the first file to column 17, was rejected.

## Alternatives considered

- **Report the setting or entry that holds the escape, with its usual problem text, and validate the rest** (option B of the issue) — rejected by the maintainer. "Entries in 'naming.allowedNamespaceDeclarations' must be strings." is misleading for something that is a string, a name holding the escape cannot be printed in a message, and a copyright value has no fitting text at all.
- **Only text RH0001 decodes** — rejected by the maintainer. The output would depend on whether the surrounding section is known, repeated, or of the wrong type.
- **Report at the opening quote of the string** — rejected. The escape is the offending text, and a string can hold many escapes.
