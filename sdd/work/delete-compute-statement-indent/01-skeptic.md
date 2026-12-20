Role: skeptic
Commit: bf10e8c
Verdict: proceed narrower

My prompt carried no intended fix, suspected cause, or hoped-for verdict. `00-lead.md` plans for the test implementer to delete the two tests. I challenge that plan below, under *Issue goals*.

## Premise

Real. `SyntaxIndentationUtilities.ComputeStatementIndentLevel` (`src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, lines 53-65) consists only of `return ComputeIndentLevel(statement);`.

- `rg -n "ComputeStatementIndentLevel" .` over the whole repository finds the declaration (line 62), two `<see cref>` references in other members' XML docs (line 71 in the summary of `ComputeIndentLevel`, line 211 in the summary of `HasAnchorScopeAncestor`), the two tests in `tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs` (lines 21/42 and 49/68), and `00-lead.md`. No production caller exists, and no spec, change doc, rule page, deferred entry, or other non-C# file names the method.
- History: `git log -S "ComputeStatementIndentLevel" -- src tests` shows the last production callers were removed by 354a054 (#2279). It deleted two calls in `BlankLineCodeFixUtilities` and one in a code fix, each of the form `ComputeStatementIndentLevel(x) * IndentSize`. 3859046 (#2263) made the method a pass-through.
- Reachability: the change deletes internal code and changes nothing that a caller can reach. `Reihitsu.Core` is not a public API (`sdd/policy.md`, *Supported inputs*). No visible surface changes.

## Mechanism and candidates

_N/A._ This is a dead-code deletion and has no failing behavior. The only "dispatch" is the set of references to the symbol, which the premise lists in full: one declaration, two crefs, and two test calls.

## Breaking inputs

- FC-031 applies. Two XML summaries that stay in the file name the deleted method:
  - `ComputeIndentLevel` (line 71): "none for an initializer or anonymous object (see `ComputeStatementIndentLevel`)". The reasoning it points to is in the deleted method's summary, which itself defers to `GetIndentingScopeRange` (lines 563-574). That summary states why initializers and anonymous objects are omitted.
  - `HasAnchorScopeAncestor` (line 211): "no caller of `ComputeBaseIndentLevel` or `ComputeStatementIndentLevel` can turn …". After the deletion, `ComputeIndentLevel` is the method that sentence means.
  - The deleted summary also says that this model answers a different question from `ComputeBaseIndentLevel`, which also recognizes initializers and anonymous objects. `ComputeIndentLevel`'s own summary does not say this. That contrast is lost unless it is moved.
  - Whatever the compiler reports, both crefs point to a removed member and describe something that no longer exists, so they must be retargeted or reworded. I did not run a build to see whether the compiler flags them, and `TreatWarningsAsErrors` is on for Release (`Directory.Build.props`, line 57).
- FC-017/coverage: the two tests are the only direct Core assertions on the sum that `ComputeIndentLevel` computes over a statement's ancestors. `rg "ComputeIndentLevel" tests` finds no test that calls it. The `GetChildIndentLevel*` tests check one parent-child step each, and none of them covers a block that starts after a `case` label on the same line (`case 1: { Consume(); break; }`, expected 5) or an unbraced embedded `if` under a `while` (expected 4). The formatter reaches `ComputeIndentLevel` only indirectly, through `FormatNode`'s default depth (`ReihitsuFormatter.cs`, lines 141, 575, 883).
- None of the matrices under *Matrices for every change* applies, because no rewrite, formatter phase, or code fix changes.
- Candidate inputs to keep covered: the two existing shapes above, which the existing tests already pin. No new input is needed.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` `SyntaxIndentationUtilities` | Must change: delete `ComputeStatementIndentLevel`; retarget the crefs at lines 71 and 211 |
| `Reihitsu.Core.Test` `SyntaxIndentationUtilitiesTests` | Must change: the two tests' calls (see *Issue goals*) |
| Formatter (`ReihitsuFormatter` callers of `ComputeIndentLevel`) | Must stay |
| Analyzer, code fixes, Fix All | Not involved: no caller since #2279 |
| Specs, change docs, rule pages, docs | Not involved: no file names the method |
| CLI, Playground | Not involved |

## Refuse option

The refuse option is to keep the method. That costs nothing at runtime but keeps a second public name for one decision: two names answer the same question, and the doc comments split the reasoning between them. The requested change removes about 13 production lines and adds no new type or mechanism. No input class is involved. Declaring a shape unsupported is not an option here, because no shape is in play. A simpler option than the issue's: delete the method but keep its two tests, pointing them at `ComputeIndentLevel` (see below).

## Output questions

_None._

## Internal choices

- **Retarget the two tests instead of deleting them.** Rename them `ComputeIndentLevelCountsInlineExplicitSwitchSectionBlock` and `ComputeIndentLevelCountsUnbracedEmbeddedAncestor`, and call `SyntaxIndentationUtilities.ComputeIndentLevel(breakStatement)` with the same inputs and the same expected values (5 and 4). Because the method returns `ComputeIndentLevel(statement)` unchanged, those values are already what `ComputeIndentLevel` returns, and no assertion value changes. The consequence is that the only direct Core coverage of `ComputeIndentLevel` is kept. Deleting the tests would lose it. Recommended.
- **Doc text.** Retarget the cref at line 71 to `GetIndentingScopeRange`, which holds the reason initializers and anonymous objects are omitted. Replace `ComputeStatementIndentLevel` with `ComputeIndentLevel` at line 211. Optionally move the "answers a different question from `ComputeBaseIndentLevel`" sentence into `ComputeIndentLevel`'s summary. `scripts/verify-text-only.sh` cannot prove the whole change text-only, because a member is deleted, so the build and tests decide it. Recommended as stated.

## Issue goals

- "Delete the two Core tests that cover only it": change this to retarget them. They do not cover only the pass-through: they are the only direct assertions on `ComputeIndentLevel`, which the formatter uses to set a node-level root's depth. Deleting them would meet the "no remaining test lost an assertion" goal only by its wording, while losing real coverage. No visible output changes.
- "Done when … no remaining test lost an assertion": keep it, and read it as "no assertion is lost". With the retargeting, every assertion survives under the new method name.
- Add a goal the issue does not state: the crefs at lines 71 and 211 are retargeted. No visible output changes.

## Architecture findings

_None._ Deleting the method removes the duplicate name for one decision. No other component makes the decision that `ComputeIndentLevel` makes.

## Follow-up candidates

_None._
