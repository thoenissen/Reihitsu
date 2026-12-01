Role: auditor
Commit: b6b1b31b1c06f28441c36b9e401b693cfacc0fa4
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta of round 1 against `3a00962` (audit `08-auditor.md`), thoenissen/Reihitsu#2024, lane bug fix.

- Head: `b6b1b31b1c06f28441c36b9e401b693cfacc0fa4`. The checkout is at the head, and the tree is clean.
- Base: `origin/main` is `e66029077294b23e701eaccc2a891546378ef5d1`, and the head contains it (`merge-base --is-ancestor`).
- The repair diff matches `09-test-implementer.md` and `10-cleaner.md`, and lead decisions 10–12:
  - `src/Reihitsu.Core/SyntaxNodeUtilities.cs`: two `<summary>` lines, doc comment only;
  - `tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs`: the two moved `IsAutoPropertyAccessorList` tests;
  - `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AutoAccessorListLayoutTests.cs`: one test deleted;
  - `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakDetectionTests.cs`: the moved tests, their parse helper, `TestContext`, and two usings removed;
  - the run's `sdd/work/` files.
- Scope did not grow: no spec, rule page, change doc, or compiled production code changed.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` is deleted. The cell stays pinned on the shared owner (`SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirectiveReturnsFalseForCommentInsideAccessorAttributeList`, `AttributeTargetUtilitiesTests.IsAttributeListOnInlineAutoPropertyAccessorReturnsFalseForCommentInsideAccessorAttributeList`). FMT-BREAK-025 keeps 48 tagged tests across six formatter test classes, 7 of them in `AutoAccessorListLayoutTests` |
| 2 | closed | Both summaries now say "property or indexer declaration". The code is unchanged. Its one further member, a test summary, is #4 |
| 3 | closed | Both tests are now in `SyntaxNodeUtilitiesTests` (lines 538–568), with names, summaries, inputs, and assertion messages verbatim. `rg "IsAutoPropertyAccessorList\("` over `tests` finds only these two |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs:973-978`, summary of `CanJoinSignatureOntoAccessorListReturnsTrueForEventDeclaration` | FC-031 | #2 | PR-introduced | The summary still makes the claim that #2 removed from the production summaries. See the details below the table | Reword the test summary so that it says what the test pins: an event whose signature starts with a modifier gives the same answer. Drop "since the test judges the signature and not the kind of declaration". Text only. Deleting the test would also close it |

**Finding #4.**

- **What the summary says.** "Verifies that the signature of an event with an accessor list can be joined as well, since the test judges the signature and not the kind of declaration."
- **What the contract says.** The repair narrowed `CanJoinSignatureOntoAccessorList` to "a property or indexer declaration", because the method does not judge an event's whole signature. `GetSignatureStartToken` skips the `event` keyword, so for this input the method returns `true` although the signature spans two lines:

  ```csharp
  event
  Action E { add { } remove { } }
  ```

- **Why it is a member of #2's class.** It is the same false promise about events, about the same decision. #2's enumeration named only the two production summaries. `08-auditor.md` let the test stay because its input has a modifier, but it did not judge the test's summary.
- **Why it is text only.** The test's input (`public event Action Changed …`) has a modifier, so its assertion is correct. No caller passes an event (`AccessorListLayout.Apply` gets properties and indexers, RH5408 gets properties). The finding is in a comment and cannot reach compiled behavior, diagnostics, or rule metadata.

## Guard scope

_N/A — the repair changes no predicate, guard, or exemption. The only `src` change is two doc-comment lines, which the cleaner proved text-only with `scripts/verify-text-only.sh` against `438f381`. The guard-scope table of `08-auditor.md` holds byte for byte._

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Auto list (`IsAutoPropertyAccessorList`) | `SyntaxNodeUtilities.IsAutoPropertyAccessorList` only. The formatter test project no longer references it. Its direct tests are only in `SyntaxNodeUtilitiesTests` | one owner (unchanged from `08-auditor.md`) |
| The signature joins onto `{` / the signature start | `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList:325` and `GetSignatureStartToken:309`. The production callers are `AccessorListLayout.cs:74` and `RH5408…Analyzer.cs:57/68` | one owner (unchanged) |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Core `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListReturnsTrueForAutoProperty` (moved) | A list of bodiless accessors is an auto list | `false` | `CoreSyntaxTestHelper.GetSingleNode<AccessorListSyntax>`, which uses `.Single()` and so is stricter than the old `.First()` helper; exact bool | adequate, same input and assertion |
| Core `SyntaxNodeUtilitiesTests.IsAutoPropertyAccessorListReturnsFalseWhenAccessorHasBody` (moved) | An accessor with a block body disqualifies the list | `true` | same | adequate, same input and assertion |
| Formatter `LineBreakDetectionTests` (remaining 5 `IsMultiLine` tests) | unchanged | — | `SyntaxFactory.ParseStatement`, which needs neither the removed `TestContext` nor the removed usings | unaffected |
| Formatter `AutoAccessorListLayoutTests.SingleLineAutoPropertyWithCommentInsideAccessorAttributeListIsLaidOut` (deleted) | — | — | — | Removing it loses no required coverage. FMT-BREAK-027 leaves that layout unspecified. The predicate cell stays pinned in Core |

## Failure classes dismissed

- **Every class that reaches compiled behavior** (FC-001 to FC-030, FC-032 to FC-036, FC-038 to FC-044): the repair changes no compiled production code. The text-only proof is in `10-cleaner.md`. The dismissals of `08-auditor.md` hold unchanged for the production diff, which is byte-identical apart from the two summary lines.
- **FC-017:** checked under *Assertion adequacy*. The moved tests are no weaker, because the helper now requires exactly one accessor list.
- **FC-031:** reaches the change, and gives #4.
- **FC-037:** the cleaner's text-only claim rests on `scripts/verify-text-only.sh`, not on `grep`.

## Architecture findings

_None._ #4 repeats #2's class, but only in a test's doc comment: no component makes a decision there. The lead decides how to handle a repeat under `findings.md`, *Architecture findings*. Refusing the class is already done in production: no caller passes an event.

## Hints

_None._

## Follow-up candidates

_None_ beyond the lead's two in `00-lead.md`.
