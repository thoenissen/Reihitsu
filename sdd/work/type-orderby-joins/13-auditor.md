Role: auditor
Commit: b868647b5fa30e85227e82b3e77543d08566d80b
Verdict: findings

## Scope

Full audit, the run's first: head `b868647b` against `origin/main` `68909056`, which `git ls-remote` confirms and which is merged. `68eb8ad`, committed during the audit, adds only `12-spec-checker.md`. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change` confirms the lane. The prompt carried no intended fix or hoped-for verdict.

Run besides the static trace, with the built head and, for comparisons, a build of `origin/main` outside the repository:

- 318 files (127 kinds of ordering, 74 places of a type part, LF and CRLF): nothing changes on a second pass; the CRLF output equals the LF output.
- 682 files (7 clauses in 31 surrounding constructs, two forms, LF and partly CRLF): stable, and every later ordering of a wrapped clause stands under the first.
- 700 files of `src/` with random line breaks: stable; `main` and head give the same tokens. Every difference from the same files with the `<` and `?` breaks joined by hand is a type parameter list or a conditional expression, which the change leaves alone.
- 180 files with nine kinds of comment or directive in and next to the three gaps: every refusal and every reason as specified; the neighbours are not refused.
- `scripts/apply-fix.sh` for RH3202, RH5102, RH5403, RH5404.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `LineBreakListRewriter.VisitOrderByClause` in the layout-only mode; change doc, *Code fixes*, second bullet | FC-027, FC-003 | – | undecided output | A fix that keeps the parts of its construct joins an `orderby` clause that the formatter keeps wrapped, when an ordering is written on one line and only the formatter would split it. See *Finding 1* | Ask the output question below. With option A, correct the change doc and pin the output with a test; with option B, the implementer re-derives the check |
| 2 | low | `LineBreakListRewriter.VisitOrderByClause`, `<remarks>` | FC-031 | – | PR-introduced | "The gap in front of a comma holds only whitespace and line breaks, because the precheck refuses a comment, a directive, or disabled text there (FMT-UNSUP-009)" is wrong for a comma on the ordering's line: `orderby y /* a */, -y` is supported and reaches this method. The code is right, because it joins only a gap that holds a line break | Limit the sentence to a comma on a later line. Owner: implementer |
| 3 | low | `sdd/formatter-architecture.md`, row `PrecheckPhase` | – | – | PR-introduced | The added "in front of a nullable type's ?, a pointer type's *, or a type argument list's `<`" leaves the `?` and the `*` without code formatting, unlike every other token of the row and the same words in the row `LineBreakPhase` | Put both in backticks. Owner: spec author |

### Finding 1

Input, RH5403 (the block of the `foreach` is reported):

```csharp
foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }),
    -y select y) { M(xs); }
```

The fix writes `foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }), -y select y)`; on `main` it keeps the line break. Formatting the document keeps that line break, because the lambda's block spans several lines (FMT-BREAK-073).

Cause: in the layout-only mode the block stays on one line, so the rewriter finds no ordering that spans lines and joins, and `KeptParts` accepts the join. Two requirements read differently for this input. RH5403-003 lets the fix remove only "the line breaks formatting would join". FMT-PIPE-035 reads a join "from what that rule does to the part", and there the rule joins. The change doc says that a fix "removes inside a part only the line breaks the formatter joins there" and that a wrapped clause "moves only with its part"; neither holds here. No test and no answer covers the case.

The class, with the line break behind or in front of a comma:

| Axis | Fails (joined, `main` keeps) | Holds |
|---|---|---|
| Ordering the formatter splits, written on one line | lambda block, anonymous method block, nested conditional, switch expression, initializer, `with` — all observed | – |
| Other reasons to wrap | – | an ordering written over several lines, also next to such an ordering; a comment or a directive that keeps a line break |
| Fix | RH5403 (header), RH5102 (argument) observed; every other fix under SHARED-FIX-013 through the same path | RH3202 and RH5401, which format the whole node; a part that cannot keep its lines, as observed for RH5404 |

No code is lost, the result compiles, and the fix converges. Formatting the document afterwards wraps the clause again; only a blank line behind the comma stays lost. `main` treats an index list alike: `this[xs.Count(z => { return true; }),⏎2]` inside a part becomes one line, although FMT-BREAK-014 keeps it wrapped in a document.

**Output question.** Which result does the fix give for the input above?

- **A (recommended):** the clause becomes one line, as today at the head. The fix judges the ordering as it leaves it, on one line, as it does for an index list. The change doc is corrected and a test pins it.
- **B:** the line break stays where it was written, as on `main`. The clause would then differ from an index list in the same place, or the index list changes too.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The three gaps (`GetTypePartGap`) | the two tokens around the gap, by the node that owns the second | `ContinuationJoinRewriter.IsJoinedGap`; the precheck's `FindTriviaInJoinedGap` | both read `GetGap` | ok |
| A comment keeps a line break behind a comma | trailing trivia of the comma, leading trivia of the next ordering's first token | `AreSeparatedByEndOfLine` over the same two lists | same span; "both in the same gap" is explicit | ok |
| An ordering spans lines | the ordering, first through last token, direction included | `SpansLinesAfterThisPass`, as for lists | same judgment; in the layout-only mode it reads the kept part | #1 |
| Line break in front of a comma | the last token of the ordering and the comma | FMT-UNSUP-009, `FindTriviaInFrontOfComma` | every gap that is joined is one the precheck checks | ok, comment #2 |
| Constraint joins skip every `GetGap` gap | each gap inside a constraint | `ContinuationJoinRewriter`, which runs earlier | `new⏎(`, `class⏎?`, `allows⏎ref⏎struct`, `A⏎.IFoo⏎<int⏎[]>` all end on one line | ok |
| Reason of FMT-UNSUP-024 goes first | the first trivia of each shape, compared for identity | position order in `CreateFirstUnsupportedSyntax` | an earlier trivia wins by position, the same trivia by the comparison | ok |
| Column of later orderings | first token of each later ordering, when it starts a line | FMT-INDENT-034, FMT-INDENT-013 | the alignment wins in all 31 surrounding constructs | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The three joined gaps | `JoinedGapUtilities.GetTypePartGap`; `rg "NullableTypeSyntax\|PointerTypeSyntax\|TypeArgumentListSyntax" src/Reihitsu.Formatter` finds no second one | one owner |
| Joining them | `ContinuationJoinRewriter`; `ListElementInteriorJoinRewriter` and `GenericConstraintLineBreakRewriter` leave them out | one owner |
| Line breaks of the orderings | `LineBreakListRewriter.VisitOrderByClause`; `EnsureSeparatorsHaveEndOfLine` states another rule (a written break wraps an argument list) | one owner |
| Column of the orderings | `QueryClauseContributor.AlignLaterOrderings` | one owner |
| The three reasons | `PrecheckPhase`; the copies in `FormatterTestsBase` are the tests' expected texts | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `OrderByClauseLayoutTests` | exact layout of the clause and its columns | any other text, a second pass that changes it, a phase that changes it alone, a mixed line ending | `AssertRuleResult` (LF, CRLF) | as strong as the guarantee |
| `TypePartJoinTests` | the gaps join everywhere, the same tokens of other nodes do not | as above; a removed line break | `AssertRuleResult`, `AssertLineBreakIsKept` | as strong |
| `UnsupportedTypePartCommentTests` | refusal, reason, location, unchanged input, and the other side | another reason or span, a refused neighbour | `AssertUnsupportedFor`, `AssertSupported`, the public entry points | as strong |
| `CliTypePartCommentEndToEndTests` | exit code, message, unchanged file | another message, code, or text | `Program.Main` | as strong |
| RH3202, RH5102, RH5401, RH5403, RH5404, RH5419 additions | the fix's result and offer | another result, a missing or an extra offer | the verifiers with both line endings | as strong; no case of #1 |
| `LongExpressionCostTests` additions | cost along list length and nesting | growth above the bound | the class's cost assertions | as strong |
| Changed `HorizontalSpacingTests`, `QueryClause…Tests`, `UnsupportedOmitted…`, `UnsupportedDeclaration…`, RH6011 parity | the old guarantee on an input that is still supported | the old failure | unchanged helpers | as strong |

Visible output: every new or changed expected value is decided by answers 2 to 9, decisions 1 to 11, or an unchanged requirement. No rule page changes.

## Failure classes dismissed

- FC-001, FC-002, FC-005, FC-015, FC-016, FC-044 — *Guard scope* and *Policy ownership*; no guard models another component's result.
- FC-004, FC-019, FC-020, FC-021 — every gap of the matrix *Trivia in a gap* was run; nothing is dropped or moved.
- FC-006, FC-018, FC-023, FC-024, FC-025, FC-026, FC-036, FC-045 — the change writes and removes only whitespace and line breaks. Tokens are looked up by identity, and joined tokens go through `CreateJoinSeparator`.
- FC-007, FC-008, FC-009, FC-030, FC-043 — no fix changes; the runs converge, and the withheld RH5403 fix is pinned.
- FC-010, FC-011, FC-012 — second passes and the phase stability check; no loop is added.
- FC-013, FC-014 — no analyzer judges orderings; RH6011 and RH6015 accept the joined output.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; expected values come from the spec, and the disputed ones were corrected against it.
- FC-022, FC-029 — verbatim, raw, and interpolated strings inside orderings run; no key/value layout.
- FC-028 — a node-level input that holds a clause holds all its gaps.
- FC-032 — the cleaner's results are newer than the last compiled change (`007929e`).
- FC-037 — no text-only claim.
- FC-038 to FC-042 — no phase writes trivia into the three gaps; the token walk reaches nested types; every documentation mode is pinned; node-level parts are pinned; no guard for the shape is left.
- FC-046 — `JoinGaps` now walks its whole node, also where the chain and the assignment rewriter call it per nesting level. Chains and queries nested 300 deep take at most 0.5 s more than on `main`; nested `where` clauses got faster.

## Architecture findings

_None._ #1 lies between `KeptParts` and a rewriter, but neither copies nor predicts the other; what is open is which result the specs want.

## Hints

- Index lists show the same difference between RH5403-003 and FMT-PIPE-035 on `main` (*Finding 1*). An answer to #1 may cover them.
- `squad/deferred/line-break-phase-batch-replacetokens-cost.md` names `LineBreakTriviaUtilities.JoinGaps` as a batch `ReplaceTokens` call. It is none any more; the entry's *Component* needs the correction, the other three places stay.

## Follow-up candidates

- Assignments nested in arguments with a line break behind each `=` (`F(a =⏎F(a =⏎…))`) take about twice as long per level: 0.3 s at depth 10, 1.1 s at depth 20, more than 12 s at depth 30, on `main` and at the head alike. Damages no code; no corpus hit (not searched). The component was not traced.
