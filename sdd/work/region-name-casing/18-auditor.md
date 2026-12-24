Role: auditor
Commit: 1b2797317917342a95d3f66b83b5575929359fc2
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in my prompt. (The launch context held short maintainer replies to the lead; I did not use them.)

## Scope

Repair round 1, delta against 9f9104b9ebb055dd2d66a5be3a559f02229c7c65. Head 1b2797317917342a95d3f66b83b5575929359fc2; `git ls-remote origin refs/heads/main` gives 2ad336e23ba83049e94fafbe83ddb0c38e549046, which is the merge base (merged in 817935e, no conflict resolution in it). The working tree is clean, the delta 817935e..HEAD is what 12 to 17 describe, and `scripts/lane-check.sh behavior-change` confirms the lane.

The scope did not grow: the round changes two production files (`PrescribedRegionNameUtilities`, `RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer`), and the spec changes are the ones answers 7 and 8 and decisions 14 to 16 call for. No confirmed defect in production code; both findings are about tests.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Decided by answer 7. Its input is silent without and with `FEATURE`: `myBase` (RH7302, RH7401), `Implementation` (RH7306), `Member` (RH7307), and the pair `MyBase`/`myBase` (RH7311, RH7409); LF and CRLF. RH7308 stays as answer 7 says |
| 2 | closed | One owner is left. RH7402 and RH7308 agree at every place the class lists (between a modifier and `class`, in the parameter list, in front of and behind `:`, in front of `where`, in front of `{`), and also behind an attribute list and for a record: both accept the region. In front of the declaration both put it outside (RH7402 reports). LF and CRLF |
| 3 | closed | *An excluded base list does not count* names the nested type, and visible change 5 shows it |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | `RH7305...AnalyzerTests.RegionThatOpensInTheHeaderOrganizesTheType`, `RH7309...AnalyzerTests.RegionThatOpensInTheHeaderIsComparedWithTheRegionsOfTheType` (both new in this round) | – (check 10) | – | undecided output | Both tests pin a diagnostic result that contradicts SHARED-TYPEREGION-006 as it holds for RH7305 and RH7309, and that no maintainer answer covers. Details below | Remove the two tests; the open question stays in the follow-up candidate. Keeping them needs an answer first |
| 5 | medium | `RegionNameAnalysisCostTests.ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime`, through `AnalysisCostVerifier.AssertAnalysisGrowsLinearlyAsync` | FC-017, FC-046 | – | PR-introduced | The test says it fails when the time grows with the sum of the lengths of the regions. It stays green then, because the measured part never collects the positions. Details below | Measure an analysis whose syntax tree has not been analyzed before, or guard the collection in another way |

### Finding 4

Input of the RH7305 test, which expects no diagnostic (and gets none, LF and CRLF):

```csharp
class C
#region Methods
{
    public void M()
    {
    }

    #endregion
}
```

- SHARED-TYPEREGION-006, for every rule outside the list the run added: "A region MUST belong to the innermost class, ... declaration whose braces enclose it", and top-level regions lie inside the braces. That sentence is unchanged. The region opens in front of `{`, so by it `M` lies in no top-level region of `C`, and RH7305 (SHARED-TYPEREGION-003) would report `C`.
- In the RH7309 test, the region `IFoo` opens in front of `{`. By the same sentence it is no region of `C`, so `#region Fields` would have nothing to be compared with, and the test expects a report on it.
- Answer 8 lists RH7302, RH7306, RH7307, RH7308, and RH7311, and names RH7401-RH7412 as the present state. RH7305 and RH7309 are in neither list, and `00-lead.md` records no decision that lets them follow the answer. Decision 14 keeps the span of the helper; it is internal and does not decide the output of these rules.
- The code is as on `main`, and `00-lead.md` holds the mismatch as a follow-up candidate, so the output itself is not this run's defect. The new tests are: they fix one side of an open question, without a requirement tag, and a later fix in line with the spec would break them. 13 and 17 both name the contradiction.
- Nothing is lost without them: the span of `RegionDirectiveUtilities.GetOwningTypeDeclaration` is pinned by the tagged header tests of RH7402 and RH7405.

Members of the class (tests of the round on a header or trailing region): RH7302, RH7306, RH7307, RH7308, RH7311, RH7402, and RH7405 hold, decided by answer 8, decision 15, or the unchanged behavior the answer names. Only RH7305 and RH7309 fail.

### Finding 5

`PrescribedRegionNameUtilities` keeps the collected positions in a table keyed by the syntax tree. `AssertAnalysisGrowsLinearlyAsync` parses each input once, analyzes it once to count the diagnostics, and then measures repeated analyses of the same tree. The count fills the table, so `GetDirectivesAroundExcludedBranches` runs outside the measured time.

Run in a clone outside the repository, in Debug, with the table kept and the binary search replaced by a walk over the trivia of each region (cost: the sum of the lengths, 64 times as much for the large nested input):

| | Head | With the walk |
|---|---|---|
| Result of the nested test | passed | passed |
| Duration of the nested test | 1 s | 14 s |
| Ratios per analysis (bound 20) | 6.2 to 7.5 | 6.8 to 7.5 |

The class, by the regression each new cost test can see:

- `ManyRegionsAroundAnExcludedBranchAreAnalyzedInLinearTime`, `ManyRegionsAroundAnExcludedBranchAreComparedInLinearTime`: a collection per region instead of per tree is seen. With the table removed, the filtered run did not finish within 9 minutes, against about 12 s. Their summaries claim only that, so they hold.
- `ManyNestedRegionsAroundOneExcludedBranchAreAnalyzedInLinearTime`: fails, as above.
- The two older tests rest on the table of names keyed by the type symbol, not by the tree; not part of the class.

The code itself is linear: one walk, one pairing, one binary search per pair.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Type a directive belongs to (`GetDirectiveType`) | first to last token of the innermost declaration | `GetTypeRegions`, which calls the same `GetOwningTypeDeclaration` | same owner | ok |
| Region encloses an excluded branch (`GetDirectivesAroundExcludedBranches`) | start of the `#region` to start of the `#endregion` | pairing of `GetRegionPairs`, used by RH7301 and RH7304 | same owner; a branch counts by its opening directive, so an empty branch and `#elif`/`#else` count, and an `#endif` behind the region does not matter because such a pair does not compile | ok |
| Excluded branch (`BranchTaken: false`) | `#if`, `#elif`, `#else` | the compiler's own result | read, not modelled (FC-044) | ok |
| Name in or around an excluded branch | every base type and interface of the directive's type | RH7309's category (`GetRegionCategory`) | same helper | ok |
| Which rules use which predicate | RH7302, RH7306, RH7307, RH7311: `IsPrescribedInAnyBranch`; RH7308: `IsPrescribed` | SHARED-REGGROUP-008, answer 7 | yes | ok |
| Pairs in RH7311 | each region judged on its own directive | RH7311-004 | yes; an exact repeat is reported first | ok |

Also run with RH7306: a region in a parameter list, between two members with a documentation comment, in the header of a delegate, in the header of an extension block, around a whole file's end, and a pair that opens in a nested type's header and closes behind that type. Each directive is judged by its own type, as SHARED-REGGROUP-007 states; no analyzer failure.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Type a region directive belongs to | `RegionDirectiveUtilities.GetOwningTypeDeclaration`; `PrescribedRegionNameUtilities` and the RH7309 fix call it | one owner |
| Pairing of region directives | `RegionDirectiveUtilities.GetRegionPairs` | one owner |
| Whether a branch is excluded | `PrescribedRegionNameUtilities` is the only reader of `BranchTaken` | one owner |

The other policies are as in 11-auditor.md; their code did not change.

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7302: header, `;`, in front of and behind the type | the type a region belongs to | a missing or an extra diagnostic at a marked span | `Verify` | adequate |
| RH7302: compiled region around an excluded branch (12 kinds, 4 counterparts, next to or around the branch, other names and types, compiled build) | both sides of SHARED-REGGROUP-008 | same | `Verify`, `VerifyWithPreprocessorSymbols` | adequate |
| RH7306, RH7307 additions | both directives, each on its own text and type | a diagnostic on either directive | `Verify` | adequate |
| RH7308 additions | header region is judged by its type; an excluded override prescribes nothing | `Name` reported, `_a` or `Path` not | `Verify` | adequate |
| RH7311 additions | pair by pair, each region on its own | a wrong region | `Verify` | adequate |
| RH7402, RH7405 header tests | the shared helper's span stays | a changed diagnostic | `Verify` | adequate |
| RH7305, RH7309 header tests | today's output | a changed diagnostic | `Verify` | strong enough, expected value undecided: finding 4 |
| Cost tests, many regions (RH7302, RH7311) | one collection per tree | ratio above 20 | `AnalysisCostVerifier` | adequate |
| Cost test, nested regions | time not proportional to the sum of the lengths | ratio above 20 | `AnalysisCostVerifier` | too weak: finding 5 |

Expected values of visible output: finding 4 apart, each follows answer 7 or 8 or decision 15, 16, or 17, and the change doc shows the changes. No rule page changes.

## Failure classes dismissed

The dismissals of 11-auditor.md stand for the unchanged code. For the delta:

- FC-001, FC-002, FC-015: see *Guard scope* and *Policy ownership*; the second owner is gone.
- FC-003, FC-020: both sides of the new condition are tested, with every kind of branch and an empty one.
- FC-004 to FC-012, FC-018, FC-019, FC-021, FC-022, FC-025 to FC-030, FC-036, FC-045: no code fix or formatter code changes in the round. I ran the fixes of RH7302 and RH7306 on regions around an excluded branch: RH7302 converges and leaves the prescribed name alone; RH7306 withholds the fix where a partner is only the suffix.
- FC-013, FC-014: content of a name, which SHARED-DIAG-010 leaves out.
- FC-016: RH7302, RH7306, RH7307, RH7308, and RH7311 all go through the changed utility.
- FC-023, FC-024: the name comparison is unchanged; a `partial` type without braces is tested.
- FC-031: the changed summaries and comments describe the new code.
- FC-032: the cleaner's and the spec checker's runs follow the last compiled change and the merge.
- FC-033 to FC-035: the inputs of findings 1 and 2 are tested in their shape, and 13 states that no patched code was run.
- FC-037: the diff is not claimed to be text only.
- FC-038 to FC-043: no shape is declared unsupported.
- FC-044: the compiler's result is read; no other build is modelled.
- FC-046: the production code is linear (finding 5 is about the test).

## Architecture findings

_None._ The one of the first audit is resolved: one owner decides which type a region directive belongs to. SHARED-TYPEREGION-006 still states two spans, one for the listed rules and one for the rest, while the code has one; that mismatch is on `main` too and is in `00-lead.md` as a follow-up candidate.

## Hints

_None._

## Follow-up candidates

_None._ The ones in `00-lead.md` cover what I met.
