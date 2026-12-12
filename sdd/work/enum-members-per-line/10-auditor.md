Role: auditor
Commit: 26b5a01c340758296992d602a3c80f999c5c5cd6
Verdict: findings

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

This is a full audit of head `26b5a01` against base `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`.

- **State.** The checkout is `26b5a01`. `git ls-remote origin refs/heads/main` still returns `dc12bb4`, and the branch contains it (`merge-base --is-ancestor`).
- **The diff matches the handovers.**
  - Production: 4 files, as `06-implementer.md` lists them.
  - Tests: 8 files, as `05-test-implementer.md` and `07-test-implementer.md` list them.
  - Specs, change doc, rule page, and architecture doc: as `01-`, `03-`, and `04-spec-author.md` list them.
- **Lane.** `scripts/lane-check.sh behavior-change --base dc12bb4` gives "confirmed".
- **Issue.** thoenissen/Reihitsu#2178 is `agent-filed`. Its only "Done when" item is "the chosen layout is specified and implemented with tests", and the run addresses it (option A, answer 1A).

### Evidence

Fixtures are in `/tmp/aud`. I ran each one through `scripts/format.sh` twice, under LF and CRLF.

- **Comments around commas** (`a1.cs`):
  - comma-first followed by an own-line `/* c */ B`;
  - comments in front of the comma and behind it, two of each;
  - a cast, `nameof`, and conditional values;
  - an end-of-line comment followed by an own-line comment;
  - a multi-line comment followed by a further comment;
  - a wrapped conditional and a binary value in a nested enum;
  - `A,B ,C ,D`.

  The output matches FMT-BREAK-065 and FMT-BREAK-038. The second pass is unchanged. The CRLF output equals the LF output.
- **Multi-line comments** (`g/b1.cs`): a multi-line comment that starts its own line in front of a member, and a multi-line `/** */` behind a comma in `Parse`. See finding #1.
- **Other enum shapes** (`h/c1.cs`): a multi-line attribute list behind a comma, `@class`, `file enum`, and a comma-first `long` enum. The output is correct and stable.
- **RH5404 fix** (`scripts/apply-fix.sh RH5404`, `/tmp/aud/fix`, LF and CRLF): a multi-line comment behind a comma, `[Obsolete] C = 1 << 2`, an end-of-line comment on the last member, a nested enum with a class member behind it, comma-first, and an enum in a one-line namespace. All 8 runs were fixed in 1–2 iterations, with no `no-progress` and no line-ending drift.
- **RH5111 fix** (`/tmp/aud/fix5111`): a target behind another member, with a wrapped `=` value, a wrapped operator, and several spaces, both in a top-level enum and in a nested one. The target keeps its line and column (FMT-PIPE-017), and `| 2` lands 4 columns right of the target's column.
- **Analyzers on the formatter output** (`--diagnostics-only` over `a1` and `b1`):
  - RH5204, RH5517, RH5111, RH5302, and RH5023 report nothing.
  - RH5020 reports only comments that start a line in front of a member, which the input already held at the same place.

Every new test uses the full-strength helpers, so I re-ran none.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/formatter/line-breaks-declarations.md`, FMT-BREAK-065, 2nd paragraph: "so a member behind the `*/` of a comment that starts on an earlier line gets a line break behind that comment". Same reading in `sdd/changes/2026-12/enum-members-per-line.md` (*What*, 3rd bullet: "a member behind the `*/` of such a comment gets a line break behind it"). Missing test in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/EnumMemberLineStartTests.cs` | FC-003 | – | same requirement | See *Finding #1 in detail* below | See *Finding #1 in detail* below |

### Finding #1 in detail

**What goes wrong.** The sentence covers every comment that starts on an earlier line. That includes a multi-line comment that starts its own line in front of a member. For that cell the sentence and the code disagree. Input:

```csharp
enum E
{
    A,
    /* x
    y */ B
}
```

- The sentence demands `y */` and then `B` on separate lines.
- The code keeps `y */ B`, and so do `main` and the sibling paths:
  - `StartLineOfToken` treats the comment as glued to `B`, and the gap holds a line break behind the comma;
  - switch arms keep `/* x⏎y */ 2 => 3`.
- The normative first sentence ("the gap … MUST hold a line break outside the text of a comment") and the 3rd paragraph ("keeps its line, also behind a comment that starts the line in front of it") give "keep". So does the spec's own doc-comment sentence: in `Parse`, `C, /** p⏎q */ D` becomes `C,`, a blank line, then `/** p⏎q */ D`, with `D` kept behind `q */`.

The spec therefore reads two ways for this cell. Nothing pins the boundary on the "keep" side:

- The multi-line comment behind the comma ("break") is tested.
- The single-line `/* c */ C` ("keep") is tested.
- The multi-line comment that starts its line is tested nowhere. I searched the formatter and analyzer tests; `MultiLineGluedCommentBlankLineTests` has no enum case.

**What holds.** I checked these cells and they hold:

- a multi-line comment behind the comma;
- a multi-line `/** */` behind the comma in `Parse`, `Diagnose`, and `None`;
- `/* c */ C`;
- `/* x */ /* z */` behind `*/`;
- comma-first with an own-line `/* c */ B`.

**Suggested change.**

1. Narrow the sentence, and the change-doc bullet, to a comment that starts on the line of the comma in front of the member (the token in front).
2. Add a test that pins `A,⏎/* x⏎y */ B` keeping its line, run through `AssertRuleResult`.

The output does not change, and `main` gives the same result. The lead decides whether answer 4's second sentence ("a member behind a comment that starts its line keeps that line") covers this cell as an answered pattern, or whether it is asked as two readings of a spec.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether an enum member (index ≥ 1) needs a line break (`MemberLineStartRewriter.EnsureEnumMembersStartOnSeparateLines` → `TokenGapNormalizer.StartLineOfToken`) | The comma's trailing trivia, plus the member's first-token leading trivia up to the first content on the token's line (`TriviaListUtilities.FindFirstContentIndexOnLine`, `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`). The first token is the `[` of the first attribute list or the name (`GetFirstToken`) | `TokenGapNormalizer.EnsureTokenStartsLine` (switch arms, statements, sections), which now calls the same `StartLineOfToken`; SHARED-BLANK-008 as `TokenGapAnalysis` counts it, which the indentation and blank-line phases also read | Same helper and same span. Directives and disabled text end the line through `EndsWithLineBreak`, and a line break inside a `/* */` does not count. The span ends at the first content of the token's line, so a comment glued to the member moves with it (FC-001, FC-002 checked) | agrees; the only open cell is finding #1, which is wording and a missing test |
| Member 0 is skipped (loop from 1) | The gap after `{` | `DeclarationBraceLineBreakRewriter` (FMT-BREAK-002), which runs earlier in `CreateRewriters` | `enum E{A}` and `enum E{A,B}` (`OneAndTwoMembersStartTheirOwnLines`) and every parent row show the first member on its own line | agrees |
| A comma-first comma moves behind the previous member (`CollapseSeparatorsToPreviousElementLine`) | The comma's leading trivia and the previous token's trailing trivia | Precheck FMT-UNSUP-009, which refuses a comment, directive, or disabled text there (`UnsupportedListSeparatorCommentTests`, enum rows) | The helper's stated precondition is exactly what the precheck guarantees. The trailing comma in front of `#if` is covered by `LeadingTrailingCommaKeptInFrontOfAConditionalDirective…` | agrees |
| Replacement keyed by token (`Dictionary<SyntaxToken, SyntaxToken>` + `TokenRewriter.RewriteTokens`) | The tokens of the same red tree `node` | The input-tree tokens that `TokenRewriter` passes | Same tree, so equality holds. Each placement writes only the first token's leading trivia, and no placement reads another placement's output | agrees |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A list element starts its own line, counted as SHARED-BLANK-008 counts it | `TokenGapNormalizer.StartLineOfToken`, which `TokenGapNormalizer.EnsureTokenStartsLine` now calls (used by `LineBreakBlockRewriter` and `LineBreakInitializerRewriter.VisitSwitchExpression`); `Reihitsu.Core.TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` | One owner. The enum path reuses it and adds no private copy |
| A type member starts its own line (FMT-BREAK-007) | `MemberLineStartRewriter.EnsureElementsStartOnSeparateLines` with `TokenGapUtilities.HasLineBreakBetween`, which counts a line break inside a comment | Unchanged and pre-existing. It differs by spec and is `00-lead.md` follow-up 1. This run does not depend on it |
| Comma-first commas move behind the previous element (FMT-BREAK-038) | `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, called from `LineBreakListRewriter`, `LineBreakInitializerRewriter`, and now `MemberLineStartRewriter` | One owner |
| The end-of-line sequence | `context.EndOfLine`, passed to both `TokenGapNormalizer` and `MemberLineStartRewriter` | One source, two holders (see *Hints*) |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EnumMemberLineStartTests` (23 methods, data rows included) | Exact output under FMT-BREAK-065 and FMT-BREAK-038 | Any byte difference in the output; a second pass that changes the output; a phase that changes the output when run alone; a stray line ending | `AssertRuleResult` (LF and CRLF, exact output, second pass, `PhaseStabilityCheck`) | adequate. It misses one boundary cell (finding #1) |
| `LongExpressionCostTests.EnumMembersOnOneLineGrowLinearly` | Linear cost; all 500 members start their lines | Fewer than 500 lines start with `V`; allocation or time ratio above the bound | `AssertCostGrowsLinearly` plus a count per line ending | adequate. A `ReplaceToken` per member would allocate quadratically and exceed the allocation bound |
| `LongExpressionCostTests.EnumMembersWithLeadingCommasGrowLinearly` | Linear cost; no comma starts a line | A line that starts with `,`; the ratio | `AssertLeadingCommasMoveAtLinearCost` | adequate |
| `RH5404…AnalyzerTests` (2 new tests, 9 changed expectations, Fix All included) | Exact fix result, the diagnostic cleared | A different text; another diagnostic; a different line ending | `VerifyCodeFixWithEndOfLine` / `Verify` (Fix All) | adequate. The repaired CRLF row now holds a line break, so FMT-PIPE-007 decides the line ending (FC-033) |
| `RH5110…VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine` | Exact fix result | A different text | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | adequate |
| `OneLineClassBodyMembersFullPipelineTests.PutsEachEnumMemberOnItsOwnLine`, `LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized`, `DeclarationClosingBraceSemicolonRemovalTests.SemicolonsBehindOneLineBodiesAreRemoved`, `RH5404…FormatterTests` | Exact output | A byte difference | `AssertRuleResult` / `VerifyFormatter` | adequate |

### Visible outputs (check 10)

Every expected value the diff adds or changes is decided by one of the following, through the spec examples or an answered pattern:

- answer 1 (one member per line);
- answer 2 (a comma or comment stays behind its member, and an attribute list starts its own line);
- answer 3 (comma-first);
- answer 4 (a multi-line comment behind the comma);
- answer 5 (the RH5404 and RH5110 fixes; RH5404 keeps an attribute list on its member's line);
- unchanged requirements: FMT-DOC-001, FMT-BLANK-012, FMT-STRUCT-019, and the region blank lines.

Answer 6 covers the RH5404 rule-page sentence. No expected value is undecided.

## Failure classes dismissed

Classes checked and holding:

- **FC-003:** holds except for finding #1.
- **FC-004:** holds. Only a line break is inserted, and only into leading trivia in front of the first content. Comments that trail the comma stay with it.
- **FC-005, FC-020:** hold. Tests cover `#if` with disabled text, an active `#if`, a `#pragma` pair, and `#region`. A directive cannot share a line with a member.
- **FC-019, FC-021:** hold. Tests cover `//` behind the comma, `//` behind the last member, a `/* */` comment in front of the comma and behind it, and a multi-line comment. My fixtures also cover two comments on each side.
- **FC-007, FC-008:** hold. RH5404 converges in one iteration per diagnostic, and the Fix All test passes. RH5517 already reported `[Obsolete] B` before the change (`02-skeptic.md`).
- **FC-010, FC-012, FC-017, FC-033:** hold. `AssertRuleResult` checks LF and CRLF, a second pass, and the phase stability check.
- **FC-013:** holds. The diagnostics sweep above found nothing new.
- **FC-016, FC-027:** hold. Every parent is covered, as are single-line and multi-line members and attribute lists.
- **FC-026:** holds. Tokens are keyed by tree position, and `C = A | B` is covered.
- **FC-030:** holds. RH5404 formats the enum it reports, and RH5110 formats the whole type, as before.
- **FC-031:** holds. The summaries of `MemberLineStartRewriter`, `LineBreakPhase`, and `CollapseSeparatorsToPreviousElementLine` are updated. The remarks of `EnsureElementsStartOnSeparateLines` still describe type members correctly.
- **FC-032:** holds. The implementer ran the whole analyzer suite after the change.
- **FC-034:** holds. The issue's `enum E{A,B,C}` is tested.
- **FC-035:** holds. Expected values come from the spec examples and from unchanged code (`05-test-implementer.md`).
- **FC-038:** holds. The change inserts only a line break behind a trailing comment, so it cannot put a comment in front of a comma on a later line (FMT-UNSUP-009) or behind an `=` (FMT-UNSUP-020).
- **FC-040:** holds. `Parse`, `Diagnose`, and `None` are covered.
- **FC-046:** holds. One `RewriteTokens` walk; the cost tests above.

Classes that cannot reach the change:

- **FC-001, FC-002:** the guard span is in the table above.
- **FC-006, FC-022, FC-023, FC-024, FC-025, FC-036, FC-045:** no rewrite of tokens or literals, no rename, and no type reading. The identifier kind does not reach the member-start decision; `@class` and `file enum` were checked.
- **FC-009, FC-018, FC-043:** no code-fix code changed.
- **FC-011:** no loop until stable.
- **FC-014:** the formatter, not a rule, owns the layout. A missing rule is P11 and `00-lead.md` follow-up 2.
- **FC-015:** single owners (table above).
- **FC-028, FC-041:** no caller passes an enum to `FormatNode`. `FormatNodeInDocumentWithContextAsync` with an enum as context (RH5111) is covered by the existing later-line tests and by my RH5111 sweep.
- **FC-029:** the key is an identifier, or an attribute list and an identifier. Multi-line values and multi-line attribute lists were checked.
- **FC-037:** no claim of a text-only change.
- **FC-039, FC-042:** no shape is declared, and no precheck check changed.
- **FC-044:** no guard models a computed result.

## Architecture findings

_None._ The two line-start statements in `MemberLineStartRewriter` existed before the run:

- type members use `HasLineBreakBetween`;
- enum members now use `StartLineOfToken`.

The enum path takes the SHARED-BLANK-008 statement that its spec names, and does not depend on the type-member statement. This structural cause is already recorded with `00-lead.md` follow-up 1.

## Hints

- **Naming (low, not blocking).** `TokenGapNormalizer.StartLineOfToken` reads like a query that returns a line. The method returns the placed token, and its sibling is `EnsureTokenStartsLine`. A name such as `PlaceTokenAtLineStart` would say what it does.
- **Duplicated end-of-line value.** `MemberLineStartRewriter` now holds the end-of-line sequence in its own `_endOfLine` field, next to the `TokenGapNormalizer` it already holds, which carries the same value. Both come from `context.EndOfLine`, so they cannot differ today.

## Follow-up candidates

_None new._ The candidates in `00-lead.md` stand. Item 1 already names the structural cause that also appears under *Architecture findings* above.
