Role: auditor
Commit: b4960882d3755b878787c1008e3a1e45fe40d6ec
Verdict: #2077: findings; #2092: pass; #2093: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Decision 16 in `00-lead.md` dropped the `IsTypeShaped` concern because the previous audit had measured those shapes as flat. This audit measured them again and did not rely on that earlier result.

## thoenissen/Reihitsu#2077

### Scope
- Head: b496088. Base: `origin/main` 7257263, an ancestor of the head.
- Audit type: repair delta against c13b2c6, not a full audit.
- The two merges of `main` since c13b2c6 touch no RH3002 file.
- Diff checked against the handovers:
  - production: 36cbc65, the `[` case of `IsFollowedByCastOperand` and the new `RH3002TypeArgumentListUtilities.GetRemainingToken`, with a fallback (11-implementer);
  - tests: three cost cells (10-test-implementer) and `Parse` on a thread with a 64 MB stack (12-test-implementer);
  - comments: two summaries re-wrapped (13-cleaner).
- Scope did not grow: the same two files and components as before, and no spec change.

Status of the previous findings:
- **#1 closed.** The member it listed as failing, nested pairs followed by `[0]` around identifier-led content, is now linear.
  - Cost test ratio: 5.0 to 6.3 (LF and CRLF, three runs).
  - `apply-fix` at depth 6400: 6.1 s, against 6.4 s for the `.b` control.
  - The members #1 named as holding fail. They are reported as #4.
- **#2 closed.** The D cells now exist, and the regression exceeds the bound by a wide margin: `.b` 47.0 / 53.7 and `pluskept` 66.2 / 72.2 on `main`, against a bound of 20. The head-side margin of `pluskept` is #5.
- **#3 closed.** Both summaries are wrapped at about 120 characters.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetPairsThatWouldLeaveCast` → `RH3002TypeArgumentListUtilities.IsTypeShaped(outermostExpression.Expression)` (analyzer line 256); the summary's cost claim (FC-031) | FC-046 (matrix *Cost on the analyzer path*, axis expression nesting depth), FC-031 | #1 | same requirement (decisions 3 and 11) | **Cause.** For every outermost pair whose follower makes `IsFollowedByCastOperand` true, the pre-pass calls `IsTypeShaped` on the content. That scan starts afresh at the start of the content, through `GetTokensWithoutParentheses(content, null)`. With left nesting, pair k's content begins with the k−1 removed opening parentheses of the pairs inside it, and the scan has to walk past them to reach the first token. The total cost is therefore quadratic in the depth. The repair memoized only the `[` branch's first-token and last-token reads, and the scan behind them is unchanged.<br>**Counterexample** (`dynamic a`, 0 diagnostics): `var s = ((((a + 1)(0) + 1)(0) … + 1)(0);`, built as N × `(`, then `a`, then N × ` + 1)(0)`.<br>**Failing members:**<ul><li>Follower `(`: ratio 76.9 wall / 104.8 processor; 20.8 s at depth 6400</li><li>Follower `!` (` + 1)!`): ratio 86.3 / 115.4; 20.1 s at 6400</li><li>Follower `with` (` + 1) with { }`): 20.2 s at 6400</li><li>Follower `[0]` with content that starts with `(`, built from `(a, a).Item1`: ratio 85.8 / 117.7; 20.0 s at 6400</li><li>Follower `[0]` with content that ends in `>` (` + G<int>)[0]`): 20.8 s at 6400</li></ul>**How measured.**<ul><li>Ratios: audit-only copies of the existing cost helper, base 400 → 3200, LF, bound 20, in a scratch worktree that has since been removed.</li><li>Seconds: `scripts/apply-fix.sh --diagnostics-only RH3002`, both endings, about 3.1 s of tool start-up included.</li><li>Growth from 3200 to 6400 is 3.7× to 3.9× net, which is quadratic.</li></ul>**Attribution.** With the `IsTypeShaped` call replaced by `true` in the scratch worktree, the same fixtures give the same 0 diagnostics and match the controls: 6.2 s for `(`, 6.3 s for `!` and `with`, and 6.9 s for the `(`-led `[0]` content.<br>**Members that hold:**<ul><li>Follower `.b` (the switch's default branch; 6.1 to 6.4 s)</li><li>`[0]` around identifier-led content (the repaired member)</li><li>`.b` around `(`-led content (6.7 to 7.0 s)</li><li>Right nesting, where each scan stops at its first token (by reading)</li></ul>**Comparison with `main`.** The cells are slower on `main`, where `WouldLeaveCast` walked the ancestors of every pair. The run improves them but does not make them linear.<br>**Stale summary and test claim.** The summary of `GetPairsThatWouldLeaveCast` still says "the cost does not grow with the depth of the expression around a pair". 10-test-implementer states that the `.b` cell covers "the non-`[` side of `IsFollowedByCastOperand`". It does not: `.` takes the `default: return false` branch. The `(`, `!`, and `with` branch reaches `IsTypeShaped`, and no cell covers it. | This repeats #1's class: the same decision fails between the same components, with a different follower. Handle it under `findings.md`, *Architecture findings*, *A repeated class*. Refuse the class: record the left-nested cast-operand cells as outside the run's cost target and as a follow-up member of D, since `main` is slower on them. If the lead repairs it instead, the shared cause is that the scan restarts per pair at the start of the content. Every failing member needs a cost cell, and the summary needs correcting. |
| 5 | medium | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` (8000 → 64000) | FC-046 (test sizing), FC-017 | – | PR-introduced (a test added in the repair round) | **The head ratio sits too close to the bound.** Over seven runs on head in this sandbox (LF and CRLF), the minimum of processor and wall-clock ratio reached 17.8, 16.0, 13.9, and 12.8 against a bound of 20. The processor ratio alone reached 19.5 and 21.5. The test passes on the minimum of the two, so the head-side margin is 1.1×. On a loaded CI runner it can fail without a regression, which is the kind of flake decision 17 removed. The regression side is adequate.<br>**Why the head ratio is high.** Head grows faster than linearly on this cell (ratio about 10 to 18 for 8× size, not 64). 10-test-implementer attributes the extra growth to something other than D, and I did not trace it. The repeat rule is about one decision failing between components, which this is not, so `Repeats` is `–`. | Re-size or reshape the cell so head stays well below the bound while `main` still exceeds it by a wide margin. If head's own extra growth comes from the analyzer, the owner names its cause. |
| 6 | low | `RH3002TypeArgumentListUtilities.GetRemainingTokensOneByOne` and its call in `GetRemainingToken` (the `children.Count == 0` branch) | – | – | PR-introduced | A dead branch: its own summary says "A parsed expression holds no such node". No caller produces a node without children on a first-child or last-child path. Every node of a parsed tree has at least one token, a missing token included. The fallback adds about 25 lines and a second reader built on `GetTokensWithoutParentheses` for an input nothing reaches (`sdd/policy.md`, *Supported inputs*). | Delete the fallback. At a node without children, return the default token, or assert. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Follower `[`: the remaining content starts with `(` or ends with `>` | `GetRemainingToken(pair, first or last)`: the first-child or last-child path from `pair.Expression`, passing every `ParenthesizedExpressionSyntax` over to its `Expression` and stopping at the first token child | The removed `GetTokensWithoutParentheses(pair.Expression, null).ToList()`, first and last element | **Agree.** The walk never stops on a token of a parenthesized expression, because it enters one only through `Expression`. With `decisions == null`, the old scan removes exactly those tokens. `ChildNodesAndTokens` and `DescendantTokens` both include missing tokens, and neither descends into structured trivia. The memo is keyed by node and does not depend on decisions, so sharing it between pairs is exact. The `IsKind` of a default token is false, which matches the old `Count > 0` check. | ok |
| Cost of the memo | Every node on a first-child or last-child path is walked once per direction | — | Ancestors come first in `DescendantNodes` order. The first walker of a node is therefore its outermost walking ancestor on that path, and every later walker is a pair already recorded on the path, so it hits the memo at its own entry. | ok |
| Content that could become a type (`IsTypeShaped`, unchanged, reached for `(`, `!`, `with`, and for `[` with `(`-led or `>`-last content) | Lazy scan of `GetTokensWithoutParentheses(content, null)` from the start of the content | The memoized endpoint reader above, for the same "remaining tokens of a content" | The two readers decide the same thing, but only one of them is shared between nested pairs | finding 4 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Remaining tokens of a pair's content, without decisions | `GetTokensWithoutParentheses(…, null)` (analyzer `:120`), called from `IsTypeShaped` (`RH3002TypeArgumentListUtilities.cs:102`) and from the fallback (`:315`). `GetRemainingToken` (`:121`) reads first and last only, from one caller (analyzer `:224`–`:225`). The calls at analyzer `:381` and `:437` pass decisions, which is a different policy. | Two readers, proven equivalent for the endpoints. Only the endpoint reader is shared between pairs (finding 4). The fallback is finding 6. |
| Pairs that could leave a cast | `GetPairsThatWouldLeaveCast` only | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptPairsNestedInEachOtherAndFollowedByAnElementAccessAreAnalyzedInLinearTime` | Linear in depth for `[0]` around identifier-led content; 0 diagnostics | Ratio > 20. Pre-repair head: 77 to 109. Head: 5.0 to 6.3, and once 12.5 processor / 8.6 wall under CRLF | Ratio helper, minimum of the samples, LF and CRLF, exact count, parse not measured | Adequate for its member. Its timings are small (about 5 ms for the large analysis), but the minimum-of-samples rule holds it below the bound. The `(`-led and `>`-last members of the same follower are not covered (finding 4). |
| `KeptPairsNestedInEachOtherAndFollowedByAMemberAccessAreAnalyzedInLinearTime` | Linear in depth for a non-cast follower: no ancestor walk per pair | Ratio > 20 (`main` 47.0 / 53.7; head 5.0 to 7.5) | same | Adequate for what it guards. It does not cover the cast-operand branch, contrary to 10-'s claim (finding 4). |
| `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` | Linear along a left-nested chain of kept operand pairs | Ratio > 20 (`main` 66.2 / 72.2) | same | Weak on the head side (finding 5) |
| `Parse` on a thread with a 64 MB stack (12-) | Each input parses without CS8078 whatever the test thread's stack; parsing is not measured | A syntax error in the assertion message | `ExceptionDispatchInfo` rethrows on the test thread; the first three errors are named | Adequate. No size, count, or bound changed. |

*Visible output is decided:* no test of a visible surface had its expected value changed in the repair. The cost cells assert 0 RH3002 diagnostics, taken from `main`.

### Failure classes dismissed
The dismissals of 09-auditor.md are unchanged for the repair delta: FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045. The repair changes no rewrite, fix, formatter, or type reading, and the diagnostics are unchanged; the RH3002 suite is green per 11- and 13-.
- FC-001, FC-002, FC-003: the guard spans are under *Guard scope*. The `[` boundary (a default token when nothing remains) agrees with the old `Count > 0`.
- FC-015: see *Policy ownership*.
- FC-016: the sibling followers are finding 4.
- FC-031: the summaries of `IsFollowedByCastOperand`, `GetRemainingToken`, and the class match the new code. The cost claim of `GetPairsThatWouldLeaveCast` is part of finding 4.
- FC-032: the cleaner's Release build and RH3002 run at 9bf2d9d follow the last compiled change, 36cbc65. 5266eb1 is test-only. The merge b496088 touches no RH3002 file.
- FC-033, FC-034, FC-035: the cells run under LF and CRLF on the analyzer surface, on the auditor's own shapes, with counts from `main`.
- FC-037: 13-cleaner proved its re-wrap with `scripts/verify-text-only.sh`.

### Architecture findings
Finding 4 repeats #1. Both failures are in the same decision: which pairs could leave a cast, decided once per outermost pair by `GetPairsThatWouldLeaveCast`. Both fail between the same components: `IsFollowedByCastOperand`, `IsTypeShaped`, and `GetTokensWithoutParentheses(…, null)`.

The cause shared by every failing member is that each pair's decision reads the remaining tokens of its content from the start of the content. Nested pairs share the leading removed parentheses of those contents, and each pair reads them again. The repair shared that work only for the endpoint reads of the `[` branch, through a second reader of the same token sequence (`GetRemainingToken`). The full scan behind it still restarts per pair.

The failing members and the members that hold are listed in finding 4. Per `findings.md`, the lead decides this as an architecture finding, not as another repair round.

### Hints
- The other callers of `IsTypeShaped` also scan from the start of the node they are given: `RH3002TypeArgumentListUtilities.cs:633`, `:666`, `:726`, `:769`, the operand and argument guards. They were not traced along nesting depth. They are outside the repair delta, but they belong to the same reader.
- On head, `pluskept` grows faster than linearly at 64000 operands (ratio about 10 to 18 for 8× size), short of quadratic. The cause was not traced (finding 5).

### Follow-up candidates
_None new._ The A follow-up and its two added cells in `00-lead.md` are unchanged. Finding 4's cells go there only if the lead refuses the class.

## thoenissen/Reihitsu#2092

### Scope
Repair delta: only `Parse` changed (12-test-implementer). No production change.

### Findings
_None._

### Guard scope
_N/A — no guard changed for this issue in the repair._

### Policy ownership
_N/A — no policy changed for this issue in the repair._

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` and the six other deep-nesting cells | As in 09-. The parse no longer depends on the stack left on the test thread. | Ratio > 20 on `main` (31.5 to 42.9 per 12-, past the parse) | `Parse` on a 64 MB thread | Adequate. The cause of the flake (CS8078 at about 1.4 MB, against 1.5 MB on a thread-pool thread) is measured in 12- and covered for every cell through the one helper. |

### Failure classes dismissed
As for #2077. FC-046: unchanged from 09-.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2093

### Scope
The repair round did not touch it: no change to `RH3002TypeArgumentListUtilities`' join guards, the RH3002-004 spec, or its tests. Evidence from 09- is reused, since those parts are byte-identical.

### Findings
_None._

### Guard scope
_N/A — unchanged since 09-._

### Policy ownership
_N/A — unchanged since 09-._

### Assertion adequacy
_N/A — no test changed._

### Failure classes dismissed
As in 09-.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

- **State.** The checkout is b496088. `git ls-remote origin refs/heads/main` returns 7257263, an ancestor of the head. `git status` was clean before this handover.
- **Lane.** `scripts/lane-check.sh bug-fix` gives "LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix". The repair makes no edit outside the run's components.
- **Source text.** No `TODO`, no commented-out code, and no tracker numbers in the changed RH3002 source (`rg`).
- **Measurements.**
  - `scripts/apply-fix.sh --diagnostics-only RH3002` over fixtures in `/tmp/audit15/fx`, outside the repository. Wall clock includes tool start-up (empty fixture 3.1 s).
  - Audit-only cost cells and the `IsTypeShaped` attribution ran in a scratch worktree at b496088 under `/tmp/audit15/wt`, since removed. No repository file was changed.
  - The repair's three cost tests ran three times on head, and `pluskept` four more times, to get the ratios above.
