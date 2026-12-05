Role: spec author
Commit: ae65318
Verdict: spec written

Worklist from the lead: answer 15B, decisions 10, 11, and 12 of `00-lead.md`. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict beyond the decisions the lead records in `00-lead.md`, which I worked from.

## thoenissen/Reihitsu#1927

### Changed requirements

- FMT-SPACE-029 — One space in front of a `foreach` statement's `in` — added (answer 15B). Normative: exactly one space between a `foreach` statement's `in` (`await foreach` included) and the token in front of it, whichever token that is (loop variable's name, or the `)` of a parenthesized designation or a tuple of declarations), for a joined gap as for one written on one line. The query `in` is not decided by it (a range variable's name always stands in front of it). The space behind `in` stays FMT-SPACE-024's. Ledger entry inserted. `horizontal-spacing.md` `Uses` gains FMT-UNSUP-017.
- FMT-SPACE-002 — changed: the rule order list ends with the `in` of a `foreach` statement (FMT-SPACE-029). No pair that an earlier rule decides overlaps with `)`/name + `in` (checked against FMT-SPACE-004 to FMT-SPACE-028).
- FMT-BREAK-041 — clarified: the join paragraph and the intro of the `foreach`/`stackalloc` example now say that the `in` joined onto a deconstruction's `)` gets its space from FMT-SPACE-029. The example output itself (`foreach (var (a, b) in ps)`) was already the 15B output and is unchanged. `line-breaks.md` `Uses` gains FMT-SPACE-029.
- FMT-STRUCT-006 — changed (decision 12): "a comment or directive in the trivia of the removed semicolon MUST be carried into the block" becomes "a comment behind the removed semicolon MUST be carried into the block rather than dropped, and a directive or disabled text in front of it MUST travel into the created statement, in front of its `;` (FMT-STRUCT-007)". The comment half in front of the `;` is gone; the directive half (12B) and the trailing comment stay as they were.
- FMT-STRUCT-012 — clarified (decision 10): "a comment after `return` or before the returned expression … in these places the phase meets only a directive or disabled text" now reads that a comment, a directive, or disabled text in the gap behind `return` and a comment before the statement's `;` are refused (FMT-UNSUP-017): behind `return` the phase meets none of them, before the `;` only a directive or disabled text. The closing sentence now says the clauses for what the phase never meets stay because the get-only rules decide by the same predicate (SHARED-GETONLY-003, SHARED-GETONLY-007; both already in `Uses`).
- SHARED-GETONLY-003 — changed (decision 11): the sentence "this holds for the returned expression of a getter block as well (FMT-STRUCT-012)" is replaced by: behind the returned expression of a getter block the same delimited comment stands in front of the `return` statement's `;`, which the formatter refuses (FMT-UNSUP-017), so no fix is offered (SHARED-GETONLY-006). Example B (`get { return _value /* d */; }`) moved out of the "reported with a fix" block into its own block: reported, no code fix offered. `get-only-expression-bodies.md` `Uses` gains FMT-UNSUP-017.

Change doc `sdd/changes/2026-12/unowned-gap-joins.md` (stays Accepted; 15 is answered):
- Affected requirements: + FMT-SPACE-029, FMT-SPACE-002 (rule order), FMT-STRUCT-012 (clarified), SHARED-GETONLY-003 (example).
- What: a paragraph for the space in front of a `foreach`'s `in`.
- Visible output changes: new section *A `foreach` statement's `in` behind a deconstruction's `)`* (joined `(a, b)⏎in`, one-line `(c, d)in`, tuple `(int e, int f)in`). Under *Code fixes*, two new items: RH5403 on `foreach (var (c, d)in ps) { M(ps); }` now writes the space. RH3209/RH3210 on a getter block `{ get { return _value /* d */; } }` gave `=> _value /* d */;` on `main` and now report without a fix.
- Decisions: new subsection, item 15 (15B).
- Where the requirements live: FMT-SPACE-029 is a spacing requirement, not part of the join.
- Special cases, Deleted: the carry of a comment from in front of an expression body's `;` to the created statement's `;` (`ExpressionBodyToBlockConverter`), with the directive carry kept (answer 12). The FMT-STRUCT-006 spec-text entry now says how far the clause was narrowed. Checked and kept: the conversion entry points to that deletion.

No rule page changes. RH3209 and RH3210 lose the fix only for a refused shape, which `general-notes.md` covers, and no rule reports the `foreach` spacing.

### Examples for the tests

- FMT-SPACE-029: both examples (the four loop headers, and the joined `(a, b)⏎in`).
- SHARED-GETONLY-003: the new no-fix block B (`RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.DelimitedCommentTrailingTheExpressionStaysBehindIt` has to drop B from its fixed case and get a no-fix case. This is decision 11, and the test implementer's work).
- FMT-STRUCT-006: no new example. Its existing example holds no comment in front of the `;`. The directive case is FMT-STRUCT-007's example.

### Examples checked

All fixtures are under `/tmp/sa09`.
- FMT-SPACE-029 example 1: `scripts/compile-fixture.sh` gave 3 of 3 compiled. `scripts/format.sh` was run twice on a copy at HEAD ae65318. The only difference from the example output is `(a, b)in` and `(e, f)in`, which is the space this change adds and which is not built yet. Every other line matches, the `var x   in` collapse and the `(int c, int d)  in` collapse included. The output is stable on the second run.
- FMT-SPACE-029 example 2 (joined): compiles. At HEAD the result is `foreach (var (a, b)in ps)`: the join is built and the space is not yet.
- FMT-BREAK-041 `foreach`/`stackalloc` example: compiles (2 of 2). At HEAD the only difference from its After is `(a, b)in`, which is 15B and not built yet.
- Change doc, new `foreach` section: compiles (3 of 3). The Before was checked against `main` c9a7d5d in a temporary worktree with `scripts/format.sh`, and it matches (only the final newline differs, which is cleanup). At HEAD the After differs only in the three `)in` spaces.
- Change doc, RH5403: `scripts/apply-fix.sh RH5403` at HEAD gives the block on lines of their own and the header `foreach (var (c, d)in ps)`. That is the `main` output for the header, because no join is involved, and the After adds the space.
- SHARED-GETONLY-003, A and B: `scripts/apply-fix.sh RH3209` gave A fixed to `public int A => _value /* c */;` and B `no-fix-offered`, under LF and CRLF.
- RH3210 indexer `{ get { return _value /* d */; } }`: `scripts/apply-fix.sh RH3210` gave `no-fix-offered`, under LF and CRLF.
- `scripts/test.sh --project architecture`: 281 of 282 pass. The one failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: "FMT-SPACE-029: no test covers it". This is expected until the test implementer tags its tests.

### Output questions

_None._ Every output written is covered by answer 15B, by unchanged SHARED-GETONLY-006 (decision 11), or by answers 10A/12B (decision 12).

### Internal choices

- FMT-SPACE-029 says "the token in front of it, whichever token that is", rather than "a `)` in front of it". The output is the same, because a name in front of the `in` already gets exactly one space through FMT-SPACE-002's collapse. The alternative wording, with `)` only, reads narrower and states the same outputs.
- FMT-SPACE-029 is a new requirement, rather than a clause added to FMT-SPACE-024 (which covers the space *behind* modifiers and prefix keywords). The space here is in front of the keyword and has another reason.
- No code owner was added for FMT-SPACE-029, because the rule type does not exist yet and a missing type fails `SpecConsistencyTests`. If the implementer adds a new `ISpacingRule` type, its name belongs in the `Code owners` of `horizontal-spacing.md` and in `sdd/specs/README.md`. The spec author or the cleaner pass should add it then. If an existing rule type takes the case over, nothing changes.
- FMT-STRUCT-006 keeps "a comment behind the removed semicolon MUST be carried into the block" with its existing wording. `00-lead.md` follow-up candidate 6 already questions whether `} // why` matches that wording, and narrowing it here would decide that candidate.

### Follow-up candidates

_None new._ Candidate 6 of `00-lead.md` stands.

## thoenissen/Reihitsu#1905

Nothing to do in this pass: the worklist touches no qualified-name requirement.

## thoenissen/Reihitsu#1875

Nothing to do in this pass: the worklist touches no postfix-operator requirement.

## thoenissen/Reihitsu#1876

Nothing to do in this pass: the worklist touches no array-rank or `stackalloc` requirement.

## Whole run

Files changed: `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/structural-transforms.md`, `sdd/specs/shared/get-only-expression-bodies.md`, `sdd/specs/requirement-ids.txt`, `sdd/changes/2026-12/unowned-gap-joins.md`, and this handover. No tests and no production code were touched.
