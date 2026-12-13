Role: spec author
Commit: 857af0e2
Verdict: open question

The prompt carried no intended fix or verdict. The maintainer's 1.9.0 answer (question 2, answer A) in `00-lead.md` decides the main outputs, and the spec is written on it. One output question within the issue is open: how the CLI reports a nearest `reihitsu.json` that it cannot use. It decides one requirement that is not written yet. Everything else is written and can be tested.

## Changed requirements

- RH0001-002 — Every problem is one diagnostic in the configuration file — changed (example only: the unknown section `formatting` becomes `layout`)
- RH0001-003 — An empty or malformed file is one problem — changed (example only: `formatting` → `layout`)
- RH0001-004 — The root is an object of known sections — changed (`formatting` is a known section)
- RH0001-008 — A section or setting written more than once is reported — changed (`maximumLineLength` in `formatting` is a setting)
- RH0001-009 — The first occurrence of a section or setting takes effect — changed (cites RH0001-011)
- RH0001-010 — An unpaired surrogate escape is invalid JSON syntax — changed (examples only: `formatting` → `layout`, and the columns move: 36 → 32, 19 → 15)
- RH0001-011 — The `formatting` section holds the maximum line length — added
- SHARED-LIMIT-001 — A setting without a valid value keeps its default — changed (now covers a code fix reading the maximum line length and any section, not only `design`; example `"formatting": 1` → `"layout": 1`, plus a maximum-line-length example)
- SHARED-LIMIT-003 — The maximum line length is `formatting.maximumLineLength`, 150 by default — added
- FMT-PIPE-037 — The formatting entry points take a maximum line length that does not change the output — added
- SHARED-FIX-014 — A fix formats with the configured maximum line length — added
- CLI-001 — Arguments are options and paths — changed (`--max-line-length <length>`)
- CLI-002 — Invalid arguments fail before any file is read — changed (two new messages)
- CLI-025 — `--max-line-length` sets the maximum line length for every file — added
- CLI-026 — Without `--max-line-length`, each file takes the maximum line length of the nearest `reihitsu.json` — added
- RH2009 spec: the example with `"formatting": 1` now uses `"layout": 1` (no requirement text change)
- Non-goals changed: `formatter/pipeline.md` (Configuration), `cli/reihitsu-format.md` (reading `reihitsu.json`), `shared/configured-limits.md` (two non-goals added), `analyzer/RH0001.md` (two non-goals added). Spec title of `shared/configured-limits.md` is now "Configured limits".

Files: `/home/user/Reihitsu/sdd/changes/2026-12/max-line-length.md` (change doc, `Status: Draft`), `/home/user/Reihitsu/sdd/specs/analyzer/RH0001.md`, `/home/user/Reihitsu/sdd/specs/analyzer/RH2009.md`, `/home/user/Reihitsu/sdd/specs/shared/configured-limits.md`, `/home/user/Reihitsu/sdd/specs/shared/code-fixes.md`, `/home/user/Reihitsu/sdd/specs/formatter/pipeline.md`, `/home/user/Reihitsu/sdd/specs/cli/reihitsu-format.md`, `/home/user/Reihitsu/sdd/specs/requirement-ids.txt`, `/home/user/Reihitsu/src/Reihitsu.Cli/README.MD`.

The rule page `documentation/rules/RH0001.md` is left unchanged. It names no section, and "only known sections and properties" stays true. The CLI README documents the setting and the option.

## Examples for the tests

RH0001-011, SHARED-LIMIT-001 (the new maximum-line-length example), SHARED-LIMIT-003, FMT-PIPE-037, SHARED-FIX-014, CLI-002 (the two new bullets), CLI-025, CLI-026.

Existing tests that these spec changes make stale:
- `tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs` line 710 asserts `Unknown configuration section 'formatting'.` for `{ "formatting": 1 }`. Once the analyzer knows the section, RH0001-004 reports `The 'formatting' section must be a JSON object.` on `1` instead.
- The same file, lines 699, 1646, and 1783, use `"formatting"` in invalid-JSON inputs. They still pass, but the spec examples now use `"layout"`, so the columns are 17 (`{ "layout": 1 } junk`), 32, and 15.
- `RH2008…Tests` line 482, `RH2009…Tests` line 364, and `RH2111…Tests` line 212 use `"formatting": 1` as "a problem elsewhere". They still pass because RH0001 reports the non-object section, but the spec examples now use `"layout": 1`.

Which code fixes format through the three node-level entry points that SHARED-FIX-014 names: in `src/Reihitsu.Analyzer.CodeFixes`, direct calls to `ReihitsuFormatter.FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, and `FormatNode`, plus helpers such as `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync`, which the RH3202 fix reaches through `ExpressionBodyCodeFixUtilities`. No code-fix result changes (FMT-PIPE-037).

## Examples checked

- FMT-PIPE-037: wrote the input to `/tmp/fxrun/In.cs` and ran `scripts/format.sh` twice. The output matches the example's output, and the second run changes nothing. `scripts/compile-fixture.sh` on the input and the output: both compile. The limit cannot be passed yet, so this checks only today's output, which the requirement says stays the same.
- SHARED-FIX-014: wrote the RH3202 input to a fixture and ran `scripts/apply-fix.sh RH3202 /tmp/fx3202`. Result: fixed in 1 action under LF and CRLF, and the result matches the example. The configured value cannot be observed yet.
- RH0001-011, RH0001-002/-003/-010 edits, SHARED-LIMIT-001/-003, CLI-025, CLI-026: these examples are JSON or shell, not C#, and were checked by hand only. `{ "layout": 1, "Copyright": { "\ud800": 1 } }` puts the `\` at column 32, `{ "layout": 1,, "Copyright": "\uD800" }` puts the second `,` at column 15, and `{ "layout": 1 } junk` puts the `j` at column 17. The RH0001 messages copy the `design` messages of RH0001-007, with the section and setting names swapped.
- `scripts/test.sh --project architecture`: result in *Whole-tree checks* below.

## Output questions

**1 · CLI · a nearest `reihitsu.json` that cannot give the maximum line length**

Input:
```shell
reihitsu-format --check src/
```
`/work/src/A.cs` needs no formatting, and `/work/src/reihitsu.json` is the nearest configuration file. The rows below differ only in that file's content. The last row adds `--max-line-length 100` to the command.

| `/work/src/reihitsu.json` | Before (`main`) | After, A | After, B (recommended) | After, C |
|---|---|---|---|---|
| absent, or `{ "formatting": { "maximumLineLength": 120 } }` | not read; `0 of 1 file(s) need formatting.`, exit code 0 | no message; limit 150 or 120; exit code 0 | the same as A | the same as A |
| `{ "formatting": { "maximumLineLength": 120 }, "naming": 1 }` (a problem only in another section) | not read; exit code 0 | no message; limit 120; exit code 0 | the same as A | the same as A |
| `{ "formatting": { "maximumLineLength": 0 } }` (also `{ "formatting": 150 }`) | not read; exit code 0 | no message; limit 150; exit code 0 | on standard error, before the lines of the first file that uses it, once per configuration file: `Warning: /work/src/reihitsu.json: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647. Using the maximum line length 150.`; exit code 0 | on standard error: `Error processing /work/src/A.cs: The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.`; the file counts as `1 file(s) encountered errors.`; exit code 2 |
| empty, or `{ } junk` | not read; exit code 0 | no message; limit 150; exit code 0 | `Warning: /work/src/reihitsu.json: The configuration file contains invalid JSON syntax. Using the maximum line length 150.` (`… must not be empty or whitespace-only.` for an empty file); exit code 0 | `Error processing /work/src/A.cs: The configuration file contains invalid JSON syntax.`; exit code 2 |
| cannot be read (no read permission) | not read; exit code 0 | no message; limit 150; exit code 0 | `Warning: /work/src/reihitsu.json: the file could not be read (<system message>). Using the maximum line length 150.`; exit code 0 | `Error processing /work/src/A.cs: <system message>`; exit code 2 |
| any row above, with `--max-line-length 100` | `Unknown option` (today) | no message; limit 100 | no message; the file is not read; limit 100 | no message; the file is not read; limit 100 |

The rows are complete for the cases a `reihitsu.json` can be in. A file further up is never read in place of the nearest one, under every option. Formatted output does not depend on the limit yet, so the output differs between the options only in the messages and exit codes shown.

Why B: CI often runs the CLI without the analyzers, so a silent fallback would hide that the configured limit is not in effect. A warning tells the user while the limit stays the one the code fixes use. Failing every file under the configuration file (C) would break a CI run over a setting that does not change any output yet.

## Internal choices

- The value of `--max-line-length` is checked like `--max-parallelism`: digits only, 1 to 2147483647, the same message shapes, and the last value wins. Alternative: accept a sign or white space. The exact texts are listed as visible output change 2 in the change doc, for the lead to ask.
- `reihitsu.json` is matched case-insensitively in the CLI, as RH0001-001 matches it. Alternative: an exact name on case-sensitive file systems. This has no visible effect in this run except through question 1. I left unspecified which of two files whose names differ only in case is read; nothing reaches it today.
- The nearest file decides alone. The search never falls through to a parent, even when the nearest file gives no value. Alternative: merge files, or fall through. This has no visible effect in this run (FMT-PIPE-037). It is consistent across all options of question 1.
- The search uses the directories of the selected path, without resolving symbolic links (as CLI-024 does). Alternative: resolve links. This has no visible effect in this run.
- The entry points that take the length are the five code-formatting ones. `OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync` do not take it. Alternative: all seven.
- SHARED-LIMIT-001 is widened to cover the code fixes. The maximum line length goes into `shared/configured-limits.md`, with the spec renamed "Configured limits", instead of a new shared spec.
- The examples that used `"formatting": 1` as an unknown section now use `"layout": 1`.
- The RH0001 rule page is not changed. The CLI README gains the option row, a *Configuration* section saying the formatter does not wrap yet, and one example.

## Follow-up candidates

_None._

## Whole-tree checks

- `scripts/test.sh --project architecture`, first run: 2 failures. (1) `UsesListsExactlyTheReferencedRequirements`: `shared/code-fixes.md` was missing RH0001-001. I fixed it. Rerun `--filter` over `SpecStructureTests`, `SpecConsistencyTests`, and `WorkFolderPointerTests`: 39 passed, 0 failed. (2) `EveryRequirementOfAnEnforcedSpecIsCovered`: RH0001-011, CLI-025, CLI-026, FMT-PIPE-037, SHARED-FIX-014, and SHARED-LIMIT-003 have no covering test yet. This is expected until the test implementer tags tests for them.
