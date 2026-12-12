Role: spec author
Commit: 33b27760c3a5a82fa7409911b9bee231b965e020
Verdict: spec written

This handover carries out decision 18 (architecture finding, audit 23 findings 5 and 6). It is not a repair round. I took the change from decision 18 in `00-lead.md` and the escalation-9 answer, not from the auditor's suggested text, and re-derived the wording. My prompt carried no intended fix beyond naming decision 18.

- Spec: `sdd/specs/analyzer/RH3002.md`, RH3002-013 and RH3002-014.
- Change doc: `sdd/changes/2026-12/rh3002-remaining-positions.md`. It stays `Accepted`, but it gains one visible output change against `main` (see *Output questions*).
- No requirement ID was added or retired. The rule page is unchanged: only stacked-pair corner shapes change.

Two points depart from decision 18's letter. The evidence for both is below.

1. **`with` is read by value, not by written spelling.** Decision 18 says "token text, not value text". The parser reads `with` as the keyword `with`. `scripts/compile-fixture.sh` gives CS9355 ("'with(...)' elements are not supported for type 'int[]'") for `int[] b = [with(5)];`, and no error for `int[] a = [@with(5)];`. Under the token-text reading, `[(with(5))]` would be reported, and its fix would turn the element into a `with` element. Audit 23 assumed that the parser reads neither spelling as the keyword; that is true for `@with` only. The spec now says: the identifier `with` written without `@`; an escaped spelling counts.
2. **RH3002-014 reads past every pair the content ends with.** Decision 18 says "the content's last token is the last token of a query expression inside the content". Read literally, the outer pair of `select (e = (from b in ys select b)) into g` would be reported, because its last token is `)`. The inner pair is reported too (right side of an assignment, RH3002-001), so Fix All gives `select e = from b … into g`, which is CS0411. The same reading would report the outer pair of the spec's own example q4, `select ((from b in ys select b)) into g`. This is the RH3002-014 counterpart of audit 23's class (C), which the audit said does not exist.
   - Head reports this outer pair in a deep statement today (probe below, member R1).
   - I mirrored decision 18's RH3002-013 rule: read past the `)` of every parenthesized expression the content ends with.
   - This revises decision 9, the same way decision 18 revised decision 10. `select (a + (from b in ys select b)) into g`, `select (c ? xs : (from b in ys select b)) into g`, and decision 9's cost-test shape are now kept. Head reports them; `main` does not.

## Changed requirements

- **RH3002-013 — clarified.**
  - Stated by its cause: the first token of the content, read past the `(` of every parenthesized expression the content starts with, is `..`, or is the identifier `with` (written without `@`) followed by `(`.
  - The pair stays whatever else the content holds: the element; a receiver or operand at its start; a pair around such a receiver or operand (outer pairs of `[((with(5)).ToString())]`, `[((..a) + b)]`, `[((..a).ToString()).Length]`).
  - `[(@with(5))]` and `(@with(5))` in `[(@with(5)).ToString()]` are named as reported.
  - "Read from the tokens of the content alone, so it holds however deeply the code … is nested."
  - `Why:` covers the escaped spelling and why the requirement reads past every leading pair, not only reported ones.
  - The `with` example gains `g` (outer kept, inner reported), `h` (`[((..r).ToString()).Length]`, kept), `i` (`[(with(5))]`, kept), `j` (`[(@with(5))]`, reported), and `k` (`[(@with(5)).ToString()]`, reported).
- **RH3002-014 — clarified.**
  - Stated by its cause: the last token of the content, read past the `)` of every parenthesized expression the content ends with, is the last token of a query expression, whatever construct holds it.
  - The arms are now examples: binary or range right operand, prefix operand, conditional false branch, assignment right side, lambda body, pair content.
  - Other content is described as one whose last token is the `)` of an argument list, a `]`, a `}`, or a token that ends no query.
  - Nested pairs are decided by their own position.
  - `Why:` names prefix `-` and range `..`, and explains why the requirement reads past every trailing pair.
  - The kept example gains `q7` (`c ? xs : (from …)`) and `q8` (`e ?? (from …)`). The reported example gains `q9` (`select (e = (from …)) into g`, inner reported, outer kept) and `r4` (`select (xs.Concat(from …)) into g`, reported).

Change doc:
- *What*, bullets for 013 and 014: restated by the cause.
- `with (` section: input gains `g`, `i`, `j`, `k`, with a Before and an After. The only change from `main` is `j`, a new element position.
- New section *a pair around a receiver or an operand at the start of an element (RH3002-013)*: `t1` to `t3`, reported on `main` and kept now. This is the visible change under *Output questions*.
- RH3002-014 section: input and fix result gain `q7`, `q8`, `q9`, `r4`. Before: the inner pairs of q4 and q9.
- *Decisions*, `with (`: adds the spelling paragraph and the read-past-every-leading-pair paragraph. The old "so nothing visible changes" is removed.
- *Decisions*, *How far a query in front of `into` reaches*: rewritten by the cause.
- *Decisions*, *A statement too deep to read again*: re-derived (see *Examples checked*).
- *Alternatives considered*: three entries added: a re-parse with a syntactic stand-in; reading past only reported pairs; `with` by its written spelling.

## Examples for the tests

The expected output is the same at 2 and at 100 000 terms. Pair each deep cell with its shallow twin, as `…DeepStatementTests` does.

- **RH3002-013, kept:**
  - `[(with(5))]`;
  - the outer pair of `[((with(5)).ToString())]` and of `[((with(5)) + 1)]` (inner pairs reported);
  - `[((..a) + b)]` (decision 10 revised);
  - the outer pairs of `[((..a).ToString()).Length]`, `[((with(5) + 1).ToString()).Length]`, and `[((..a).ToString()) + "x"]`.
- **RH3002-013, reported:**
  - `[(@with(5))]`;
  - `(@with(5))` in `[(@with(5)).ToString()]`;
  - existing cells such as `(a)` in `[(a).ToString()]`.
- **RH3002-014, kept:**
  - with a user-defined `-`/`!` on the query type: `select (-from q in ys select q) into g`, `select (!from q …) into g`, `group p by (-from q …) into g`, `join … equals (-from r …) into g`;
  - with an implicit conversion to `Index`: `select (a..from q …) into g`;
  - `select (c ? xs : (from b …)) into g`, `select (e ?? (from b …)) into g`, `select (a + (from b …)) into g`, and the outer pair of `select (e = (from b …)) into g`.
- **RH3002-014, reported:**
  - `select (xs.Concat(from b in ys select b)) into g`;
  - the inner pair of `select (e = (from b …)) into g`;
  - existing cells.
- Decision 9's cost test (`KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime`) expects 1 diagnostic. Under the revised RH3002-014 it expects 0, because the trailing pairs are read past.

## Examples checked

Fixtures are under `/tmp/sa24`; I left them in place. `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, LF and CRLF; the two endings gave the same results throughout. `main` is a temporary worktree of `origin/main` 268afcf, removed after the run. Head means 33b2776.

- **RH3002-013 and RH3002-014 spec examples** (`/tmp/sa24/ex/E0`–`E6`, markup stripped).
  - `compile-fixture.sh`: all 7 compile.
  - Head matches the spec except where the change is not built yet:
    - `h` is reported (the stacked-pair receiver, kept by the new text);
    - `i` `[(with(5))]` is reported. That is a head defect at ordinary depth: the fix would make it a `with` element. Head keeps the same pair in a smaller file (`/tmp/sa24/w2`), so head's output depends on the statement around the pair;
    - `q7` and `q8` are reported (kept by the revised RH3002-014).
  - `main`: the reported cells it shares are the same; it does not report the new positions.
- **Change-doc blocks** (`/tmp/sa24/cd/D0`–`D3`). All compile.
  - `diag` on `main` gives exactly the stated Before: `with` section e, f, g inner, k; t1–t3 outer; q4 and q9 inner; nothing in the fix result.
  - `scripts/apply-fix.sh RH3002` on `main` for t1–t3 gives the stated fix results.
- **Depth probe**: `/tmp/sa24/gen/gen.py` and `/tmp/sa24/gen2/gen.py`, one statement at 2 and at 100 000 terms. Parsed only: CS9174 from `F(object)` with collection expressions, CS0019 for `Range + int`. RH3002 is a syntax action. Members A1, A3, A5, R1, R3–R6, B1–B3, C1, C2, T1–T3, D10, N1, W1–W3, X1, X2.
  - `main`, 2 terms: R1 inner, R5 inner, B2, C1 inner, C2 inner, T1–T3 outer, N1 inner, W3 inner, X1, X2.
  - `main`, 100 000 terms: the same, plus W1 `(with(5))` in `[(with(5)).ToString()]`, W2 in `[(with(5)) + 1]`, and the outer pair of W3 `[((with(5))).ToString()]`. This is the basis for the change doc's deep statements.
  - Head, 2 terms: also reports R3 and R6 outer, R4, B1, B3, and D10.
  - Head, 100 000 terms: also reports A1, A3, A5, the R1 outer pair, and the C1 and C2 outer pairs. That is audit 23's table, plus R1.
  - Target under the new text, at both depths: A*, R1/R3/R5/R6 outer, B3, C* outer, T1–T3 outer, D10, N1 outer, and W* outer kept; R4, B1, B2, and the inner pairs reported.
- Not re-run: the change doc's `select -(p) into g` and `join … equals b + (q) into g` rows come from `17-auditor.md`'s probe, and `[(a) + b]` from `18-spec-author.md`'s.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

**1. A receiver or an operand at the start of an element, wrapped around a pair that stays.** This belongs to decision 18's premise, so the lead decides or asks.

Decision 18 reads RH3002-013 past every leading `(` and states that "no output `main` reports in ordinary code changes". That premise is false for this class.

Input:

```csharp
using System.Collections.Generic;

class C
{
    static int with(int x) => x;

    void M(int a)
    {
        List<int> t1 = [((..a).ToString()).Length];
        List<int> t2 = [((with(5) + 1).ToString()).Length];
        List<string> t3 = [((..a).ToString()) + "x"];
    }
}
```

- **Real output on `main`, at both depths:** the outer pair of each element is reported under RH3002-002. The fix gives `[(..a).ToString().Length]`, `[(with(5) + 1).ToString().Length]`, and `[(..a).ToString() + "x"]`, with the same meaning.
- **Why it matters:** RH3002-013 reads past the inner pair `(..a)` / `(with(5) + 1)` to `..` / `with (`, so it keeps the outer pair. The inner pair stays, though, so the outer one is not needed. Batch 1's pattern keeps a pair only when its removal changes meaning, and here it does not.
- **Requirements:** RH3002-013, RH3002-002.
- **Reading A (decision 18, written into the spec and change doc):** none of the three is reported, at any depth. The output is purely token-based and identical at every depth. It over-keeps a shape that stacks two pairs at an element's start.

  ```csharp
  List<int> t1 = [((..a).ToString()).Length]; // not reported
  ```
- **Reading B (read past only the pairs the run reports itself, audit 23's first suggestion):** the outer pairs are reported, as on `main`, and `[((..a) + b)]` stays reported (decision 10). The RH3002-014 counterpart reports `select (a + (from b …)) into g` and `select (c ? xs : (from b …)) into g` (decision 9).

  ```csharp
  List<int> t1 = [{|RH3002:((..a).ToString())|}.Length];
  ```

  RH3002-013/014 would then depend on each inner pair's own decision, including its re-parse. At depth, that pair's decision is taken without the re-parse. Agreement across depths would no longer hold by construction.
- **Recommendation:** A. It is the only reading that keeps one syntactic owner, which three audits have failed on. The shape is double parentheses at a collection element's start, around a receiver whose inner pair holds a range or a binary starting with `with(`, which nobody writes (`sdd/policy.md`, *Supported inputs*). The change doc lists it under *Visible output changes*, so the maintainer sees it if the lead asks. If the lead takes B, both requirements' "read past every pair" sentences become "read past the pairs reported themselves". The `h` cell of the `with` example and the t1–t3 section flip, and decisions 9 and 10 stand.

## Internal choices

- **RH3002-014 reads past every trailing parenthesized-expression `)`**, mirroring decision 18's RH3002-013 rule. This is required for R1/q9 and q4 (above).
  - Alternative: the literal decision 18 text. Rejected, because it reports pairs whose Fix All result is CS0411 or changes the query.
  - Consequence: decision 9 is revised. The changed outputs (R3, R6, the cost-test shape) are kept pairs that `main` does not report either.
- **The leading and trailing pairs read past are parenthesized expressions only**, not every `(` or `)` token. RH3002 removes only those pairs. A cast's `(`, a tuple's `(`, or an argument list's `)` is never removed, so a query that an argument list closes ends there.
  - Alternative: decision 18's "every leading `(`" at the token level. Rejected: it would also keep `[((with(5), 1))]` and `select (xs.Concat(from …)) into g`, which are safe to report.
- **`with` by value, excluding `@`** (point 1 above). This matches the parser. Decision 18's token-text reading would report a pair that the parser needs.
- **No depth paragraph.** Both requirements end with "read from the tokens of the content alone, so it holds however deeply the code … is nested". That is a property of the condition, not of the implementation.

## Follow-up candidates

_None._
