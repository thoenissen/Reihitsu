Role: auditor
Commit: 2cd19c3448a155e0faf3f14259f1febfbd5ee1e7
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing was ignored for that reason.

## Scope

- Head: 2cd19c3448a155e0faf3f14259f1febfbd5ee1e7 on `claude/kind-planck-4jp4qb`. The checkout is that SHA and the tree is clean.
- Base: `origin/main` at 4c09463ae5d87cd4332b43b04514415a94ef3d83. It is an ancestor of the head, so main is merged.
- The diff is what handovers 01–07 describe:
  - production: `DocumentationCommentFormattingPhase`, `ExpressionBodiedMethodTransform`, `ExpressionBodiedConstructorTransform`, and the `EndOfLineWhitespace` remark;
  - specs: FMT-CLEAN-010 (new), FMT-CLEAN-001, FMT-BREAK-029, FMT-PIPE-021, FMT-STRUCT-026;
  - tests: as listed in 03.
- `scripts/lane-check.sh bug-fix --base 4c09463`: confirmed.
- This is a full audit.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/BlockWrapTriviaUtilities.cs` `GetCarriedTrailingTrivia` (`endsLine: true` branch), called from `SwitchCaseBraceRewriter.AddBraces` and `GetBlockStatements` (lines 629, 672, 718). Also `DeclarationClosingBraceSemicolonRemovalTransform.BuildRemainingTrivia` against `sdd/specs/formatter/cleanup.md` FMT-CLEAN-010 | FC-015, FC-016, FC-001 | – | same requirement | The run's MUST does not hold. FMT-CLEAN-010 says that inside the pipeline only `CleanupPhase` removes whitespace in front of a line break the output keeps, and that every earlier phase must keep it, also in front of a line break the phase writes itself. The issue's "Done when" requires the same: the cleanup phase alone, or every remaining remover named in the spec with its reason. Two pipeline components that the run neither changed nor named still remove that whitespace. Members are in *Class enumeration* below. | **(a) Switch-case brace phase.** Either keep the whitespace in front of the line break in the `endsLine` branch, so the switch-case phase leaves it to cleanup as the run did for the documentation phase and the transforms, or name the phase in FMT-CLEAN-010 with its reason. Either way, add an FMT-CLEAN-010 test at the switch-case phase's output. **(b) Closing-brace semicolon removal.** The code follows FMT-STRUCT-031, so the spec has to settle it. FMT-CLEAN-010 should state that whitespace a structural requirement removes together with a token it removes (FMT-STRUCT-031's "What goes with it", FMT-STRUCT-026's dropped `=>` trivia, the comma of the field split) is outside its scope. That also writes decision 9's reading into the text. The owner re-derives the wording. |
| 2 | low | `src/Reihitsu.Formatter/Utilities/EndOfLineWhitespace.cs` `<remarks>` of `StripBeforeFollowingLineBreak` | FC-031 | – | PR-introduced | The new remark says the cleanup phase "is the only phase of the pipeline that removes this whitespace (FMT-CLEAN-010)". FMT-CLEAN-010 itself names the using-directive phase as an exception inside the pipeline, and the switch-case phase is another remover today (#1). | Drop the word "only", or state the exception, so that the remark agrees with FMT-CLEAN-010 once #1 is resolved. This is comment-only; prove it with `scripts/verify-text-only.sh`. |

### Class enumeration for #1

The class: a pipeline component other than `CleanupPhase` removes whitespace that stands in front of an end-of-line in the same trivia list, or that ends a trailing trivia whose next token's leading trivia starts with an end-of-line, in a gap that still holds a line break in the pipeline's output. The axes are the phase, the construct the phase rebuilds, and where the line break comes from (the input, written by the phase, written by a later phase).

**Method.** I wrote fixtures with three trailing spaces in front of almost every line break (`/tmp/aud-eol/f1.cs`–`f4.cs`, LF; `f4.cs` also as CRLF). I ran each through `scripts/trace.sh --passes 1`. I scanned every phase hunk except `CleanupPhase` for a line that lost its ending whitespace while keeping its content, using `/tmp/aud-tools/eolscan2.py`. I then traced each hit to its code.

**Failing members:**

- **Switch-case brace phase, when it braces a section** (`GetCarriedTrailingTrivia` with `endsLine: true` keeps the trivia only through the last comment, then writes the line break):
  1. Trailing trivia of the last label: `case 1:···` → `case 1:`. `case 1: /* note */···` → `case 1: /* note */`.
  2. Trailing trivia of the last statement inside the new block: `K(3);···` → `K(3);`. `return;···` → `return;`.
  3. Trailing trivia of the terminal `break` when the section ends its own line: `break;···` → `break;`.

  In the same section, the first statement's `K(2);···` survives until `CleanupPhase`, so one switch section has two owners of the same decision. Same result under LF and CRLF (`f4.cs`). Reached by the CLI and whole-document formatting for every switch whose sections get braces. No spec demands the removal: FMT-SWITCH (switch-case-braces.md, around line 585) only requires the gap in front of a comment to be carried as written.

- **Closing-brace semicolon removal (FMT-STRUCT-031):**
  4. `class D2 { int x; } /* c */···` + line break + `;` → structural output `} /* c */`, with no whitespace in front of the kept line break.
  5. `}···` + line break + `;` → `}` + the semicolon's line break.

  FMT-STRUCT-031's "What goes with it" demands both removals, so FMT-CLEAN-010 and FMT-STRUCT-031 contradict each other on this phase output. Decision 9's reading ("the whitespace belongs to the removed token") does not cover member 5: that whitespace is the brace's, and the brace stays. Reached by the CLI for a `;` on its own line behind a type's closing brace.

- **Removed-token trivia.** Decision 9's reading holds these, but FMT-CLEAN-010's text does not state it:
  6. The field split drops the comma's `···` and its line break: `private int _a,···` / `_b;` → `private int _a;private int _b;`. The line-break phase then writes a line break into the same output gap.
  7. `ExpressionBodyToBlockConverter` drops the `=>`'s trailing whitespace together with its line break in the expression-statement form (FMT-STRUCT-026 MAY).

  Both are covered by the carve-out suggested for (b).

**Members that hold** (whitespace kept until `CleanupPhase`):

- `DocumentationCommentFormattingPhase`, both relocation paths and the owning-token path (tests D1–D8);
- `ExpressionBodiedMethodTransform` and `ExpressionBodiedConstructorTransform` (E1–E5);
- `ControlFlowBraceTransform` (`GetCarriedTrailingTrivia` with `endsLine: false`): `M(x - 1);···` kept;
- trailing-comma removal: `2,···` → `2···`;
- attribute-list split: `[Serializable]···` kept;
- empty-type semicolon: `}···;···` → `class B;···`;
- the line-break phase: brace placement, one member per line, the attribute line, the chain, the constraint clause;
- `BlankLinePhase`, `HorizontalSpacingPhase`, and `IndentationPhase`: no hunk lost ending whitespace;
- the using phase on moved directives: `using Zeta;···/* t */···` kept; it removes only under its named exception;
- `RegionFormattingPhase`: whitespace inside the directive, which FMT-CLEAN-010 excludes.

Joins (`LineBreakTriviaUtilities.CreateJoinedTrailingTrivia`, `TernaryLineBreakRewriter`, the get-only and accessor expression-body joins, `EmptyTypeDeclarationSemicolonTransform`) leave no line break in the output gap, so FMT-CLEAN-010 does not decide them.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a delimited documentation comment's previous token is touched (`RegisterRelocation`) | The previous token is no longer computed for the delimited branch, which now only registers the owning relocation | `CleanupPhase.StripTrailingWhitespaceAtEndOfLine`: last trailing whitespace when the next token's leading trivia starts with an end-of-line, which is the shape the owning relocation produces | Agree: the owning token's leading trivia starts with the inserted end-of-line | ok |
| Whether the `///` relocation appends line breaks behind whitespace | Previous token's full trailing trivia, in root only (`isPreviousTokenInRoot`, unchanged) | `CleanupPhase.CleanWhitespaceBeforeEndOfLine`: whitespace directly in front of an end-of-line in the same list | Agree: `[…, ws, EOL]` | ok |
| `MoveBeforeOwningToken` | Owning token's leading trivia | `CleanWhitespaceBeforeEndOfLine` on leading trivia | Agree: `[/* banner */, ws, EOL, ///…]` | ok |

No new predicate is added. The diff removes three removals and one count-zero registration.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Removing whitespace in front of a line break that stays, inside the pipeline (FMT-CLEAN-010) | `CleanupPhase.CleanWhitespaceBeforeEndOfLine`, `EndOfLineWhitespace.StripBeforeFollowingLineBreak` (owner); `UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia` (named exception); **`BlockWrapTriviaUtilities.GetCarriedTrailingTrivia` (`endsLine: true`) via `SwitchCaseBraceRewriter`** (unnamed); **`DeclarationClosingBraceSemicolonRemovalTransform.BuildRemainingTrivia`** (unnamed, demanded by FMT-STRUCT-031) | Finding #1 |
| The same removal outside the pipeline | `TargetWriteBackUtilities` lines 133, 183, 233 (named exception, FMT-PIPE-010/029) | ok |
| Out of class | `LineBreakTriviaUtilities`:227/386, `TernaryLineBreakRewriter`:156/194 (joins); `ChainLineBreakRewriter`:200, `ArrayInitializerBraceLineBreakRewriter`:118, `ExpressionBodyToBlockConverter`:140 (whitespace that starts a line); `EmptyTypeDeclarationSemicolonTransform`:65 (join); `DocCommentElementNormalizer` `TrimEnd` (comment text) | ok |

The commands were `rg "RemoveTrailingWhitespace\|StripBeforeFollowingLineBreak\|CleanWhitespaceBeforeEndOfLine\|StripTrailing\|TrimEnd\("` and `rg "IsKind\(SyntaxKind\.WhitespaceTrivia\) == false\|Where\(.*WhitespaceTrivia"` over `src/Reihitsu.Formatter`, plus the trace scan. The rebuild-style removers (`Take`/`Where` filters, `GetRange`) were found only by the trace scan.

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EndOfLineWhitespaceOwnerTests.DocumentationPhase*` (8) | The documentation phase moves the comment and keeps the exact whitespace in front of the line break | The line still holds the comment (no line ends in the code text), or the whitespace differs | `AssertPhaseLineEndsWith`, LF and CRLF, exact whitespace | adequate |
| `EndOfLineWhitespaceOwnerTests.StructuralPhase*` (8) | The transform's exact output line | Any difference in the line, its ending whitespace included | `AssertPhaseHoldsLine`, LF and CRLF | adequate |
| `EndOfLineWhitespaceOwnerTests` final-output tests (11) | The final output is exact and has no ending whitespace | Any byte of the output | `AssertRuleResult`: LF, CRLF, second pass, each phase alone | adequate |
| `ReihitsuFormatterNodeTrailingLineEndTests` (2 new, 3 tagged) | Node-level output is exact (FC-028) | Any byte | `AssertFormatsUnderEveryLineEnding`, first and second pass | adequate |
| `ReihitsuFormatterUsingDirectivesTests` (2), RH7201 test | The using-phase exception leaves no ending whitespace on the standalone path and the code-fix path | Any byte | `AssertOrganizes` (LF and CRLF); `Verify` (batch base) | adequate |
| Rewritten phase-level tests (`ExpressionBodiedTransformTests`, `DelimitedDocumentationRelocationPhaseTests`, `PhaseCombinationTests`, `StructuralTransformPhaseIntegrationTests`, `PhaseTreeRoundTripTests`) | The phase output under FMT-CLEAN-010 | An exact string | unchanged helpers | adequate. FMT-CLEAN-010 has no test at the switch-case phase's output (part of #1) |

Visible output (check 10): every new or changed expected value of a final output, a node-level output, or a code-fix output is demanded by an unchanged requirement: FMT-CLEAN-001, FMT-DOC-001/002, FMT-STRUCT-004, the line-break requirements, FMT-PIPE-010, and RH7201. Handover 03 reports that all of them passed before the production change. Only internal phase outputs changed (decision 3). Nothing is undecided.

## Failure classes dismissed

- FC-002, FC-003: no qualifier and no boundary was added. The removed conditions are covered on both sides (whitespace / no whitespace / line break in input).
- FC-004, FC-005, FC-019, FC-020, FC-021: no token is joined, moved, or removed differently. Only whitespace survives longer. A directive cannot share the line in front of a relocated documentation comment, and the `=>` gap refuses comments and directives (FMT-UNSUP-013).
- FC-006, FC-022–FC-027, FC-029, FC-036: the rewrite semantics, identifiers, literals, and member-kind coverage are unchanged. The kept space only separates `)` from `{`, `where`, or `:`.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix changed. The analyzer suite passed (05).
- FC-010, FC-012, FC-017: exact final outputs under LF, CRLF, and a second pass in the new tests. No phase between the remover and cleanup reacts to the surviving whitespace: the full formatter suite passed (05), and the traces showed no other change.
- FC-011: no loop.
- FC-013, FC-014: no analyzer change.
- FC-028: every entry point runs the same pipeline ending in `CleanupPhase`. Kept whitespace never lies on the root's last token or in the target's leading trivia, which FMT-PIPE-010 writes back as in the document. Node-level tests cover D1 and E6.
- FC-032: the analyzer and CLI results in 05 were taken after the production commit.
- FC-033–FC-035: the reported shapes are reproduced through the production pipeline (`ObservedPipeline`) under both line endings. Expected values come from the spec text (03).
- FC-037: not a text-only change.
- FC-038–FC-042: no unsupported shape is declared or checked.
- FC-040: the relocation itself is unchanged. With documentation mode off, `///` is an ordinary trailing comment and the phase does nothing.
- FC-044: no guard models a computed result.

## Architecture findings

**One decision, more owners than the run removed.** Decision 4 made `CleanupPhase` the single owner of end-of-line whitespace in the pipeline. The skeptic's enumeration (01, architecture finding 1) found the owners by method name and missed two:

- `SwitchCaseBracePhase`, through the shared helper `BlockWrapTriviaUtilities.GetCarriedTrailingTrivia` (its `endsLine: true` branch, used only by the switch-case phase; `ControlFlowBraceTransform` uses `endsLine: false` and keeps the whitespace);
- the structural phase's semicolon removal, whose removal a second requirement (FMT-STRUCT-031) states.

Input that shows it: `f4.cs`. In one switch section, the switch-case phase removes the whitespace behind `case 1:`, `K(3);`, and `break;`, and `CleanupPhase` removes it behind `K(2);`. The same input's `} /* c */···` loses its whitespace in the structural phase.

This is the first audit of the run, so it is not a repeat.

## Hints

- Rebuild-style removers (trivia rebuilt through `Take`, `Where`, or `GetRange` instead of a named removal) are invisible to an `rg` for removal method names. A phase-by-phase trace scan over a fixture with ending whitespace on every line found them in one pass.
- If #1(a) is resolved in code, the phase-level expectations of the switch-case brace tests that pin the label, last-statement, or `break` trailing trivia may change. As with decision 3, they are internal.

## Follow-up candidates

_None._
