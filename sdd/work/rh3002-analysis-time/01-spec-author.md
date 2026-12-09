Role: spec author
Commit: 52fd042
Verdict: #2077: no spec change; #2092: no spec change; #2093: spec written (clarification)

## thoenissen/Reihitsu#2077

No clarification needed: the issue is about analysis time only, `sdd/specs/analyzer/RH3002.md` states no requirement about time or about how the parse check is carried out, and the issue asks for unchanged diagnostics, which the existing requirements and tests already pin.

## thoenissen/Reihitsu#2092

No clarification needed: the issue is about analysis time of the between-operators check only; RH3002-004 already states which pairs stand between the operators, and the issue asks for unchanged diagnostics.

## thoenissen/Reihitsu#2093

### Changed requirements

- RH3002-004 — Parentheses the parser needs are not reported — clarified. The first paragraph now states which pairs the joining of arguments decides: the pair of the argument or element that holds the `<`, for each token behind the `>` that lets them join (`(`, `[`, `&`, `^`, or a declared identifier), and the pairs of the arguments or elements behind it only when the token behind the `>` is an identifier the joined name would declare. When the token behind the `>` is `(`, `[`, `&`, or `^`, the second paragraph alone decides those pairs. The `Why:` gives the reason in one sentence. The example text that said `(c > (d + 1))` and the attribute argument `(B > (Y + 1))` "stay under the first paragraph" now says they stay under the second. A new example shows the declaration case and its other side. No requirement ID added, so the ledger, `Uses`, and code owners are unchanged.

Why this matches today's behavior: the analyzer decides every pair between a `<` and a `>` followed by a joining token before `IsUnnecessary` runs (see the comment there), so `WouldJoinTypeArgumentListAcrossArguments` never sees the closing and continuing pairs of that case. For those pairs it only matters when `CanCloseTypeArgumentList` succeeds through `declarationEnd`, the identifier case. The opening pair is not an operand and its `(` is not between the operators, so only the first paragraph decides it, for every follower. Examples: `M((G < A), B > (7))` keeps `(G < A)`, and `M((G < A), (B) > (7))` keeps it as well, because pairs are decided as if gone.

### Examples for the tests

- RH3002-004, the new example "where the token behind the `>` is an identifier that the joined name would declare" (`t`, `u`, `v`, and `M(G < A, (B > c))`). `ParenthesesAroundOpeningTupleElementBeforeClosingElementEndingInIdentifierKeepTheClosingPair`, `ParenthesesAroundClosingTupleElementAfterBareOpeningElementAreNotReported`, and `ParenthesesAroundClosingArgumentEndingInIdentifierAreReportedAndFixed` in `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests` already cover parts of it, without a `[Requirement]` tag. The continuing-element lines `u` and `v` may have no test yet.
- RH3002-004, the changed example text for `F(a < (b), (c > (d + 1)))` and `[A(G < (X), (B > (Y + 1)))]`. Its code and expected result are unchanged.

### Examples checked

- RH3002-004, new example: input and output written as `/tmp/rh3002ex/in/decl.cs` and `/tmp/rh3002ex/out/decl.cs`. `scripts/apply-fix.sh --diagnostics-only RH3002 /tmp/rh3002ex/in` reports exactly the three marked spans under LF and CRLF: `(G < A)` in `t`, `(E)` in `v`, and `(B > c)` in `M`. `scripts/apply-fix.sh RH3002 /tmp/rh3002ex/in` gives the shown output under both endings (`fixed`, 0 failures). `scripts/compile-fixture.sh /tmp/rh3002ex` shows that both files compile.
- RH3002-004, the claim in the `Why:` and the example that the joined forms read as declarations: `scripts/compile-fixture.sh` on `var t = (G < A, B > c, x);` and `var u = (x, G < A, E, B > c);` gives CS8185 "A declaration is not allowed in this context" and CS0246 for `G<,>` / `G<,,>`, so both read as a declared `c`.
- RH3002-004, changed example text: prose only. The code block is unchanged and is pinned by the existing tests.

### Output questions

_None._ No visible output changes. The clarification states today's results.

### Internal choices

- The first paragraph is narrowed by naming the identifier-follower case, and the second paragraph and its examples are left as they are. The alternative was to narrow the second paragraph to leave argument pairs to the first. Rejected because the second paragraph is the general rule, covering operands, receivers, and nested constructs, and the first paragraph's leftover is the smaller case.
- The rule page `documentation/rules/RH3002.md` is not changed, because nothing reported or fixed changes for the user.

### Follow-up candidates

_None._

### Amendment (decisions 7 and 8 in 00-lead.md)

- Decision 8: the opening-pair sentence said "whatever follows the `>`", which could be read as including followers such as `-`, for which nothing is kept (`OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed`). It now names the followers that let the arguments join: `(`, `[`, `&`, `^`, or an identifier that the joined name would declare. The meaning is unchanged, and the examples and checks above still apply.
- Decision 7 makes the code part of #2093 conditional. That does not affect this handover: the spec states the behavior the same way whether or not code is deleted.

## Whole run

The spec diff is `sdd/specs/analyzer/RH3002.md` (RH3002-004 only). `scripts/test.sh --project architecture` was not run, because no requirement ID, `Uses` row, or code owner changed. The prompt contained no intended fix or verdict to ignore. The lead note's statements about the issues were used as given.
