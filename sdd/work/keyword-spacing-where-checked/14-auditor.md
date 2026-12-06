Role: auditor
Commit: cc865de
Verdict: #2115: pass; #2119: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, the earlier audit `11-auditor.md`, the repair `12-cleaner.md`, `13-spec-checker.md`, and the diff.

## Scope

Head cc865de is checked out and the tree is clean. `origin/main` is 47eb0e4913d9aa164765a7d071d97a008a88779e, and it is an ancestor of the head (merged). This is a repair delta against 99b2ec6.

`git diff 99b2ec6 cc865de` changes one source-tree file: it removes `using Microsoft.CodeAnalysis.CSharp.Syntax;` from `tests/Reihitsu.Formatter.Test/Regression/Spacing/VerbatimIdentifierKeywordSpacingTests.cs`. The other changes are the run's work files (`00-lead.md`, `11-auditor.md`, `12-cleaner.md`, `13-spec-checker.md`). That matches handovers 12 and 13. The repair did not grow into another surface or change a spec, so this is not a full audit. Everything else in the tree is byte-identical to the first audit, so I reused that audit's evidence. `scripts/lane-check.sh behavior-change` still says `confirmed — claimed behavior-change, diff needs behavior-change`.

## thoenissen/Reihitsu#2115

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | The using is gone. The file's remaining usings are all used: `System.Linq` (`.First(`, line 685), `Microsoft.CodeAnalysis` (`IsKind`, `DescendantNodes`), `Microsoft.CodeAnalysis.CSharp` (`SyntaxKind`, `CSharpSyntaxTree`), MSTest, and `Helpers`. The UTF-8 BOM and the rest of the file are unchanged. The cleaner's Release build has 0 warnings and 0 errors (handover 12). |

The class of #1 (an unused `using` in a file the PR adds) spans every C# file the PR adds or changes. I checked each added `using` against the file's identifiers. Every one is used:
- `CheckedOperatorSpacingTests.cs`: `Syntax` (`OperatorDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`), `CSharp` (`CSharpSyntaxTree`), `System.Linq` (`OfType`, `Single`).
- `CheckedOperatorSpacingRule.cs`: `Syntax`, `CSharp`, and `Microsoft.CodeAnalysis` (`SyntaxToken`, `IsKind`).
- `VerbatimIdentifierKeywordSpacingRule.cs`: `CSharp` (`SyntaxFacts`, `SyntaxKind`) and `Microsoft.CodeAnalysis` (`SyntaxToken`).
- The other changed files (`SpacingPolicy.cs`, the RH3205, RH3206, and RH5110 tests, and the two join tests) add no `using`.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| — | — | — | — | – | — | None. | — |

### Guard scope
_N/A — the repair changes no predicate, guard, or exemption. The guard-scope table in 11-auditor.md stands for the byte-identical production code._

### Policy ownership
_N/A — the repair changes no policy. The ownership table in 11-auditor.md stands._

### Assertion adequacy
_N/A — the repair changes no test or assertion. Removing an unused `using` cannot change what a test observes, and the build confirms the file compiles._

### Failure classes dismissed
- Every class: the repair is a single removed `using` directive in a test file. It reaches no formatter, analyzer, code-fix, or CLI behavior. My dismissals in 11-auditor.md stand for the unchanged production code.
- FC-037: not claimed text-only. The change is a test-file directive, and the build verifies it.

### Architecture findings
_None._

### Hints
- Handover 12 records the focused `VerbatimIdentifierKeywordSpacingTests` run only as "see report line" and gives no result. No finding turns on it: the build has 0 errors, and a removed unused `using` cannot change a test outcome. The validator's default run covers the class.

### Follow-up candidates
_None_ beyond the lead's existing `case`-literal candidate.

## thoenissen/Reihitsu#2119

Nothing to audit in the repair: it touched no file of this issue, and 11-auditor.md found nothing for it. No previous finding exists for this issue.

## Whole run

- Lane check: confirmed `behavior-change`.
- Scope: the repair edits only the file named in finding #1, plus work files.
- Comments (check 8): the repair adds no line of source.
- Tests: not re-run, because no finding turns on a test run.
