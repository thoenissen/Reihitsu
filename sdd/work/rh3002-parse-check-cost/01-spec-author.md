Role: spec author
Commit: f635ae9086516b8fff27421730de7917b4dd9957 (plus the diff committed with this handover)
Verdict: text written

## Changed requirements

No requirement is added, changed, or retired. Text changes:

- `sdd/specs/analyzer/RH3002.md`, *Non-goals*: one bullet, "Analysis time in proportion to the number of reported pairs".
- `src/Reihitsu.Core/RewriteParseUtilities.cs`: the summary of `ParsesAsWritten` (the claim that the cost does not grow with the document is gone) and the comment above its re-parse, which said the parser "reuses the rest of the original tree".

The rule page is unchanged: what is reported and how to fix it stay the same.

Proof, `scripts/verify-text-only.sh --head worktree`: `text-only  src/Reihitsu.Core/RewriteParseUtilities.cs  —  840 tokens identical (0 literal), directives and disabled text identical, changed trivia: comments, documentation` and `TEXT-ONLY PROOF: PASS`. `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`. `scripts/test.sh --project architecture`: 331 passed.

## Cost statements and their evidence

Measured with file-based apps outside the repository, still in place: `dotnet run -c Release /tmp/rh3002cost/cost.cs` (tables A and B, about 5 min), `/tmp/rh3002cost2/split.cs` (C and D), `/tmp/rh3002guard/guard.cs` (guards). They reference `Reihitsu.Analyzer` and `Reihitsu.Core` and run the analyzer through `CompilationWithAnalyzers` on a tree parsed beforehand. One machine, not repeated on another.

**A — whole analysis (measured, minimum of 3).** Every element holds one reported pair; the diagnostic count was asserted by printing it and equals n. n = 250 / 500 / 1000 / 2000, times in ms; the ratio is last to first (8 linear, 64 square).

| Input | Times | Ratio |
|---|---|---|
| `s = (a);` n times in one block | 130 / 444 / 1657 / 6212 | 47.8 |
| n methods of one type, one `s = (a);` each | 66 / 226 / 851 / 3156 | 47.7 |
| n types of one file, one such method each | 47 / 148 / 562 / 2116 | 44.8 |
| `F((a), (a), ...)` | 242 / 946 / 5014 / 17251 | 71.3 |
| `s = [(a), (a), ...]` | 204 / 754 / 3586 / 13758 | 67.4 |
| `s = (a) + (a) + ...` | 207 / 742 / 3442 / 13046 | 63.0 |
| `s = (a);` as leaves of a balanced tree of nested blocks in one method | 103 / 327 / 1208 / 4915 | 47.9 |

**B — one check (measured, median of 15).** One pair in the middle, n plain siblings; `ParsesAsWritten` in µs at n = 1000 / 4000 / 16000.

| Input | Time |
|---|---|
| statements of one block | 1240 / 4671 / 19645 |
| methods of one type | 734 / 3027 / 13182 |
| types of one file | 487 / 1766 / 7322 |
| arguments of one call | 2249 / 9967 / 44239 |
| operands of one `+` chain | 1201 / 5942 / 30677 |
| balanced block tree in one method | 1235 / 3830 / 15425 |
| balanced tree of nested namespaces with one type per leaf | 2364 / 7544 / 37152 |
| pair in one method, n statements in the only other method | 26 / 25 / 26 |

`ReplaceNode` in the analyzer grows too, from 50 to 693 µs in the first row.

**C — re-parse alone (measured).** `WithChangedText(...).GetRoot()` at the same n: block tree 25 / 28 / 31 µs, namespace tree 2598 / 9821 / 41591 µs. So the growth of the block tree in B comes from the comparison of the member, and that of the namespace tree from the parser, which does not keep the sibling namespace as the same node.

| Statement | Basis |
|---|---|
| Spec: one check grows with the elements of each list around the pair | Measured (B) for the five lists the bullet names |
| Spec: the analysis is quadratic in the reported pairs of one list | Measured (A) for the same lists |
| Spec: one parse per pair the rule would report, without it and the reported pairs inside it; none for a pair nested too deeply | Read: `OnSyntaxTree`, `ParsesAsWrittenWithoutParentheses` (its `InsufficientExecutionStackException` handler). The depth case was not run |
| Spec: skipping the check would report the pair in `for (await (task); ; )` | Run: `ShouldReport` alone returns true for it, and `scripts/apply-fix.sh --diagnostics-only RH3002 /tmp/rh3002fix` lists no diagnostic; the fixture compiles |
| Spec: one parse for several pairs does not show whether each can go alone | Reasoned, not run; no input was built where the two differ |
| Doc comment: growth with the children of every node around the change | Read: `GetOnlyChangedChildNode` goes through all children on each level. Measured: B |
| Doc comment: only the innermost non-namespace member, or the whole root, is compared, and the cost grows with it | Read: the loop in `ParsesAsWritten`, `HaveSameTokensAndStructure`. Measured: block tree in B and C. The whole-root case was not run |
| Comment: the parser can reuse parts of the original tree outside the node | Measured (C): sibling statements, methods, and types are kept, sibling namespaces are not |

## Examples for the tests

_None._

## Examples checked

- Non-goal, `for (await (task); ; )`: `apply-fix.sh --diagnostics-only` shows no diagnostic under LF and CRLF; `compile-fixture.sh` compiles it.

## Output questions

_None._

## Internal choices

- The statement is a non-goal, not a requirement: it is a deliberate exclusion, and a requirement would need a covering test, which leaves the docs lane. No change doc, since no behavior changes.
- The spec keeps to the pairs of one list, as the maintainer's answer does. The block tree in A shows the same growth for pairs spread over many short lists of one member. The doc comment covers that ("the size of the compared member"); the spec does not mention it. Alternative: add "or of one member" to the bullet.

## Follow-up candidates

- Nested reported receivers grow faster than the square. Input: `s = ((a)[0])[0];` continued to depth d, `a` of type `dynamic`. Measured once each (D): d = 100 / 200 / 400 took 0.7 / 2.8 / 29.0 s with d diagnostics. The new spec text does not cover it. It does not damage user code; no corpus file was searched for, so `no corpus hit` is not claimed. The cause was not traced.
