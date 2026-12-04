Role: implementer
Commit: 8243b73
Verdict: tests pass

Prompt check: the prompt named the issue, slug, lane, handovers, change doc, and spec, and asked for the 26 red tests to pass without changing assertions. It carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | New `StandsBetweenJoiningOperators(ParenthesizedExpressionSyntax)`. It returns false for a pair in structured trivia (directive condition). Otherwise it walks the pair's ancestors, skipping parenthesized expressions. At every span level around the pair's `(`, it checks for a `<` before the `(` and a `>` after it that has a joining token (`(`, `[`, `&`, `^`) behind it. A level is a non-parenthesized node with its own bracket open at the `(`, or a span holder, or the root. A `<` only counts if it stands behind the `(` of the innermost enclosing parenthesized expression, so an outer pair between the same operators shields the inner pair. The existing span traversal moved into `GetRelationalOperatorsOfSpan(bracketOwner, opener)`, which both `GetJoiningOperatorPositions` (same behavior) and the new check use. New helpers: `HasJoiningOperatorsAround` and `IsSpanHolder`. `IsSpanHolder` now replaces the two inline copies of the holder predicate. | RH3002-004 (second paragraph, "between" condition, inner-pair scope, directive case) |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsUnnecessary` adds `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators` to the guard chain that keeps parentheses. The comment now names pairs between the operators. | RH3002-004 |

The code fix is unchanged, as the change doc requires.

## Policy owners
- `rg -n "StatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax" src` found the span-holder predicate only in `RH3002OperatorSpanUtilities.cs`, where it is now the single `IsSpanHolder`. The other hit, in RH3106, is an unrelated function lookup.
- `rg -n "IsFollowedByJoiningToken|GetJoiningOperatorPositions|StandsBetweenJoiningOperators" src`: the joining-token set and the span definition are owned only by `RH3002OperatorSpanUtilities`. The new check reuses both and has no private copy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 127 insertions(+), 25 deletions(-). No new type and no new public member; the new method is `internal`, in an existing internal static class.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 errors and 0 warnings. A first draft had two RH2009 warnings; splitting the helpers removed them.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 446, Skipped: 0, Total: 446`. Before the change this was 26 failed and 420 passed.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13645, Skipped: 0, Total: 13645`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`
- `scripts/format.sh` on both changed files: 0 of 2 files formatted.

## Disputed tests or scope
_None._

Cost note for the auditor: the check runs for every parenthesized expression that reaches the guard chain. It visits each span level from the pair up to the root. Each level visits only the nodes of its own span: nested holders and nested bracket pairs are skipped. Class, namespace, and block levels are therefore cheap, because their children are holders. The cost per pair is the sum of the sizes of the spans around it, the same order as the existing operand check.

## Architecture findings
_None._

## Follow-up candidates
_None._

# Repair round 1

Role: implementer
Commit: see the commit that adds this section
Verdict: tests pass

Prompt check: the prompt named the issue, slug, lane, handovers, and the auditor findings #1, #3, and #4. It carried a suggested approach for #1 (cache the operator positions per span in state shared across one tree run). The approach matches the auditor's suggested change, which I re-derived from the code; no verdict was hoped for.

## Changes
| File | What changed | Requirement / finding |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | `StandsBetweenJoiningOperators` is now private. The new internal `GetPairsBetweenJoiningOperators(IEnumerable<ParenthesizedExpressionSyntax>)` runs it for every pair of one tree with two caches that live for that call: the `<` positions (sorted) and the latest joining `>` of each span, keyed by (bracket owner, opener) (`GetOperatorPositionsOfSpan`), and the own bracket tokens of each node (`GetOwnBrackets`). `HasJoiningOperatorsAround` now answers from the cached positions with a binary search. `GetEnclosingOpeningBracket` takes the own tokens instead of the node, so the operator path (`GetInnermostOpeningBracket`, unchanged behavior) passes `node.ChildTokens()` and the new path passes the cached brackets; one bracket rule, two inputs. The bracket cache was needed too: without it, `GetEnclosingOpeningBracket` still read up to every comma of a long initializer for each element (8000 elements: 2.7 s). | #1 |
| same file | The `node.Parent == null` disjunct is removed; the method summary says why the root's own span never holds such operators. | #3 |
| same file | The class summary names the span and both readers: `RH3002TypeArgumentListUtilities` (operators of an operator's span) and the analyzer (pairs between a `<` and a later joining `>`). | #4 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `OnSyntaxTree` seeds `decisions` with every pair from `GetPairsBetweenJoiningOperators`, as `false` (kept). The call in `IsUnnecessary`'s guard chain is removed. This is equivalent: every path of `IsUnnecessary` before and inside that guard chain returns `false`, decisions are memoized pure results without cycles (a cycle would recurse forever today), and `decisions` is created only in `OnSyntaxTree` (`rg "ShouldReport\(|GetTokensWithoutParentheses" src tests`: the code-fix side passes `null` and never calls `ShouldReport`). The summaries of `ShouldReport` and `OnSyntaxTree` and the guard-chain comment now say that these pairs are decided first. | #1, FC-031 |

## Policy owners
- `rg -n "GetEnclosingOpeningBracket|IsSpanHolder|IsFollowedByJoiningToken|GetRelationalOperatorsOfSpan" src`: all in `RH3002OperatorSpanUtilities`; the joining set, holder kinds, span enumerator, and bracket rule each stay single-owned. `IsFollowedByJoiningToken` consumers unchanged.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this commit: 2 files changed, 127 insertions(+), 25 deletions(-). This round: 2 files changed, 140 insertions(+), 52 deletions(-). No new type and no new public member; one internal method replaces another internal method in the same internal class.

## Deleted special cases
_N/A._

## Performance
The auditor's harness `/tmp/aud/h/time.cs` (head) and `/tmp/aud/hb/time.cs` (base `5b674b5`), third run of three:

| Fixture | Base | Audited head | This round |
|---|---|---|---|
| `perf/t2000.cs` (2000 × `(i << 3) \| 4`) | 91 ms | ~3.4 s | 132 ms |
| `/tmp/impl/t8000.cs` (8000 × the same) | 1996 ms | — | 1766 ms |
| `perf/p1_init.cs` (5000 × `(a)`) | 1115 ms | ~10 s | 1221 ms |
| `perf/i1000.cs` (1000 × `(a)`) | 69 ms | ~0.4 s | 47 ms |

The remaining superlinear growth from 2000 to 8000 elements exists at base as well and is not from this run.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 449, Skipped: 0, Total: 449`
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13710, Skipped: 0, Total: 13710`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`
- `scripts/format.sh` on both changed files: 0 files formatted.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
- The superlinear cost that remains at base for a long array initializer of `(i << 3) | 4` (8000 elements: about 2 s at base and at head). Not traced; it is outside the new check.

# Repair round 2

Role: implementer
Commit: see the commit that adds this section
Verdict: tests pass

Prompt check: the prompt named the issue, slug, lane, repair round, `00-lead.md` decision #3, and the auditor's findings #5 and #6 and its two hints. It carried a suggested approach for #5 (walk only the ancestors that own a bracket or hold a span, and cache each node's nearest such ancestor). That approach matches the auditor's suggested change. I re-derived it from the code and kept it, with one addition: the `SpanStart` cost described below. No verdict was hoped for.

## Changes
| File | What changed | Requirement / finding |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | `GetPairsBetweenJoiningOperators` now holds a third per-tree cache, `ancestries`. New `GetAncestry` and `GetAncestryFromParent` fill it top-down and iteratively, once per node. For each node the cache keeps four things: the nearest non-parenthesized ancestor that owns a bracket open around the node or is a span holder, with that bracket; the opening parenthesis of the nearest enclosing parenthesized expression; and whether the node stands in structured trivia. `StandsBetweenJoiningOperators` follows these links instead of `Ancestors()`. The links also replace the depth walks of `FirstAncestorOrSelf<ParenthesizedExpressionSyntax>` and `IsPartOfStructuredTrivia()`. | #5 |
| same file | Exactness. The old code read a parent's own brackets at the pair's `(` position `p`. A cached link reads them at `child.FullSpan.Start + 1`. The two readings agree whenever `child.FullSpan.Start < p`. The parent's tokens in front of the child start at or before `child.FullSpan.Start`. The tokens behind the child start at or after `child.FullSpan.End`, which is greater than `p`, because the real `(` lies inside the child. So the walk reads the parent at `p` itself only while the node's full span starts at `p`. There a zero-width (missing) bracket of the parent can stand at `p` and does not count. After that, the walk follows the links. A node's full span starts at the `(` of at most one pair, so these direct steps are linear over all pairs. The prefix test uses `FullSpan.Start`, which takes constant time. `SpanStart` descends to the first token, so a first draft that used it was quadratic on a left-nested chain. `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` (depth 100000) timed out under that draft and passes now. | #5 |
| same file | `GetPairsBetweenJoiningOperators` no longer claims the cost is linear in the tree. Its summary now says the cost grows with the tree and with the number of brackets and holders around each pair, not with expression depth. The summary of `StandsBetweenJoiningOperators` describes the two kinds of step. | #5, FC-031 |
| same file | New `IsOpeningBracket(SyntaxKind)` and `IsClosingBracket(SyntaxKind)`. `PushNodesOfSpan`, `GetEnclosingOpeningBracket`, and `GetOwnBrackets` all use them, so the bracket-kind set is stated once. | #6 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | The `decisions` parameter of `ShouldReport` now documents its precondition: the decisions must be seeded from `GetPairsBetweenJoiningOperators`, as `OnSyntaxTree` does. Without that seeding, the guards would report pairs between the operators. I documented the precondition instead of enforcing it, because `OnSyntaxTree` is still the only place that creates `decisions`. | hint 1 |
| same file | The 160-character line of the `OnSyntaxTree` summary is wrapped at about 120 characters. | hint 2 |

## Policy owners
- Bracket kinds: `rg -n "OpenParenToken or SyntaxKind.OpenBracketToken|OpenBraceToken or SyntaxKind.OpenParenToken|IsOpeningBracket|IsClosingBracket" src -g '*.cs'`. Within RH3002, `IsOpeningBracket` and `IsClosingBracket` are now the only statement of the set. The other hit is `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:114`, a trivia/spacing decision in Core. It is unrelated, so I left it alone.
- Span holder, joining follower, and span enumerator: still single-owned in `RH3002OperatorSpanUtilities` (`IsSpanHolder`, `IsFollowedByJoiningToken`, `GetRelationalOperatorsOfSpan`).

## Production diff size
`git diff --shortstat origin/main -- src`: 2 files changed, 338 insertions(+), 43 deletions(-). This round: 2 files changed, 134 insertions(+), 29 deletions(-). No new type and no new public or internal member. The four new methods are private. The cache entries are tuples.

## Deleted special cases
_N/A._

## Performance
These numbers come from the auditor's harness `t2` (second run reported), applied to a `git ls-files` copy of the working tree under `/tmp/impl2/head`. The base column was measured in the same session with the auditor's `/tmp/aud9/hb/t2.cs`, against `main` `5b674b5`. The audited-head column is from `09-auditor.md`.

| Fixture | Base | Audited head `77445ba` | This round |
|---|---|---|---|
| `castchain5000` | 25 ms | 821 ms | 47 ms |
| `castchain10000` | 47 ms | 3248 ms | 95 ms |
| `sumchain5000` | 125 ms | 768 ms | 121 ms |
| `sumchain10000` | 437 ms | 3237 ms | 414 ms |
| `fluent5000` | 32 ms | 1802 ms | 32 ms |
| `cond5000` | 28 ms | 878 ms | 13 ms |
| `between5000` | 29696 ms | — | 123 ms |
| `tuplebetween5000` | 146978 ms (5000 diagnostics) | — | 11 ms (0) |
| `manylt5000` | 17035 ms | — | 125 ms |
| `/tmp/aud/perf/t2000` | 146 ms | 174 ms | 204 ms |
| `/tmp/aud/perf/p1_init` | 1903 ms | 974 ms | 1863 ms |
| `/tmp/aud/perf/i1000` | 79 ms | 91 ms | 73 ms |

The cast chain doubles from 5000 to 10000 terms, so it is linear. In absolute terms it stays about twice base, because every pair now builds the cache. All the other depth fixtures match base.

## Equivalence
I ran the auditor's `dump.cs`, pointed at the working-tree copy, over the auditor's 2040-file corpus (`/tmp/aud9/files.txt`). I added three malformed files with missing brackets and unclosed lists around between-operator pairs (`/tmp/impl2/bad/b1.cs` to `b3.cs`). The RH3002 and AD0001 output of all 2043 files is byte-identical to the audited head's (`/tmp/aud9/head.out`, plus the audited head's dump of the three new files).

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. A first draft had an RH2009 warning in `GetAncestry`; splitting out `GetAncestryFromParent` removed it.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 449, Skipped: 0, Total: 449`
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13710, Skipped: 0, Total: 13710`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`
- `scripts/format.sh` on both changed files: 0 files formatted.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None new._ The candidates in `00-lead.md` are unchanged.
