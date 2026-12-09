Role: skeptic
Commit: b5a5efe
Verdict: #1775: proceed; #1961: proceed, goal widened (the class is wider and fails in two ways); #1957: proceed, goal widened (the class is wider, and it does not share the shared-line helper's mechanism)

The prompt carried no intended fix or verdict. The issues' own cause statements and their agent comments are proposals; I checked each against runs, below. Code at b5a5efe equals `main` 09320fb in `src/` (the run has changed only `sdd/`). Fixtures lived under `/tmp/sk/` and are deleted. `apply-fix.sh` parses with the default parse options (documentation mode `Parse`); the analyzer tests use `Diagnose`.

## thoenissen/Reihitsu#1775

### Premise

Real, reached by every member fix in the IDE (the code-fix caller). Two owners write the break in front of and behind a member: `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (line's whitespace, line must begin with a member, whitespace-only gap) and the private branch in `TargetAttributePlacementCodeFixProviderBase.PlaceAttributeListAsync` (in front only, depth spaces from `CreateCloseBracketTrailingTrivia`, any line). The attribute base then calls the helper for the side behind, so one fix uses both rules. The befores in `01-spec-author.md` and the change doc stand; I re-ran two cells (below) and they match.

One sub-claim of the issue is stale: "`public int A { get => 1; } /** c */ public int B => 2;` is offered and stays on one line in `Parse`". On `main` it is withheld:

```
/tmp/sk/g/a.cs:  class C { public int A { get => 1; } /** c */ public int B => 2; }   (three lines, as written)
scripts/apply-fix.sh RH3209 /tmp/sk/g  ->  == a.cs [LF] == no-fix-offered ; == a.cs [CRLF] == no-fix-offered
```

(`IsCommentGapToSiblingMember` checks for trivia other than whitespace, so the kind of comment does not matter.) Answer 2A makes the point moot.

### Mechanism and candidates

Mechanism: a member fix decides on its own whether and where to break the gap to a sibling on its line. It breaks only a gap of whitespace only, on a line that begins with a member, and copies that line's whitespace. The attribute base breaks the gap in front on any line at the declaration's depth. So for one input the two paths disagree on the column and on whether to break, and neither path breaks a gap that holds a comment.

Dispatch (the callers come from `rg -l 'FormatMemberOnLinesOfItsOwnAsync|SharesLineWithSiblingMember' src` and the four bases):

| Path | Rules (complete) | Fix All provider |
|---|---|---|
| `ExpressionBodyToBlockCodeFixProviderBase` | RH3205, RH3206, RH3207, RH3208 | BatchFixer |
| own provider → helper | RH3202, RH5110, RH5404, RH5417 | DocumentOrder |
| own provider → helper | RH2001 | DocumentOrder (solution scoped) |
| own provider → helper | RH3203, RH5111, RH5113, RH5401, RH5408, RH5419 | BatchFixer |
| `GetOnlyMemberExpressionBodyCodeFixProviderBase` | RH3209, RH3210 | DocumentOrder |
| `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` | RH5412–RH5416, RH5418 | BatchFixer |
| `TargetAttributePlacementCodeFixProviderBase`, separate-line mode, list of a `MemberDeclarationSyntax` | RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525 (RH5517 also on enum members) | BatchFixer |

RH5501/RH5503/RH5523/RH5527/RH5530 use the same base, but their lists belong to no member of a member list, so they are not involved. The member-list owners (`MemberDeclarationSyntax.Parent`) are the type body, the namespace body, the file-scoped namespace, the compilation unit (top-level types and global statements, so RH3208's local function in top-level code), and the enum body (separator: the comma).

### Breaking inputs

Failure classes that reach the changed code: FC-003, FC-004, FC-015, FC-016, FC-019, FC-021, FC-040, FC-008 (see #1961), FC-033 (documentation mode of the harness). Matrices that apply: *Trivia in a gap*, *Documentation-comment ownership* (the change moves a member's first token with its leading trivia), and *Both sides of a removed token* only for RH5412-family `{ }`→`;` (already pinned by the RH5412 shared-line tests, `VerifyFixGivesAClassThatSharesItsLineWith…`).

Class matrix of the separation (each cell under LF and CRLF; a cell holds when the output is what SHARED-FIX-007 / SHARED-ATTR-026 give, nothing is dropped (SHARED-FIX-003), and a second iteration changes nothing):

| Axis | Members |
|---|---|
| Path | helper caller; attribute-placement caller |
| Side | sibling in front; sibling behind; both |
| Gap | empty (`int _a;int M() => 1;`); spaces; `/* c */`; two comments `/* c */ /* d */`; `/** c */` under `Parse`/`Diagnose`; `/** c */` under `None`; `/* c */ /** d */` mixed under `Parse`; multi-line `/* a⏎ b */` (left unspecified / RH3209 withheld) |
| Line start | depth spaces; spaces off depth; tab; nothing (column 0, compilation unit) |
| Line begins with | the changed member; a member in front; a comment whose text starts on the line, then a member; a type's header (one-line type); a sibling's continuation; the tail of a multi-line comment |
| Owner | type body; namespace; compilation unit; enum (comma) |

Cells I want named because they can break, each with the existing test or "none found" (search: test names with `Comment`, `Tab`, `Sibling`, `SharesItsLine` in the rule's test classes):

1. **A documentation comment the token behind owns, when the implementation writes that token's leading trivia** (FC-004, drop risk). Today both write sites set the token's leading trivia to whitespace (`original.WithLeadingTrivia(indentation)` in the helper; `rewritten.WithLeadingTrivia(updatedCloseBracket.TrailingTrivia.Skip(1))` in the attribute base). Today they only run on whitespace gaps. Once a comment gap is broken, a `/** c */` under `Parse` in front of the token behind is lost unless it is kept. Input (RH5511, both sides):
   ```csharp
   class C
   {
       int _x; /** c */ [A] C() { } /** d */ int _y;
   }

   class AAttribute : System.Attribute
   {
   }
   ```
   `scripts/apply-fix.sh RH5511 /tmp/sk/ad` today, LF and CRLF alike, 1 iteration: `    int _x; /** c */ [A]` / `    C() { } /** d */ int _y;`. `scripts/format.sh` on the input gives `    int _x;` ⏎ ⏎ `    /** c */ [A]` ⏎ `    C()` … ⏎ ⏎ `    /** d */ int _y;`. None found for the attribute path; for the helper path the spec examples (RH3202 `/** d */`, RH3209 `/** c */`) cover it.
2. **The same input under `None`**: `/** c */` is then trailing trivia of the `;` in front and stays behind it (spec). Whole-document formatting (the CLI parses with `CSharpParseOptions.Default`, i.e. `Parse`) would later move it, so the fix's result is final only under `Parse`/`Diagnose` (FC-040). This is the subject of the pending question (a). Existing: RH7101 `FixKeepsAnOrdinaryCommentInTheGapInFrontBehindTheMemberInFrontInDocumentationModeNone` shows the harness switch (`ApplyDocumentationModeNoneToTestProject`). None found for the shared-line callers.
3. **Mixed ownership in one gap**: `int M() => 1; /* c */ /** d */ int _b;` under `Parse` (RH3202). The spec gives `} /* c */` ⏎ `    /** d */ int _b;` only if Roslyn ends the `;`'s trailing trivia in front of `/**`. Read the ownership from the parse in the test; I did not run it. None found.
4. **Empty gap**: `int _a;int M() => 1;int _b;` (no trivia at all). Today the helper treats it as whitespace (`All` over an empty list). None found.
5. **Line begins with a comment, then a member**: `/* x */ int _a; int M() => 1; /* c */ int _b;`. The separated code starts with the whitespace in front of `/* x */`. Existing for the whitespace gap: RH3202 `FixSeparatesTheMemberBehindWhenTheConvertedMethodBeginsItsLineBehindAComment`; none with a comment gap.
6. **Attribute path on a line that does not begin with a member** (SHARED-ATTR-026 breaks there, the helper does not): a one-line type (spec example), and a sibling's continuation (`private int _x = F(⏎        1); [A] C() { } int _y;`). None found for the continuation.
7. **Enum members** (RH5517 on `enum E { A, [X] B, C }`): the comma belongs to no member, so nothing is separated. The spec author ran it: `A, [X]` / `B, C`. Pin it, because SHARED-ATTR-026's "whatever that line begins with" must not reach the comma. None found.
8. **RH3208 local function as a global statement** (top-level code, two on one line): the member list is the compilation unit. None found.
9. **Fix All with a comment gap between two reported members**, for a BatchFixer caller (RH3203, RH5412 nested, RH5511): after the change both fixes edit the comment gap. This is the #1961 class with a new gap axis. None found.

Existing tests whose asserted output the change doc changes (the test implementer updates them, `coverage-first.md`):
- RH3202 `FixKeepsACommentBetweenTheConvertedMethodAndTheMemberBehindItAndDoesNotSeparateThem`, `FixKeepsACommentBetweenTheMemberInFrontAndTheConvertedMethodAndDoesNotSeparateThem`.
- RH3202 `VerifyFixKeepsDelimitedDocumentationBehindPreviousMemberWhenMethodSharesItsLine` (`private int _a; /** d */ public int M() => 1;` → today `/** d */ public int M()` with the body under column 20). The spec author did not name it. Under `Diagnose` it is the documentation-comment case of pending question (a).
- RH5513 `FixKeepsACommentBetweenAFieldAndTheAttributeListAndDoesNotSeparateThem`.
- RH5511 `VerifyCodeFixUsesSpacesRegardlessOfSurroundingTabIndentation` pins 1a (sibling in front, tab), which stays. The side behind with a tab (1b) has no test: none found.
- RH3209/RH3210 no-fix tests for `/* c */` and `/** c */` gaps (around `RH3209…AnalyzerTests` line 2188, `RH3210…AnalyzerTests` line 782).

Unchanged by the run and already pinned: the whitespace-gap separation per caller (`VerifyFixGives…ThatSharesItsLineWith…ALineOfItsOwn` in RH2001, RH3203, RH5110, RH5412, RH5419), the comment-tail line (`FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment`), and the `{ /** d */ public int M()` line beginning with a brace (`VerifyFixKeepsDelimitedDocumentationBehindOpeningBraceWhenMethodSharesItsLine`).

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `BlankLineCodeFixUtilities` (helper, comment-gap guard) | must change |
| `TargetAttributePlacementCodeFixProviderBase` | must change (private in-front branch; column of the side behind) |
| `GetOnlyMemberExpressionBodyCodeFixProviderBase` (RH3209/RH3210 withholding) | must change (withhold only for the multi-line-comment gap) |
| Other callers listed above | must stay (they inherit the helper) |
| Analyzers | not involved |
| Formatter (`MemberLineStartRewriter`, `FormatSplitFieldInContext`) | must stay (it is the reference for the outputs; see Architecture findings) |
| `Reihitsu.Core` | not involved (`SyntaxTriviaUtilities.AreSeparatedByEndOfLine` already gives the one-line test) |
| Rule pages | not involved (corner cases, as the change doc says) |
| Tests | must change (list above) |

### Refuse option

Withholding the fix for a comment gap (2B) and keeping the members on one line (2C, today) were both offered to the maintainer, who chose 2A. For the column, 1C (today) was offered and 1B chosen. So no refusal is open for the decided cells. Cost of the requested change: a token-ownership split of the gap is a cheap syntactic check (which token's trivia list holds the comment), and it removes the comment-gap guard for one-line gaps. No new type is needed.

Declaring a shape unsupported is an option for a shape next to this issue, not for the comment-gap cases 2A decided. See *Output questions*, item 1 (escalation 10).

### Output questions

**1 · Formatter and member fixes — declare "two members joined only across a multi-line comment" unsupported (escalation 10)**

Shape: in a member list, the gap from the last token of one member through the first token of the next member of the same list, where the only line break in the gap lies inside the text of one multi-line comment (`/* … */` or `/** … */`). Excepted: a gap that also holds an end-of-line trivia, or the line break that ends a `//`/`///` comment, a directive, or disabled text. Enum members are excepted if the comma is taken as a member token. Today this shape costs: the RH3209/RH3210 withholding (SHARED-GETONLY-008, multi-line clause; `SharesLineWithSiblingMemberAcrossComment`/`IsCommentGapToSiblingMember`), the "tail of a multi-line comment" clause of SHARED-FIX-007's *line begins with a member*, the unspecified-gap sentence of SHARED-FIX-007, and the formatter's open defect thoenissen/Reihitsu#2074, where `MemberLineStartRewriter` leaves a member behind `*/` against SHARED-COMMENT-012. Common code it would refuse: none that I know of. Moving a member behind the `*/` of a comment that started behind other code is rare.

Input:
```csharp
class C
{
    int _a; int M() => 1; /* c
        d */ int _b;
}
```

Before (`main`): RH3202 converts `M` and leaves `    } /* c` ⏎ `        d */ int _b;` (spec author's run). RH3209 on the equivalent property input: no fix offered. The formatter leaves `d */ int _b;` behind the comment.

After, A (recommended): the input unchanged.
`error: <path>(4,9): unsupported syntax: a member that shares a line with another member across a multi-line comment. The file was left unchanged.` (reason wording illustrative; the spec author words it)
No longer offered on that code: every code fix whose formatted node holds the shape (SHARED-FIX-010), among them RH3202 and the other shared-line fixes listed above, RH3209, and RH3210; this list is not complete.
Declared in a change of its own, together with thoenissen/Reihitsu#2074.

After, B: no declaration. Today's outputs stay, and the case is decided in thoenissen/Reihitsu#2074 (the follow-up candidate in `02-spec-author.md`).

Why A: the shape keeps coming back (this run, #2074, the RH3209 guard, a clause of SHARED-FIX-007), and refusing it deletes the special cases on both the fix side and the formatter side.
Special cases it deletes: the get-only fixes' withholding for a comment that spans lines between two members, the "tail of a comment" exception when a fix decides whether a line begins with a member, and the formatter's open choice of where a member behind such a comment starts.

The run does not wait on this beyond the batch. Until the maintainer answers, it keeps today's behavior for the shape, as the spec draft already does.

**2 · Sibling of pending question (a) — the attribute-placement fixes and a documentation comment in the gap.** Question (a) in `02-spec-author.md` (a `/** */` comment in the gap under `Parse`) also decides the attribute path, on both sides. Add this input to (a), so the boundary is shown on the attribute fixes too (`asking-the-maintainer.md`, *Both sides of a boundary*). Input and today's output are in *Breaking inputs*, item 1. Reading (i) gives `    int _x;` / `    /** c */ [A]` / `    C() { }` / `    /** d */ int _y;` (this matches the lines `scripts/format.sh` writes, without its blank lines). Reading (ii) gives `    int _x; /** c */` / `    [A]` / `    C() { } /** d */` / `    int _y;`. Recommendation as for (a): (i).

### Internal choices

- **One owner of the break.** Route the attribute base's in-front break through the same helper as the side behind, with the column (depth spaces versus the line's whitespace) and the "line begins with a member" condition as its inputs. The alternative is to keep the private branch and align it. Recommended: one path (FC-015). The issue's goal names exactly this disagreement, and two write sites are where the drop risk of *Breaking inputs* item 1 lives. No output differs between the two.
- **Where the comment rule lives.** The token-ownership split is a fix-side statement of what the formatter already does (see Architecture findings). Implementing it in the helper is the narrow choice. Reading the phases' result instead (as `FormatSplitFieldInContext` does for RH7101) would give the formatter's column, the depth, for the separated member, not the line's whitespace that SHARED-FIX-007 now specifies. So for off-depth and tab lines it is not internal: it would change specified output. Recommended: the helper, with the rule stated once there.

### Issue goals

- "One owner decides the break": keep. It is the FC-015 fix, and nothing visible depends on it beyond what answers 1B and 2A decide.
- The issue's own output question recommended keeping the tab (A). The maintainer chose B. Drop the issue's recommendation. It is already superseded, so nothing new is visible.
- "`/** c */` in the gap is offered in `Parse`/`Diagnose` and stays on one line": drop. Stale on `main` (withheld, above). No visible change.
- "Tested for RH5511, RH5513, RH5517 under LF and CRLF with spaces and tabs": keep, and add the side behind with a tab (1b), which has no test.

### Architecture findings

**Four owners of one decision: where the line break between two members on one line goes, and on which line a comment in the gap stays.**
- `MemberLineStartRewriter` + `TokenGapNormalizer.NormalizeGapBeforeToken` (formatter, whole document, FMT-BREAK-007; its remarks: "any comment in the gap stays on the preceding line").
- `ReihitsuFormatter.FormatSplitFieldInContext` (RH7101, FMT-PIPE-029). It reads whether a member shares a line from the phases' layout (`TargetWriteBackUtilities.StartsLineInLayout`). Its remarks state the same carry-over rule the spec now gives SHARED-FIX-007: "a comment in the trailing trivia in front of the gap stays behind its token, and the leading trivia behind the gap, a documentation comment included, goes with its member onto the next line". Pinned by RH7101 `FixKeepsAnOrdinaryCommentInTheGapInFrontBehindTheMemberInFrontInDocumentationModeNone`, `FixStartsTheMemberBehindADocumentationCommentThatSpansLinesInTheGapBehindOnTheNextLine`, and others in `RH7101DoNotCombineFieldsCommentAndDirectiveTests`.
- `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (the helper, predicting the formatter's phase).
- `TargetAttributePlacementCodeFixProviderBase.PlaceAttributeListAsync` (in-front branch).

The run removes the fourth one (internal choice above). It also adds the comment rule to the third, making a third statement of a rule two places already hold. The structure is pre-existing, and the run newly depends on it. Question 10 of my role: the helper predicts FMT-BREAK-007's decision (whether a member starts a line, and where the comment goes), and the attribute base predicts the indentation phase's column (already the case under SHARED-ATTR-008). The safe shape that reads the phases' result exists (`FormatSplitFieldInContext`). Applying it here would change the specified column (internal choices), so it is not a drop-in. The lead decides under `findings.md`. The class is not rare in the sense of the policy (any member fix on two members on one line), but the shapes are uncommon.

### Follow-up candidates

- Escalation 10 for the multi-line-comment shape (Output questions, item 1). If the answer is "in a change of its own", it rides with thoenissen/Reihitsu#2074, which the spec author already proposes to extend with the fix-side input.

## thoenissen/Reihitsu#1961

### Premise

Real, but the run's intake evidence for it is not evidence. `scripts/apply-fix.sh` applies one single fix per iteration and never runs a Fix All provider (`scripts/apply-fix/apply-fix.cs` has no Fix All path). So "converges in 2 iterations" is the normal result for two diagnostics. For every fixture below, apply-fix reports `fixed (1 action(s), 2 iteration(s))`, including the ones whose Fix All holds.

Reproduced with a throwaway probe: a test class per cell in a detached worktree of b5a5efe under `/tmp` (removed afterwards). Each class derived from `AnalyzerTestsBase<TAnalyzer, TCodeFix>`, marked `// <auto-generated/>` so the repository's analyzers skip it. It ran `Verify(source, fixed, t => { t.NumberOfFixAllIterations = 1; t.CodeFixTestBehaviors |= SkipFixAllInProjectCheck | SkipFixAllInSolutionCheck; })` for Fix All in the document, and `SkipFixAllCheck` for the single fixes. `fixed` is the single-fix result from apply-fix, and every single-fix run passed. Command: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Probe"`. The caller is the IDE's Fix All in document, project, or solution.

Results (LF and CRLF identical in every cell):

| Rule | Provider | Input (inside `class C { … }` unless top level) | Fix All in document |
|---|---|---|---|
| RH5412 | BatchFixer | top level `class A { } class B { }` | **fails**: "Expected '1' iterations but found '2' iterations" |
| RH5412 | BatchFixer | top level `class A { }; class B { };` | **fails**: 2 iterations |
| RH5413 | BatchFixer | top level `struct A { } struct B { }` | **fails**: 2 iterations |
| RH5412 | BatchFixer | `    class A { } class B { }` | **fails**: wrong text, a whitespace-only line between `class A;` and `class B;` |
| RH3203 | BatchFixer | `    C() => _x = 1; C(int x) => _x = x;` | **fails**: wrong text, a whitespace-only line between the two constructors |
| RH3205 | BatchFixer | `    public static C operator +(C a, C b) => a; public static C operator -(C a, C b) => a;` | **fails**: wrong text, a whitespace-only line |
| RH5511 | BatchFixer | `    [A] C() { } [A] C(int x) { }` | **fails**: 2 iterations |
| RH5513 | BatchFixer | `    [A] void M() { } [A] void N() { }` | **fails**: 2 iterations |
| RH5517 | BatchFixer | `    [A] int _a; [A] int _b;` | holds |
| RH5113 | BatchFixer | `    int _a⏎        ; int _b⏎        ;` | holds (only the first fix breaks the gap; the second line does not begin with a member) |
| RH5412 | BatchFixer | `    class A { } int _x; class B { }` | holds (sibling between: two gaps) |
| RH5511 | BatchFixer | `    [A] C() { } int _x; [A] C(int x) { }` | holds (sibling between) |
| RH3202 | DocumentOrder | `    internal int M() => 1; internal int N() => 2;` | holds |
| RH3209 | DocumentOrder | `    public int A { get => 1; } public int B { get => 2; }` | holds |
| RH5417 | DocumentOrder | `    void M() { } void N() { }` | holds |
| RH5110 | DocumentOrder | `    class D<T> where T : class { } class E<T> where T : class { }` | holds |
| RH2001 | DocumentOrder (solution) | `    private int A { get; } private int B { get; }` + `int Read() => A + B;` | holds |

Example of the wrong-text failure (RH3203, LF), the verifier's diff against the single-fix result:
```
     C()
     {
         _x = 1;
     }
+   
     C(int x)
```

### Mechanism and candidates

Mechanism: under `WellKnownFixAllProviders.BatchFixer`, each diagnostic's fix is computed on the starting document, and the text changes are then merged. When two reported members of one rule share a line and both fixes rewrite the one gap between them, the merger either drops one fix (a second iteration is needed) or applies both rewrites of the gap (a whitespace-only line between the members). Which of the two happens, and whether the cell holds at all (RH5517), depends on how each fix's text change around the gap is shaped. Membership is decidable: the provider is a BatchFixer, the two members are reported by the same rule, they are adjacent in one member list across one gap on one line, and both fixes break that gap. A fix breaks a gap when the line its member starts on begins with a member, or always on the attribute path in front.

Candidates (dispatch: the providers table under #1775, BatchFixer rows): RH3203, RH3205, RH3206, RH3207, RH3208, RH5111, RH5113, RH5401, RH5408, RH5419, RH5412–RH5416, RH5418, and the ten attribute-placement member fixes. Run: RH3203, RH3205, RH5412, RH5413, RH5511, RH5513, RH5517, RH5113. Not run: RH3206, RH3207, RH3208, RH5111, RH5401, RH5408, RH5414–RH5416, RH5418, RH5419, RH5505, RH5507, RH5509, RH5515, RH5519, RH5521, RH5525. The DocumentOrder providers are not members: they apply the fixes one after another (`DocumentOrderFixAllProvider`, SHARED-FIX-002).

### Breaking inputs

FC-008, FC-017 (one-iteration assertion), FC-033 (apply-fix is not a Fix All harness). Matrix: Provider (each BatchFixer candidate) × Gap between the two reported members (whitespace; after the change also `/* c */` and `/** c */`, *Breaking inputs* item 9 under #1775) × Line start (column 0 at the top level; depth; tab) × Line ending. A cell holds when one Fix All application equals the single fixes in sequence (SHARED-FIX-002). Existing: none found. Each class's `GetFixAllScenario` puts its two diagnostics on separate lines (RH5412's at line 1160 is `First`/`Second` on separate lines). The RH5511/RH5513 tests with `{|#0:[First]|} {|#1:[Second]|}` concern two lists of one member, which is another class.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Fix All of the BatchFixer providers that break the shared-line gap | must change |
| The single fixes | must stay |
| DocumentOrder providers | not involved |
| Analyzers, formatter, Core, rule pages | not involved |

### Refuse option

Withholding is not available. Fix All cannot be withheld for one input class, and the issue's alternative ("the spec states that two iterations are needed") contradicts SHARED-FIX-002, an unchanged requirement. So drop it. A simpler option exists in the repository: `DocumentOrderFixAllProvider`, which RH3202, RH3209/RH3210, RH5110, RH5404, RH5417, and RH2001 already use, and whose cells all hold above. The other option, making the two fixes' edits of the gap identical, depends on the text-diff shape: RH5517 holds and RH5511 fails with the same gap text on the same base. The class is rare (two reported members on one line).

### Output questions

_None._ SHARED-FIX-002 decides every cell: Fix All gives the single-fix result.

### Internal choices

- Fix All provider for the BatchFixer candidates: the existing `DocumentOrderFixAllProvider` versus identical gap edits under the BatchFixer. Consequence of the latter: every caller's change shape has to be proven per cell. Recommended: the existing provider. Its cost is one analyzer run per fix in the document (FC-046 applies only if a test shows it, and the providers above already accept it).

### Issue goals

- "One iteration for RH5412 and the other empty-type rules": widen to every BatchFixer caller in the class, and to "the result equals the single fixes", because the wrong-text failure (RH5412 nested, RH3203, RH3205) needs no second iteration and the iteration check alone would not catch it. This changes Fix All output only toward what SHARED-FIX-002 demands, so nothing is in question.
- "Or the spec states two iterations are needed": drop (SHARED-FIX-002).
- The issue's cause, "BatchFixer drops one of the two overlapping text changes", is half the observed behavior. See *Mechanism*.

### Architecture findings

Two fixes own one gap: the fix of each of two adjacent members rewrites the same trivia, and the BatchFixer merges the rewrites without a shared owner. This is the FC-008 class. The structural option that already exists is the sequential provider (internal choice).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1957

### Premise

Real, reached by the RH2001 fix. The class is wider than the issue states, and it is **not** the shared-line helper's mechanism, so the batching reason in `00-lead.md` ("the fix goes through `FormatMemberOnLinesOfItsOwnAsync`") does not hold for this issue. In the issue's input no gap is broken, and four other callers of the same helper, with the same default formatting step (`FormatNodeInDocumentAsync`), keep the trivia.

RH2001 runs (`scripts/apply-fix.sh RH2001 /tmp/sk/r1957 /tmp/sk/r1957b /tmp/sk/h`). Each fixture is a class with the property, the shown lines behind it, and `int Read() => A + _b;` (`void Write() => A = _b;` for f):

| Fixture | Lines behind `private int A { get; }` | LF result | CRLF |
|---|---|---|---|
| a (issue) | `    #nullable enable` / `    private int _b;` | `#nullable enable` at column 0 | drift CRLF=7, LF=1 |
| d | blank line, `    #nullable enable` | column 0 | drift CRLF=7, LF=2 |
| e | property with `= 1`, then `    #nullable enable` | column 0 | drift |
| f | `{ get; set; }` property, `    #nullable enable` | column 0 | drift |
| g | `    #pragma warning disable CS0169` | column 0 | drift |
| i | `    #nullable enable` in front of the type's `}` | column 0 | drift |
| j | `    // c` / `    #nullable enable` | directive at column 0, comment kept | drift |
| k | `    #nullable enable` also in front of the property | only the one behind moves | drift |
| cmt | `          // c` (10 spaces) | `    // c` (re-indented) | drift |
| mis | `          private int _b;` (10 spaces) | `    private int _b;` (re-indented) | drift |
| wsline | a line of 8 spaces, then a blank line… | whitespace removed (empty line) | drift |
| b | `    #region R` … `    #endregion` | unchanged | no drift |
| c | `    // comment` (at depth) | unchanged | no drift |
| blanks | three blank lines | unchanged | no drift |

Controls with the same lines behind the changed member (`#nullable` at depth; or a misindented `// c` and member), all unchanged, no drift: RH3202 (`internal int M() => 1;`), RH3209 (`public int A { get => 1; }`), RH5412 (`internal class A { }` in a namespace), RH5417 (`void M() { }`).

Whole-document formatting of the CRLF issue input (`scripts/format.sh`) writes CRLF only and puts `#nullable` at column 0. So the LF is not the formatter's whole-document output, and the outdent is the formatter's layout applied outside the node the fix replaces. That is SHARED-FIX-006 (and FC-030), not something SHARED-FIX-003 leaves open. I agree with the spec author against the agent comment's narrowing.

### Mechanism and candidates

Mechanism: the RH2001 fix re-lays out the leading trivia of the token behind the converted property, and that token's indentation, the way a formatter would. A non-region directive goes to column 0, a comment line or the next member's line goes to the member depth, and a whitespace-only line is emptied. Every line break it rewrites there is LF whatever the document uses. A line already in that layout, a `#region`/`#endregion`, and a blank line are left as written. The other callers of the shared-line helper leave that trivia as written. Membership is decidable from the leading trivia of the token behind the property. The cause inside RH2001's path is not established. RH2001's own steps are the Renamer rename, the `SyntaxFactory`-built field, and the replacement; the formatting step is shared with the controls.

Candidates: the token behind the property is the next member's first token or the type's closing brace. Its leading trivia holds non-canonical whitespace, a comment line off depth, a non-region directive (`#nullable`, `#pragma`; a conditional directive there withholds the fix under RH2001-010), or a whitespace-only line. The property kind: get-only (`readonly` added), get/set, with initializer.

### Breaking inputs

FC-030, FC-017 (CRLF), FC-033 (the drift shows only under CRLF; the outdent under both). Cells: every row of the table above that changes, under LF and CRLF, each asserting the input lines kept byte for byte (SHARED-FIX-006, SHARED-FIX-008). Also the rows that hold (b, c, blanks) as the other side of the boundary. Plus the two property kinds (f, e) and the `}` case (i). Existing: none found. RH2001's trivia tests cover directives in front of the property and conditional groups (`…TriviaTests`, RH2001-009/010); none has a non-conditional directive, a misindented comment, or a misindented member behind it.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH2001 code fix | must change |
| `BlankLineCodeFixUtilities` | not involved for this issue (controls hold) |
| Formatter | must stay (whole-document output is correct) |
| Analyzer, Core, rule page | not involved |

### Refuse option

Withholding RH2001 when the token behind holds a directive would hide only part of the class (comments, misindented members, and whitespace lines fail too) and would refuse code people write. It is not a cheap check on the cause. The class is not rare enough to withhold: an indented `#nullable`/`#pragma` or a misindented comment line behind a private auto-property. A simpler option is none that I can name without knowing the cause.

### Output questions

_None._ SHARED-FIX-006 and SHARED-FIX-008 decide every cell: the lines behind the property stay as written, with the document's line ending.

### Internal choices

_None._

### Issue goals

- Title and "Done when" name only an indented `#nullable`. Widen to the leading trivia of the token behind the property: directive, comment line, the next token's indentation, whitespace-only line. Nothing visible is in question, because SHARED-FIX-006 demands it.
- "If the cause lies outside RH2001, retitle": the controls put it in RH2001's path, so no retitle.
- The agent comment's narrowing (only the line ending): not taken, as `00-lead.md` decision 2 already records.

### Architecture findings

_None found._ The cause is not established, so I cannot say whether a second owner is involved.

### Follow-up candidates

_None._

## Whole run

- The three issues do not share one mechanism. #1775 is the helper's separation rule. #1961 is the BatchFixer merging two fixes' edits of the gap that rule writes. #1957 is RH2001-specific, and it reproduces where the helper breaks nothing. The lead decides whether #1957 stays in the run (same component area, behavior-change lane admits it).
- The intake check in `00-lead.md` for #1961 used `apply-fix.sh`, which never runs Fix All. Its "converges in 2 iterations" is the expected single-fix count, not a reproduction.
- No repository file other than this handover was changed. The probe worktree (`/tmp/sk/wt`) is removed, and `git worktree list` shows only the main tree.
