Role: implementer
Commit: 7f75bec
Verdict: tests pass

Merge of `origin/main` (fd2a029) with a merge commit, parents 63ee8c1 and fd2a029. One open point under *Disputed tests or scope*.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` (the only conflict) | `main` had added `IsContentHalfWrapped` directly in front of `IsEmpty`, which the branch had removed. `IsContentHalfWrapped` stays, because RH8307 and RH8310 call it; `IsEmpty` and its helper `HasMeaningfulContent` stay removed, because nothing calls them on either side any more | RH8307-001, RH8310-001 |

No other production line is written by hand: against `origin/main`, `src` still differs by the run's 802 insertions and 164 deletions.

### Files git merged by itself
| File | Result |
|---|---|
| `sdd/specs/README.md` | the row of `element-documentation.md` with `DocumentationText`, and the row of RH8310, are both there |
| `sdd/specs/requirement-ids.txt` | RH8030-003, RH8310-001 to -006, RH8402-009 and -010 are there; sorted, no duplicate |
| `sdd/specs/shared/element-documentation.md` | `main` changed two ranges to RH8310, the branch other paragraphs; no `RH8309` range is left in the specs |
| `CostTestCategoryTests.cs` | the cost classes of both sides are in the list; the test passes |

### Meaning of the two sides together
- RH8310 and RH8307 judge layout, SHARED-DOC-010 judges text. They ask different questions of the same element (an XML comment is content for RH8310-001 and no text for SHARED-DOC-010), and both specs say so.
- `main`'s change to RH8307 only moves its check into `IsContentHalfWrapped`; the RH0001 and RH8402 changes share no code or requirement with the run.
- One place does not fit: see *Disputed tests or scope*.

## Policy owners
- `rg -n "IsContentHalfWrapped|HasMeaningfulContent|DocumentationAnalysisUtilities\.IsEmpty" src tests -g '*.cs'`: one owner of the half-wrapped shape, called by RH8307 and RH8310; no hit for the removed helpers.

## Production diff size
`git diff --shortstat origin/main -- src`: 16 files changed, 802 insertions(+), 164 deletions(-); unchanged by the merge. No new type.

## Deleted special cases
_N/A._

## Tests run
Release:
- `scripts/build.sh`: 0 warnings, 0 errors.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation|FullyQualifiedName~GeneratedCodeTests"`: 3382 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`: 36 passed, 0 failed.

`scripts/format.sh` on the resolved file: 0 formatted. The self-hosting tests did not run: the merge brings `main`'s rule page and package README in unchanged. For the run's note: leave out the failed Debug run of this role in `timing.log`; it is the scratch test below (deleted).

## Disputed tests or scope
- **RH8310 reports in a part of a partial type marked `[GeneratedCode]`.** Confirmed with a scratch test: a `<para>` whose content starts beside its start tag, in a marked part of a type with two parts, gets RH8310; in a marked type with one part it gets nothing. SHARED-DIAG-001 forbids the report. The run made its ten rules silent there; row 19 of *Decisions taken* leaves every other rule as it is, but RH8310 did not exist then. Its spec, change doc, and tests do not mention the attribute.
  Recommendation: leave it as `main` has it. RH8310 is not one of the rules the run changes, RH8307 and the other layout rules leave the same question to the compiler, and row 19 already names the repair for all rules in the base class. `squad/deferred/generated-code-attribute-partial-type-local-function.md` holds the cause and gets a sighting. Not decided or changed here.

## Architecture findings
_None._

## Follow-up candidates
_None._ The point above belongs to the existing register entry.
