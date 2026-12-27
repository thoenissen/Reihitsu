Role: spec author
Commit: d8244b67
Verdict: change doc written

Repair round 1, both findings of `08-spec-checker.md`. One output question is open (below). It does not block these texts, but the code for finding 1 has to give one of its answers, so the implementer needs it.

- Finding 1: the rule of batch 3 is a requirement of its own, RH8402-010. RH8402 owns how the header is filled in; RH8402-002 and RH0001-006 refer to it. The change doc has it as change 5 and under `Decisions`.
- Finding 2: the withheld fix moved from RH8402-005 to RH8402-009. RH8402-005 again reads as on `main`.

## Changed requirements

- RH8402-009 — No fix is offered when the file's name breaks the header — added (moved out of RH8402-005, content unchanged)
- RH8402-010 — A placeholder inside a setting's value is filled in too — added
- RH8402-002 — The expected header is the configured text with its placeholders filled in — clarified (reference to RH8402-010)
- RH8402-005 — The fix writes the header at the start of the file — no longer changed by the run
- RH0001-006 — The `copyright` section describes a comment header — changed (refers to RH8402-010; a placeholder inside a value needs no setting, as today; new example)

## Tests whose `Requirement` tag has to change

In `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests`, RH8402-005 becomes RH8402-009; other tags stay:

- `FixIsWithheldForAFileNameThatEndsALineCommentOfTheHeader`
- `FixIsWithheldForAFileNameThatGivesTheHeaderAnEmptyLine`
- `FixIsWithheldForAFileNameInsideAPlaceholderValue` (also gains RH8402-010)
- `FixIsWithheldForAFileNameThatBreaksTheHeaderInFrontOfAnOldHeader`
- `FixIsWithheldForAFileNameThatBreaksTheHeaderBehindTheShebangLine`
- `FixWritesADelimitedHeaderForAFileNameWithALineTerminator` (the other side of RH8402-009)

`FixWritesTheHeaderForAFileNameWithBraces` gains RH8402-010 and keeps RH8402-002 and RH8402-005.

In `RH0001ConfigurationFileMustBeValidAnalyzerTests`, `PlaceholderInsideAPlaceholderValueIsFilledInInTheOrderOfTheSettings` pins the replaced behavior: its second configuration is now reported. Its name, comment, and expected value change, decided by batch 3 (third row of the table shown).

A code comment in `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider` ("it would be written as code or a directive (RH8402-005)") has to name RH8402-009.

## Examples for the tests

- RH8402-010: every example, and the rows of change 5, in both orders of the settings.
- RH0001-006: the example "a line break in a value that another value names".
- RH8402-009: its examples have tests already.

## Examples checked

`scripts/apply-fix.sh RH8402` and `--diagnostics-only RH0001` with `--config` on `namespace N;`, LF and CRLF alike, on the branch, where nested placeholders are still filled in in the order of the settings:

- Change 5, column "Before": the header the fix wrote is the one shown in every accepted row. The method that fills in the header differs from `main` in nothing. The `error` in the last row was seen on the branch; on `main` the text `{a}` has neither form, so it is an error there too.
- RH8402-010, outputs not built yet: `// X` for `"b"` first, `// C.cs` through two values, `// {a} X` with `"b"` first, `// 12{a}` with `"b"` first, `// 12{a} 21{b}` in either order. All other headers of its examples are today's output.
- RH8402-010, file named `{company}.cs`: `// {company}.cs`, `fixed`.
- RH8402-009: `// {fileName}` gives `no-fix-offered` for `A`+U+2028+`B.cs` and `A`+U+2028+`#pragma x.cs`; `/* {fileName} */` gives `fixed` for both.
- RH0001-006, new example: `"a"` in front of `"b"` is reported; `"b"` in front of `"a"` is not reported yet. `{c}` without a setting and `"a": "{a}"` are not reported. The variant `"X\n// Y"` was not run.
- `scripts/compile-fixture.sh` on the eight headers that RH8402-010's examples show, each in front of a namespace: 8 compile.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails only because no test covers RH8402-009 and RH8402-010 yet.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed`.

## Output questions

**1 · RH8402 · Files must start with configured copyright header — braces that only become a placeholder once another one is filled in**

The text `// {{a}}` holds the placeholder `{a}` between two more braces. Filling in `{a}` with `b` gives `// {b}`. Batch 3 decides placeholders written inside a value; here `{b}` is written nowhere, so its reason leaves both outputs open. Requirement IDs: RH8402-002, RH8402-010. Today's output depends on the order of the settings, which looks wrong for the reason batch 3 gives.

Input: `C.cs` with this code, and the `copyright` section of each row.

```csharp
namespace N;
```

The header RH8402 expects and its fix writes:

| `copyright` section | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `{ "copyrightText": "// {{a}}", "a": "b", "b": "X" }` | `// X` | `// {b}` | `// X` |
| `{ "copyrightText": "// {{a}}", "b": "X", "a": "b" }` | `// {b}` | `// {b}` | `// X` |
| `{ "copyrightText": "// {{a}}", "b": "X\nY", "a": "b" }` | `// {b}` | `// {b}` | error (RH0001) |
| `{ "copyrightText": "// {{a}}", "a": "fileName" }` | `// C.cs` | `// {fileName}` | `// C.cs` |
| `{ "copyrightText": "// {{a}}", "a": "b" }` | `// {b}` | `// {b}` | `// {b}` |
| `{ "copyrightText": "// {a}", "b": "X", "a": "{b}" }` (decided in batch 3) | `// {b}` | `// X` | `// X` |

The rows are examples; the options hold for every placeholder put together from more than one text.

Why A: only a placeholder someone wrote is filled in, so braces around a value stay braces, whatever the value is.

The specs say nothing about this case. The answer goes into RH8402-010 and the change doc.

## Internal choices

- Finding 1 became a requirement of its own instead of a part of RH8402-002, because its reason is a different one (the order of JSON settings).
- RH8402-009 and RH8402-010 stand next to the requirements they belong to, not in the order of their IDs, as in other analyzer specs.
- The rows of change 5 that the maintainer was not shown follow from the rule of batch 3: the delimited header, `{fileName}` through two values, a value that names itself and another setting, the placeholders that reach themselves through other values, and the header that is a comment only through two values.
- The rule page of RH8402 is unchanged: "Every other placeholder is replaced with the value of the entry of the same name" stays true.

## Follow-up candidates

_None._
