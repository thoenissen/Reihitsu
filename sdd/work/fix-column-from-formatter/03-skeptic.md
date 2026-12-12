Role: skeptic
Commit: 1be7c419bdc56297aaf26def1f60ab0046482504
Verdict: output question

The prompt named the issue, the slug, the handovers, and the spec commit, and carried no intended fix or verdict. The issue (thoenissen/Reihitsu#1684, `agent-filed`) prescribes a mechanism, delegating to `ReihitsuFormatter.FormatNodeInDocumentAsync`. I treated that as a proposal and checked it under *Premise*.

## Premise

**The issue is real as a description of today's code.** Two components each decide the column of a statement that a fix moves:

- `BlankLineCodeFixUtilities.TryGetIndentation`/`TryGetListIndentation` (`src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs:452-535`), used by the statement blank-line base, RH3208 and RH5030.
- `RH5103…CodeFixProvider.GetIndentation` (`src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider.cs:66-99`).

Both use `SyntaxIndentationUtilities.ComputeAnchorDerivedIndentation` inside an initializer and `ComputeStatementIndentLevel` outside one. The refusal inside an initializer exists: the registration guards call `CanInsertBlankLineBefore` (`StatementShouldBePrecededByABlankLineCodeFixProviderBase.cs:113`, `RH3208…CodeFixProvider.cs:177`). Callers reach the case. The code fixes run in the IDE and in Fix All, and every fixture below runs through `scripts/apply-fix.sh`, which drives the analyzer and the code-fix provider. Spec author 01 measured the withheld initializer case (E1: `no-fix-offered`).

**The prescribed mechanism cannot give the answered output, so the column stays a rule of the fix.**
- The node-level entry points never choose the column of their target's first token. FMT-PIPE-017 keeps it where the document has it, and FMT-PIPE-018 writes the leading trivia back as it stands. A fix that formats the moved statement therefore has to put its first token in a column first. That is exactly the decision at issue.
- Formatting an enclosing node instead (the block or the section, including in the layout-only mode of FMT-PIPE-035) moves the other statements of the list ("a part that starts a line of the result starts in the column the indentation phase gives that line"). SHARED-STMT-007 forbids that ("a statement of the list that stands in another column keeps it"), and SHARED-FIX-006 forbids it too.
- Even reading back only the moved statement's column from such a call gives a different column than answer B:
  - FMT-PIPE-017 measures from the node's first token, not from the start of its line. `if (a > 0) {` with the block as target gives the `{` column plus 4 (23), while B gives 12.
  - A section whose first label stands behind other code gives the label's column plus 4.
- The maintainer chose B over C (the whole-document column). So B is a rule the fix owns: the indentation of one line, plus `IndentSize`. It is no longer a prediction of a phase.
- The architecture concern the issue describes, a fix predicting the formatter, goes away because ownership is redefined, not because the column is delegated. See *Issue goals*.

## Mechanism and candidates

This is a behavior change, not a bug. Today's class, for the record: the column is read from the line on which the *preceding statement* starts, and that line can start with code of another list or of another nesting level. SHARED-STMT-007 moves the read to the line on which the *list opens*. The new decision depends on what starts that line, and that is the axis the candidates span.

Dispatch:
- Statement lists: `BlockSyntax.Statements` and `SwitchSectionSyntax.Statements`. Both fixes return early for any other parent (`GetPreviousStatement`/`GetPrecedingSiblingStatement`). Top-level `GlobalStatementSyntax` is no list here (SHARED-STMT-001).
- The opening token: `BlockSyntax.OpenBraceToken`, or `SwitchSectionSyntax.Labels[0]` (`CaseSwitchLabelSyntax`, `CasePatternSwitchLabelSyntax`, `DefaultSwitchLabelSyntax`).

What starts the line of the opening token:

| What starts the opening line | B (SHARED-STMT-007) vs today, outside an initializer | Formatter's column relative to that line |
|---|---|---|
| the `{` itself, at the depth | same | same |
| the `{` itself, off the depth (change doc 4) | differs (follows the `{`) | same as B |
| the block's owner header (`if (…) {`, `=> {`, `} else {`, `try {`, `delegate {`) | same when on the depth | same as B |
| a sibling of the owner (`a++; if (b) {`) | same | same as B |
| **a switch label in front of the owner (`case 1: if (a > 0) {`)** | **B 16, today 20** (measured below) | 20 |
| **an outer unbraced statement (`if (x) if (y) {`)** | **B one level shallower than today** (derived, not run) | today's |
| the section's first label, at the depth | same | same |
| the first label off the depth (change doc 9) | B 18, today 16 | — |
| **the `switch`'s `{` line (`switch (a) { case 1:`, change doc 8)** | **B 12, today 16** | 16 |
| **a statement of another section (`break; case 7:`, change doc 7)** | **B 20, today 16** | 16 |
| another section's label (`case 1: break; case 2:`) | same (16) | same |
| the rest of a multi-line comment (`  end */ if (a > 0) {`) | **B 6, today 12** (measured) | — |
| the rest of a verbatim or raw string (`  def" + F(() => {`) | **B 6, today 12** (measured) | — |
| a tab in the line's whitespace | unspecified in the spec; two existing tests pin values (see Q2) | — |

The bold rows are where B's letter and "the column the list gets when it is laid out from that line" (the reason given with Q1-B, and the `Why:` of SHARED-STMT-007) give different columns. See Q1 and Q3.

## Breaking inputs

Failure classes that reach the change:
- FC-007: the result raises RH5204 in the edited line. Measured; see below.
- FC-008: Fix All with a stale opening line.
- FC-015/FC-016: one owner for the column (RH5103, the blank-line owner, RH5011).
- FC-022: a string literal on the opening line.
- FC-027: the parents of the block.
- FC-003: both sides of each boundary in the table.
- FC-033: LF and CRLF.

Matrices: *Parents of the handled node* applies (statement in a block or a section, and the block's owner). *Trivia in a gap* applies to the gap the fix rebuilds, which is unchanged by this run and pinned by the SHARED-STMT-004 tests.

**Measured today** (`scripts/apply-fix.sh RH5002 /tmp/sk03/rh5002` and `RH5103 /tmp/sk03/rh5103`; LF and CRLF give identical results; all fixtures compile under `scripts/compile-fixture.sh`):

`label_block.cs` (RH5002), today `if` at 20; B gives 16:
```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1: if (a > 0) {
                a++; if (a > 1) { }
            }
                break;
        }
    }
}
```
Observed: `+                    if (a > 1) { }` (column 20).

`comment_led.cs` (RH5002), today 12; B gives 6, the column of `end` (2) plus 4:
```csharp
class C
{
    void M(int a)
    {
        /* note
  end */ if (a > 0) {
            a++; if (a > 1) { }
        }
    }
}
```
Observed: `+            if (a > 1) { }` (column 12).

`verbatim_line.cs` (RH5002), today 12; B gives 6, the column of `def` (2) plus 4. Neither RH5402 nor RH5205 reports this input (`--diagnostics-only`: `no-diagnostic` for both):
```csharp
using System;

class C
{
    void M()
    {
        var s = @"abc
  def" + F(() => {
            int value = 1; if (value > 0) { }
        });
    }

    static string F(Action a) => "";
}
```
Observed: `+            if (value > 0) { }` (column 12).

`lambda_one_line.cs`:
- RH5002 on `Action<int> f = value => { value++; if (value > 0) { } };`: today `if` at 12, and B also gives 12.
- RH5103 on `Action<int> f = value => { value++; value--; };`: `no-fix-offered` (RH5103-005, kept by Q2).
- The two rules still disagree on this shape. Nothing visible changes, but the change doc's "it makes the four fixes agree" is not true here.

RH5103 `case7.cs` (`break; case 7: M(x); break;` under `case 6:`), `case8.cs` (`switch (a) { case 1: a++; break; }`), and `case9.cs` (label `case 1: a++; break;` in column 14): today `break;` goes to 16 in all three. This confirms the spec author's "before" values.

**FC-007, measured** with `scripts/apply-fix.sh --diagnostics-only RH5204 /tmp/sk03/after`, on hand-written after-states (LF; CRLF identical):

| After-state | Moved line reported by RH5204? |
|---|---|
| change doc 4 as specced (`if` at 10, `{` at 6) | yes, `(7,11)`; today's 8: no |
| `label_block` as specced (16) | yes, `(10,17)`; today's 20: no |
| change doc 7 as specced (20) | yes, `(9,21)`; at 16: no |
| change doc 8 as specced (12) | yes, `(6,13)`; at 16: no |
| change doc 9 as specced (18) | yes, `(8,19)`; at 16: no (only the label line, `(7,15)`) |

RH5204 reports only lines that start with a keyword (RH5204-001), so the unmoved siblings `a++;` are not reported while the moved `if`/`break` is. Change doc 4 follows B's principle unambiguously and is not in question. The others are the class of Q1. The test implementer must not assert that the result is free of other RH diagnostics in these cells.

**Derived, not run (FC-008):** Fix All and the order of single fixes when another fix of the same batch moves the list's opening line. Example, RH5103 on both statements:
```csharp
    void M(int a)
    {
      a++; if (a > 0) {
            a--; a -= 2;
        }
    }
```
- The fix of `if` moves `if (a > 0) {` to column 8. The fix of `a -= 2;` reads the `{` line.
- Batch Fix All reads the original line (column 6) and gives 10. Applying `if` first and then `a -= 2;` gives 12.
- Today RH5103 gives 12 in both orders, because it reads `a--;`'s line.
- Rare: a `{` behind a statement on its line, which RH5402 and RH5103 report. The letter ("as that line stands in the document") decides the output, so nothing is in question. The test implementer should pin the Fix All result of one such cell so the behavior is a decision, not an accident.

**Candidate inputs the test implementer must cover:**

Existing tests found by `rg` on the requirement tags; many pin today's columns and change:
- `RH5103…AnalyzerTests`: `VerifySplitStatementCompensatesWhenLineStartsWithAnotherSectionsLabel`, `VerifySplitStatementDoesNotCompensateWhenLineStartsWithAnEarlierSiblingSectionsStatement`, `VerifyStatementBehindStatementOnCaseLabelLineIsFixedToSectionIndentation`, `SwitchSectionChainInsideObjectInitializerFixAllKeepsLabelRelativeIndentation`, `TabIndentedBlockChainFixAllPreservesExactIndentation`, and the `FixMovesAStatementBehind…` series.
- `RH5029…AnalyzerTests` and `RH5002…AnalyzerTests`: the `VerifyNoCodeFixWhen…InsideObjectInitializer` and `…LabelContinuation…` tests.
- `RH3208…AnalyzerTests`: the SHARED-AFTERBRACE-002 initializer refusals.

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | Every withheld initializer member: comment tail, wrapped argument, nested unbraced statement, closing brace, label continuation without an own-line statement — RH5002, RH5029, RH3208 | offered, column = opening line + 4 | the `VerifyNoCodeFixWhen…` tests pin the refusal; update them |
| 2 | One cell inside an anonymous object, one inside a collection initializer, one inside a `with` initializer (`HasAnchorScopeAncestor` keyed on `InitializerExpressionSyntax`/`AnonymousObjectCreationExpressionSyntax`) | as row 1 | anonymous object: `…InsideAnonymousObject` (RH5029); `with` and collection: none found |
| 3 | Sibling off the list's column, in an initializer and in a method body (E2, E4) | opening line + 4; sibling unchanged | none found for B |
| 4 | `{` off the depth (change doc 4); lambda block under the lambda (change doc 3) | 10; 28 | none found for B |
| 5 | Opening line starts with the owner header (`if (a > 0) {`), `} else {`, a sibling (`a++; if (b) {`) | line + 4 | `FixMovesAStatementBehindAnIfStatementWithABlock` (check) |
| 6 | `case 1: if (a > 0) {` (label in front of the owner) | per Q1 | none found |
| 7 | Change docs 7, 8, 9 | per Q1 | RH5103 tests above |
| 8 | Section labels: several labels, first label spans lines, `default:`, pattern label with `when` | first label's line + 4 | `…WhenSecondOfTwoLabelsSpansMultipleLines`, `…WhenGuardSpansThreeLines` |
| 9 | Opening line starts inside a comment / a verbatim string | per Q3 | none found |
| 10 | Tab in the opening line's whitespace | per Q2 | `TabIndentedBlockChainFixAllPreservesExactIndentation` (RH5103), `RH5029…:824` |
| 11 | Fix All with an opening line moved by another fix of the batch (above) | Fix All reads the original line | none found |
| 12 | RH3208 with the local function on its list's opening line (`case 1: int M() => 1; /* a⏎b */ M();` and behind `{`) | opening line read after its own formatting of the local function; that line is in front of the target and unchanged | none found |
| 13 | RH5103-005 boundary: `{` on the preceding statement's line (withheld) vs one line above (offered) | unchanged | the RH5103-005 tests |
| 14 | CRLF for one offered initializer cell and one RH5103 cell | as LF | `…WithCarriageReturnLineFeed` variants exist for the label cases |

The SHARED-AFTERBRACE-002 initializer example (RH3208, wrapped argument) is derived, not run, by the spec author's own account. Its converted block's layout has to be confirmed by the test, not copied (FC-035).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `BlankLineCodeFixUtilities` (statement blank-line fixes, RH3208, RH5030) | Must change. The column becomes SHARED-STMT-007's. `CanInsertBlankLineBefore`, `TryGetIndentation`, `TryGetListIndentation`, `StartsLineBehindComments`, `GetLineStartToken`, and `GetPrecedingSiblingStatement` lose their purpose, and `TryInsertBlankLineBefore` no longer returns `false` |
| `StatementShouldBePrecededByABlankLineCodeFixProviderBase` registration | Must change. The `CanInsertBlankLineBefore` guard goes |
| RH3208 fix registration (`CanRegister…`, line 177) | Must change. Same guard |
| RH5103 fix `GetIndentation` | Must change, to the same owner (FC-015). `HasEditableLeadingGap` stays (RH5103-004/005) |
| RH5030 fix | Must stay. It never moves a statement (RH5030-003), but it shares the owner, and its tests must stay green |
| RH5011 fix | Changes if the lead takes RH5011-005 in (see *Issue goals*); otherwise not involved, but SHARED-STMT-007's first sentence must then be narrowed |
| `Reihitsu.Core` `SyntaxIndentationUtilities` | `ComputeAnchorDerivedIndentation` and `IsWithinSwitchSectionLabelRegion` lose their only callers, so they go with their Core tests (`SyntaxIndentationUtilitiesTests.cs:433-624`). `ComputeStatementIndentLevel` loses its `src` callers. `HasAnchorScopeAncestor` must stay (`TargetAttributePlacementCodeFixProviderBase`), and so must `ComputeIndentLevel` (formatter depth) |
| Analyzers | Not involved |
| Formatter / entry points | Not involved (no prediction added; question 10: none) |
| Fix All | Involved through the batch fixer (row 11) |
| Rule page `documentation/rules/RH5103.md` | Its "case label spans several lines" hint is obsolete under SHARED-STMT-007. The single-line-switch hint depends on Q1. Lead's call |
| `sdd/specs/shared/code-fixes.md` SHARED-FIX-007 | Must reference SHARED-STMT-007 as a departure (see *Internal choices*) |

## Refuse option

- **Refuse:** keep today's three rules and the initializer refusal (Q1-A). The maintainer has rejected this.
- **Declare a shape unsupported:** not an option. The change deletes every special case the refusal needed (`TryGetListIndentation`, the label-continuation fallback, `ComputeAnchorDerivedIndentation`, `IsWithinSwitchSectionLabelRegion`) without any declaration. A shape whose declaration would delete nothing further is not declared (`sdd/policy.md`).
- **Cost of the requested change:** a net deletion. About 150 production lines go (the methods listed under *Surfaces*, plus the RH5103 branch comment), against about 20 new lines that find the opening token's line and add `IndentSize`. There is no new type and no new mechanism. Existing helpers are `SyntaxTokenPositionUtilities.GetLine` and `FormattingTextAnalysisUtilities.GetLeadingWhitespace`.
- **Is the class rare:**
  - The cells that change visibly outside initializers need a `{` or a label behind other code on its line (RH5402 and RH5103 report these), an off-depth `{` or label (RH5204 reports these), or a sibling off its column.
  - The verbatim-string cell is reported by no rule I found, but it needs a multi-line string ending on a K&R lambda's line.
  - Inside initializers, the formerly withheld members are rare too, but offering them is the point of the answer.
- **Other simpler option:** none. B is already the smallest rule.

## Output questions

The lead's decision 3 treated the switch cases as following Q1-B to the letter. That holds only if the maintainer's answer is the letter alone. The Q1-B text the maintainer answered also gave its reason: "This is the column the formatter gives the statements of a block when it lays the block out from that line". For the class below, that reason gives a different column than the letter, and that is true for a block too, not only for sections. So the class stays in question (`maintainer.md`, answered pattern). Q2 is in question because an existing test pins an output that the spec now leaves unspecified. Q3 is a case of the run whose output looks wrong.

### 1 · Statement blank-line fixes and RH5103 — the line a statement list opens on starts with code of another nesting level

Input A, a block behind a `case` label (RH5002 · If statements should be preceded by a blank line):
```csharp
        switch (a)
        {
            case 1: if (a > 0) {
                a++; if (a > 1) { }
            }
                break;
        }
```
Before (`main`):
```csharp
            case 1: if (a > 0) {
                a++;

                    if (a > 1) { }
            }
```
Input B, a switch on one line (RH5103 · Code must not contain multiple statements on one line):
```csharp
        switch (a) { case 1: a++; break; }
```
Before (`main`):
```csharp
        switch (a) { case 1: a++;
                break; }
```
Input C, a section label behind a statement of another section (RH5103):
```csharp
            case 6:
                break; case 7: M(x); break;
```
Before (`main`):
```csharp
            case 6:
                break; case 7: M(x);
                break;
```
After, A (recommended), one level below the line, whatever starts it (the spec as written):
```csharp
// Input A
            case 1: if (a > 0) {
                a++;

                if (a > 1) { }
            }
// Input B
        switch (a) { case 1: a++;
            break; }
// Input C
            case 6:
                break; case 7: M(x);
                    break;
```
After, B, the column the statements get when the code that starts that line keeps its place and the rest is laid out by nesting (today's output in these cases):
```csharp
// Input A
            case 1: if (a > 0) {
                a++;

                    if (a > 1) { }
            }
// Input B
        switch (a) { case 1: a++;
                break; }
// Input C
            case 6:
                break; case 7: M(x);
                break;
```
Both sides of the boundary: where the line starts with the `{` itself, the owner of the block (`if (a > 0) {`), a sibling of the owner, or the section's own first label, A and B give the same column, which is the column the spec's examples show (for example `if (a > 0) {` → 12, `case 1: break; case 2: …` → 16).

Why A: these shapes are all rare (code another rule already reports), and A is one rule with no depth model. B has to count nesting levels between the line's first code and the list. The cost of A is that indentation rule RH5204 reports the moved line in Inputs A, B and C, and with B it does not.

### 2 · RH5103 and the statement blank-line fixes — the line the list opens on is indented with tabs

Input (RH5103, the existing test `TabIndentedBlockChainFixAllPreservesExactIndentation`; `→` is a tab):
```csharp
→void Method()
→{
→→int first = 1; int second = 2; int third = 3;
→}
```
Before (`main`): `→→int second = 2;` and `→→int third = 3;`. The RH5103 fix copies the preceding line. The statement fixes write spaces by depth in a method body, and inside an initializer they copy the line and add four spaces (the existing RH5029 test at `RH5029…AnalyzerTests.cs:824` pins `→→→→····var y = 1;` below `→→→→case 0:`).

After, A (recommended), the whitespace of the opening line as written, then four spaces:
```csharp
→{
→→int first = 1;
→····int second = 2;
→····int third = 3;
```
After, B: one more tab than the opening line when that line is indented with tabs only, otherwise as A:
```csharp
→{
→→int first = 1;
→→int second = 2;
→→int third = 3;
```
Why A: it is one mechanism, and it keeps the RH5029 initializer test. B needs a special case for a shape that "Tab characters must not be used" (RH5601) already reports. At a tab width of 4 both put the statement in the same visible column.

### 3 · Statement blank-line fixes — the line a block opens on starts inside a multi-line comment or string

Input (RH5002 · If statements should be preceded by a blank line):
```csharp
        /* note
  end */ if (a > 0) {
            a++; if (a > 1) { }
        }
```
Before (`main`):
```csharp
  end */ if (a > 0) {
            a++;

            if (a > 1) { }
        }
```
After, A (recommended), the spec as written: one level below the first character of the line (`end`, column 2):
```csharp
  end */ if (a > 0) {
            a++;

      if (a > 1) { }
        }
```
After, B: the fix is not offered when the line the list opens on starts inside a comment or a string; the diagnostic stays.

The same holds for a K&R lambda behind the last line of a verbatim string (`  def" + F(() => {`). There the result is column 6 under A and no fix under B. Today it is column 12.

Why A: the case needs a block brace behind other code and a multi-line comment or string ending on the same line, so it is rare, and A adds no special case. B withholds a fix that is offered today.

## Internal choices

- **SHARED-STMT-007's first sentence is wider than its fixes.** "A code fix that moves a statement of a block or of a switch section to the start of a new line MUST …" covers every such fix. That includes RH5011-005 (column of the `break` line), the RH5402/RH5403/RH5417 fixes (which lay statements out through the formatter and move the opening line themselves), and RH5011, all of which state other columns. Recommendation: scope the sentence to the fixes the next paragraph lists, and add RH5011 if the lead takes it in. This is a spec conflict (question 3), and it is internal wording.
- **SHARED-STMT-007 `Why:` is false for the class of Q1.** It says "One level below that line is where the list's statements stand when the list is laid out from it". Inputs A to C show it is not. Under answer A, reword it to say the column follows the line as written, whatever starts it. Under B, the normative text changes instead.
- **The change doc's claim is false, and its list is incomplete.** "Nothing else changes: where a list's statements stand where the line its list opens on puts them — the normal case — every fix gives the same output as before." Input A of Q1 has its sibling `a++;` exactly where the opening line puts it (16), and the output still changes (20 → 16). The list of visible changes also lacks the label-led block (Q1 Input A), the comment-led and string-led opening lines (Q3), and the tab output (Q2). Recommendation: the spec author lists them once the answers are in, and narrows the claim to "where the opening line is where formatting puts it".
- **SHARED-FIX-007 conflict.** It requires the changed code to be laid out as the formatter lays it out. B departs from that wherever the opening line is not where formatting puts it, and in the class of Q1 even relative to that line. The maintainer chose that (rejecting C). Recommendation: SHARED-FIX-007 names SHARED-STMT-007 as a departure, so the two specs do not contradict each other.
- **One owner.** The RH5103 fix and `BlankLineCodeFixUtilities` should call one helper for SHARED-STMT-007 (FC-015). Today's two copies are the cause the issue names.
- **Tab coverage sentence.** It cannot stay as "unspecified" while two existing tests pin tab outputs. Q2 decides it.

## Issue goals

- **"Fixes no longer compute an indentation column themselves"** — drop. Under the answered output B, the column is a rule of the fix, and the node-level entry points never choose their target's first-token column (FMT-PIPE-017/018), so no formatter call can supply it without moving the list's other statements (see *Premise*). The goal's purpose, no prediction of a phase and no refusal, is met: SHARED-STMT-007 is the fix's own decision, not a model of the formatter. No visible change. The PR can still say `Closes`, because the issue allowed "or closed with the reason" for the mechanism, and its refusal goal is met.
- **"Delete the refusal inside an initializer"** — keep. The spec does this.
- **"Every existing code-fix test passes unchanged except those that pinned the refusal"** — change. The tests that pin today's columns in change doc items 2–9, the RH5103 tab test (Q2), and the RH5103 initializer Fix All test change too. That follows from the answered output, so nothing visible is in question beyond Q1–Q3.
- **Stale references in the issue:**
  - `AGENTS.md` no longer holds "Formatting-aware code fixes should delegate final layout…"; that sentence is in `sdd/formatter-architecture.md`.
  - `sdd/specs/shared/after-brace.md` is `blank-line-after-brace-fixes.md`.
  - `Lane: bug-fix` was replaced by the lead.
- **Scope: RH5011.** The issue names "RH5001–RH5021", and Q1 as asked and answered (`00-lead.md`) named "RH5001–RH5021, RH5029". RH5011 is in that range, and its fix moves a statement (RH5011-005), so the reason of answer B gives it exactly one column (16 in the spec author's example). Recommendation: take RH5011-005 into this run as an answered-pattern case rather than a follow-up. Otherwise SHARED-STMT-007's universal first sentence contradicts RH5011-005 (see *Internal choices*), and the decision keeps a third owner.

## Architecture findings

- **Today:** `BlankLineCodeFixUtilities.TryGetIndentation` and `RH5103…CodeFixProvider.GetIndentation` both own the column of a moved statement, with different rules. E3/E4 of `01-spec-author.md` show them disagreeing on the same input. `RH5011…CodeFixProvider` owns a third rule (RH5011-005). The run's change resolves the first two if both call one owner. RH5011 stays a separate statement of the same decision unless the lead takes it in (*Issue goals*). The structural change stays within the components the run changes and deletes more than it adds; it is not escalation 9.
- **After the change:** no prediction of a phase remains. The column is SHARED-STMT-007's own rule.

## Follow-up candidates

- RH5011-005, only if the lead does not take it in (see *Issue goals*). It is spec author 02's candidate, with its question as written there.
- RH5103 and RH5002 still disagree on a block whose `{` stands on the preceding statement's line (`Action<int> f = value => { value++; …; };`): RH5103 withholds (RH5103-005, kept by Q2 of the run), and RH5002 moves the statement to 12 (today and under B). Nothing in this run changes it. A follow-up would ask whether RH5002 should withhold there too or RH5103 should give 12. Low value; the lead may drop it.

Fixtures used are under `/tmp/sk03` and are deleted after this handover.
