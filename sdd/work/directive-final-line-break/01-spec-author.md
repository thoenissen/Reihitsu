Role: spec author
Commit: d53718a
Verdict: change doc written

Change doc: `sdd/changes/2026-12/directive-final-line-break.md` (`Status: Draft`). The target behavior in thoenissen/Reihitsu#1082 and the recommendations in its comments were read as proposals, not as answers; the draft is written on the recommended option of each output question.

## Changed requirements

- FMT-CLEAN-007 — A directive that ends a file keeps its own line but not its line break — changed (title and rule; the "file without tokens" clause now loses the final line break too)
- FMT-CLEAN-005 — The file does not end with a line break or whitespace — changed (the exception for directives is gone; the rule holds whatever holds the line break in the syntax tree)
- FMT-CLEAN-006 — A trailing comment keeps its own line — changed (documentation comments stated, `///` included)
- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — example updated, its output follows FMT-CLEAN-007
- RH5603-001, RH5603-002, RH5603-004 — clarified (directive lines, documentation comments, files without code); analyzer and fix do not change

No requirement ID is added or retired; the ledger and `specs/README.md` are unchanged. `Uses` gained FMT-PIPE-005 and RH5603-001 in `cleanup.md`, and FMT-CLEAN-007 in `RH5603.md`.

`documentation/rules/RH5603.md` is unchanged: it already says that a file ends immediately after its last source character.

## Examples for the tests

- FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007, FMT-STRUCT-031 (`#if X⏎#endif⏎;`), RH5603-001, RH5603-002, RH5603-004
- FMT-PIPE-004 for the outputs of the above; LF and CRLF

Existing tests whose expected value holds the old final line break, found by a search for expected strings that end in a directive and a line break (raw-string and helper-built values were not searched):

- `CleanupPhaseTrailingDirectiveAtEndOfFileTests`: the eight `FMT-CLEAN-007` tests with a `const string expected`, and `DirectiveOnlyFileIsUnchanged`, which asserts the input itself
- `DirectiveLineEndWhitespaceTests`: `DirectiveThatEndsTheFileLosesItsWhitespaceAndKeepsItsLineBreak`, `FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective`, `BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved`
- `EndOfFileWhitespaceTests` (line 280), `WhitespaceCleanupTests` (line 77)
- not read: `TrailingPragmaAtEndOfFileTests` and `ReihitsuFormatterTrailingDirectiveAtEndOfFileTests`, which also tag FMT-CLEAN-007

## Examples checked

Every `csharp` block of FMT-CLEAN-006, FMT-CLEAN-007, RH5603, and the change doc was written to a file with its marked line breaks (46 files).

- All: `scripts/compile-fixture.sh` — 46 compiled, 0 with errors.
- FMT-CLEAN-006, FMT-CLEAN-007, change doc: `scripts/format.sh --force` on a copy. Every "after" is unchanged by today's formatter, so it is already a stable output. Every "before" of the change doc is exactly today's output. Today's output for each changed input differs from its "after" only in the one final line break.
- FMT-STRUCT-031: `#if X⏎#endif⏎;`, with and without a line break behind the semicolon, gives `…#endif⏎` today; the changed output is stable.
- RH5603-001, RH5603-003, RH5603-004: `scripts/apply-fix.sh RH5603` — every reported example `fixed` in one iteration under LF and CRLF, spans as marked. RH5603-002 and the fixed blocks: `no-diagnostic`.
- Further ends run beyond the examples: `#endregion`, `#warning` text, an unclosed string in `#pragma foo "a`, `///` behind `}` on its line, `/// x⏎` with a whitespace-only last line, `/// x⏎///⏎`, `<summary>`, `/** */`, `/// x⏎#pragma …⏎`, `/// x⏎;`. All but `/** */` keep a final line break today and are reported by RH5603 after formatting; `/** */` already loses it.
- `#if NEVER⏎int ignored;⏎` without `#endif` is a syntax error; the formatter skips the file. Disabled text is therefore never the last thing in a file it changes.
- Code fixes: no call site in `Reihitsu.Analyzer.CodeFixes` formats a compilation unit, as far as a search shows, and the RH5404 fix on a class in front of a final `#pragma` line leaves that line and its line break alone.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

In every block, `⏎` marks the line breaks at the end of the file; where a block shows none, the file ends with its last character. The three questions together are the complete list of file ends that change. The neighbour on the other side is a file that ends in code or in a `//`, `/* */`, or `/** */` comment: it already ends without a line break and does not change. Under each A, `--check` reports a file whose only difference is this line break (exit code 1). Requirement IDs, for the run only: 1 — FMT-CLEAN-005, FMT-CLEAN-007, FMT-STRUCT-031, RH5603-001; 2 — FMT-CLEAN-005, FMT-CLEAN-006, RH5603-001; 3 — FMT-CLEAN-005, FMT-CLEAN-007, RH5603-001.

**1 · Formatter · a file that ends in a directive**

Input (and every other directive, such as `#endif` behind disabled text, `#endregion`, or `#nullable`, with or without a comment on its line):
```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
⏎
```

Before (`main`), which RH5603 · File must not end with a newline then reports:
```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
```

After, A (recommended) — not reported by RH5603:
```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end
```

After, B: the formatter's output stays as before, and RH5603 no longer reports it:
```csharp
class C
{
    int x;
}

#pragma warning restore CS1591 // end⏎
```

Why A: every file then ends the same way, and the compiler needs no line break behind the last directive.

**2 · Formatter · a file that ends in a `///` comment**

Input:
```csharp
class C
{
    int x;
}

/// x⏎
```

Before (`main`): unchanged, and RH5603 · File must not end with a newline reports the line break.

After, A (recommended) — not reported by RH5603:
```csharp
class C
{
    int x;
}

/// x
```

After, B: unchanged, and RH5603 no longer reports the line break.

Why A: the same file with `// x` or `/** x */` at its end already ends without a line break.

**3 · Formatter · a file that holds no code, only directives or a `///` comment**

Input:
```csharp
#nullable enable

#pragma warning restore CS1591⏎
⏎
⏎
```

Before (`main`), which RH5603 · File must not end with a newline then reports:
```csharp
#nullable enable

#pragma warning restore CS1591⏎
```

After, A (recommended) — not reported by RH5603:
```csharp
#nullable enable

#pragma warning restore CS1591
```

After, B: the output stays as before, and RH5603 no longer reports it:
```csharp
#nullable enable

#pragma warning restore CS1591⏎
```

A file that holds only `/// x⏎` follows the same option: `/// x` under A, unchanged under B. So does a whitespace-only last line behind a directive (`···` is three spaces):
```csharp
#pragma warning disable CS1591
···
```

Before (`main`) and after, B:
```csharp
#pragma warning disable CS1591⏎
```

After, A:
```csharp
#pragma warning disable CS1591
```

Why A: a file without code then ends like every other file.

## Internal choices

- No shape question was handed over first: the issue and its comments already name the siblings (directive, disabled text, `///` comment, file without code), and the draft states one rule for all. Alternative: ask before the draft. If the maintainer picks B for one question, FMT-CLEAN-005 to FMT-CLEAN-007, RH5603, and the change doc are amended for it.
- The byte-identical option for a whitespace-only last line behind a directive, option B in the issue's second comment, is not offered: the accepted change doc `sdd/changes/2026-12/directive-line-end-whitespace.md`, answer 4 of the maintainer, already decided that a file of directives is not left unchanged. Alternative: offer it as a third option of question 3.
- The rule for `///` comments stands in FMT-CLEAN-006, not in a new requirement: its reason is the one for every trailing comment. Alternative: a new ID.
- RH5603-001 and RH5603-002 are widened instead of adding the requirement the issue asks for: the report is one decision, whatever the last character belongs to. Alternative: a new RH5603-005.

## Architecture findings

_None._

## Follow-up candidates

_None._ Whitespace at the end of a `///` comment's text stays, as it does for `//`; that is thoenissen/Reihitsu#959, which the cleanup spec's non-goals already name.
