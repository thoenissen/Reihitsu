Role: auditor
Commit: 7e17b747bba350f1fd0c8698887a2fd05e29043b
Verdict: pass, text cleanup

## Scope
Head `7e17b747bba350f1fd0c8698887a2fd05e29043b`, base `3eba3a463c24b5d6aa4f8ba4b7c61de7f529719e` (`git ls-remote`, `origin/main`, and the merge base agree). Full audit of `git diff origin/main...HEAD`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Both findings are confined to documentation: they name text that is wrong or missing and reach no compiled code, diagnostic, or rule metadata. No defect was found in the compiled change.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `AGENTS.md`, *Workflow expectations*; `CONTRIBUTING.md`, step 4; `squad/roles/cleaner.md`, *Job* 1; `squad/roles/test-implementer.md`, line 112 | FC-016 (the exception was made for the self-hosting test, not for its siblings) | – | PR-introduced | All four tell the reader to run `scripts/format.sh <changed paths>` without a length. From this change on, that wraps every long line of a touched file at 150. The change doc decides the opposite (*This repository's own files are rewritten later*: "rewritten once and not three times"), and the length this run used instead (decision 5) stands only in `00-lead.md`, which is deleted. Input: the tree's `src/` and `tests/`. `scripts/format.sh --check`: 835 of 2408 files need formatting; with `--max-line-length 2147483647`: 0 of 2408. | State once, at the format step in `AGENTS.md`, that this repository's files are formatted with `--max-line-length 2147483647` until #2230 is done, and let the other three follow it. Owner: spec author (text). |
| 2 | low | `sdd/changes/2026-12/wrap-by-width.md`, *The cost of a wrap* | FC-031 | – | PR-introduced | "Otherwise the document is laid out once per nesting level" does not hold. Counted runs of the phases: 12 lists side by side at one level (`v = Get0(first, second).Value = Get1(first, second).Value = …`, maximum 40) take 13 runs; `n` `orderby` clauses that share a line, nested or side by side, take n(n+1)/2 + 1 (4: 11, 8: 37, 12: 79), because each break in front joins the clauses behind it again. Only nested lists follow the sentence (12 levels: 13 runs). No output is wrong, and 12 clauses take about a second. | Say: one run for each further break point of the same line, and up to a quadratic number for several `orderby` clauses on one line. Owner: spec author. |

## The open facts

**Idempotency on the final engine.** Copies of `src/` and `tests/` at the audited SHA (2408 files), outside the repository, `scripts/format.sh --max-line-length <n> --force`, compared by hash:

| Maximum | First run | Second run | First run, against the input |
|---|---|---|---|
| 150 | 835 files changed | 0 changed | 831 whitespace only, 4 whitespace and braces, 0 anything else |
| 80 | 1950 files changed | 0 changed | 1943 whitespace only, 7 whitespace and braces, 0 anything else |

Generated files, each formatted twice (chains, lists, lambdas, queries with several orderings, conditionals, operators, patterns, initializers, `with`, `switch`, primary constructors; without and with author line breaks and comments): about 6,300 runs at 150, 80, 70, and 40, no second run changes anything, no token is lost. A matrix of 190 contexts for a chain, a call, and an `orderby` clause (every statement head, member kind, pattern, initializer, index, raw and interpolated string), at 1, 20, 40, and 60: 3,780 runs, 0 unstable, 0 that do not parse. 129 of these contexts with a block comment, a comment over two lines, an end-of-line comment, a comment on its own line, a `#pragma`, or a plain line break in one gap in front of `(`, `)`, `.`, `?`, `,` or behind `,`: about 15,100 runs at 40, 0 unstable. No input that the formatter accepts without a limit was refused with one (FC-038).

**Does the repetition always end.** Yes, as long as the phases keep every line break the wrap writes outside an `orderby` clause. Read the gaps of all break points in text order as broken or not: in a repetition the first gap that changes goes from unbroken to broken, and only gaps behind it can be given back, since a break unmarks only clauses behind its first gap. The finite sequence therefore grows lexicographically in every repetition. The premise is the risk: a gap that `WidthConstruct` breaks and a phase joins would loop forever. I looked for one in the context matrix above at a maximum of 1, where every break point is over the limit: none of about 25,200 runs reached the time limit (10 or 20 s). The argument alone would allow an exponential number of repetitions for several `orderby` clauses; the waiting rule makes it quadratic (finding 2).

**Decision 13, the line ending.** The gap does not matter. The wrap runs only between two complete runs of the phases with the same `FormattingContext`, so the line ending is detected once, from the input, and the preparation phase of the next run rewrites whatever the wrap wrote. Shown in a copy: with a hard-coded `\r\n` in the wrap, the output of 400 generated LF files at three maxima stays byte-identical, and a one-line document still gives `\n` only. No wrong value there can reach the output. The fallback itself is pinned for the phases by `ReihitsuFormatterEntryPointTests` ("input without any line break is formatted with `Environment.NewLine`").

**Decision 12, the waiting rule.** No input found whose second run changes the output. Beyond second runs, I compared the engine with a variant that breaks only the first over-long line in each repetition, so no line can be measured too early and `MovedLines` decides nothing. The outputs are byte-identical: about 174,000 output lines of generated files and 4,730 context cases, all wrapped at one maximum and then formatted at a smaller one, and about 29,000 output lines of generated files formatted once. The comparison can fail: a variant without waiting differs from the engine on one of these sets (92 lines of the diff).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which gaps a break point has (`WidthConstruct.Create`) | separators of argument and parameter lists and `orderby` clauses; link operators behind the first invoked link | `LineBreakListRewriter`, `ChainLineBreakRewriter` | every gap written is kept by the phases, in all 190 contexts at maximum 1 | holds |
| What holds a break point back (`GetGapsOfHoldingConstruct`, `OverlongLine.SelectBreakPoint`) | unbroken gaps on the line; a construct around the break point or behind its last token | FMT-BREAK-086 | same list, both sides of each condition; tests cover each construct inside and in front | holds |
| Whether a line has a length over the maximum (`GetCodeEnd`) | first column through the last token on the line | FMT-BREAK-078 | comments, directives, and disabled text give no length; a token over several lines counts what is on the line | holds |
| Whether a line waits (`MovedLines.GetEnd`) | constructs in which a line can be laid out from a moved token, through the line on which each ends | alignment of `IndentationPhase` | wider than needed is only a later measurement; no narrower case found by the comparison above | holds |
| Which type's base list has its own line (`PlacesBaseListOf`) | class, struct, record with a parameter list and a base list | `WidthConstruct.BreaksFirst`, `ContinuationJoinRewriter` (calls `PlacesBaseListOf`), precheck (FMT-UNSUP-017) | same three type kinds; union, interface, and extension block excluded in both | holds |
| Whether an `orderby` clause keeps its line breaks (`WrappedOrderByClauses.IsMarked`) | the annotation, set only by the wrap | `UnmarkAll` at the end of `ExecuteDocument` | the mark does not leave the formatter | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Chain links and the first invoked link | `FluentChain` | one owner |
| Whether a gap holds a line break; writing one | `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`; `LineBreakTriviaUtilities.AppendEndOfLine` | one owner each |
| The gap in front of a base list's `:` | `PrimaryConstructorBaseListRewriter` for primary constructors, `ContinuationJoinRewriter` for the rest, split by `PlacesBaseListOf` | one owner per gap |
| Accepted values of `--max-line-length` | `MaximumLineLengthValue`, used by `Program` and `PipelineTraceCommand` | one owner |
| Length a code fix passes | `CodeFixLineLength`; `OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync` never reach `ExecuteDocument` (its callers are the two whole-document entry points and the trace) | one owner, SHARED-FIX-014 holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `WrapByWidthTests`, `WrapByWidthConstructTests`, `WrapByWidthHeldBackTests`, `WrapByWidthOrderByTests`, `PrimaryConstructorBaseListTests` | exact layout at the limit and one character over it, stable in a second pass | any other text, LF or CRLF | `AssertRuleResult` through `FormatSyntaxTree` when a line is over the maximum | adequate |
| `SpecExampleALineWaitsForEveryBreakInFrontThatCanMoveIt`, `SecondPassLeavesALineBehindSeveralBreaksUnchanged`, `LineBreaksWhenTheLineInFrontOfItBreaksNowhere` | FMT-BREAK-077, waiting, both sides | 08-test-implementer.md shows each failing under a changed rule | same | adequate |
| `PhaseStabilityCheck` with `LengthWrappedOrderByClauses` | FMT-PIPE-027 with its one exception | a phase changes more than such a clause, or joins one that fits | accepts only `LineBreakPhase`, and only clauses whose joined line is over the maximum | adequate |
| `LongExpressionCostTests`, three new tests | linear cost of one list, chain, or clause | cost ratio over the bound, or no line added | asserts the number of added lines first | adequate |
| `FormatterProducesNoChangesOnSourceFile` | the repository's files are formatted apart from their length | any other change | no limit, as the change doc states | adequate |
| RH3202, RH5404, RH5412, RH5413, RH5415, RH5416 | no wrap by a code fix; the base list on its own line | any other fix result | `Verify`, Fix All, LF and CRLF | adequate |
| CLI, trace, Playground, and entry-point tests | the length reaches the output | wrapped at the wrong length | `Program.Main` and direct calls, both sides of the limit | adequate |

Visible output (check 10): the changed expected values follow answers 1A to 12A, the rule for primary constructors, or an unchanged requirement (decision 11 b); none is undecided.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — see *Guard scope*; both sides of each condition are tested or were constructed.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the wrap only adds line breaks behind the trivia of a gap; the comment and directive runs lose nothing. A comment in front of the base list's `:` is refused as before.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026 — tokens are unchanged; raw and verbatim strings are in the context matrix.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-036, FC-043, FC-045 — no code fix changes; those that lay out a type follow FMT-BREAK-087 (tests).
- FC-010, FC-011, FC-012 — above.
- FC-013, FC-014 — all 354 analyzers over the context matrix at 40 and 60, and over `src/Reihitsu.Formatter` at 80, before and after the wrap: no layout rule (RH5###) reports the output; only RH2008 (member length) does, 10 times in `src/Reihitsu.Formatter` at 80.
- FC-015 — *Policy ownership*. FC-016 — finding 1. FC-027, FC-029 — the context matrix. FC-028 — node-level entry points do not wrap; no caller passes them a smaller length.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; expected values come from the specs.
- FC-031 — the changed summaries match the code; finding 2 is in the change doc. FC-032 — build and tests after the merge: d30335f. FC-037 — no comment-only claim beyond the proof in 12-cleaner.md.
- FC-038 — above. FC-039, FC-040, FC-041, FC-042 — no unsupported shape and no check of the precheck changes.
- FC-044 — `MovedLines` computes no column and may only name too many lines; see *Hints*.
- FC-046 — not on the analyzer path; the walks of the wrap are loops or Roslyn enumerations. Cost: finding 2.

## Architecture findings
_None._

## Hints
- `FormattingPipeline.ExecuteDocument` has no guard against a gap that `WidthConstruct` breaks and a later change to a phase joins: the result would be a hang, not a failing test. #2229 and #2230 add constructs to exactly this list; each needs a run at a maximum of 1 in every context it can stand in.
- `MovedLines` knows which constructs the indentation phase aligns to a moved token. A new alignment that is not inside such a construct would make it name too few lines. The comparison with a variant that breaks one line per repetition finds that at once.
- `MaximumLineLengthValue.TryParseWholeNumber` also parses `--max-parallelism`, which its name does not say.
- Unrelated and unchanged by this run: a file whose only line break is a CRLF inside a block comment gets `\n` on Linux, since the detection counts no line break inside a comment (FMT-PIPE-007).

## Follow-up candidates
_None._
