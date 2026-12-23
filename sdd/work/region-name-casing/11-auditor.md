Role: auditor
Commit: 9f9104b9ebb055dd2d66a5be3a559f02229c7c65
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in my prompt. (The launch context held a two-word maintainer reply to the lead; I did not use it.)

## Scope

Head 9f9104b9ebb055dd2d66a5be3a559f02229c7c65, base dedcf3135b256798707d15ddecea0a54cc586388 (`git ls-remote origin refs/heads/main` gives the same, and it is the merge base). Full audit, first of the run. The working tree is clean, the diff is what the handovers describe, and `scripts/lane-check.sh behavior-change` confirms the lane.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | SHARED-REGGROUP-007 and -008 ("For a directive that the analyzed build compiles, the name of a base type or an interface alone MUST NOT count"); test `OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode` | FC-003, FC-020 | – | undecided output | The region is compiled and only the override inside it is excluded. RH7302 reports `#region myBase` in the build without the symbol, and its fix writes the name that RH7401 reports in the other build, so a project built both ways has no name without a diagnostic. No question of the two batches showed this case, and neither the change doc nor `00-lead.md` records it. Details below. | Ask it as an output question; the spec and the test follow the answer |
| 2 | medium | `PrescribedRegionNameUtilities.GetDirectiveType` against `RegionDirectiveUtilities.GetOwningTypeDeclaration` | FC-001, FC-015 | – | new mechanism | Two owners decide which type a region directive belongs to, with different spans. When a region opens in the header of the type, RH7402 accepts it as the region `Event` of the type while RH7308 calls the name not prescribed and reports the override in it. Details below. | One owner for the decision, or a refusal of header regions that all the rules share; see *Architecture findings* |
| 3 | low | Change doc, *An excluded base list does not count*, first sentence | – (documentation) | – | PR-introduced | It says a region named after its base type stays reported when `#if` excludes the whole type declaration. For a type nested in a compiled type that has the base type of that name, it is left out (SHARED-REGGROUP-008, second paragraph; decision 12; the `Nested` half of `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt`). 10-spec-checker.md noted it without counting it. | Name the nested case in that decision |

### Finding 1: the input

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class C : myBase
{
    #region myBase

#if FEATURE
    public override void M()
    {
    }
#endif

    #endregion // myBase
}
```

Run with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF; the build with the symbol is the same file under `#define FEATURE`:

| Region name | Without `FEATURE` | With `FEATURE` |
|---|---|---|
| `myBase` | RH7302 reports the `#region` | nothing |
| `MyBase` | nothing | RH7401 reports `M` |

Why it is not resolved:

- Answer 3 leaves such names out so that a project built both ways has a name without a diagnostic. That reason fits this input word for word, but the answer's words cover only a region *in* the excluded branch.
- Answer 6 accepts the cost for an excluded type declaration or base list only. Here both are compiled.
- For "reported" speak SHARED-DIAG-008 (excluded code counts as absent) and answer 4 (a type that overrides nothing stays reported). The same two would have given "reported" for the case of answer 3, where the maintainer decided the other way, so they do not settle this one.
- The change doc rejects leaving out every base type name in compiled code, but gives as its reason that no rule asks for the name. In this project one does.

The output is the same as on `main`. What is undecided is whether it should stay, and the new test pins it.

The class, by region, override, and base list (compiled or excluded):

| Region | Override | Base list | Result | Decided by |
|---|---|---|---|---|
| compiled | compiled | compiled | left out | issue, answer 4 |
| compiled | excluded | compiled | **reported** | **nothing** |
| compiled | excluded | excluded | reported | answer 6 |
| excluded | compiled | compiled | left out | issue, answer 4 |
| excluded | excluded | compiled | left out | answer 3 |
| excluded | excluded | excluded | reported | answer 6 |

Members of the undecided row that I ran, each reported without the symbol and silent with it:

- RH7302 with `myBase`, RH7306 with `Implementation`, RH7307 with `Member` (both directives for the last two; the build with the symbol was not run for RH7306).
- RH7311: `#region MyBase` with a compiled implementation, `#region myBase` with the excluded override. The second region is reported.
- RH7308: `#region Event` that holds the override under `#if` and a `new` property under `#else`. The property is reported. Here another layout is clean, because the `#else` member can lie in another region.

### Finding 2: the input

```csharp
abstract class Event
{
    public abstract string Name { get; }
}

class Created : Event
#region Event
{
    public override string Name => "";

    #endregion // Event
}
```

RH7402 reports nothing, so it accepts the region. RH7308 reports `Name`: "The standard region 'Event' should contain only event declarations." Without the region, RH7402 asks for `Event`.

`RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer` uses both owners in one verdict: it finds the region through `GetTypeRegions` (the declaration's span) and then asks `IsPrescribed` (the declaration's braces). The new loop follows the text of SHARED-REGGROUP-007 and SHARED-TYPEREGION-006, which both say "braces"; the older helper does not. 05-implementer.md names the difference in span but not its effect.

The class, by the place where the region opens (it closes in the body), run for RH7402 and RH7308 on a class with a primary constructor:

- Fails: between a modifier and `class`; in the parameter list; in front of `:`; behind `:`; in front of `where`; in front of `{`.
- Holds: in front of the declaration (both owners say outside); behind `{` (both say inside).

The same mismatch was run in front of `{` for two more pairs: RH7302 reports `#region myBase`, which RH7401 accepts; RH7311 reports `myBase` next to a required `MyBase`, which RH7409 accepts. The shape is rare and a clean layout exists (open the region behind `{`), hence medium. No diagnostic is new against `main`: these regions were reported before.

`RegionsOutsideTheBracesOfTheTypeAreReported` pins the brace rule for RH7302, so a repair that takes the older helper's span changes that test. The owner has to check whether the changed output follows answers 1 and 4 or is a question.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Type a directive belongs to (`GetDirectiveType`) | between `{` and `}` of the innermost declaration | `RegionDirectiveUtilities.GetOwningTypeDeclaration`: first token to `}` | no, for the header | finding 2 |
| Member prescribes a name (`IsCheckedByGroupingRule`) | methods, properties, and indexers by declaring syntax; every event | `GetExpectedRegionNames` of RH7401-RH7404 and RH7409-RH7412 | yes; accessors, operators, finalizers, positional properties, and synthesized members are out on both sides | ok |
| Kind of type (`CollectPrescribedNames`: class, struct) | type symbol | syntax kinds in `MembersShouldBeGroupedByRegionsAnalyzerBase.Initialize` | yes; records, record structs, and unions are classes or structs, and interfaces, enums, and extension blocks are out | ok |
| Name matches | ordinal, trimmed description, simple name | `HasMatchingRegion` | yes | ok |
| Name in an excluded branch (`IsActive == false`) | the directive | `IsActive: true` in RH7311 | yes; the boundary to a compiled region is finding 1 | ok |
| Pairs in RH7311 | every earlier region of the group, in one pass | RH7311-004, pair by pair | yes; derived for each combination of prescribed and exact repeat, and six orders are tested | ok |
| Which regions the formatter rewrites | every paired directive | unchanged | yes | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Names of the types a type's overrides come from | `OverrideMemberUtilities.GetOverrideRegionNames`, both overloads; the private walk of the RH7405-RH7408 base is gone | one owner |
| Interfaces a member implements | `InterfaceImplementationUtilities.GetInterfaceRegionNames` | one owner |
| Which names are prescribed | `PrescribedRegionNameUtilities` | one owner |
| Name of any base type or interface | `RegionCategoryUtilities.GetRegionCategory`, shared with RH7309 | one owner |
| Type a region directive belongs to | `RegionDirectiveUtilities.GetOwningTypeDeclaration`, `PrescribedRegionNameUtilities.GetDirectiveType` | two owners, finding 2 |
| Capital letter of a region name | RH7302 analyzer and its code fix; none left in `Reihitsu.Formatter` | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7302 `...PrescribedNameTests`, except the next two rows | which names are prescribed, by source, place, kind of type, and branch | an extra or a missing diagnostic at a marked span | `Verify`, exact spans | adequate |
| `OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode` | the region stays reported | no diagnostic | `Verify` | strong enough, but its expected value is undecided: finding 1 |
| `RegionsOutsideTheBracesOfTheTypeAreReported` | header regions are outside | no diagnostic | `Verify` | its header regions hold no member, so it does not show the disagreement of finding 2 |
| RH7302 `CodeFixAndFixAllLeaveAPrescribedNameUnchanged` | the fix changes only the other names | a changed `myBase` | exact text, Fix All | adequate |
| RH7306 and RH7307 additions | both directives are judged, each on its own text | a diagnostic on either directive | `Verify`, `VerifyNoCodeFixIsOffered` | adequate |
| RH7308 additions | innermost region, exact name, every member in it | a diagnostic on a member | `Verify` | adequate |
| RH7311 additions | pair by pair | a wrong region among three | `Verify`, six rows | adequate |
| RH7405 additions | the shared walk keeps the rule's diagnostics | a lost or an extra diagnostic | `Verify` | adequate |
| `RegionNameAnalysisCostTests`, RH7302 | members are collected once per type | time grows with regions times members | `AnalysisCostVerifier` | adequate; in a clone without the cache it failed with a ratio of 52.8 per analysis |
| `RegionNameAnalysisCostTests`, RH7311 | regions are compared in linear time | time grows with pairs | `AnalysisCostVerifier` | adequate by reading; not run against a slower version |
| Formatter tests | the description is kept, `#endregion` repeats it | any changed character | exact text; the spec examples through `AssertRuleResult` (LF, CRLF, second pass) | adequate |

Expected values of visible output: apart from finding 1, each follows the issue's recorded decision, answers 1 to 6, or a decision recorded under them (4, 8, 9, 10, 12). The README row of RH7302 follows from the formatter decision. No rule page changes.

## Failure classes dismissed

- FC-002: the qualifiers of SHARED-REGGROUP-007 and -008 (a member a grouping rule checks, braces, excluded branch) are explicit conditions.
- FC-004, FC-005, FC-019, FC-021, FC-022: no token or trivia is moved, joined, or dropped. The formatter change only stops replacing one character of a description.
- FC-006, FC-018, FC-025, FC-026, FC-027, FC-029, FC-036, FC-045: no code is rewritten or renamed, no list position is picked, and no expression type is read.
- FC-007, FC-008, FC-009, FC-030: no code fix changes. A withheld RH7306 fix for a prescribed partner is tested.
- FC-010, FC-011, FC-012: one rewrite was removed and no phase depends on it; second passes are covered by `AssertRuleResult`.
- FC-013, FC-014: RH7302 judges content, which SHARED-DIAG-010 leaves out.
- FC-016: every rule that reads a region's name was compared with the skeptic's table; the list of five is complete and was confirmed in answer 1.
- FC-023: `@event` is tested. FC-024: `partial` types and explicit implementations are tested; I also ran a `partial` method and a member that only the base class declares.
- FC-028: the node-level entry points skip the region phase, unchanged (FMT-PIPE-028).
- FC-031: the changed summaries and remarks describe the new code.
- FC-032, FC-033, FC-034, FC-035: test runs follow the last compiled change, the issue's inputs are tested as written, and 04 states that no patched code was run.
- FC-037: the diff is not claimed to be text only.
- FC-038 to FC-043: no shape is declared unsupported.
- FC-044: the check reads symbols of the analyzed build and models no other build.
- FC-046: names are collected once per type and only for a name that would be reported (RH7311: for names that repeat ignoring case).

Extension blocks, delegates, namespaces, and a type without braces were run with RH7302: no analyzer failure.

## Architecture findings

**Which type a region directive belongs to** (finding 2). Components: `RegionDirectiveUtilities.GetOwningTypeDeclaration` in `Reihitsu.Core`, used by the grouping rules, RH7308, RH7309, and RH7311, and the new `PrescribedRegionNameUtilities.GetDirectiveType`. Input that shows them disagreeing: `Created` above. The rule is also stated in two specs, SHARED-TYPEREGION-006 and SHARED-REGGROUP-007, both with "braces". The code runs only in an analyzer's analysis for the new class, but the older helper is also used by code fixes such as RH7309's, so changing its span reaches rules outside this run.

## Hints

- `# region myBase` is not reported when the name is prescribed (tested), while `# region Fields` still is; 02-skeptic.md names the open issue for that.

## Follow-up candidates

_None._ The older helper's span is part of finding 2; the candidate of 02-skeptic.md is already in `00-lead.md`.
