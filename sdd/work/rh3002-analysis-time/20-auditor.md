Role: auditor
Commit: ecb5a3c1eb34cdba0f107b8c0eef2f038e3b3cc4
Verdict: #2077: pass; #2092: pass; #2093: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2077

### Scope
- Head: ecb5a3c. Base: `origin/main` 7257263 (`git ls-remote` per the prompt; `git fetch` gives the same SHA), an ancestor of the head.
- Audit type: repair delta against b496088, not a full audit.
- The delta outside `sdd/work/` is three files:
  - 5e181f8 (16-implementer): `GetRemainingTokensOneByOne` deleted, and the `children.Count == 0` branch of `GetRemainingToken` now `break`s with the default token. The summaries of `GetRemainingToken` and `GetPairsThatWouldLeaveCast` changed.
  - 2c66b58 (17-test-implementer): the addition-chain cost cell is reshaped and renamed.
  - The cleaner (18-) and the spec checker (19-) changed nothing.
- The delta matches the handovers. Scope did not grow: there is no spec, rule-page, or diagnostic change, no merge of `main` since b496088, and no new component.

Status of the previous findings:
- **#1, #2, #3: closed** (15-auditor.md). The repair did not touch them.
- **#4: superseded** by decision 18, which refuses the class as an architecture finding and records it as a follow-up.
  - Its FC-031 part is done. The summary of `GetPairsThatWouldLeaveCast` no longer claims that the cost does not grow with depth. It now states the unshared `IsTypeShaped` rescan and the quadratic cost along left-nested pairs followed by a cast operand. That statement agrees with `IsFollowedByCastOperand`, whose true cases (`(`, `!`, `with`, and `[` with `(`-led or `>`-last content) are exactly the members #4 listed as failing.
  - `IsTypeShaped` and the pre-pass are byte-identical to b496088, so the failing members of #4 still fail on head, as decision 18 accepts. Every one of them is still faster than on `main`.
  - No cost cell was added for them, as decision 18 directs.
- **#5: closed.** The reshaped cell has a head margin and keeps its regression margin:
  - Head: 17- reports a lower ratio of 6.1 to 12.9 over 28 samples.
  - `main`: 54.6 to 58.6.
  - I ran the whole cost class 3 times on head (17/17 each time). I also ran the reshaped cell twice with all four cores saturated by busy loops: it passed both times.
- **#6: closed.** The fallback and its second reader are gone (`rg GetRemainingTokensOneByOne` finds nothing). The branch now does what #6 suggested: it returns the default token.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._ No finding in the repair delta.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Follower `[`: the remaining content starts with `(` or ends with `>` (`GetRemainingToken`, a node without children) | The first-child or last-child path. At a childless node, the walk now ends with the default token for the start pair and every walked pair, instead of re-reading each pair's own tokens. | Old fallback: `GetTokensWithoutParentheses(walked.Expression, null)` first or last, per walked pair | **Agree, because no input reaches the branch.** In a parsed tree, every node has at least one token, a missing token included. `ChildNodesAndTokens` flattens lists, so an empty list is never a child. A default token is never `(` or `>`, which gives the same result as an empty content under the old `Count > 0` check. Every other path is unchanged from 15-'s proof. | ok |
| Content that could become a type (`IsTypeShaped`) | Unchanged | — | Decision 18 | not reopened |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Remaining tokens of a content without decisions | `GetTokensWithoutParentheses(…, null)` (analyzer `:120`) is now called only from `IsTypeShaped` (`RH3002TypeArgumentListUtilities.cs:102`). `GetRemainingToken` (`:123`) reads the endpoints, and its one caller is `IsFollowedByCastOperand` (analyzer `:224`–`:225`). The calls at analyzer `:383` and `:439` pass decisions, which is a different policy. | The fallback's second copy is gone. The two remaining readers are the pair 15- proved equivalent for the endpoints. That the full scan is not shared between nested pairs is decision 18's follow-up. |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptOperandPairsAlongAdditionChainsNestedInKeptPairsAreAnalyzedInLinearTime` (replaces `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime`; base 400 → 3200, 0 diagnostics) | Analysis is linear in nesting depth when every kept operand pair has a chain of binary and parenthesized ancestors that grows with the input. This guards cause D: no walk over the ancestors per pair. | Ratio > 20. `main` measures 54.6 to 58.6, so the regression exceeds the bound by about 2.9×. Head's lower ratio is 6.1 to 12.9. | The unchanged ratio helper: 8× growth, the minimum of processor and wall-clock ratio, 3 to 7 rounds, LF and CRLF, exact diagnostic list, parse on a 64 MB thread and not measured | **Adequate.**<ul><li>Shape traced by hand: level k is `(P(k−1) * 2 + (a * 2) + (a * 2) + (a * 2) + (a * 2))`, and the trailing ` * 2` keeps the outermost pair.</li><li>Every follower of a pair is `*`, `+`, or `)`, so the cell stays on the `default` branch of `IsFollowedByCastOperand` and does not reach `IsTypeShaped` (decision 18).</li><li>The old cell's case was D along binary ancestors without parentheses. That case is still pinned through the shared walk. The `.b` cell also guards D.</li><li>The flat long operator span is covered by the `<`-chain cells of the run.</li><li>Head passed 3 of 3 class runs, and 2 of 2 runs under full CPU load.</li></ul> |

*Visible output is decided:* no expected value of a visible surface changed. The cell asserts 0 RH3002 diagnostics, as the old cell did, and 17- took that value from `main`.

### Failure classes dismissed
The dismissals of 09- and 15- carry over for this delta.
- No rewrite, fix, formatter, trivia, or type reading changed: FC-004 to FC-014, FC-018 to FC-030, FC-036, and FC-038 to FC-045.
- No output changed: RH3002 is 472/472 per 18- and the analyzer suite 14600/14600 per 16-.

Checked in this delta:
- FC-001, FC-002, FC-003: the boundary of the `[` branch at a childless node is under *Guard scope*.
- FC-015: the fallback's private reader is removed.
- FC-016: the sibling followers are decided by decision 18.
- FC-017, FC-046: see *Assertion adequacy*.
- FC-031: the summaries of `GetRemainingToken` and `GetPairsThatWouldLeaveCast` match the code. No other comment in the RH3002 files claims anything about cost or sharing that the delta changed (`rg cost|depth` over `RH3002*.cs`).
- FC-032: 18-'s Release build and RH3002 run were at e456f29. That follows both compiled changes, 5e181f8 and 2c66b58.
- FC-033, FC-034, FC-035: LF and CRLF; the auditor's and test implementer's own shapes; counts from `main`.
- FC-037: the summary edits come with a code change in the same commit, and the tests pin it.

### Architecture findings
_None new._ Decision 18 handles #4's class.

### Hints
- Test summary wording: the summary of the reshaped cell says each chain is "the content of a kept pair that is the left operand of the next chain". Strictly, the pair is the left operand of `(…) * 2`, and that product is the first operand of the next chain. This is test documentation only, and it does not mislead about what the cell measures.
- The defensive `children.Count == 0` branch in `GetRemainingToken` is unreachable by the reasoning in its own summary. It stays as a cheap guard instead of an assertion, as #6 allowed.

### Follow-up candidates
_None new._ The `IsTypeShaped` rescan (decision 18), mechanism A, and `IndexOf` are already in `00-lead.md`.

## thoenissen/Reihitsu#2092

### Scope
No change for this issue in repair round 2. Its seven deep-nesting cells passed in each of the 3 class runs on head.

### Findings
_None._

### Guard scope
_N/A — no guard changed._

### Policy ownership
_N/A — no policy changed._

### Assertion adequacy
_N/A — no test changed._

### Failure classes dismissed
As for #2077. FC-046: unchanged from 09- and 15-.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2093

### Scope
No change for this issue in repair round 2. The join guards, the RH3002-004 spec, and its tests are byte-identical to b496088. The evidence of 09- is reused.

### Findings
_None._

### Guard scope
_N/A — unchanged._

### Policy ownership
_N/A — unchanged._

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

- **State.** The checkout is ecb5a3c. `origin/main` is 7257263, an ancestor of the head. `git status` was clean before this handover.
- **Lane.** `scripts/lane-check.sh bug-fix` gives "LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix".
- **Source text.** The three changed files have no `TODO`, no commented-out code, and no tracker numbers (`rg`).
- **Executed.**
  - `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"`, 3 times: 17/17 each time.
  - The reshaped cell alone, twice, with four busy-loop processes saturating all four cores: passed both times. The load processes were stopped afterwards.
  - No repository file was changed apart from this handover.
