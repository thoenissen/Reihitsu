Role: implementer
Commit: be1c446
Verdict: tests pass

Repair round 1, decisions 18 to 20 (with 22). This adds to `09-implementer.md`. The prompt carried no suspected cause and no hoped-for verdict. No test and no spec was changed. The tests were not run again before the change; that they failed rests on `21-test-implementer.md`.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `RH5104...CodeFixProvider.cs`, `TryFindTargetLine`, new `StartsOutsideMember` (replaces `HasCodeInFront`) | One check for each line above the comment's line: the fix is withheld when the line's first token stands in front of the innermost member that holds the code or the declaration. Namespaces and top-level statements are no members. The two checks for whole members are gone | RH5104-007, decisions 18 and 22 |
| the same file, `WouldPassCommentOrDirective` | The list of documentation spans is gone. A documentation comment above the comment's line does not count when it documents the declaration that starts the target line, wherever it stands on that line | RH5104-007, decision 19 |
| `ReihitsuCodeFixProviderBase.cs`, `CreateFixAllProvider` | The joint fix is applied once and returned when it changes no line of a reported comment; only otherwise is each diagnostic compared and the fix applied again to the rest. `HasToCompareLinesAsync` had one caller left and is inlined | SHARED-FIX-017, decision 20 |

One span is enough in place of the list: only members carry documentation, and a member whose documentation starts behind other code is refused already, so the documentation that is passed always belongs to the first token of the target line.

## Joint Fix All, measured again

Seconds for one Fix All, Release, single runs after a warm-up, on an otherwise idle machine, with a throwaway program outside the repository. The analyzer supplied the diagnostics. The comment stands on a line no fix changes. The auditor's program no longer exists, so the inputs are my own and the figures compare in magnitude only.

| Fix All | Diagnostics | No reported comment | One comment | One comment, `19-auditor.md` |
|---|---|---|---|---|
| RH3002 | 400 / 1600 | 0.05 / 0.07 | 0.05 / 0.06 | 0.86 / 2.90 |
| RH5518 | 400 / 1600 | 0.02 / 0.12 | 0.02 / 0.13 | 0.71 / 9.47 |
| RH7303 | 800 / 3200 | 0.01 / 0.02 | 0.01 / 0.05 | not measured |
| RH7310 | 400 / 1600 | 0.01 / 0.02 | 0.01 / 0.02 | 1.26 / 12.34 |
| RH8205 | 400 / 1600 | 0.01 / 0.04 | 0.03 / 0.04 | 0.33 / 2.16 |

Apart from the comment, the result is the same text in both columns. When a comment is on a line the joint fix changes, the comparison per diagnostic remains, as decision 20 accepts, plus one application of the joint fix; not measured.

## Policy owners

- Which member holds the code: `StartsOutsideMember`, the only place that decides it for this fix.
- Which comment documents a declaration: `DocumentingCommentUtilities`, reused.
- Whether a fix may be offered: `ReihitsuCodeFixProviderBase`, unchanged.

## Production diff size

Run: 10 files changed, 775 insertions(+), 128 deletions(-). This round: 2 files changed, 44 insertions(+), 49 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Release build of this commit.

- `scripts/build.sh`: 0 warnings.
- `scripts/test.sh --no-build --project analyzer` (whole project, as the prompt asks): 21276 passed, 0 failed, all of `21`'s tests included.
- `scripts/test.sh --no-build --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --no-build --project cost --filter "ClassName~CommentOnChangedLineCheckCostTests|ClassName~RH5104|ClassName~RH8205"`, run alone: 22 passed, 0 failed.
- `apply-fix.sh RH5104`, LF and CRLF, on ad-hoc fixtures: `/** d */ int _a; int _b =` / `1; // c` gets no fix; `using System; namespace N` / `{ class E { } } // ns` gets one above the first line, since a namespace is no member.
- Fix All of RH3002 on a line `_a = (1); // read` beside `_a = ((1)); // read` in an interpolated string over several lines: the reported line stays, the other is corrected.

## Disputed tests or scope

- **Test gap, no dispute:** a `/** */` comment that documents nothing, in front of a wrapped statement: `/** x */ a =` / `1; // c`. It counts, and no fix is offered until it has moved. An intermediate version of this repair offered the fix here, and the RH5104 classes still passed. Checked by fixture only; one no-fix test would pin it.
- **Unchanged, for the spec checker:** the documentation of a member inside the type the comment goes above, `/// <summary>a</summary>` / `int _a; } // type end`, counts as another comment, so no fix is offered. RH5104-007 speaks of documentation "above which RH5104-010 puts the comment"; I read that as the documentation of the declaration the comment goes above, as before.

## Architecture findings

_None._

## Follow-up candidates

_None._
