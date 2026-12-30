Role: spec author
Commit: 3e1e9984 (production code as on `b670827`)
Verdict: open question

The change doc, the specs, and the ledger carry the second batch's four answers and decisions 3 to 5. One case is left between two sentences of answer 4 (question below), so `sdd/changes/2026-12/attribute-list-in-front.md` stays `Status: Draft`. The specs leave that case unspecified. The skeptic can start on the formatter part; only the tests of that case wait.

## Changed against 02-spec-author.md

- SHARED-ATTR-031 — changed again: stated by exclusion (decision 3). Every token in front counts, except another list's `]` and a labeled statement's colon; an empty statement, a namespace's braces, a top-level statement, and a directive in front of a top-level local function are covered. RH5501 and RH5503 compare only a list of the file.
- SHARED-ATTR-032 — owns every line break in front of a declaration's first list, also the one for a later list of a member behind another member (decision 5).
- SHARED-ATTR-026 — retitled "The separate-line fix separates the member from the member behind it"; only the gap behind the declaration.
- SHARED-ATTR-033 — retitled "... for a declaration behind code on its line"; every list of such a declaration, a `goto` label in front included (decision 4). RH5513-005 and RH5527-004 follow.
- SHARED-FIX-007 — clarified: names SHARED-ATTR-032 next to SHARED-ATTR-026. It alone says which side a comment stays on.
- FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-035 — changed: what stands behind an empty statement starts its own line; an empty statement behind another statement stays.
- FMT-SPACE-042 — clarified: `case 1: ; break;` in its text and output became stale.
- SHARED-DIAG-010 — changed: the exception for RH5103 is gone, because the formatter no longer keeps that line.
- RH5103-001, RH5103-004 — clarified: the pointers to that exception, and the reason about "where a stray `;` goes". What RH5103 reports and fixes does not change.
- Change doc: title, header, What, Why, visible output changes 4, 5, 8 (more lists), 9 (formatter), and 10 (code fixes), the decisions, and the alternatives.
- Ledger: SHARED-ATTR-033 stays the only new ID. Rule pages: unchanged since 02 (answer 1A). RH3102's and RH5103's pages say nothing that becomes stale. No resource text changes.

Everything else in 02-spec-author.md, *Changed requirements*, still holds.

## Examples for the tests

SHARED-ATTR-026, SHARED-ATTR-031, SHARED-ATTR-032, SHARED-ATTR-033, FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-035, FMT-SPACE-042, and the `-001` and fix requirements of the twelve rules.

Existing tests that assert old output, from full runs of four test projects on the prototype below:

**Formatter (17 failed, 15152 passed):**

- `LabelColonSpacingTests`: `CommentTheColonCarriesGetsOneSpaceOnEachSide`, `CommentWithOneSpaceOnEachSideIsKept`, `DocumentationCommentTheEmptyStatementCarriesGetsOneSpaceOnEachSide`, `EmptyStatementBehindEverySwitchLabelKindGetsOneSpace`, `SpacedEmptyStatementBehindASwitchLabelIsKept`, `SpecExampleLabelColonGetsOneSpaceInFrontOfTheStatementOnItsLine`, `StatementOnTheNextLineBehindALabelsColonKeepsItsLine`, `TwoCommentsInTheGapGetOneSpaceAroundEach`
- `SwitchSectionLineStartTests`: `EmptyFirstStatementBehindStackedLabelsStaysOnTheLabelsLine`
- `LineBreakPhaseSwitchSectionTests`: `EmptyFirstStatementIsLeftAsWritten`
- `LineBreakPhaseEmptyStatementTests`: `EmptyStatementAndExpressionStatementAreLeftAsWritten`, `EmptyStatementInFrontOfTerminalBreakIsLeftAsWritten`
- `EmptyStatementLineBreakTests`: `EmptyStatementInFrontOfTerminalBreakIsLeftAsWritten`, `EmptyStatementIsSplitOnlyFromStatementsABlankLineSeparates`
- `LineBreakRequirementTests`: `SpecExampleTopLevelStatementsSharingALineAreSplit`, `StatementsSharingALineAreSplitExceptNextToAnEmptyStatement`
- `OneLineClassBodyMembersFullPipelineTests`: `KeepsStatementAfterEmptyTopLevelStatementOnSharedLine`

**Analyzer (15 failed, 24643 passed, data rows counted):** the nine tests 02-spec-author.md lists, and two new ones from the formatter change:

- `RH5103CodeMustNotContainMultipleStatementsOnOneLineFormatterTests.FormatterKeepsAStatementBehindAnEmptyStatementThatStaysReported`; it also tags SHARED-DIAG-010, which no longer states this.
- `RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests.VerifySpaceBehindALabelsColonInFrontOfAnEmptyStatementStaysAnalyzerClean`

**Core and CLI:** none.

`SwitchSectionBlockBehindCommentTests.BlockBehindAnEmptyStatementThatHoldsASectionBlockIsStableInTheSecondRun` passes; it leaves the line of the `{` open, which is now decided.

## Examples checked

The change is not built. The outputs come from a **throwaway prototype** in a clone outside the repository (two line-break rewriters and the two attribute base classes; not committed, no proposal). The "before" outputs come from the branch.

- FMT-BREAK-006, 007, 035, 073, FMT-SPACE-042: all 20 examples, `scripts/format.sh` twice: output as shown, second run changes nothing. `scripts/compile-fixture.sh`: 16 compile; FMT-BREAK-006 (first) uses undeclared names, FMT-BREAK-073 (first) needs `/unsafe`, and two top-level files give only CS8805 (the script compiles a library).
- The fourteen own-line rule specs and `attribute-targets.md`: 139 fixtures with `--diagnostics-only` and `apply-fix.sh` for all fourteen rules, LF and CRLF. Every reported span and fix result matches the spec, apart from the skipped-text and missing-brace examples (`parse-error`, unchanged). The example of SHARED-ATTR-026 with the member behind (`_y`) matched after a correction of the prototype and was run again alone. 124 compile; the other 15 have undeclared names, the extern alias `X`, my added attribute class without a constructor argument, CS8805, or the syntax errors the examples are about.
- Change doc: the inputs of changes 4, 5, 9, 10, and the namespace of change 6 were run on the prototype, and on the branch for the before outputs of 6, 8, 9, and 10; all match.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered` for SHARED-ATTR-033, which has no test yet.

## Output questions

**1 · Formatter · line breaks — an empty statement behind an empty statement**

You decided that everything behind an empty statement starts its own line, and that an empty statement behind another statement stays on that statement's line. For two empty statements in a row, the two sentences give different outputs.

Input:
```csharp
class C
{
    void M(int i)
    {
        ; ;
        i++; ; ;
        i--; ; ; i++;
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int i)
    {
        ;;
        i++;;;
        i--;;; i++;
    }
}
```

After, A (recommended): the empty statements stay together; only other code behind them moves.
```csharp
class C
{
    void M(int i)
    {
        ;;
        i++;;;
        i--;;;
        i++;
    }
}
```

After, B: an empty statement behind an empty statement starts its own line too.
```csharp
class C
{
    void M(int i)
    {
        ;
        ;
        i++;;
        ;
        i--;;
        ;
        i++;
    }
}
```

The answer holds in a block, in a `case` section, and in top-level code, a complete list. `i++; ;` gives `i++;;` under both.

Why A: lines that hold nothing but a `;` help nobody, and RH3102 (Code must not contain empty statements) already asks for each of them to be removed.

_(Lead: on A, FMT-BREAK-006 says "An empty statement behind another statement, an empty one included, MUST be left as written"; on B, "an empty statement behind an empty one MUST start its own line". One example is added either way, and the doc can then be accepted.)_

### Outputs that follow from the answers but were not shown to the maintainer

No question, in my reading; the lead may name them in the message:

- **A type behind `;` gets a blank line:** `;`, an empty line, `class C`. The answer's "no blank line added" describes its four shown outputs, none of them a type; the unchanged FMT-BLANK-021 demands the blank line above the declaration behind the top-level statements.
- **`case 1: ; break;`** becomes `case 1: ;` with `break;` on the next line: answer 4 moves the `break`, and the unchanged part of FMT-BREAK-035 keeps the `;` on the label's line. The section gets no braces from it.
- **`; { … }`:** the `{` always starts its own line; before, that depended on the block's content.
- **Code fixes that lay out statements** (RH5417, RH5403) write the same new line.

## Internal choices

- **The case of the question is left out of FMT-BREAK-006**, which says "behind a statement that is not empty". Alternative: write it on A before the answer; the rulebook forbids that.
- **RH5103's fix stays withheld behind an empty statement**, although the formatter now splits there: RH5103-004 is unchanged and nothing asks for more. Alternative: offer it, a visible change of its own.
- **`; M();` stays unreported by RH5103**: RH5103-001 skips the empty statement by the maintainer's decision, and the formatter may do more than the rule (P11).
- **A later list behind another member** stays with SHARED-ATTR-032 with today's output: the fix of `[B]` in `int _a; [return: A] [B] int M()` breaks in front of `[return: A]`, and behind an opening brace it does not. Decision 5 asks for the same outputs. Alternative: break it for every token in front, which adds output nobody decided.
- **Note for the implementer:** the fix has to separate the member behind the declaration also when only the gap in front of the list is fixed; the annotation that finds the placed member is set only by the other branch today.

## Follow-up candidates

- `squad/deferred/block-behind-empty-statement-on-its-line.md`: answered and built by this run (its option A); the lead removes the entry and the sentence in `block-open-brace-two-owners.md` that points to it.
- `squad/deferred/member-behind-empty-top-level-statement-or-directive.md`: its first input is solved by this run (its option A). An empty statement behind a using or extern alias directive (`using System; ;` stays `using System;;`) remains, unchanged and unspecified; no user code is damaged, no corpus hit — `register`, narrowed to that input.
- `squad/deferred/rh5517-attributed-enum-member-behind-another.md`: as 02-spec-author.md says.
