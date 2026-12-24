Role: implementer
Commit: 617ab69
Verdict: tests pass

Repair round 2, findings 1 to 3 of `10-auditor.md`. All 34 new test rows pass.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | Finding 1: `SplitReportedLists` replaces the reported list nodes among the owner's child nodes, so every kind of owner is covered | SHARED-ATTR-017, SHARED-FIX-005 |
| same | Finding 2: `GetIndentationBehindSplits` replaces `CreateSplitSeparator`: it gives the indentation of the line on which a list stands once the lists in front of it are split. The summary of `ApplyCodeFixesAsync` is corrected | SHARED-FIX-002 |
| same, and `ReihitsuCodeFixProviderBase.cs` | Finding 3: an overload of `CreateFixAllProvider` takes the scopes; the shape rules pass all five. The other callers keep document, project, and solution | decision 17 |

`AttributeTargetUtilities.GetAttributeLists` was not widened to statements: the formatter calls it for every node (`AttributeListSplitTransform.Visit`), so its output for lists on statements could change.

## Policy owners

- `rg "CreateSplitAttributeLists\(" src`: declared in Core, called by the formatter and the shape base; still the one split construction.
- `rg "CreateFixAllProvider\(" src`: declared in `ReihitsuCodeFixProviderBase`, used by the shape base, RH3002, RH7101, RH7303, and RH7310.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 43 files changed, 364 insertions(+), 568 deletions(-). This round: 2 files, 100 insertions, 41 deletions. No new type; one new protected overload.

## Deleted special cases

_N/A._

## Fix All against the single fixes

A throwaway runner outside the repository compared one Fix All (document scope) with the offered single fixes applied one after another from the top. The inputs were random: RH5514, RH5531, and RH5518 on statements; LF and CRLF; line breaks in every gap of the lists; wrapped arguments, verbatim strings, comments, and lists nested in a lambda argument. Result on the final logic: 2,250 inputs, 1,902 of them changed by the fixes, 0 differences, and no single fix without effect. On the head before this round, one of the three seeds (750 inputs) gave 94 differences.

Two shapes the runner or a review of the code showed are handled but have no committed test:

- The last attribute of the earlier list spans several lines **and** a line break stands behind it, in front of the `]`: `[A, B(⏎  1)⏎   ] [D, E]`. The further list stands behind the whitespace of the line on which `B(...)` ends.
- The last attribute of the earlier list starts in column 0: `    [A,⏎B] [D, E]`. The further list stands behind the indentation of the earlier list.

## Fix All cost

Release build, document scope, from `GetFixAsync` to the changed text, analysis not counted. "Head before" and "after" are two alternating process runs, `main` is one. The files differ slightly from those of `05-implementer.md`, so compare only within this table.

| Case | Diagnostics | `main` | Head before | After |
|---|---|---|---|---|
| RH5514 split | 1,000 | 3.7 s | 0.27–0.29 s | 0.33–0.34 s |
| RH5514 split | 2,000 | 10.4 s | 0.36–0.50 s | 0.54–0.61 s |
| RH5531 split | 1,000 | 2.9 s | 0.05 s | 0.05 s |
| RH5531 split | 2,000 | 10.2 s | 0.14–0.17 s | 0.09 s |
| RH5502 split, all lists on one owner | 1,000 | 1.6 s | 0.10–0.11 s | 0.64–0.74 s |
| RH5502 split, all lists on one owner | 2,000 | 6.3 s | 0.17–0.28 s | 0.93–0.97 s |
| RH5524 merge, two lists (code unchanged) | 1,000 | 2.8 s | 5.4–5.9 s | 5.1–5.4 s |
| RH5524 merge, two lists (code unchanged) | 2,000 | 8.0 s | 7.4–9.2 s | 8.1–9.3 s |

- The split of many lists on **one** owner is slower than before this round, because each list is replaced on its own; it stays faster than `main`.
- The RH5524 fixture merges lists on a parameter, not on a method, so its rows do not repeat those of `05-implementer.md`. At 1,000 diagnostics both head states are slower than the one `main` run; this round does not change the merge.
- RH5524 with alternating targets and the RH5531 merge were not measured again: their code did not change.

## Tests run

- Before the change, the 34 new rows: 28 failed, 6 passed, as the test handover says. After: 34 passed.
- `scripts/test.sh --no-build --configuration Debug --project analyzer`, filter `.RH550`, `.RH551`, `.RH552`, `.RH5530`, `.RH5531`, `TargetAttribute`, and the other users of `CreateFixAllProvider` (`.RH3002`, `.RH7101`, `.RH7303`, `.RH7310`): 2,218 passed.
- `scripts/test.sh --no-build --configuration Debug --project architecture`: 368 passed.
- Debug build of the solution: no warning.

A Fix All in the scope of a member or a type was not run; the test and this round check only that the scopes are offered.

## Disputed tests or scope

- **Two shapes without a test**, above: for the test implementer, if the lead wants them pinned.
- **Special cases do not grow the source.** `GetIndentationBehindSplits` (about 30 lines with its signature, recursive) exists for a rare shape. It is not a guard and adds no type; it reads only line starts and the spans of lists and attributes, and it computes the effect of this fix's own splits, not of another component. Withholding was no way out: the single fix is offered for these lists, so SHARED-FIX-002 requires the Fix All result. Whether that fits the policy is the lead's judgment.

## Architecture findings

_None._

## Follow-up candidates

_None._
