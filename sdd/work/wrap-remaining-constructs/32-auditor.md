Role: auditor
Commit: 2b8f569fde9d8cdb804eec79d729a1553747ecb0
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The question of decision 24 is answered with yes: findings 2 and 3. Both affect thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together (the `for` header rule is shared, the tuple rule is thoenissen/Reihitsu#2230's), so nothing below is split by issue.

## Scope

Repair delta `cee1aa1..2b8f569`, with `origin/main` 1787428 (confirmed by `git ls-remote`, an ancestor of the head). The checkout was the head, the tree clean, and the diff is what handovers 25 to 31 describe. No scope growth: 10 production files, all of the wrap and its header join.

**Findings 2 and 3 do not come from the repair.** They already exist at cee1aa1, and `24-auditor.md` did not see them: its node-level run formatted methods and targets inside documents that were formatted already. They come from the join of headers and tuples this pull request adds; `main` has neither.

Status of the earlier finding: **1 — closed.** Its three failing rows and decisions 20 to 23 hold.

Runs with a harness of my own outside the repository, on Release builds of the head, cee1aa1, and `main`:

| Run | Result |
|---|---|
| Every offered fix of the RH3 and RH5 rules on 3,191 generated headers, one application per diagnostic, no maximum length, on all three trees; then the formatter on the result | No fix leaves its own diagnostic behind more often than on `main`. Findings 2 and 3; the other differences are under *Dismissed as specified* |
| 55 inputs, one per cell of the matrices below, same three trees | The matrices below |
| 1,299 headers with every construct, code between braces, and authored breaks, no maximum length | Second pass changes none; no RH5 or RH6 diagnostic in a header |
| 1,297 headers without code between braces, at 60 | Same output whether written on one line or with random line breaks; stable |
| 8,983 headers with `/* */` and `//` comments, at 60 and 40 (6,634 changed; the others are mostly refused as unsupported) | Second pass changes none; no token or comment lost. At 60 no RH5 diagnostic that `main`'s output lacks |

Not run: the test projects (no finding turns on them) and CRLF, which `27-implementer.md` and the tests cover.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `ReihitsuFormatterHelpers` (facts of a node-level root), `RootConstruct`, `TernaryLineBreakRewriter.HasNestedConditional`; caller `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider.GetFormatTarget`; FMT-PIPE-024 | FC-028 | – | PR-introduced | The RH5308 fix joins a conditional expression in parentheses that is a branch of another one onto one line, in a `for` header or a tuple. The formatter then spreads it (FMT-BREAK-018). RH5308-004 demands the formatter's layout, `?` and `:` on lines of their own. The fix target is only the inner conditional; the root gets the fact that the header is joined, but none that it is a nested branch | Refuse the class: withhold the fix for a parenthesized conditional that is a branch of another one and stands in a header or a tuple, and say so in RH5308's spec. A fact for it in FMT-PIPE-024 is the alternative, if it stays a flag |
| 3 | medium | `ReihitsuFormatter.FormatNodeInDocumentWithContextAsync`; caller `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.GetFormattingContextNode`; FMT-PIPE-024, rows *Joined construct*, *`for` header*, *Index or array size* (`none` for a context) | FC-028 | – | PR-introduced | The RH5111 fix keeps the wraps inside the value of a `?.` assignment and of a lambda parameter's default in a `for` header or a tuple; the formatter then joins them. The fix of `module.Value = …` in the same place joins them. RH5111-004 demands the formatter's layout in place, and item 23 of the change doc names RH5111 among the fixes that join. The context node is itself a fragment of the header, but a context gets no fact about it | Give a context the same facts as a target: they are plain flags the existing helper computes from any node. Otherwise refuse the class (withhold the fix there) |
| 4 | low | `src/Reihitsu.Cli/README.MD`, the sentence *In the header of a `for` statement, a method chain, a chain of operators, or an array …* | FC-031 | – | same requirement | An `or`/`and` pattern chain is stacked there too (decision 20, FMT-BREAK-099). The README lists patterns apart from operators, so the sentence leaves them out; the change doc had the same gap (finding 1 of `31-spec-checker.md`) | Add the pattern chain to the sentence |

Severity of 2 and 3: a parity divergence between fix and formatter. No code, comment, or meaning is lost, the rule is satisfied after the fix, and formatting the document gives one stable layout. Both inputs are rare: they already violate RH5308 or RH5111, and I found no header with either shape in `src/`.

**Finding 2, input** (RH5308 is reported on the second `?` as well; this is that diagnostic's fix):

```csharp
for (var index = a ? limit : (b
                              ? count : limit); index < count; index++)
```

Fix at the head and at cee1aa1, then the formatter:

```csharp
for (var index = a ? limit : (b ? count : limit); index < count; index++)
```

```csharp
for (var index = a
                     ? limit
                     : (b
                            ? count
                            : limit);
     index < count;
     index++)
```

`main`'s fix puts `? count` and `: limit` on lines of their own, and `main`'s formatter keeps them there. The tuple `var pair = (a ? limit : (b⏎? count : limit), 1);` behaves the same.

| Position of the inner conditional | Header, all three parts | Tuple | Elsewhere |
|---|---|---|---|
| `true` branch, `false` branch, branch in double parentheses | **fails** | **fails** | holds |
| Branch without parentheses (the fix takes the outermost one) | holds | holds | holds |
| In the condition, an operand, or an argument of the outer one; no outer one | holds | holds | holds |

**Finding 3, input:**

```csharp
for (var index = 0; index < limit; module?.Value
                                   = access.Find(index,
                                                 limit))
```

Fix at the head, at cee1aa1, and on `main`, then the head's formatter (`main`'s keeps the wrap):

```csharp
for (var index = 0; index < limit; module?.Value = access.Find(index,
                                                               limit))
```

```csharp
for (var index = 0; index < limit; module?.Value = access.Find(index, limit))
```

| Construct RH5111 reports | Header, all three parts | Tuple | Elsewhere |
|---|---|---|---|
| Assignment behind `?.` (context: the chain) | **fails** | **fails** | holds |
| Default value of a lambda's parameter (context: the parameter list) | **fails** | **fails** | holds |
| Other assignment (no context); variable declarator of the header (context: the statement; checked in the header's initializer) | holds | holds | holds |

**The other fixes that reach the formatter with a target or context in a header hold:**

- RH5112, RH5201, and the attached-part fixes format a chain in the statement or member that starts its line, so the header is part of the input.
- RH5302 takes the outermost `&&`/`||`; one in parentheses is a chain of its own for the formatter too.
- RH3004, RH3005, RH5101, RH5102, RH5205, RH5206, RH5301, RH5303, RH5305, RH5306, and RH5307 format a whole construct whose layout no code around it decides beyond the facts it gets.
- RH3208, RH5110, RH5403, RH5404, RH5417, RH7101, and the member fixes format statements or members, so in a header only code between braces.

**Dismissed as specified** (differences from `main` that are no findings):

- A fix with parts (RH5101, RH5102, RH5305, RH5308) joins an authored line break inside a part that holds a block or an initializer on one line, such as `b && orders.Any(x => { return x; })⏎&& c`, and the formatter stacks the chain again. Three more RH5305 and 21 more RH5308 cases than at cee1aa1 in one sample, from the new stacking. FMT-PIPE-035 decides it: a line break the phase would only write into a part does not count. A part whose block is on several lines keeps the wrap.
- A fix leaves the header around its target as written, so formatting changes that code afterwards (SHARED-FIX-006).
- A fix that joins an argument makes RH5307 or RH5102 report the list around it, whose own line breaks the author wrote. No specified behavior (*Non-goals* of `shared/code-fixes.md`), and the code is outside the target.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A construct in a header is stacked (`GetGapsOfStackedConstruct`) | Start of its first token to start of its last one, code between braces included | FMT-BREAK-099 with decision 22; `WidthConstruct` for the gaps | Yes | ok |
| Which nodes stand in a header (`WidthConstructSurroundings.IsInForHeader`) | Up to braces, a statement, or a member | `GetJoinedGaps`; the wrap reads the same type | Yes | ok |
| A header loses its mark (`CountKeptLineBreaks`) | Gaps outside braces with a comment, directive, or disabled text | The gaps `GetJoinedGaps` leaves, through the same `WouldJoinAcrossUnjoinableTrivia` | Yes; the count only grows, once per such gap at most, so it ends | ok |
| Facts of a target | From the target to the header, tuple, index, or size | `Of` walks what the wrap walks | Yes, except whether the target is a nested branch | finding 2 |
| Facts of a context | None | Those of a target | No | finding 3 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Break points and their gaps | `WidthConstruct.Create`; readers `WidthWrapper` and `JoinedConstructLineBreakRewriter` | ok |
| In a header, a tuple, an index | `WidthConstructSurroundings`; `LiesInJoinedConstruct` is gone with no reference left. `GetJoinedGaps` walks headers itself for the join, as before | ok |
| Line break in a gap | `LineBreakTriviaUtilities.EndLineInGap`, two callers | ok |
| What a nested conditional branch is | `TernaryLineBreakRewriter.HasNestedConditional` (through parentheses); RH5308's `GetFormatTarget` (without) | The difference is RH5308-001's; its effect in a header is finding 2 |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ForHeaderStackedConstructTests` | Layout of a stacked header, whatever layout it is written in | Another text, or a second pass that changes it | `AssertRuleResult` (LF, CRLF, second pass, every phase alone) | ok; both sides of decisions 22 and 23 are held |
| `ReihitsuFormatterNodeJoinedConstructTests` | A target is laid out as in its document | Another document text | Exact text, LF and CRLF | No row for a nested conditional in parentheses (finding 2), and none calls `FormatNodeInDocumentWithContextAsync` (finding 3) |
| Tests of the RH5308 and RH5111 fixes | The fix gives the formatter's layout | The formatter changes the fixed construct | The code-fix verifiers | The repair and the run add no case in a header or a tuple for either shape: findings 2 and 3 |

Visible output: the expected values the repair adds rest on answer 15A, decisions 20 to 23, and FMT-BREAK-099. None is undecided. Findings 2 and 3 need no output question: RH5308-004 and RH5111-004 decide the output; withholding the fix for these rare inputs is `sdd/policy.md`, *Code-fix coverage*.

## Failure classes dismissed

- FC-001, FC-002, FC-003: *Guard scope*; both sides of the limit and of each cause are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: `EndLineInGap` moved unchanged apart from its parameter for the space; no comment lost in these inputs. Directives: tests and `27-implementer.md`.
- FC-006, FC-022, FC-023: whitespace only, tokens compared; decision 22 covers strings.
- FC-007, FC-009: no fix leaves its own diagnostic more often than on `main`, and none became a no-op. FC-008, FC-018, FC-036, FC-043, FC-045: no provider or analyzer changes.
- FC-010, FC-011, FC-012: stability runs; the mark is lost a bounded number of times.
- FC-013, FC-014: analyzers on formatted headers, above.
- FC-015, FC-016: *Policy ownership* and the matrices.
- FC-017, FC-033, FC-034, FC-035: *Assertion adequacy*; expected values come from the answers.
- FC-024, FC-025, FC-026, FC-027, FC-029: no member kind, token search, or key/value layout changes; nested constructs were generated.
- FC-030: targets are unchanged.
- FC-031: the changed summaries describe the code; the README is finding 4. FC-037: no text-only claim is made.
- FC-032: my runs used the Release build of the head.
- FC-038 to FC-042: no unsupported shape is declared or produced.
- FC-044: the count is read from the result of the phases, not predicted.
- FC-046: one walk per run and header; measurements in `27-implementer.md`, not repeated.

## Architecture findings

_None._ Findings 2 and 3 are missing facts under the structure FMT-PIPE-024 already defines, not a second owner or a prediction.

## Hints

_None._

## Follow-up candidates

_None._

## Processes and files

My clones, builds, and harness are in `/tmp/aud32`; `/tmp/aud` is untouched. The build servers still running started before this audit, so I left them.
