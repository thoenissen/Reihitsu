Role: spec author
Commit: c2dc184537dbd30c04450dab816559435e9ac8b7
Verdict: spec written

Repair round on `00-lead.md`, *Decisions taken* 12 and 13, and `06-implementer.md`, *Disputed tests or scope*. My prompt carried those decisions and no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- SHARED-EMPTY-009 — No fix where the removal puts the containing declaration's closing brace at the start of a line — added (decision 12). It is stated by its cause: the token behind the semicolon on the semicolon's line is the closing brace of the type or namespace that contains the declaration, and the semicolon's text removal (SHARED-EMPTY-006, *The semicolon's text*) puts that brace at the start of a line, behind a comment or directive of the gap that ends its line. There is a negative example and an example of the other side: a closing brace that already starts its own line keeps the fix. The ledger is updated.
- SHARED-EMPTY-005 — clarified: it names SHARED-EMPTY-009 among the withholdings.
- SHARED-EMPTY-006 — clarified: the intro's list of withholdings includes SHARED-EMPTY-009, and the *Behind the semicolon* bullet ends with a sentence that hands the closing-brace case to SHARED-EMPTY-009.
- RH5412, RH5413, RH5414, RH5415, RH5416, RH5418 — the intro names SHARED-EMPTY-009 and `Uses` gains it.
- FMT-STRUCT-018 / FMT-STRUCT-031 Why (`formatter/structural-transforms.md`, line 920) names SHARED-EMPTY-009 as a further exception for the fix, and `Uses` gains SHARED-EMPTY-009. The formatter does not change.
- Change doc `sdd/changes/2026-12/empty-type-trivia-semicolon.md` (Accepted) has these changes: SHARED-EMPTY-009 under *Affected requirements*; the withheld list in *What*; `namespace N { class T … } // note⏎    ; }` added to the negative block of *Visible output changes*; a decision section (not a maintainer answer, rare class); and a rejected alternative ("indent the closing brace one level out").
- Decision 13 is **not carried out**. I added `EmptyTypeDeclarationSemicolonAnalysisUtilities` to the *Code owners* row of `formatter/structural-transforms.md`, and `scripts/test.sh --project architecture` then failed `EveryTypeIsCodeOwnerOfAtMostOneSpec`: the type is already a code owner of `shared/empty-type-declarations.md`. I reverted the edit. See *Internal choices* 1.

No rule page changes, because this is a withheld fix in a corner case.

## Examples for the tests

- SHARED-EMPTY-009, the negative block. **Pin this example** (RH5412, LF and CRLF, parsed without `X`):

```csharp
namespace N
{
    class {|RH5412:A|}
    {
    } // note
    ; }

class O
{
    class {|RH5412:B|}
    {
    } /* note */
    ; }

class T
{
    class {|RH5412:C|}
    {
    }
#if X
#endif
    ; }
```

  The block is reported, and no code fix is offered. Decision 12's input is A. B and C are the same cause behind a delimited comment and behind a directive. They may be one test per cell, following "many small tests".
- SHARED-EMPTY-009, the other side: `namespace N⏎{⏎    class A⏎    {⏎    } // note⏎    ;⏎}` gives `namespace N⏎{⏎    class A; // note⏎}`. The SHARED-EMPTY-006 namespace examples (`; class E;`, `; // tail`) are further cells on that side, and they are already tested.

`scripts/test.sh --project architecture` gives 281 passed and 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for SHARED-EMPTY-009 only, because no test covers it yet.

## Examples checked

The fixtures are in `/tmp/sa2066d`, outside the repository. Each input was checked with its markup stripped, because `apply-fix.sh` reports `parse-error` on `{|…|}` markup.

- SHARED-EMPTY-009 negative block (`c1/n9.cs`):
  - `scripts/compile-fixture.sh --lang-version 12`: compiles.
  - `scripts/apply-fix.sh --diagnostics-only RH5412`: 3 diagnostics on A, B, and C (LF and CRLF).
  - `scripts/apply-fix.sh RH5412` on HEAD c2dc184: `fixed`, and every enclosing `}` lands in the declaration's column (`    class A; // note⏎    }`). This confirms the defect decision 12 names, and it is the "Before" the test will turn red against.
  - `scripts/format.sh` twice on a copy: stable. It converts all three, with the closing brace one level out (`    class A; // note⏎}`), as the Why says.
- SHARED-EMPTY-009 other side (`c2/p9.cs`, output `c3/p9.cs`):
  - Both compile.
  - The input reports 1 diagnostic, and the output reports none.
  - `apply-fix.sh RH5412` on HEAD gives exactly the spec output (LF and CRLF).
- Change doc negative block (`cd/neg.cs`, which adds `namespace N { class T … ; }`):
  - It compiles.
  - It reports 4 diagnostics, on M, A, Q, and T.

## Output questions

_None._ Decision 12 withholds a fix for a rare class. The output equals `main`.

## Internal choices

1. **Decision 13 cannot be carried out as stated.** `EveryTypeIsCodeOwnerOfAtMostOneSpec` allows a type to own only one spec, and `EmptyTypeDeclarationSemicolonAnalysisUtilities` already owns SHARED-EMPTY. The two ways out:
   - (a) Recommended: leave the row as it is. `DeclarationClosingBraceSemicolonRemovalTransform` still owns FMT-STRUCT-031 and calls the Core statement, so the code owner reaches the rule.
   - (b) Move the removal into a Core type of its own that `formatter/structural-transforms.md` owns. That is a production change for the implementer, and FC-015's single statement holds either way.
2. **Decision 12 is its own requirement (SHARED-EMPTY-009), not a clause of SHARED-EMPTY-007.** The cause is different: layout of the containing scope, not a build that reads the gap differently. This follows the precedent of SHARED-EMPTY-008. The alternative was a negative example under SHARED-EMPTY-007 or SHARED-EMPTY-006, with the withholding sentence inside that requirement.
3. **The condition is "the removal puts the brace at the start of a line".** It is not "a closing brace follows the semicolon". `} /* note */; }`, all on one line, keeps the brace behind what precedes it, so SHARED-EMPTY-009 does not withhold it, and SHARED-EMPTY-006's "Otherwise it stays behind what precedes it" decides it. Decision 12 named only the line-start case.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
