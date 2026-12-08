Role: skeptic
Commit: 5fbe7a7
Verdict: proceed narrower

The prompt carried no intended fix and no suspected cause. The solution named under *Maintainer answers* in `00-lead.md` (escalation 4, answer C) is the maintainer's answer, so it binds this run. This handover checks it against the code and the specs.

## Premise

**Reachability.** Every split-mode code fix reaches the reported case. They all go through `TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync`: RH5502, RH5504, RH5506, RH5508, RH5510, RH5512, RH5514, RH5516, RH5518, RH5520, RH5522, RH5526, RH5528, and RH5531, both for a single fix and for Fix All (`BatchFixer`). The formatter reaches its own split, `AttributeListShapeUtilities.SplitAttributeLists`, through two callers: `AttributeListSplitTransform` (whole-document and node-level formatting, FMT-STRUCT-028) and `AttributeTargetFormattingRewriter` (the accessor path, FMT-BREAK-032).

**The two-pass evidence in the issue does not follow from the code.** The code fix replaces the text from `[` through `]` with `[{target.ToFullString()}{attribute}]` for each attribute. Interpolating `attribute` uses `ToString()`, which leaves out the attribute's leading and trailing trivia. So no whitespace from between the attributes can end up inside a created list. `01-test-implementer.md` confirms this with tests, and the cells below confirm it again. `git log` on both files shows only the squashed commit `643f811`, so no earlier behavior is available as evidence.

**The structural premise is partly true.** Two implementations decide what a created list holds between its brackets:
- the code fix's text replacement;
- the formatter's `BuildSplitAttributeLists` / `CreateSplitAttributeList`.

They agree on every reachable cell except trivia in front of the original `]`. The code fix drops it. The formatter's split keeps it on the last created list. The decision of *which* lists split is not one decision held twice:
- The code fix splits exactly the reported list. It applies its own withholdings: SHARED-ATTR-019, SHARED-ATTR-022, SHARED-ATTR-023, and the inline-auto-property-accessor mirror.
- The formatter splits every splittable list of an owner (`CanSplit`: known target, not merged shape, no interior comment or directive).
- The only part they share, `Count > 1` plus `SyntaxNodeUtilities.InteriorContainsCommentOrDirective`, already comes from one helper.

Command: `scripts/apply-fix.sh RH5514 /tmp/skep1555/fix`. Each fixture uses this template, with `<LIST>` replaced as shown below (`⏎` is a line break):

```csharp
using System;
class AAttribute : Attribute { }
class BAttribute : Attribute { }
class C
{
<LIST>
    void M()
    {
    }
}
```

Each result below is the same under LF and CRLF. The summary line was `CODE-FIX RUN: 11 fixture(s) x 2 endings — 20 fixed, 2 no-fix-offered, 0 no-diagnostic, 0 not-converged, 0 no-progress, …`.

| Fixture | `<LIST>` | Code-fix output (one iteration) |
|---|---|---|
| f01 | `    [A, B ]` | `    [A]` ⏎ `    [B]` |
| f02 | `    [A, B` ⏎ `    ]` | `    [A]` ⏎ `    [B]` |
| f03 | `    [A,` ⏎ `     B]` | `    [A]` ⏎ `    [B]` |
| f04 | `    [A ,B]` | `    [A]` ⏎ `    [B]` |
| f05 | `    [A,` ⏎ ⏎ `     B]` | `    [A]` ⏎ `    [B]` |
| f06 | `    [` ⏎ `        A, B]` | `    [A]` ⏎ `    [B]` |
| f07 | `    [method:  A, B]` (two spaces) | `    [method:  A]` ⏎ `    [method:  B]` |
| f08 | `    [method:` ⏎ `        A, B]` | no-fix-offered (SHARED-ATTR-023) |
| f09 | `    [ A , B ]` | `    [A]` ⏎ `    [B]` |
| f10 | `    [A` ⏎ `     , B]` | `    [A]` ⏎ `    [B]` |
| f11 | `    [method: A, B ]` | `    [method: A]` ⏎ `    [method: B]` |

The formatter's split (`CreateSplitAttributeList`) keeps the last attribute's trailing trivia and the original `]` with its leading trivia. `scripts/trace.sh /tmp/skep1555/fix/f01_space_before_close.cs --passes 1` shows the structural phase writing `    [A][B ]` for f01. By the same code, f09 gives `[B ]`, f11 gives `[method: B ]`, and f02 gives `[B⏎    ]`.

Running `scripts/format.sh` on copies of f01, f02, f06, f07, f09, and f11 confirmed the final formatter outputs. A second pass changed nothing:
- f01, f09: `[A]` ⏎ `[B]`, because the spacing phase removes the space.
- f11: `[method: A]` ⏎ `[method: B]`.
- f06: `[A]` ⏎ `[B]`.
- f07: `[method: A]` ⏎ `[method: B]`.
- f02: `[A]` ⏎ `[B` ⏎ `     ]`. The line break in front of `]` stays.

A single list `[B⏎    ]` also stays `[B⏎     ]` after formatting, so the formatter's f02 output is not specific to the split.

**Severity.** No user-visible defect is reproduced. The issue is maintenance. The one drift found (f01, f02, f09, f11) is where the code fix gives the cleaner output.

## Mechanism and candidates

No defect was reproduced, so there is no failure mechanism. Membership of the disagreement is decidable: the two splits differ exactly for a split list whose last attribute has trailing trivia or whose `]` has leading trivia. That trivia can only be whitespace and line breaks, because a comment or directive withholds both splits.

Dispatch for the owners, from `AttributeTargetUtilities.WithAttributeLists` (the owner rebuild both the shared split and the merge use):
- `CompilationUnitSyntax`
- `MemberDeclarationSyntax`: types, delegates, methods, constructors, properties, fields, events, enum members
- `AccessorDeclarationSyntax`
- `LocalFunctionStatementSyntax`
- `LambdaExpressionSyntax`
- `ParameterSyntax`, `TypeParameterSyntax` (merge only, never split)

The code-fix split reaches lambda lists. `scripts/apply-fix.sh RH5514` and `RH5528` on `Action a = [A, B] () => { };` and `Func<int> f = [return: A, B] () => 0;` both gave `fixed (1 action(s), 1 iteration(s))`, with `[A]` ⏎ `[B] () => { };`. FMT-STRUCT-028 leaves lambda lists unspecified.

## Breaking inputs

Failure classes that reach the change:

| Class | What it means here |
|---|---|
| FC-015 | The issue itself |
| FC-016 | No other private copy: `rg` for `SingletonSeparatedList(attribute` and for the code fix's interpolation finds only the two |
| FC-007 | One-pass convergence |
| FC-008 | Fix All on several lists of one owner and on nested owners, if the fix becomes a syntax rewrite of the owner |
| FC-030 | The fix must change nothing beyond the list (SHARED-FIX-006) |
| FC-003, FC-026 | First and last attribute handling |
| FC-004, FC-019, FC-020 | Trivia around the removed commas and brackets |
| FC-040 | Documentation comments in front of the list |
| FC-017 | Assertions must be exact output under LF and CRLF |

Matrices that apply:
- *Both sides of a removed token*: commas and brackets.
- *Trivia in a gap*.
- *Parents of the handled node*: the owners above.
- *Documentation-comment ownership*: the change splits attribute lists.
- *Picking the last element*: the first and last attributes are treated differently.

*Cost on the analyzer path* applies only if the change adds a walk per node. A list with many attributes is the size axis.

Candidate inputs. Each cell is checked under LF and CRLF, through the code fix (single fix and Fix All) and, where marked, through the formatter. The existing test is named, or "none found" after an `rg` of the RH55xx analyzer tests and the formatter attribute tests:

| # | Cell | Expected (today's output, unchanged) | Existing test |
|---|---|---|---|
| 1 | f01 `[A, B ]`, code fix | `[A]` ⏎ `[B]` | none found |
| 2 | f02 `[A, B⏎    ]`, code fix | `[A]` ⏎ `[B]` | none found |
| 3 | f09 `[ A , B ]`, code fix | `[A]` ⏎ `[B]` | none found |
| 4 | f11 `[method: A, B ]`, code fix | `[method: A]` ⏎ `[method: B]` | none found |
| 5 | f01 and f02, formatter (FMT-STRUCT-028 path) | `[A]` ⏎ `[B]`, and `[A]` ⏎ `[B⏎     ]` | none found (see *Internal choices* 3) |
| 6 | f03 `[A,⏎ B]` | `[A]` ⏎ `[B]` | `SplitFixIsOfferedForALineBreakBetweenTwoAttributesWhenEveryLineBreakIsTheDetectedOne`, `SplitFixSettlesInOnePassWhenTheSecondAttributeStandsOnTheNextLineBehindOneSpace` (RH5514) |
| 7 | f04 `[A ,B]` | `[A]` ⏎ `[B]` | none found |
| 8 | f05 blank line between attributes | `[A]` ⏎ `[B]` | none found |
| 9 | f10 `[A⏎ , B]` | `[A]` ⏎ `[B]` | none found |
| 10 | f06 `[⏎ A, B]` (no specifier) | `[A]` ⏎ `[B]` | `VerifyCodeFixSplitsAListWithoutATargetSpecifierWhoseFirstAttributeStartsOnTheNextLine` (RH5518) |
| 11 | f07 `[method:  A, B]`: the specifier's trailing whitespace is copied into each list | `[method:  A]` ⏎ `[method:  B]` | none found |
| 12 | f08, line break behind the specifier | no fix offered | existing SHARED-ATTR-023 tests |
| 13 | Two multi-attribute lists on one owner, `[A, B] [C, D] void M()`, **single fix** on the first | only the reported list splits: `[A]` ⏎ `[B] [C, D] void M()` | none found for the single-fix intermediate; Fix All is `GetFixAllScenario` (RH5514) |
| 14 | Nested owners with the same ID under Fix All: a method list and a local-function list inside it (RH5514); a class list and a nested class list (RH5506) | both split, one Fix All pass | none found for both owners reported at once |
| 15 | Owners: compilation unit (RH5502), member (RH5514, RH5506), accessor on a multi-line accessor list (RH5531), local function (RH5514), lambda (RH5514) | as SHARED-ATTR-017 | RH5502 `[assembly: First, Second]`; `VerifyCodeFixSplitsMultiLineAccessorListAndMergesInlineAccessorLists` (RH5531); `VerifyCodeFixSplitsLocalFunctionListInsideSwitchSection`; RH5514 lambda tests at lines 958 and 1356 |
| 16 | Elements: two; three on one line; three on three lines | one list each, in order | three on three lines: `SplitFixSettlesInOnePassForALocalFunctionListWithThreeAttributesOnThreeLines`; others in the RH5514 suite |
| 17 | Separator: tab, tab plus four spaces, lone-CR document, comment in front of the list on its line, list sharing its line (`[A] [B, D2] void M()`) | as SHARED-ATTR-017 | `SplitFixCopiesTheTabInFrontOfTheReportedList`, `SplitFixCopiesATabAndFourSpacesInFrontOfTheReportedList`, `SplitFixInsertsLineFeedInADocumentWhoseLineBreaksAreLoneCarriageReturns`, `SplitFixKeepsACommentInFrontOfTheReportedListOnItsLine`; check whether the spec's shared-line example is pinned |
| 18 | Trivia inside the list: `/* */` withholds; `#if` withholds; `#pragma` withholds | no fix offered | `VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent`, `VerifyDiagnosticWithoutCodeFixWhenConditionalDirectiveIsBetweenTheAttributes`; RH5506 test at line 369 (`#pragma`) |
| 19 | Documentation comment in front of the reported list: `///` (pinned); `/** */`; `///` in front of a reported list that is the second list of the owner; documentation mode on and off | stays in front of `[A]` | `VerifyCodeFixKeepsDocumentationCommentAndTrailingCommentAroundTheSplitLists`; `/** */` and second-list cases none found |
| 20 | Formatter's accessor path and FMT-STRUCT-028 examples | byte-identical | `AttributeListStructuralFinalOutputTests`, `AttributeListStructuralTransformTests`, `AccessorAttributeMergeCommaTests`, `UnionDeclarationStructuralTests` |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers RH5502 through RH5531 (reporting) | not involved |
| Split code fix (`TargetAttributeListShapeCodeFixProviderBase`) | must change, per the maintainer's answer; output must stay (SHARED-ATTR-017, cells 1–19) |
| Fix All (`BatchFixer`) | must stay; at risk if the fix becomes an owner rewrite (cells 13, 14) |
| Merge code fix and `MergeAttributeListGroup` | must stay |
| Formatter split (`AttributeListShapeUtilities`) and both its callers | must change only in signature or placement; output must stay byte-identical |
| `Reihitsu.Core` | possibly, if the shared split moves next to `MergeAttributeListGroup` (*Internal choices* 1) |
| FMT-PIPE-009 architecture test | must stay green: `AttributeListShapeUtilities` is a utility class, which FMT-PIPE-009 lets a code fix call, and `InternalsVisibleTo("Reihitsu.Analyzer.CodeFixes")` exists; the fix must not use `AttributeListSplitTransform` or `AttributeTargetFormattingRewriter` |
| `sdd/formatter-architecture.md` phase table (names `AttributeListShapeUtilities.SplitAttributeLists`) | must stay, or be updated if the member is renamed or moved |
| Specs: SHARED-ATTR-017, FMT-STRUCT-028 | stay; an optional clarification of SHARED-ATTR-017 is *Internal choices* 4 |
| Rule pages | not involved |

## Refuse option

- **No change**, recording the difference as intended. This is the issue's own second alternative. It costs 0 production lines. The code fix's split is about nine lines of text replacement whose output SHARED-ATTR-017 specifies independently of FMT-STRUCT-028, and the separators differ by design (FMT-STRUCT-026 writes none). The maintainer has already rejected this (escalation 4, answer C), so it is listed only for cost comparison.
- **The requested change.** The shared split takes a separator: a string of the document's line ending plus the copied line indentation, not the `AttributeListMergeSeparators` enum, because the indentation comes from the text. The split also has to keep the code fix dropping trivia in front of `]` (cells 1–4) while the formatter keeps it (cell 5). The code fix moves from a text replacement to a syntax rewrite of the owner, which adds the FC-008 risk of cells 13 and 14. Estimate: tens of production lines, below escalation 9 unless a new type is added for the separators.
- **The input class is common.** Every multi-attribute list is in it, so nothing is refused for it.
- **Declare a shape unsupported.** The only shape that costs a special case in this split is a line break between a target specifier's `:` (or `[`) and the first attribute. It spans from the list's `[` through its first attribute, excluding nothing. Declaring it would delete one clause of `HoldsLineBreakTheSplitCannotWrite` (SHARED-ATTR-023's specifier clause). Its lone-CR clause and SHARED-ATTR-022 stay. It would refuse whole files that hold `[method:⏎ A]`, which is rare. It deletes almost nothing, and the issue is not about it, so I recommend **not** declaring it. The lead decides whether this goes to escalation 10.
- **Narrower option (recommended).** Share only the per-list construction: what each created list holds between its brackets, given the original list and the separator. Leave "which lists split" with each caller.

## Output questions

_None._ The maintainer's answer (outputs unchanged on both surfaces) decides every cell above, cell 2 versus cell 5 included.

## Internal choices

1. **Where the shared per-list split lives.** It can stay in `Reihitsu.Formatter`'s `AttributeListShapeUtilities`, which FMT-PIPE-009 allows the code fix to call. Or it can move to `Reihitsu.Core` next to `MergeAttributeListGroup`; it needs only `AttributeTargetUtilities.WithAttributeLists`. Recommend `Reihitsu.Core`, to match the merge the issue cites. Neither changes output.
2. **How the trivia in front of `]` stays different between the callers.** f01, f02, f09, and f11 give `[B]` from the code fix and `[B ]` / `[B⏎    ]` from the formatter's phase. This is a constraint on the implementer, not a design. The constraint: neither output may change.
3. **Whether to pin the formatter's f02 output** (`[B⏎     ]`) as a characterization test. Recommend yes. "Formatter output unchanged" is part of the maintainer's answer, and the refactor touches exactly this trivia. The test's comment should say that FMT-STRUCT-028 leaves this trivia outside its requirement, so the test is not read as a decided layout.
4. **Spec clarification.** SHARED-ATTR-017 does not say that a created list holds nothing but its specifier (with its trailing whitespace, cell 11) and its attribute between its brackets. Recommend a one-sentence clarification, so cells 1–4 and 7–11 test a stated requirement. It states today's output, so nothing visible is in question.

## Issue goals

`agent-filed`; the goals are proposals.

- **"One split decides which lists split …"** Change this to "one construction decides what each created list holds". Which lists split stays with each caller. Sharing it would make a single fix split the owner's other lists (cell 13, against SHARED-ATTR-017's "change nothing else"), or would put the code fix's withholdings (SHARED-ATTR-022, SHARED-ATTR-023) into the formatter. Either way visible output changes. Dropping this part changes no visible output.
- **The issue's evidence paragraph** (the first pass leaves whitespace behind the created bracket). It does not follow from the code and was not reproduced. Drop it; it changes no output. The PR states this.
- **"The two-pass case is covered by a test".** Done as characterization tests (`01-test-implementer.md`). Keep.
- **"Code-fix output stays as SHARED-ATTR-017 states" and "the formatter's output is unchanged".** Keep. Cells 1–5 are where they are at risk.

## Architecture findings

The run's issue is itself this finding (FC-015).
- **Components:** `TargetAttributeListShapeCodeFixProviderBase.ApplySplitCodeFixAsync` and `AttributeListShapeUtilities.BuildSplitAttributeLists` / `CreateSplitAttributeList`.
- **Shared decision:** what a created list holds between its brackets.
- **Inputs where they disagree:** f01, f02, f09, f11 (trivia in front of the original `]`).
- **Inputs where they agree:** f03, f04, f05, f06, f07, f10.

The decision of which lists split is not shared (see *Premise*).

## Follow-up candidates

- **Formatter · line break in front of an attribute list's `]`.** No spec decides it: FMT-STRUCT-028 puts it outside its requirement, and `rg` of `sdd/specs/formatter` finds no other requirement for it. It is not specific to the split, so it is out of this run's scope.

  Input:
  ```csharp
  class C
  {
      [B
      ]
      void M()
      {
      }
  }
  ```
  Before (`main`, `scripts/format.sh`, stable on a second pass):
  ```csharp
  class C
  {
      [B
       ]
      void M()
      {
      }
  }
  ```
  After, A (recommended):
  ```csharp
  class C
  {
      [B]
      void M()
      {
      }
  }
  ```
  After, B: unchanged (as Before).

  Why A: a line break that separates nothing inside the brackets is the same leftover FMT-STRUCT-028 already removes behind `[` and between attributes.

  The same holds for the last created list of a split `[A, B⏎    ]` (cell 5).
