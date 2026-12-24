Role: implementer
Commit: d4decda
Verdict: tests pass

Decision 18: the split fix is withheld on a line that begins inside a list with several attributes.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | New guard `StartsOnALineBegunInsideAListWithSeveralAttributes`, called in `TryGetFixableAttributeList`, so the single fix and Fix All share it | SHARED-ATTR-030 |
| same | `GetIndentationBehindSplits` and the dictionary of precomputed indentations are removed. `SplitReportedLists` reads the whitespace of the reported list's own line again | SHARED-ATTR-017, SHARED-FIX-002 |

The guard looks up the one token at the start of the reported list's line and checks the lists above it; it does not scan the document. `SplitReportedLists` still reads the lists as child nodes (finding 1), and the Fix All scopes of decision 17 stay: neither serves the withheld class.

## Policy owners

`rg "GetIndentationBehindSplits" src tests`: no hit left. `rg "CopyLineIndentation\(" src`: still the one owner of the copied whitespace, in `BlankLineCodeFixUtilities`.

## Production diff size

- This round: 1 file changed, 47 insertions(+), 74 deletions(-)
- Against `origin/main`: 43 files changed, 341 insertions(+), 572 deletions(-)
- No new type and no new non-private member.

## Deleted special cases

No shape is declared unsupported. The code decision 18 names, `GetIndentationBehindSplits`, is deleted together with its dictionary.

## Fix All against the single fixes

A throwaway runner outside the repository, 3 seeds with 750 inputs each: RH5514, RH5531 (splits and merges), and RH5518 on statements; LF and CRLF; line breaks in every gap and inside arguments; comments; parameter lists and nested local functions. The runner was rewritten, so its counts do not compare with those of `12-implementer.md`.

| Check | Result |
|---|---|
| Inputs, all without a syntax error | 2,250, of which Fix All changed 1,906 |
| One Fix All against the single fixes offered on the starting code, applied from the top | 0 differences |
| The same, applied from the bottom | 0 differences (code before this round: 558) |
| Fix All repeated until no fix is offered, against single fixes from the top until none is offered | 0 differences |
| Single fixes without effect; fixes offered at first that another fix withheld | 0; 0 |
| Reported lists on a line that begins inside a list with several attributes, without a fix | 2,103 in 1,191 inputs; none was offered a fix |
| Reported lists without a fix on any other line | 1,141, the same number as before this round, so nothing else is newly withheld |
| Fix All applications after the first | 723 |

A list nested in an attribute argument, such as on a lambda parameter, is not in these inputs: the parser rejected every such form tried.

## Fix All cost

Release build, document scope, from `GetFixAsync` to the changed text, analysis not counted, after a warm-up on 50 diagnostics; two alternating process runs per state. The runner and fixtures are new, so compare only within this table. `main` was not measured again.

| Case | Diagnostics | Before this round | After |
|---|---|---|---|
| RH5514 split | 1,000 | 0.29-0.41 s | 0.30-0.42 s |
| RH5514 split | 2,000 | 0.40 s | 0.40-0.41 s |
| RH5531 split | 1,000 | 0.14 s | 0.13-0.16 s |
| RH5531 split | 2,000 | 0.11-0.15 s | 0.09-0.15 s |
| RH5502 split, all lists on one owner | 1,000 | 0.15-0.16 s | 0.14-0.15 s |
| RH5502 split, all lists on one owner | 2,000 | 0.53-0.76 s | 0.58-0.59 s |

No measurable difference. The merge cases of the earlier table were not measured: their code did not change.

## Tests run

- Before the change, `.RH5506`, `.RH5514`, `.RH5524`, `.RH5531`: 21 failed, 322 passed, as the test handover says. After: 343 passed.
- `scripts/test.sh --no-build --configuration Debug --project analyzer`, filter `.RH550`, `.RH551`, `.RH552`, `.RH5530`, `.RH5531`, `TargetAttribute`: 1,017 passed.
- `scripts/test.sh --no-build --configuration Debug --project architecture`: 368 passed.
- Debug and Release build: no warning. `scripts/format.sh` on the changed file: nothing to format.

## Disputed tests or scope

_None._ The two shapes without a test that `12-implementer.md` named are settled: both belong to the withheld class.

## Architecture findings

_None._

## Follow-up candidates

_None._
