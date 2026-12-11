Role: skeptic
Commit: 3a36c66
Verdict: proceed

Run after the spec author, against the spec diff (`git diff origin/main...HEAD -- sdd/specs`), the change doc `sdd/changes/2026-12/chained-members-fix-order.md`, and answer 1B in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Fixtures were under `/tmp/sk/` and are deleted.

## Premise

Real, and reached by a caller: a user who applies one code fix on a chosen diagnostic in the IDE (any of the 22 code fixes below, single-fix path), out of document order. Fix All (`DocumentOrderFixAllProvider`, document order, each fix registered again on the code in front of it) does not show the defect; only single fixes in another order do. No repository script picks which diagnostic a single fix corrects, so the order was simulated the way `01-spec-author.md` did it, and reproduced independently:

- The fix on `Q` while `P` is still unfixed: `P` written as a property, so RH3202 does not report it and `Q`'s line still begins with `P`'s `=> 1;`. `scripts/apply-fix.sh RH3202 /tmp/sk/prem` (LF and CRLF agree, 1 iteration):

  ```csharp
  class C
  {
      int P
          => 1; int Q()
          => 2; int R => 3;
  }
  ```
  gives
  ```csharp
  class C
  {
      int P
          => 1; int Q()
                {
                    return 2;
                } int R => 3;
  }
  ```
- Then the fix on `P` (`P` a method again, `Q` and `R` already converted), `scripts/apply-fix.sh RH3202 /tmp/sk/prem2`: `P` is converted and `Q` moved to column 4 by its first line only; `Q`'s braces stay in columns 14, `R` stays behind `Q`'s `}`:

  ```csharp
  class C
  {
      int P()
      {
          return 1;
      }
      int Q()
                {
                    return 2;
                } int R()
                  {
                      return 3;
                  }
  }
  ```
- Mechanism in today's code: `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` reads `LineBeginsWithMember` and `GetLineIndentation` on the line on which the changed member starts, in the document the fix receives (`src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`, lines 169 and 187–195). That line begins with a member only once the fix of the member in front has run, so the condition depends on which fixes ran before. This follows SHARED-FIX-007 as written on `main`, so it is a behavior change, not a bug against the spec, as `00-lead.md` claims the lane.
- Severity (question 9): the issue's "no diagnostic left" holds only for RH3202 and for the shared line. Every rule's `--diagnostics-only` run over the final state above (a loop over all rule IDs under `src/Reihitsu.Analyzer/Rules/`, LF and CRLF) reports, besides rules the fixture violates anyway (RH2004, RH4001, RH5603, RH7305, RH8001, RH8021), six RH5204 diagnostics ("Indentation must use 4 spaces per scope level") on `Q`'s and `R`'s braces and statements. `apply-fix.sh RH5204` on that state (6 iterations, LF and CRLF) restores the columns but leaves the shared line, which no rule reports:

  ```csharp
      int Q()
      {
          return 2;
      } int R()
      {
          return 3;
      }
  ```
  So what the issue's order leaves behind permanently, in the IDE, is one member behind a sibling's closing brace; formatting the document repairs that too. The case is rare code (a member that starts on the last line of a multi-line sibling), and no code is damaged. Real but minor; the maintainer has already decided to change it (answer 1B).

## Mechanism and candidates

Mechanism sentence (behavior change, stated for the decision the change moves): *a fix decides whether to separate the changed member, and which column the separated code starts in, from a line whose first token can belong to a sibling that another pending fix would move, so the decision depends on which fixes ran before it.*

The decision has two consumers, which is where the candidate set starts (dispatch: every caller of `FormatMemberOnLinesOfItsOwnAsync` and of `LineBeginsWithMember`, `rg` over `src/`):

| Path | Callers | Reads the line where |
|---|---|---|
| `ExpressionBodyToBlockCodeFixProviderBase{TNode}` | RH3202, RH3203, RH3205, RH3206, RH3207 (RH3208 passes a local function, which is no member, so it never separates) | `FormatMemberOnLinesOfItsOwnAsync` |
| `GetOnlyMemberExpressionBodyCodeFixProviderBase` | RH3209, RH3210 | same |
| `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` | RH5412, RH5413, RH5414, RH5415, RH5416, RH5418 | same, plus its own guard (`PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn`, line 168) and **its own column read** (`RemoveSemicolonBehindClosingBrace`, line 188: the whitespace of the declaration's own line) |
| Direct callers | RH2001, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419 | `FormatMemberOnLinesOfItsOwnAsync` |
| `TargetAttributePlacementCodeFixProviderBase` | RH5505–RH5525 | `SeparateMemberAsync` with the nesting depth (SHARED-ATTR-026); not affected |

The change doc's list of 22 fixes matches this dispatch exactly; the issue's list (which adds RH3208 and the attribute-placement fixes) does not.

The chain walk's own decision depends on what a line's first token is. Taken from the syntax that can stand at a line start inside a member list, not from the issue: (1) the first token of a member, `[` of its first attribute list included; (2) a token of a sibling's initializer continuation; (3) of a sibling's expression body; (4) a statement or the closing brace of a sibling's block body; (5) a token of a sibling's accessor list spanning lines (`int P { get;` / `set; } int Q() => 2;`) — not named in the spec's *As explanation only*, but covered by its rule; (6) a token of a member nested in a sibling; (7) a multi-line literal reaching in — raw, verbatim, interpolated verbatim, interpolated raw, UTF-8 raw, a regular interpolated string whose hole spans lines; (8) a token of a sibling's parameter list, base list, or constraint clause continuation; (9) a token of a sibling's attribute argument continuation; (10) the header of the containing type, extension block, or block namespace, or a continuation of that header (`where`, base list); (11) a comment tail followed by the changed member's own token, or by a sibling's token; (12) a list separator that belongs to no member (an enum comma); (13) at file level, a `using` directive, an extern alias, a file-scoped namespace's `namespace N;`, or a global statement as the sibling.

## Breaking inputs

Failure classes that reach the change: FC-002, FC-003, FC-007, FC-008, FC-015, FC-016, FC-017, FC-019, FC-021, FC-022, FC-027, FC-033, FC-034, FC-040, FC-046. Matrices that apply (*Matrices for every change*): *Trivia in a gap* (the fixes now break gaps on lines they left alone), *Parents of the handled node* (the handled node is a `MemberDeclarationSyntax`), *Documentation-comment ownership* (the separation moves a declaration's first token to a new line), and *Cost on the analyzer path* (a walk back over lines). *Both sides of a removed token*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor token*, and *A directive in the span an ordering fix moves* do not apply: the change removes, builds, picks, or moves no token beyond what the fixes do today.

Candidate inputs the test implementer covers; for each, the existing test that pins it or "none found" (`coverage-first.md`). Rows marked *flips* are existing tests whose expected output answer 1B changes; they are updated, not duplicated.

**Order (the issue's purpose; FC-017, FC-033, FC-034).**

| # | Input | Pinned by |
|---|---|---|
| O1 | The SHARED-FIX-007 order example (`P`, `Q`, `R` methods chained): the fix on `Q` alone, then the rest; also `R` first and `R, Q, P` | none found. No test in `tests/` chooses the diagnostic a single fix corrects (`rg` for a diagnostic selector finds none); the test must choose it, not inherit an iteration order, or it reproduces document order and stays green (FC-033) |
| O2 | The same chain for one caller of each path above: RH3209 (get-only base), RH5412 (empty-type base, with a comment and a semicolon behind the braces so its own column read runs), and one direct caller with a different shape, such as RH5408 or RH5111 on the issue's `public int Q { get; } = 2; public int R { get; } = 3;` shape spread over lines | none found |
| O3 | RH5113 on fields whose semicolons begin the next member's line, where each fix moves the token that begins the line the chain is read through: `int _a = 1` / `; int _b = 2` / `; int _c = 3` / `;`. Fix All gives `int _a = 1;` / `int _b = 2;` / `int _c = 3;` (`apply-fix.sh RH5113`, 3 iterations, LF and CRLF). The order `_c`, `_b`, `_a` is unsettled: the fix on `_b` moves its semicolon off a line that the fix on `_c` already separated, and whether that leaves a line `MoveSemicolonAsync` does not remove decides whether the change doc's claim "every order gives the result of Fix All" holds for RH5113 | none found |

**The walk's boundary (FC-002, FC-003, FC-022, FC-027).** Each row on both sides where it has two; columns must differ between the changed member's own line and the chain's line wherever the row allows, or the test cannot tell which line gave the column.

| # | First token of the changed member's line | Expected under the spec | Pinned by |
|---|---|---|---|
| W1 | continuation of a sibling's wrapped initializer | separated, column of the sibling's line | *flips*: `FixLeavesTheMethodOnALineThatBeginsWithTheContinuationOfASiblingsInitializer` (RH3202, line 1688), `FixLeavesTheMemberOnALineThatBeginsWithTheContinuationOfASiblingsInitializer` (RH5417, line 1476) |
| W2 | a statement of a sibling's block body | separated | *flips*: `FixLeavesTheMethodOnALineThatBeginsWithAStatementOfASiblingsBody` (RH3202, 1729), `FixLeavesTheMemberOnALineThatBeginsWithAStatementOfASiblingsBody` (RH5417, 1510) |
| W3 | closing line of a sibling's verbatim string in column 0 | separated, column 4 (not 0) | *flips*: `FixLeavesTheMethodOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString` (RH3202, 1766), `FixLeavesTheMemberOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString` (RH5417, 1542) |
| W4 | sibling's expression body, chain of two steps (SHARED-FIX-007 example 1) | separated; the unreported `Q` stays behind `P` | none found |
| W5 | closing brace of a sibling's body; raw string closing line; nested member's token (SHARED-FIX-007 example 3) | separated | none found |
| W6 | sibling's accessor list spanning lines, (5) above | separated | none found |
| W7 | sibling's parameter list or base list continuation, (8) | separated | none found |
| W8 | interpolated verbatim / interpolated raw / UTF-8 raw literal reaching in; a regular interpolated string whose hole spans lines | separated | none found |
| W9 | one-line type header at the chain's start (SHARED-FIX-007 example 4) | stays | `FixLeavesTheMembersOnTheLinesOfAMethodOfATypeWrittenOnOneLine` (RH3202, 1244), `FixLeavesTheMembersOnTheLinesOfAMemberOfATypeWrittenOnOneLine` (RH5417, 1364) cover the chain of length 0; the chain through a sibling to the header is none found |
| W10 | block namespace header at the chain's start, and a parent type's `where` or base-list continuation | stays | none found |
| W11 | comment tail, then the changed member's own token | stays (question 2, A) | `FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment` (RH3202, 1797; RH5417, 1572) |
| W12 | comment tail, then a sibling's token (`int _a; int P /* a` / `b */ => 1; int Q() => 2;`) | followed back, separated in column 4 | none found; see *Output questions* (question 2's other side) |
| W13 | the sibling's line itself begins with a comment tail (`/* x` / `*/ int P()` / `=> 1; int Q() => 2;`) | stays: the chain ends on a line that does not begin with a member | none found |
| W14 | enum comma or other separator at the line start | stays | none found (no caller separates enum members today: RH5111 passes only properties to the helper) |
| W15 | the chain's line begins with a comment and then a member (`/* c */ int P()`) | separated, the whitespace in front of the comment | `FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember` (RH3202) covers the chain of length 0; with a chain, none found |
| W16 | the chain's line indented with a tab | separated, the tab copied | `FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab` (RH3202) covers the chain of length 0; with a chain, none found |
| W17 | the sibling in front carries an attribute list on a line of its own | the line of its `[` decides | none found |

**Side and list (Parents of the handled node, FC-027).** Separation before the changed member, behind it, and both, each on a chain; the list a type body (covered above), a block namespace, a file-scoped namespace, the compilation unit with a global statement as the sibling (`Foo(1,` / `2); class A` / `{` / `}` for RH5412), and an extension block's member list. None found for any chain cell.

**The empty-type path (FC-015, FC-016).** E1: `RemoveSemicolonBehindClosingBrace` reads the column itself (line 188), next to the helper. The new SHARED-EMPTY-011 example cannot detect a change that reaches only one of the two: there, the declaration's own line `    } class A` and the chain's line `    class B` both start in column 4. An input whose two lines differ is needed — today it is withheld (`apply-fix.sh RH5412 /tmp/sk/empty`, LF and CRLF: `no-fix-offered`; the fixture compiles):

```csharp
namespace N
{
    class B
    {
        static int Compute(int a, int b) => a;

        int _a = Compute(1,
                         2); class A
        {
        } // note
        ; class E;
    }
}
```
Under SHARED-EMPTY-006/-011 as drafted (if question 1 is answered A), `class E;` starts in column 8, the column of `int _a`, not 25. None found. E2: the namespace-header side — `VerifySpecificationExampleOfDeclarationBehindANamespacesOpeningBraceOnItsLineWithholdsTheFix` and `VerifyNestedClassBehindItsContainingClassesOpeningBraceOnItsLineWithholdsTheFix` (RH5412) cover length 0; the chain through a sibling to a namespace header (the spec's new example) is none found.

**Trivia in a gap and documentation-comment ownership (FC-019, FC-021, FC-040).** In a gap the change newly breaks, on a chain: none; `/* c */`; `/** c */` in front of a member without attributes and in front of one with an attribute list, each parsed with and without documentation comments. A directive or `//` comment cannot stand in a gap on one line of the text; a directive inside the sibling between its first and last line (`#if` / `#endif` inside a wrapped initializer) is the cell that shows the walk reads tokens and not trivia. For the chain cells: none found; for the chain of length 0 the existing comment tests above and `VerifyFixMovesDelimitedDocumentationOntoTheNextLineWithTheMethodWhenItSharesTheLineOfThePreviousMember` pin it.

**Convergence and Fix All (FC-007, FC-008).** Every chain cell above: the fix's own diagnostic is gone after one application, no other RH diagnostic appears in the edited span, and Fix All equals the single fixes in document order. RH5110 item 4 of the change doc: the result must not be reported again by RH5110-001 (the `where` line in column 8 under `void` in column 4).

**Cost (FC-046).** The walk goes back one line per step. Deep end: a type written on one line followed by a long chain of reported members (`class C { int M0()` / `=> 0; int M1()` / `=> 1; …` ), where no fix separates and every fix walks back to the header, under Fix All: the walks add up quadratically in the chain length. A chain of a few thousand members is enough to show it next to the cost of the formatter call per fix; none found.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers (all 22 rules) | must stay: nothing reported changes |
| Code fixes RH2001, RH3202, RH3203, RH3205–RH3207, RH3209, RH3210, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419 | must change, through `BlankLineCodeFixUtilities` only |
| Code fixes RH5412–RH5416, RH5418 | must change: the separation, the guard (SHARED-EMPTY-011), and the column of SHARED-EMPTY-006, which `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` reads itself |
| Code fix RH3208 | not involved (a local function is no member) |
| Attribute-placement fixes RH5505–RH5525 | must stay (SHARED-ATTR-026) |
| Fix All (`DocumentOrderFixAllProvider`) | must stay; its results change only where the member in front is not fixed by the same rule (W1–W8), through the single fixes |
| Formatter, CLI | not involved: SHARED-FIX-007 is a code-fix requirement; FMT-STRUCT-018 changes wording only |
| `Reihitsu.Core` | not involved, unless the lead moves the chain walk there; no Core helper decides "the line where a member's chain starts" today (`rg` for `LineBeginsWithMember`, `GetLineStartToken`) |
| Rule pages | not involved: none states the shared-line condition (`rg` over `documentation/rules/`) |
| Tests | must change: the six *flips* above, plus the new cells |

## Refuse option

- **Refuse (leave the order dependence, reading A):** no production change; rejected by the maintainer (answer 1B). The input class is rare.
- **Declare a shape unsupported:** not an option. The shape would be "a member that starts on the last line of a multi-line sibling", which spans two members; a code fix's formatted node is one member and does not hold it, so the precheck could not refuse it from the fix's input alone (FMT-UNSUP-003), and the formatter has no special case for it to delete (`MemberLineStartRewriter` separates such members today). A shape that deletes nothing is not declared.
- **Withhold the fix on a chained member** (reading D of `01-spec-author.md`): rejected in the change doc; it takes away fixes for every chained member.
- **Nesting-depth column, as the attribute-placement fixes do** (`SyntaxIndentationUtilities.ComputeBaseIndentLevel` in `Reihitsu.Core`, used by SHARED-ATTR-026): would make every order agree without a walk and delete `LineBeginsWithMember` and SHARED-EMPTY-011. Not recommended: it models the indentation phase's column instead of reading one from the text (FC-044), and it changes visible output beyond answer 1B — the one-line-header side, tab-indented lines, and lines indented off the depth, which existing tests pin (`FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab`, `VerifyFixKeepsTheTabsInFrontOfTheSignatureOfAMethodIndentedWithTabs`). Named so the lead can see it was weighed; no question raised.
- Cost of the requested change: one walk back over lines, a few dozen production lines, no new type. It needs no machinery the policy forbids: each step is a token lookup and an ancestor test.

## Output questions

Questions 1 and 2 of `02-spec-author.md` stand; I agree with both recommendations (A). One addition each:

- **Question 1** must keep its complete list (RH5412, RH5413, RH5414, RH5415, RH5416, RH5418) and its namespace-header side; nothing to add.
- **Question 2** shows only the side where the token behind the comment's tail is the changed member's own. Under the drafted spec, the neighbouring shape — the token behind the tail belongs to the member in front — is followed back and separated. *Both sides of a boundary* asks for it in the same batch, so add to question 2, as the other side under both options:

  ```csharp
  class C
  {
      int _a; int P /* a
         b */ => 1; int Q() => 2;
  }
  ```
  Before (`main`), the fix on `Q` (`apply-fix.sh RH3202`, LF and CRLF agree; the fixture compiles):
  ```csharp
  class C
  {
      int _a; int P /* a
         b */ => 1; int Q()
                    {
                        return 2;
                    }
  }
  ```
  After, under both options of question 2 (the drafted spec follows the line back to `_a`'s line, because the token behind the tail is `P`'s `=>`):
  ```csharp
  class C
  {
      int _a; int P /* a
         b */ => 1;
      int Q()
      {
          return 2;
      }
  }
  ```
  The *After* is derived from the drafted SHARED-FIX-007, not run (not built). The shape is rare by definition: RH5040 reports the comment in front of `=>` (`apply-fix.sh --diagnostics-only RH5040` on this fixture, LF and CRLF: one diagnostic, `(3,19)-(4,12)`, the comment).

No other output question. Everything else this handover names follows answer 1B's stated reason (the line where the chain starts decides) with exactly one output, so the lead can record it as the answered pattern: W2 (a statement of a sibling's body), W3 (a verbatim string's closing line), W6 (an accessor list), W7 (a parameter or base list), W8 (other multi-line literals), and the list kinds. W2 and W3 are not among the change doc's *Visible output changes*, although existing tests pin their old output; the spec checker will expect the change doc to name them.

## Internal choices

1. **SHARED-EMPTY-011 restates the chain rule.** Its new text defines the chain line and "begins with a member" a second time instead of referring to SHARED-FIX-007, and the two statements already differ in wording ("a member in front of the declaration in the same list" against "another member of the same list that starts on an earlier line"). Recommend: refer to SHARED-FIX-007 for both definitions and keep only the withholding condition. Consequence otherwise: two statements of one rule that can drift (FC-015).
2. **RH5110-006's `Why:` keeps two stale phrases**: "or the line does not begin with a member, such as a line that begins with the tail of a multi-line comment" and "on a line that begins with a member, such as `int _b; /* e */ void P<U>()`". Under the drafted condition, `int _a = 1` / `+ 2; /* e */ void P<U>() where U : struct` is in the second group, not the first. These cells are not reported, so no output changes; recommend rewording both to the line where the chain starts.
3. **SHARED-FIX-002's `Why:`** still says equal results make the outcome independent of the order; recommend narrowing it to chains that start on a line that begins with a member, as SHARED-FIX-007's new `Why:` states, and as O3 may narrow further.
4. **"A line's first token"**: the spec takes the token that reaches into the line; today's `GetLineStartToken` takes the token behind it. Both lie in the same member for every multi-line literal a member can end its line with (a member's last token is `;` or `}`), so the readings give the same output; recommend the spec's wording and say so in a test name rather than in code.
5. **One owner for "which line gives the member column".** See *Architecture findings*; recommend one helper that returns the chain's line, used for the guard, the separation, and the SHARED-EMPTY-006 column alike.

## Issue goals

The issue is `agent-filed`.

- *"a test applies the single fixes … for each caller named above"* — change: one order test per path (expression-body base, get-only base, empty-type base, one direct caller; O1, O2) plus O3, not one per caller. Every caller reaches the decision through the same helper (dispatch table above), so 22 order tests pin one decision 22 times. No visible output changes.
- *The caller list in "Affected"* — change: drop RH3208 and the attribute-placement fixes RH5505 onwards (not affected, as the dispatch shows); add RH2001 and RH5404. No visible output changes.
- *Reading B as worded in the issue* ("decide on the document without the other pending fixes' text") — already replaced by the decidable form the maintainer answered; nothing left to drop.
- *"Pre-existing before the change that introduced `DocumentOrderFixAllProvider`"* — a statement about history, not a goal; irrelevant to the work.

## Architecture findings

**Two places decide which line gives a separated member's column** (FC-015). `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` reads `GetLineIndentation` and `LineBeginsWithMember` on the member's line; `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.RemoveSemicolonBehindClosingBrace` reads the declaration's line whitespace again on its own (line 188), and its guard calls `LineBeginsWithMember` (line 168). The change moves the decision for all three; a change that reaches only the helper leaves SHARED-EMPTY-006's column on the declaration's own line. The input that shows them disagreeing is E1 above. It is within the components the run changes, and the narrow fix is the same size as the shared one; the lead decides.

Question 10 (entry-point predictions): the fixes write the line break between members (owned in whole-document formatting by `LineBreakPhase`, `MemberLineStartRewriter`) and the column of the separated line (owned by `IndentationPhase`) before calling `FormatNodeInDocumentAsync`, which keeps the target's first token in its document column (FMT-PIPE-017). That is today's design (SHARED-FIX-007), not a new prediction: the change moves which line's whitespace is copied, and still reads it from the text rather than computing it. No new prediction.

## Follow-up candidates

_None._
