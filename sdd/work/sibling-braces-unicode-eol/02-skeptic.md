Role: skeptic
Commit: 687d5e8
Verdict: output question

Lane: tests — checked the spec diff since 26574fb (`sdd/specs/analyzer/RH5025.md`, `sdd/specs/formatter/pipeline.md`, `documentation/rules/RH5025.md`) against the code. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## Premise

Both goals describe behavior that holds on `main`; a repository caller reaches each.

- **Goal A (RH5025, sibling braces).** Caller: the analyzer on any document, so the IDE and the build. Code: `RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer.OnSyntaxTree` reports the blank line above **every** line whose first token is an `OpenBraceToken`. It makes three exceptions: an interpolation brace (RH5025-006), a block statement after a statement (`BlankLineSpacingPolicy.IsBlockStatementAfterStatement`, RH5025-005), and a line below an active region directive (RH5025-007). It does not check which construct owns the brace. The spec author's run on the RH5025-008 example (5 of 5 reported, LF and CRLF) matches the code.
- **Goal B (FMT-PIPE-007, Unicode terminators).** Caller: the CLI (`scripts/format.sh`) and whole-document formatting. Code: `LineEndingUtilities.DetectEndOfLine` counts every `EndOfLineTrivia` and every `XmlTextLiteralNewLineToken` of length 1 as `\n`. Roslyn produces such trivia for U+0085, U+2028, and U+2029. My own run, with fixtures written byte-exact through Python into `/tmp/sk1081/e` (deleted afterwards):

  | Input (C# string) | `scripts/format.sh` result |
  |---|---|
  | `"class C\u0085{\u0085void M(){}\u0085int x;\r\n}"` | `'class C\n{\n    void M()\n    {\n    }\n    int x;\n}'` |
  | `"class C { void M(){} int x;\r\n}"` | same, all `\n` |
  | `"class C { void M(){}\r\nint x;\r\n}"` (tie) | `'class C\r\n{\r\n    void M()\r\n    {\r\n    }\r\n    int x;\r\n}'` |
  | `"class C // a { // b int x; // c int y;\r\n}"` (U+2028 ending `//` comments) | `'class C // a\n{ // b\n    int x; // c\n    int y;\n}'` |

  A second `format.sh` run printed "Formatted 0 of 4 file(s)". `scripts/compile-fixture.sh` compiled all 4.

**The intake statement in `00-lead.md` is partly wrong.** It says no FMT-PIPE-007 test pins Unicode terminators in detection. Two tests tagged FMT-PIPE-007 already pin the new sentence "a file whose line breaks are all one of these gets `\n`", with data rows `\r`, U+0085, U+2028, and U+2029:

- `Reihitsu.Formatter.Test.Unit.ReihitsuFormatterLineEndingTests.FileWhoseEveryLineBreakIsTheSameOtherTerminatorGetsLineFeed`
- `Reihitsu.Core.Test.LineEndingUtilitiesTests.DetectEndOfLineReturnsLineFeedWhenEveryLineBreakIsTheSameOtherTerminator`

Neither test can falsify a detection that ignores those terminators on CI. Without a counted line break, detection falls back to `Environment.NewLine`, which is `\n` on every CI job (all workflows `runs-on: ubuntu-latest`), so both tests pass either way (FC-017, FC-033). Only a mixed file in which the Unicode terminators outnumber `\r\n` discriminates. No test covers that file, and no test covers the tie (see *Breaking inputs*).

## Mechanism and candidates

_N/A._ (Tests lane; no defect.)

## Breaking inputs

Failure classes that reach the run: FC-003 (the first-element / later-element boundary), FC-013 (analyzer vs. formatter), FC-016/FC-027 (sibling parents and nesting), FC-019/FC-020/FC-021 (trivia in the gap the fix deletes), and FC-017/FC-033 (weak line-ending assertions, above).

Matrix applied: *Parents of the handled node* (the rule handles `OpenBraceToken` under each parent). *Trivia in a gap* applies to the gap the fix deletes. *Picking the last element* applies only as the first/later boundary. Candidate parents were derived from the `OpenBraceToken` owners, not from the issue. An element of a comma-separated list can begin with `{` only in an `InitializerExpressionSyntax` (collection/complex-element, array, multi-dimensional array), a `SwitchExpressionArmSyntax`, a `ListPatternSyntax` subpattern, or a `PositionalPatternClauseSyntax` subpattern. A property-pattern subpattern needs a name, so it never begins with `{`: `o is { { } }` gives CS8503 under `scripts/compile-fixture.sh`. Collection-expression elements, arguments, and tuple elements are expressions and cannot begin with `{`.

Every result below comes from `scripts/apply-fix.sh --diagnostics-only RH5025`, identical under LF and CRLF, and every fixture compiled under `scripts/compile-fixture.sh`.

**RH5025-008 (reported):**

| Cell | Result | Existing test |
|---|---|---|
| Dictionary (complex-element) initializer, later element, element on one line | reported | none found without a comment (only below a comment: `VerifyBlankLineBelowCommentAboveInitializerElementIsReported`, LF only) |
| Multi-dimensional array initializer, later element | reported | analyzer: none found; formatter test `VerifyFormatterRemovesBlankLineBehindCommentBeforeOpeningBraceOfNestedArrayElement` asserts the RH5025 diagnostic below a comment |
| Multi-dimensional array initializer nested inside another initializer (`int[][,] _f = { new int[,] { { 1 },` blank `{ 2 }, }, };`) | reported | none found |
| Switch-expression arm whose pattern begins with a property pattern | reported | none found |
| List-pattern subpattern, later element | reported | none found |
| Positional-pattern subpattern, later element | reported | none found |
| Element above spans several lines (`{` / `"a",` / `1` / `},`), followed by two blank lines, then `{ "b", 2 },` | reported (line directly above the brace); fix deletes the run | none found |
| CRLF | reported, fixed | none found for RH5025-008 |

**Trivia in the gap (dictionary initializer, later element):**

| Cell | Result | Existing test |
|---|---|---|
| End-of-line `// trailing` after `{ "a", 1 },`, blank, `{ "b", 2 },` | reported | none found |
| End-of-line `/* block */` after the element | reported | none found |
| Own-line `//` comment, blank, element | reported | `VerifyBlankLineBelowCommentAboveInitializerElementIsReported` |
| Own-line `#if !NEVER`, blank, element, `#endif` | reported | none found for an element (`VerifyBlankLineBetweenDirectiveAndBlockStatementThatFollowsStatementIsNotReported` is a block statement) |
| Own-line `#pragma warning disable CS0168`, blank, element | reported | none found |
| `#region`/`#endregion`, blank, element | not reported (RH5025-007) | `VerifyBlankLineBelowRegionDirectivesAboveInitializerElementIsNotReported` |
| `#if DEBUG` (undefined), blank, element | not reported: the element is disabled text (RH5025-002) | `VerifyDisabledCodeOpeningBraceDoesNotProduceDiagnostics` covers the class |

Fix: `scripts/apply-fix.sh RH5025` on the trivia fixtures → "2 fixed … 0 not-converged … 0 line-ending-drift" for each directory (1 fixture × LF/CRLF).

**Boundary (FC-003):** the first element of each list. `{`, blank, `{ "a", 1 },` → reported today, also by RH5022. The first switch arm, the first list subpattern after `[`, and the first positional subpattern after `(` → all reported. RH5025-008 leaves this line undecided; see *Internal choices*.

**RH5025-005 (goal A's third shape):** `case 1:`, blank, `{` → reported (the spec author's run). Existing test: none found. `VerifyBlankLineAboveFirstBlockStatementOfBlockIsReported` covers a block, not a switch section.

**FC-013 (analyzer vs. formatter):** I formatted the shapes fixture, which holds all 12 shapes listed under *Internal choices*. `scripts/format.sh` removed every blank line, and RH5025 then reported 0 under LF and CRLF. The formatter also removes the blank line in the `#if !NEVER` and `#pragma` cells. No conflict found.

**FMT-PIPE-007 cells for the test implementer:**

| Cell | Result | Existing test |
|---|---|---|
| U+0085, U+2028, U+2029 each: three of the terminator plus one `\r\n` → all `\n` | holds | none found — the discriminating test |
| Two U+2028 plus two `\r\n` → all `\r\n` (tie) | holds | none found (the lone-`\r` tie is pinned by `ReihitsuFormatterHelpersTests.DetectEndOfLineReturnsCarriageReturnLineFeedWhenALoneCarriageReturnTiesWithIt`) |
| All one terminator → `\n` | holds | `FileWhoseEveryLineBreakIsTheSameOtherTerminatorGetsLineFeed`, `DetectEndOfLineReturnsLineFeedWhenEveryLineBreakIsTheSameOtherTerminator` — pinned; write no new test (`coverage-first.md`) |
| Carriers (doc-comment XML, CDATA, attribute values) with U+2028 | — | `LineEndingUtilitiesTests.LineBreakInside…IsACarrier` (FMT-PIPE-007) — pinned |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5025 analyzer | must stay |
| RH5025 code fix / Fix All | must stay (the sibling cells fix and converge) |
| Formatter (`LineEndingUtilities.DetectEndOfLine`, `LineEndingNormalizationPhase`, blank-line phase) | must stay |
| `Reihitsu.Core` | must stay |
| CLI | not involved |
| Specs RH5025, FMT-PIPE-007 | change (spec author's diff; see *Internal choices*) |
| Rule page `documentation/rules/RH5025.md` | changed by the spec author — visible, see *Output questions* |
| Tests | must change: RH5025-008 cells, the RH5025-005 switch-section cell, the FMT-PIPE-007 mixed and tie cells |

## Refuse option

- **Refuse for goal A:** write no RH5025-008 and keep RH5025-001 as is. Cost: none in production. But the architecture test requires a tagged test for each requirement, and the issue's purpose, which is to state the sibling shapes, stays unmet. Not recommended.
- **Refuse for goal B:** leave FMT-PIPE-007 at "such as a lone `\r`". Its sentence already covers the terminators as "a line break of a single character". Cost of the requested change: one sentence and two or three tests. Proceeding is cheap.
- **Declaring a shape unsupported** is not an option. No refusal, guard, or special case is involved.
- **Simpler option (spec):** state RH5025 as the principle the code implements and the formatter states (FMT-BLANK-008): every line whose first token is an opening brace, minus RH5025-002/005/006/007, with the constructs as examples. See *Internal choices*.

## Output questions

The rule page is a visible surface (`maintainer.md`). Decision 6 in `00-lead.md` calls its change "covered by" the maintainer's answer on thoenissen/Reihitsu#1059 Q2. The recorded answer (a comment of 2026-10-18 that carries the agent footer) says only "reading A: sibling braces stay reported; a clarification". It says nothing about the rule page. The request to adjust the page comes from the body of thoenissen/Reihitsu#1081, which is `agent-filed` and so a proposal. The merged change doc `sdd/changes/2026-11/blank-line-sole-owner.md` also records, under *The RH5025 rule page stays as it is*, that the page describes only the normal case. As I read `maintainer.md`, no answer covers the new page text, so it is in question. The lead could instead keep the page unchanged, which puts nothing in question.

**1 · RH5025 · Opening brace must not be preceded by blank line — rule page text**

Input: the RH5025 rule page, sections *Description*, *Why is this a problem?*, *How to fix it* (examples unchanged).

Before (`main`):
```markdown
No blank line may appear between a declaration and its opening brace.

A blank line before the opening brace separates a declaration from its body, making it harder to see that the brace belongs to that declaration.

Remove the blank line between the declaration and its opening brace. The code fix applies this change automatically.
```

After, A (recommended):
```markdown
No blank line may appear directly above a line that begins with an opening brace: neither between a declaration or a statement and the brace of its body, nor between two elements of a list, such as the entries of an initializer or the arms of a switch expression, when the next element begins with a brace.

A blank line before an opening brace detaches the brace from the code it belongs to: it separates a declaration from its body, making it harder to see that the brace belongs to that declaration, and it splits a list of elements into parts.

Remove the blank line above the opening brace. The code fix applies this change automatically.
```

After, B: the page stays as it is on `main`.

Why A: the rule reports blank lines above initializer entries and switch arms, and today's page does not tell a user who sees that diagnostic why it applies.

## Internal choices

1. **The first element of a list (RH5025-008's "follows an earlier element").** Today `{`, blank, `{ "a", 1 },` is reported, and so are the first switch arm, the first list subpattern, and the first positional subpattern. The formatter removes the same line, and RH5022 also reports it. RH5025-008 says it "does not decide that line". Options:
   - (a) Drop "and that element follows an earlier element of the same list". The requirement then covers every element that begins with `{` and notes that RH5022 also reports the first one.
   - (b) Keep the hole.

   Recommend (a). It states today's output, which does not look wrong: RH5025-005 already specifies the same RH5025/RH5022 double report for a first block statement, which the maintainer decided under option A of `blank-line-sole-owner.md`. It also removes an explicit gap from an enforced spec. No visible output changes either way.
2. **RH5025-001's list reads as complete, but the code reports more.** The analyzer also reports these shapes, which RH5025-001 does not name; all were checked in `/tmp/sk1081/a` and compile:
   - `r with`, blank, `{ A = 1 }`
   - `int[] a =`, blank, `{ 1 }` (array initializer without `new`)
   - `L =`, blank, `{ 1 }` (collection initializer assigned to a member)
   - `{ Length: 0 } or`, blank, `{ Length: 1 }`
   - `not`, blank, `{ Length: 2 }`
   - `case`, blank, `{ }:`
   - `o is P`, blank, `{ X: 1 }`
   - `X:`, blank, `{ }` (nested property subpattern)

   Options:
   - (a) Write "such as" before RH5025-001's list.
   - (b) Restate RH5025-001 (or RH5025-001 together with RH5025-008) as FMT-BLANK-008's principle: every line that begins with an opening-brace token, except RH5025-002/005/006/007.
   - (c) Leave it and file a follow-up.

   Recommend (a) as the minimal change. RH5025-008's second paragraph already relies on RH5025-001 as the catch-all for "continues the code above". (b) is cleaner, but it overlaps Decision 3. No visible output changes either way.
3. **SHARED-FIX-008** still says only "a lone `\r` counts as `\n`" when it restates FMT-PIPE-007's detection. Its first sentence defers to FMT-PIPE-007, so the restatement names one instance and is not wrong. Recommend leaving it, as the spec author did. Widening it would ask for code-fix tests under U+2028 that this issue does not need.

## Issue goals

- Item 1 (standalone block) and item 2 (lone `\r`): agree with dropping them (Decision 2). `blank-line-sole-owner.md`, *The opening brace of a block statement is exempt…*, records the supersession and keeps the other braces of item 1 reported.
- "Add this to RH5025-001": changed to a new RH5025-008 (Decision 3). No visible change; agree.
- "Adjust the rule page": a visible change that no answer covers — Output question 1.
- "Done when: covered by tests tagged with the requirement IDs": for FMT-PIPE-007, the all-one-terminator sentence is already pinned, so only the mixed and tie cells need new tests.

## Architecture findings

_None._ FMT-BLANK-008 states the formatter's rule as a principle ("every opening brace", except FMT-BLANK-017), and RH5025 lists constructs. The two agree on every probed shape: formatted output is RH5025-clean. Internal choice 2 would align the wording.

## Follow-up candidates

_None_, unless the lead takes option (c) of Internal choice 2. That follow-up would be: RH5025-001 lists only some of the braces the analyzer reports.
