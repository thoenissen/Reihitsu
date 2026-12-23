Role: spec author
Commit: 817935e
Verdict: spec written

Repair round 1, findings 1 to 3 of 11-auditor.md. The prompt carried no intended fix or hoped-for verdict. The launch context held short maintainer replies to the lead; they were not used, the answers come from 00-lead.md.

- Finding 1 (answer 7): SHARED-REGGROUP-008, RH7311-004, RH7308-004; change doc *What*, visible changes 8 and 9, a new decision, a new rejected alternative.
- Finding 2 (answer 8, decision 14): SHARED-TYPEREGION-006 is now the one statement of which declaration a region directive belongs to; SHARED-REGGROUP-007 refers to it. Change doc *What*, visible change 10, a new decision, a new rejected alternative.
- Finding 3: the exception of the nested type is named in *An excluded base list does not count*; visible change 5 shows it as an input.

## Changed requirements

- SHARED-REGGROUP-008 — A region name in or around a branch the build excludes — changed (new title): a compiled region with an excluded branch between its two directives counts too; RH7311 joins the list, RH7308 is excluded from it.
- SHARED-REGGROUP-007 — A region name the grouping rules prescribe — changed: the directive's type follows SHARED-TYPEREGION-006, so a header directive belongs to the type it is in.
- SHARED-TYPEREGION-006 — The top-level regions of a type declaration — changed: for RH7302, RH7306, RH7307, RH7308, RH7311, and RH7401–RH7412 the declaration reaches from its first token to its last one. The sentence for every other rule is unchanged.
- RH7311-004 — Two prescribed names that differ in casing are not compared — changed: names count under SHARED-REGGROUP-008 as well.
- RH7308-004 — A region whose name another rule prescribes is not checked — changed: header regions; clarified: an excluded override prescribes nothing.
- RH7302-006, RH7306-005, RH7307-003: unchanged text; they refer to the two shared requirements.

No requirement ID was added.

## Examples for the tests

| Example added | Existing test |
|---|---|
| SHARED-REGGROUP-008, `C` and `D`, compiled regions around an excluded branch (RH7302) | `C`: **missing**. `D`: covered by `OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode`, whose expected value stays right (its region encloses no excluded branch) |
| SHARED-REGGROUP-007, regions in front of `C`, in the header of `C`, in the header of nested `N` (RH7302) | in front of `C`: `RegionsOutsideTheBracesOfTheTypeAreReported`; header of `C`: same test, with the wrong expected value (below); header of `N`: **missing** |
| SHARED-TYPEREGION-006, `A` and `B` with an attribute list (RH7402) | **missing**; no test of RH7401–RH7412 has a region in a type header. The output is today's |
| RH7308-004, `Created` with the region in its header | **missing** |
| RH7308-004, `Created` with the override under `#if` and `Path` under `#else` | **missing**; the output is today's |
| RH7311-004, `C` and `D`, region `myBase` around an excluded override, and one without an excluded branch | **missing** |
| RH7311-004, `C` with the region `myBase` in its header | **missing** |
| Change doc 5, nested type excluded as a whole | covered by `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt` (its `Nested` half) |

Conditions of the requirements without an example and without a test:

- RH7306 and RH7307, SHARED-REGGROUP-008: a compiled region around an excluded branch, where both the `#region` and the `#endregion` are left out. **Missing** for both rules.
- SHARED-REGGROUP-008: the excluded branch is an `#else` or `#elif`, is empty, or lies in a member's body or a nested type inside the region; the type is an interface. **Missing**.
- RH7311-004: an exact repeat of `myBase` where a region encloses an excluded branch stays reported. **Missing**.

Existing tests whose expected value the answers change:

- `RegionsOutsideTheBracesOfTheTypeAreReported` (`RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests`): the region in the parameter list and the one in front of `: myBase` are no longer reported. The one in front of `class C(` and the one behind `}` stay reported. The test's name and summary no longer fit.

No other one was found. Checked by reading: the prescribed-name tests of RH7302, RH7306, RH7307, RH7308, and RH7311, and the header regions in `RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzerTests` (named `lower`, so they stay reported).

## Examples checked

Every new example was a fixture of its own: `scripts/compile-fixture.sh` compiles all of them, and `scripts/apply-fix.sh --diagnostics-only` ran on LF and CRLF without a parse error. The spec blocks are these files plus the markup. The changed behavior is not built, so "differs" is the change asked for.

| Example | Today's branch | Spec |
|---|---|---|
| REGGROUP-008, RH7302 | all four regions reported; RH7401 reports nothing | `fields` and `D` |
| REGGROUP-007, RH7302 | in front of `C` and header of `C` | in front of `C` and header of `N` |
| TYPEREGION-006, RH7402 | `Name` of `B` | same |
| RH7308-004, header | `Name` reported; RH7402 reports nothing | not reported |
| RH7308-004, `#if`/`#else` | `Path` | same |
| RH7311-004, excluded override | `myBase` in `C` and `D` | `D` only |
| RH7311-004, header | `MyBase` reported; RH7401 and RH7409 report nothing | not reported |
| Change doc 5, nested type | not reported | same |

`Before` in the change doc is `main`. It was not run on `main`: where the branch differs from it (the nested type of change 5, the header of `N`), it follows from RH7302-001, which had no exception there.

A compiled region and a conditional directive cannot overlap: a `#region` closed behind the `#else` or `#endif` of the branch it opens in, or a pair with an unpaired region directive in the excluded branch, fails with CS1038 or CS1027 (three fixtures). An excluded branch is therefore either wholly between the two directives or not between them.

`scripts/test.sh --project architecture`: 367 passed, 0 failed. One clause of SHARED-REGGROUP-008 ("also when the branch is empty") and this handover were added after it.

## Output questions

_None._ See the two rows under *Internal choices* that the lead has to record as following an answer.

## Internal choices

- The rule on header regions is stated in SHARED-TYPEREGION-006, for the named rules only. Alternative: state it in SHARED-REGGROUP-007, which would keep two statements of one decision.
- To record as following answer 8 and decision 14: a region between a declaration's `}` and a `;` behind it, or in front of the `;` of a type without braces, belongs to that type as well. For `partial class C : myBase { …override… } #region myBase … #endregion ;`, RH7302 reports the region before and does not after. Answer 8 names only the header, but its reason, the ownership RH7401–RH7412 use, gives this one output, and RH7311 already treats such a region as one of the type (run). Not in the change doc's list; the alternative is to ask.
- To record as following answer 7: an empty excluded branch counts, and so does one inside a member's body or a nested type in the region. The answer says "whatever the excluded code is" and names no place.
- Unchanged and not addressed by the answers: `#region` and `#endregion` are judged each by its own type (SHARED-REGGROUP-007), which matters only for a pair that crosses the start or the end of a type.

## Follow-up candidates

- **RH7309's code fix breaks a type whose region opens in its header.** Outside the run's rules, damages user code, no hit in `src/` by a text search, Scruffy not searched. Input:

  ```csharp
  interface IFoo
  {
      void N();
  }

  class B
  {
      public virtual void M()
      {
      }
  }

  class C : B, IFoo
  #region IFoo
  {
      public void N()
      {
      }

      #endregion

      #region B

      public override void M()
      {
      }

      #endregion

      #region Fields

      int _a;

      #endregion
  }
  ```

  `scripts/apply-fix.sh RH7309` ends with `invalid-result` (LF and CRLF): the fix moves the region together with the `{` of `C` behind the region `B`, so the members in front stand outside the braces. Touches SHARED-TYPEREGION-006, RH7309, SHARED-FIX-003. Withholding the fix would follow SHARED-FIX-003; whether RH7309 reports such a region at all is an output question of that issue.
- **SHARED-TYPEREGION-006 says "braces" for the rules outside this run** (RH7305, RH7305A, RH7309, and the ordering rules such as RH7110), while the shared code uses the whole declaration. Run for RH7305: a class whose method lies in a region that opens in the header is not reported, so the region counts as one of the type. Not run for RH7305A and RH7110. No damage apart from the RH7309 case above; no hit in `src/` by a text search, Scruffy not searched. Best decided together with that issue.
