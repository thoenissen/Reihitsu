Role: auditor
Commit: 92dc676b2427873bf06347e5bd094d062677879d
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against d9340d25d44c9e392e78a344a19b83d6d7489559, at full depth. Head 92dc676b2427873bf06347e5bd094d062677879d, tree clean; `origin/main` 5a93487e0556d8d669a7e8ad66ca5cd949fdabec is merged. The scope did not grow beyond decisions 11 to 13.

One finding, a missing test. No defect was found in the shipped behavior.

What was run, on throwaway programs outside the repository that load the Release assemblies of the head and of d9340d2:

| Check | Head | d9340d2 |
|---|---|---|
| **Corpus sweep, Fix All included.** Sources from the test corpus with random uncompiled blocks (openings, nested `#if` groups, tabs, trailing whitespace; LF, CRLF, mixed), every analyzer, each offered fix, and the document Fix All of its rule. 13,776 samples, 119,466 single fixes, 61,446 Fix Alls of 233 rules | 0 kept lines changed | not run |
| **Rename sweep.** RH2001, RH4002, RH4103, RH4106, RH4107, RH4111, RH4114 with and without a name that forces a qualified reference, one or several documents, one or two projects; single fixes and Fix All for document, project, and solution. 200 samples, all compile | 2,781 single fixes and 3,873 Fix Alls: 0 kept lines changed, 0 compile errors | kept lines changed, 1,630 records |
| **Precision of the withholding**, same samples | the 484 fixes withheld in addition are exactly the 484 that changed a kept line on d9340d2; the 2,781 others stay offered | – |
| **Kept trivia put back.** `KeptParts.ToValues` and `FromValues` over 25,107 trivia lists | same kind, text, and active state every time | – |
| **Layout-only fixes without an opening** (RH5110, RH5404, and the other rules on that mode), 5,905 fixes | 18 differ from d9340d2, all from how an `#endregion` line is put back; the seven viewed follow FMT-PIPE-035 and FMT-CLEAN-011 (the line moves with its part, and the end of a region line stays) | – |

### Cost of the casing Fix All

Unmeasured in handover 13. RH4103, one run each, nothing else running, seconds:

| Shape | n | d9340d2 | Head |
|---|---|---|---|
| no kept line, one document | 50 / 100 | 1.3 / 3.1 | 1.5 / 3.4 |
| one kept line, one document | 50 / 100 | 1.7 / 3.4 | 3.5 / 4.2 |
| a kept line per class, one document | 50 / 100 | 1.8 / 3.9 | 4.0 / 5.9 |
| a document per class, each with a kept line, solution scope | 100 / 200 | 4.5 / 5.0 | 5.4 / 9.0 |
| the same, every reference qualified | 100 / 200 | 4.6 / 5.4 | 7.7 / 12.0 |
| 50 classes, plus 400 other documents, one with a kept line | 50 | 2.9 | 3.4 |

The Fix All takes up to about 2.7 times as long where a document keeps such lines, and grows no faster than before. Without such lines the difference is within the noise. A single fix does not get slower. The RH2001 Fix All of 100 properties: 3.2 before, 5.0 after. No FC-046 finding.

### Findings of handover 10

| # | Status | Evidence |
|---|---|---|
| 1 | closed | the rename sweep: single and Fix All, own and other documents, two projects |
| 2 | closed | the corpus sweep and the put-back check; RH5110, RH5303, RH5304, RH5305, RH5308, RH5403, RH5404, and RH5417 all ran with fixes and Fix All |
| 3 | closed | registering 8,000 tabs without an opening: 25.3 s on d9340d2, 0.9 s on the head |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs`, `GetDirectivesInFront`, the arms for `#elif`, `#else`, and `#endif`; `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests.cs` | FC-017, FC-020 | – | PR-introduced | No test pins these three arms, see *Finding 4*. The code is correct; without the arms, kept lines are rewritten and the tests stay green | Add a nested `#if` group with whitespace at the end of its lines to the kept block of the layout-only test, or as a test of its own |

### Finding 4

The kept blocks of the new tests hold `#region`, `#pragma`, and `#endregion`, never a nested `#if` group. With the three arms removed in a throwaway copy, all 14,977 formatter tests pass, and so do the 2,296 analyzer tests of RH5110, RH530x, RH5403, RH5404, RH5417, and `KeptDirectiveLine`. The same copy then changes kept lines (`·` is a space):

```csharp
class C<T> where T : class
{
    int _a;
#if NEVER
    string s = @"
  #if FOO···
  #elif BAR···
  #else···
  #endif···
";
#endif
    void M()
    {
    }
}
```

`scripts/apply-fix.sh RH5110`: the head leaves the four lines as written. Without the arms, `#elif`, `#else`, and `#endif` lose their three spaces, which changes the string in the build that defines `NEVER`.

| Directive put back | Pinned by a test |
|---|---|
| inactive `#region`, `#pragma`, `#endregion`; active `#endregion` | yes |
| inactive `#if` | same path as `#pragma` |
| inactive `#elif`, `#else`, `#endif` | no |
| active `#elif`, `#else`, `#endif` | no; without the arms, 11,718 layout-only fixes without an opening gave the same output, so nothing visible is known to depend on it |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A rename is withheld (`ChangesKeptDirectiveAsync`) | the whole line of every inactive directive, in every changed document that keeps them, in the solution after the code action's own processing | SHARED-FIX-018; the formatter's kept lines | same | ok |
| The Fix All applies a rename once more (`MayChangeKeptLineAsync`) | a comment of SHARED-FIX-017 in the document, or any document of the solution that keeps lines | the documents a rename can change | wider, costs time only | ok |
| RH2001 applies its fix for the check | the documents that declare a part of the type | the documents the rename of a private property changes | same | ok |
| A directive is put back as inactive | the kept flag of that trivia | `IsInactiveDirective` on the original | same, 25,107 lists | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A document keeps its inactive directives | `LineEndingUtilities.KeepsDisabledText`; the code fixes read it through `KeepsInactiveDirectives` | one owner |
| A result changes a kept line | `ReihitsuCodeFixProviderBase.ChangesKeptDirectiveAsync`, called by the only two users of `Renamer` | one owner |
| Kept trivia put back | `KeptParts.FromValues` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The `NoFixIsOffered…` and `FixIsOffered…` tests of RH2001 and the RH4xxx rules | withheld exactly where the result changes a kept line | an offered or a missing fix | `VerifyNoCodeFixIsOffered`, exact text; LF and CRLF | ok; three LF-only cases, for the reason handover 12 gives |
| `FixAll…` of RH4002, RH4107, RH2001 | a withheld fix stays out, the others apply, a group is skipped | a changed line, a renamed member | exact batch output | ok |
| `ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests` | kept lines in a part stay | any changed character | exact text, two passes, LF and CRLF | finding 4 |
| Kept-line tests of RH5110, RH5303, RH5304, RH5305, RH5308, RH5403, RH5404, RH5417 | the same through the fixes | any changed character | exact text; I read those of RH5110, RH5303, RH5304, RH5305, and RH5308 | ok for the directives they hold |
| `FixForManyTabsBehindKeptDirectiveLinesIsRegisteredInLinearTime` | registration is linear | growth above the bound | `LinearCostVerifier`, opening at the end of the file | ok |

Check 10: each changed expected value follows from the maintainer's answers, from SHARED-FIX-018 and SHARED-FIX-003, or from FMT-PIPE-035 and FMT-CLEAN-011, both as they decided it before the repair. No undecided visible output.

## Failure classes dismissed

- FC-001, FC-002, FC-005, FC-044: the guard reads the computed result and matched it in the rename sweep; nothing models the Renamer.
- FC-003, FC-034: both sides of the opening and of the qualification are tested, on the audited shapes.
- FC-004, FC-006, FC-022: no kept line changed and no rename result failed to compile in the sweeps.
- FC-007, FC-009, FC-010, FC-012: the repair adds no rewrite; the layout-only tests run two passes. The fixes that made no progress do the same on d9340d2 (*Follow-up candidates*).
- FC-008, FC-018, FC-036: renames go through the Renamer as before; Fix All was swept.
- FC-011, FC-013, FC-014, FC-045: no new loop, rule, or converted type.
- FC-015: one owner per policy.
- FC-016: every caller of `Renamer` asks the check; the put-back is one shared helper.
- FC-019, FC-021, FC-023 to FC-030: the repair joins no gap and decides on no name, member kind, or node entry point.
- FC-031: the changed summaries and comments describe the new code; no `TODO`, no tracker number.
- FC-032, FC-037: process classes; the Release build of the head was used.
- FC-033, FC-035: exact text under both line endings; the values come from the specs.
- FC-038 to FC-043: no unsupported shape is declared or changed.
- FC-046: measured above.

## Architecture findings

_None._

## Hints

- The change doc says "In a file without such an opening, nothing changes." The adjacent fix of decision 12 does change such a file: a layout-only fix now moves an `#endregion` line with its part and keeps the whitespace at its end. FMT-PIPE-035 and FMT-CLEAN-011 already demanded that, so it is no new decision. The pull request should name it, as decision 12 says.

## Follow-up candidates

Both occur on d9340d2 as well; whether `main` does the same was not run. Neither damages user code; no corpus hit known, not searched. Structural cause: not traced.

- The RH5307 fix is offered but does not remove its diagnostic for an index list over two lines that holds an attributed local function on one line: `this[xs.Count(z => { [Obsolete] bool F() => true; return F(); }),` with `2]` on the next line (`scripts/apply-fix.sh`: `no-progress`).
- The RH5304 fix does the same for a nested initializer with an `#if` group between the member name and its `=`.
