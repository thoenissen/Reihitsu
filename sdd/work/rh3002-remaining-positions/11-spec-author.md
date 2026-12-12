Role: spec author
Commit: c69789eb6d89a06970309bd026278757ecd7ef90
Verdict: spec written

Repair round 1, decision 13 (audit 10, finding 2), plus finding 1 as my reading of RH3002-013/014 required (see *Internal choices*). My prompt named the change to make (refuse the finding-2 class in the spec) and gave no hoped-for verdict. I derived the wording from the guard's cause rather than from the finding's list of cells. Spec: `sdd/specs/analyzer/RH3002.md`. Change doc `sdd/changes/2026-12/rh3002-remaining-positions.md` stays `Accepted`; RH3002-004 was added to *Affected requirements*, and two new `Decisions` sections were added. No requirement ID was added or retired, so the ledger is unchanged. The rule page is unchanged: both changes are refusals in corner cases.

## Changed requirements

- RH3002-004 — Parentheses the parser needs are not reported — clarified (finding 2). New normative paragraph, stated by its cause:
  - It applies to the resource of a `using` statement, `await using` included, and to a pair whose `(` is the resource's first token.
  - The pair MUST NOT be reported when the resource, without this pair and the reported pairs inside it, starts with a name (simple, qualified, aliased, or with type arguments), then any number of `*` tokens, then an identifier, whatever follows that identifier.
  - A pair further inside the resource, and a resource of any other shape, are decided by the other requirements.
  - `Why:` gains one sentence: in a resource, the parser reads such a declaration only when `=` follows the name; the class compiles only with a user-defined `*`, `<`, or `>` that returns a disposable, which is rare; so the pair stays instead of the check modelling the `=` lookahead.
  - New example block (input with markup, plus output).
  - This also covers the members the finding did not list: `using ((a < b > c))`, and the operand `(a)` in `using ((a) * b)`, which RH3002-002 would otherwise report. RH3002-002's existing "unless RH3002-004" applies.
- RH3002-013 — clarified (finding 1). New paragraph: where the analyzer cannot read the code without a pair because the code is nested deeper than its stack allows, a pair whose `(` is the first token of a collection-expression element MUST NOT be reported, whatever its content. "Any other content …" now says "unless the next paragraph applies". `Why:` gains one sentence.
- RH3002-014 — clarified (finding 1). Same paragraph for a pair whose `)` is directly followed by the `into` of a query continuation or of a `join` clause. "Other content … MUST be reported" now says "unless the next paragraph applies". `Why:` gains one sentence.

## Examples for the tests

- RH3002-004: the new `using` resource example block, the last example of the requirement.
  - Not reported: `using ((a * b))`, `await using ((a * b))`, `using ((a.b * b))`, `using ((a * b.b))`, and `(a)` in `using ((a) * b)`.
  - Reported and fixed: `using ((a + b))` and `(b)` in `using (a * (b))`.
  - The generic member `using ((a < b > c))` needs a type with user-defined `<` and `>` returning the disposable. It is in `/tmp/sa11/g/G.cs`, which compiles and gives no diagnostic today.
- RH3002-013 and RH3002-014, the stack-depth paragraphs: they have no code block, because the input is a statement of roughly 20 000 terms. The auditor's fixtures `/tmp/aud2076/f4/Deep.cs` and `f6/Deep2.cs` are the seed. They are expected to keep `[(with(5))]`, `[(..a)]`, `[(with(5)).ToString()]`, and the pair in front of `into`. Under decision 12, a pair such as `[(a)]` or `select (x + 1) into g` in a statement that deep is kept too.

## Examples checked

Fixtures are under `/tmp/sa11` and were left in place. `compile` means `scripts/compile-fixture.sh`. `diag` and `fix` mean `scripts/apply-fix.sh [--diagnostics-only] RH3002` at c69789e, with LF and CRLF.

- RH3002-004 `using` example: I extracted both blocks from the spec, with the markup stripped, into `/tmp/sa11/ex`; they are byte-equal to `/tmp/sa11/in/U.cs` and `/tmp/sa11/out/U.cs`.
  - `compile`: both compile.
  - `diag`: exactly 2 diagnostics, at `(a + b)` and `(b)`, the marked spans.
  - `fix`: gives the output block.
  - It matches and compiles. The kept pairs match today's code, as decision 13 requires.
- The `Why` claim that these resources are expressions without the pair: `/tmp/sa11/p/P.cs` (`using (a * b)`, `await using (a * b)`, `using (a.b * b)`, `using (a * b.b)`) and `/tmp/sa11/g2/G.cs` (`using (a < b > c)`) compile.
- RH3002-013 and RH3002-014 stack-depth paragraphs: there is no block to run. They are not built yet (decision 12 goes to the implementer). The auditor's `diag` on the head reports these pairs today.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._

- Finding 2's output equals `main`: no `using` resource pair is reported there.
- The finding-1 refusal keeps pairs that are not reported on `main` either. Both are refusals for a rare class, under `sdd/policy.md` *Code-fix coverage* and decisions 12 and 13.

## Internal choices

- **Finding 1 needed a spec change, in my reading.**
  - Decision 12's refusal is broader than RH3002-013/014. It keeps every pair at the start of an element, and every pair in front of `into`, whatever its content.
  - So without a sentence, the spec would require reporting `[(a)]`, `[(c).ToString()]`, and `select (x + 1) into g` in a statement too deep to re-parse (RH3002-001/002), and a test of the refusal would contradict the spec.
  - I wrote the refusal into RH3002-013 and RH3002-014, matching decision 12.
  - Alternative: the implementer draws the refusal exactly by the two requirements' own conditions instead. Those conditions are content starting with `..` or `with (`, and a query ending at the content's last token, both cheap syntactic checks. Then the two stack-depth paragraphs and the change doc's section *A statement too deep to read again* should be reverted, and no spec change is needed.
  - The lead decides. My recommendation is to keep decision 12 as worded, with these paragraphs, because a second exact check would restate the re-parse's decision (decision 11).
- The finding-2 refusal sits in RH3002-004, the requirement that owns the "local declaration" reading. It does not go in RH3002-001. The alternative was an exception in RH3002-001's position list, but the class's cause is the declaration reading, not the position.
- The class is stated by its token shape, which is what the guard models: a name, then `*`s, then an identifier, with the following tokens ignored. Its cause, the missing `=` lookahead, is stated in `Why:`. The finding's four cells are only examples.
- The stack-depth condition is stated as "nested more deeply than its stack allows", with an example ("thousands of binary operators"), not as a number. The threshold depends on the environment.

## Follow-up candidates

_None._
