Role: cleaner
Commit: 2cb2682d0c20efb59d9d595126f7e19285f8f081
Verdict: clean

## Repaired
Finding 1 of `04-spec-checker.md`, comment only, in `tests/Reihitsu.Analyzer.Test/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests.cs`. The summary of `FixBaseDepth` now reads:

> The nesting depth of the base input. The parser recurses once per level, and not every platform gives a test thread enough stack for the large input, so <see cref="LargeStackThread"/> parses the inputs. No step behind that parses a document again

## Formatted
_None._ `scripts/format.sh` over the file: `Formatted 0 of 1 file(s).`

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/verify-text-only.sh --base 6ded1d6 --head worktree`: `TEXT-ONLY PROOF: PASS — base=6ded1d6 head=worktree — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- `scripts/build.sh` and `scripts/test.sh` were not run; the lead's prompt leaves them to the validator on this tree.

## Follow-up candidates
_None._
