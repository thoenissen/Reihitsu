Role: auditor
Commit: 014a7650f2a7db36c4425da395f9204a5ec4ffe8
Verdict: pass

My prompt named the issue, slug, lane, branch, head, and base, plus the handovers to read. It carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside.

## Scope

- This audit covers only the delta of repair round 1 for thoenissen/Reihitsu#1758. It is measured against the previous audited SHA, 67cdd35 (`09-auditor.md`).
- State checks:
  - HEAD is 014a765 and the working tree is clean.
  - `origin/main` is dbf08c71f75c8418acc686c137f6ae847965a19b, and it is an ancestor of HEAD.
  - `scripts/lane-check.sh behavior-change` reports `confirmed`.
- What changed outside `sdd/work/` since 67cdd35, and how it matches the handovers:
  - The audit-time text fixes: the `MayOfferFix` summary of the RH5107 provider, the first sentence of the How-to-fix section on the RH5107 rule page, and change-doc item 14. `00-lead.md` records that they were proven text-only against 67cdd35.
  - `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs` (9f4bf73). `CollapseSeparatorsToPreviousElementLine` now computes every comma's edit from the original tokens and rewrites the list once through `TokenRewriter.RewriteTokens`. This is decision 15.
  - `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs` (796658d) adds three leading-comma cost tests and two helpers. This is decision 16.
- Scope growth: the repair reaches `Reihitsu.Formatter`, a second production component. Decision 15 took this in as an adjacent fix: the RH5107 fix newly depends on the formatter, and the output does not change. The repair changes no spec, so it does not call for a full audit. I audited the changed helper, all 9 of its call sites (its counterparts), and the added tests.

Probes. They ran on Release builds outside the repository. The head build is `src/Reihitsu.Cli/bin/Release`, which was built after 9f4bf73. The base build came from a throwaway worktree at 67cdd35, which has the old helper; that worktree is now removed.

- **Differential output:** `/tmp/au19-fix/src`. Three fixtures, each under LF and CRLF, formatted by the base CLI and by the head CLI.
  - The fixtures cover all 9 call-site shapes of the helper: argument, parameter, bracketed parameter, attribute-argument, and base lists; array, complex-element, and collection initializers; anonymous objects; collection expressions; list, positional, and property patterns; and switch-expression arms with a trailing comma.
  - They also cover these element shapes: single-token elements next to each other, nested lists that each have leading commas, interpolated, verbatim, and raw string elements, `//` and `/* */` behind a moved comma, a blank line in front of a comma, mixed leading and trailing commas, a binary expression that spans lines, and `,b` without a space.
  - Result: `diff -r` of the two outputs is empty, and all 6 files were formatted without being refused.
- **Nesting-depth cost and stack:** `/tmp/au19-gen` and `/tmp/au19-harness`. Nested invocations and nested lambda arguments, with one leading comma at every level, at depths 100 to 1600.
  - In-process formatting time for lambda depths 400, 800, and 1600: base 1.6 s, 5.6 s, and 19.3 s; head 1.4 s, 5.1 s, and 18.4 s. CLI wall-clock time for expr depth 1600: base 48 to 51 s, head 52 to 55 s.
  - The stack limit on a 1.5 MB thread is the same for both builds: lambda depth 335 passes and 340 fails; expr depth 500 passes and 600 fails. Tiered compilation was off for the fine bisection.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | The `MayOfferFix` summary now reads "when a parameter that spans lines has a tab in front of one of its moving lines (SHARED-FIX-013)" (872e77d). |
| 2 | closed | The first How-to-fix sentence of `documentation/rules/RH5107.md` and change-doc item 14 now read "Move the comma to the end of the line of the parameter in front of it." (93e4e03). |

## Findings
_N/A — no confirmed finding in the repair delta._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Move a comma (`HasLineBreakBetween(previousToken, separator)`), unchanged predicate, now evaluated on the original tokens of the whole list instead of on the list as rewritten by earlier edits | The trailing trivia of the element's last token and the leading trivia of the comma (`TokenGapAnalysis.Between`, which only reads those two lists) | The old sequential loop, same predicate | Same verdict for every comma. Edit *i* writes three things: the trailing trivia of `previousToken_i`, the trailing trivia of `separator_i`, and the leading trivia of `separator_i`. Edit *i* reads five things: the trivia of `previousToken_i` and `separator_i`, the leading trivia of `nextToken_i` (`AreSeparatedByEndOfLine`), and the texts of both tokens (`WouldMergeIntoOneToken`; for an interpolated-string end token, the string's text without its outer trivia). No edit *j ≠ i* writes anything that edit *i* reads. `nextToken_i` is never a separator, not even the next token behind a trailing comma, and a token that is both `nextToken_i` and `previousToken_{i+1}` (a single-token element) only has its leading trivia read and its trailing trivia written. The keys are distinct, so the dictionary holds no overwrites. The differential probe shows the same bytes. | holds |
| Which tokens the one-walk rewrite replaces | `TokenRewriter.RewriteTokens(node, lookup)`: every token of `node` in text order, never inside structured trivia | The old `ReplaceTokens([previousToken, separator])` | The keys come from `getElements(node)` on the same node the rewriter walks, so `SyntaxToken` equality (parent, green node, position, index) matches the visited tokens. With no edit, the same node instance is returned. A syntax error that could produce a default `GetLastToken()` cannot reach the helper, because the formatter skips such trees (`ReihitsuFormatterHelpers.HasSyntaxErrors`). | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Moving a comma that starts a line (FMT-BREAK-011/012/038) | `rg -n "CollapseSeparatorsToPreviousElementLine" src --type cs`: one owner, `LineBreakTriviaUtilities`, with 9 call sites in `LineBreakListRewriter` (705, 729, 764, 791, 823) and `LineBreakInitializerRewriter` (174, 272, 371, 423) | One owner. Every call site gets the same output (differential probe). |
| One-walk token rewrite | `TokenRewriter.RewriteTokens` (`Pipeline/Core/Rewriter/TokenRewriter.cs`), reused. The other batch `ReplaceTokens` callers (`JoinGaps` and three line-break rewriters) are decision 17, follow-up #2272. | One owner, and the helper reuses it. No private copy. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParameterListWithLeadingCommasGrowsLinearly`, `ArgumentListWithLeadingCommasGrowsLinearly`, `ArrayInitializerWithLeadingCommasGrowsLinearly` (LF and CRLF) | FC-046, list-length axis: formatting a list whose commas start their lines costs time and memory in proportion to its length, through two rewriters and three call sites | Allocated-memory ratio, or the smaller of the processor-time and wall-clock ratios, above 16 for 500 against 4000 elements (about 8 if linear, about 64 if quadratic) | `AssertLeadingCommasMoveAtLinearCost`. It first asserts that the input is not refused and that no output line starts with a comma, so the input reaches the helper. Then it calls the class's existing `AssertCostGrowsLinearly`. | Adequate. The memory ratio is deterministic and failed at 52 to 54 before the fix (`15-test-implementer.md`), far above the bound, so the test does not depend on machine load. The other 6 call sites share the one method in which the cost lived, and the differential probe pins their output. |

## Failure classes dismissed

The repair changes no output: the differential probe gives the same bytes, and the full formatter project passed per `14-implementer.md`. For that reason the following classes cannot reach it:

- The trivia classes: FC-004, FC-005, FC-019, FC-020, FC-021.
- The rewrite and semantics classes: FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045.
- The stability classes: FC-010, FC-012, FC-013, FC-014. Output is unchanged, so idempotency and parity are unchanged.
- FC-038 to FC-043: no unsupported shape and no change to the precheck.
- FC-007 to FC-009, FC-018, FC-030: no code-fix logic changed. The provider changed only in its XML summary.
- FC-011: the loop is a bounded `for` over the separators, followed by one rewrite.
- FC-028: the helper is node-local. `TokenRewriter.Visit` on a non-root node returns a rebuilt node, as `ReplaceTokens` did. The trailing-comma `GetNextToken` lookup is unchanged.
- FC-032: my probes ran on a head build made after 9f4bf73. No result from before the change was reused.
- FC-033 to FC-035: this round adds no reproduction and no expected output value.
- FC-037: no text-only claim covers the formatter change.
- FC-044: the guard models no computed result.

Classes that reach the repair were traced and hold:

- FC-001, FC-002, FC-003, FC-016: see *Guard scope*. All 9 call sites were probed.
- FC-015: see *Policy ownership*.
- FC-017: see *Assertion adequacy*.
- FC-031: the summary, the `getElements` parameter doc, and both inline comments describe the new code. See the hint about the first inline comment.
- FC-046, *Cost on the analyzer path*:
  - List length: pinned by the three tests and the RH5107 analyzer cost test.
  - Nesting depth (the deep end): the stack limit is unchanged and the time grows as on base (measurements under *Scope*). The one-walk rewrite does visit the whole subtree of each list that moves a comma, so a nesting of such lists adds a term quadratic in depth that the old path-only replacer did not have. At depth 1600 this term does not show against the formatter's existing cost. See the hints.

## Architecture findings

_None._

## Hints

- The first inline comment in `CollapseSeparatorsToPreviousElementLine` says each edit "reads only the trivia of those two tokens and the leading trivia of the token behind the comma". The edit also reads the texts of both tokens: `CreateJoinSeparator` calls `WouldMergeIntoOneToken`, which reads an interpolated string's whole text when the token is that string's end token. No edit writes those texts, so the comment's conclusion, that the edits are independent, holds. This is not a finding.
- The whole formatter already grows faster than linearly with nesting depth, on base as well. For nested lambda arguments it took 1.6 s, 5.6 s, and 19.3 s at depths 400, 800, and 1600, and the repair leaves that unchanged. That pre-existing growth hides the helper's new term, which is quadratic in depth (see FC-046 above). I did not profile the cause, and nesting 800 levels deep is not code people write, so I do not file it as a follow-up candidate. Recorded for the lead.

## Follow-up candidates

_None_ new. Decision 17 (#2272) already covers the other batch `ReplaceTokens` callers.
