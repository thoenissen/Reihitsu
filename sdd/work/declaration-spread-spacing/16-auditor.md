Role: auditor
Commit: 86d8185bfd6453405e0d366d2dfdca3b6b5134cd
Verdict: pass

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#2357

### Scope

Repair delta against `d599b885`, head `86d8185b`, base `origin/main` `dc7d020e` (read again with `git ls-remote`, merged into the head). For this issue: `43f74ac6`, the correction of `sdd/changes/2026-12/opening-bracket-spacing.md`. No spec, test, or production file changes for it, so the scope did not grow. The evidence of `10-auditor.md` on `src/` and `sdd/specs/` is reused; both are byte-identical.

### Findings

_N/A — no new finding._

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Answer 6 decides `interface I(int a)` and says that it is the only addition. The change doc lists the output under `Visible output changes`, names the answer under `Decisions`, and names the rejected option. No text derives the case from the answer on structs and unions any more. The bullet of FMT-SPACE-043 and the row "Interface, which parses but does not compile" of `OpeningBracketSpacingTests` state the same output. All members of the class now have an answer or an unchanged requirement |

### Guard scope

_N/A — no predicate, guard, or exemption changes._

### Policy ownership

_N/A — no policy changes._

### Assertion adequacy

_N/A — no test changes for this issue._

### Failure classes dismissed

- All classes: the delta is one Markdown record, which reaches no compiled behavior.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

### Scope

As for the other issue; here `2695f5ca`, two test files.

### Findings

_N/A — no finding._ The previous audit had none on this issue.

- Check 10: the changed expected value, `[1, /* c1 */ .. xs]`, is decided by answer 2. FMT-SPACE-044 and the second block of FMT-UNSUP-017's example state it.
- `git diff -w d599b885 0515afb6 -- tests` is empty: the repair changes whitespace only. In `WarningWaveDiagnostics.cs` all of it stands outside literals, so the helper behaves as before; the chained lines still align with the first `.` of the chain.

### Guard scope

_N/A — no predicate, guard, or exemption changes._

### Policy ownership

_N/A — no policy changes._

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported` | Comments next to the refused gaps are not refused, and formatted code stays as it is | A nonzero exit code (refused or to be formatted), any line on standard error, a changed file | `Program.Main` with `--check`; assertions unchanged | adequate; the constant is formatted again, as its summary says, so exit code 0 can only mean "supported and unchanged" |

### Failure classes dismissed

- FC-016, siblings of the outdated value: `rg` over the C#, Razor, and Markdown files of `src/`, `tests/`, `scripts/`, `documentation/`, and `sdd/specs/` finds a tight spread or slice only as formatter input, as input or output of a code fix that does not lay the line out, or inside a literal. The spaced `delegate (` left in the analyzer and Core tests is source text in literals, which the self-hosting check does not format.
- FC-017: table above.
- FC-031: the summary of `NeighboursSource` still describes it.
- FC-032: `src/` is unchanged since the first audit. `12-validator.md` predates the repair; the cleaner ran the two affected test classes on it, and the validator's new run covers the rest.
- FC-033, FC-034, FC-035: the new value is the spec's example, not taken from the output.
- All others: no guard, rewrite, code fix, phase, declared shape, or cost changes.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- The merge brings in exactly the diff of `main` (`1eda53ff..dc7d020e` equals `0515afb6..86d8185b`): 14 Markdown files, none of which states a spacing this run changes.
- `scripts/lane-check.sh behavior-change`: confirmed. No edit is outside the scope.
- No build and no test run, as the prompt asks; no finding turned on one.
