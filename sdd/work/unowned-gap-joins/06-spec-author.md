Role: spec author
Commit: a23c5ec
Verdict: #1927: spec written; #1905: spec written; #1875: no change; #1876: no change

This pass works through the worklist the lead routed from `05-test-implementer.md`, *Findings for the lead*: findings 1–4 and 6–9, decided as `00-lead.md` decisions 7 and 9. Finding 5 is decided by decision 8. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict; it named the findings and the decisions only. No requirement ID was added or retired, so the ledger is unchanged. No rule page changes: every edit is either a spec example or a corner case of a withheld fix.

Files changed in this pass:

- `sdd/specs/formatter/unsupported-syntax.md`
- `sdd/specs/formatter/pipeline.md`
- `sdd/specs/formatter/structural-transforms.md`
- `sdd/specs/formatter/line-breaks.md`
- `sdd/specs/shared/expression-body-conversion.md`
- `sdd/specs/shared/using-directive-ordering.md`
- `sdd/specs/analyzer/RH5419.md`
- `sdd/changes/2026-12/unowned-gap-joins.md`

## thoenissen/Reihitsu#1927

### Changed requirements

- **FMT-UNSUP-011 — clarified (finding 1).**
  - In the other-side example, `var w = n is > /* c4 */ 1 or 3;` is now `var w = n is > 1 /* c4 */ or 3;`, as in `SpecExampleCommentsInFrontOfTheOperatorsAreSupported`.
  - The condition "The operator of a binary expression" now says that FMT-UNSUP-017 also refuses the gap behind the operator of a relational pattern. The parenthesis used to name only `and`, `or`, and `not`.
- **FMT-UNSUP-017 — clarified (finding 2).** In *These gaps only*, the example of a comment behind the operand, `await t /* c */;`, is now `Use(await t /* c */);`. The old example is a comment in front of a statement's `;`, which the statement row refuses.
- **FMT-PIPE-013 — example changed (finding 3).**
  - The example no longer has the member `int Get() => 42 /* why */;`, which is refused now (10A).
  - The intro line is now "the comment behind `Foo();` stays on its line". The rest of the example matches `PipelineRequirementTests.WrappingInABlockKeepsOwnLineAndTrailingCommentsOnTheirLines` exactly.
  - The requirement text still covers the block body of an expression-bodied member, because a comment above the member or behind its `;` still reaches it.
- **SHARED-BODY-003 — example changed (finding 4).**
  - The RH3207 example is now "an expression on the line after `=>`" without the comment: `~C() {|RH3207:=>⏎Release()|};` → `~C()⏎{⏎Release();⏎}`.
  - SHARED-BODY-001's RH3202 example already shows the comment case (reported, no fix).
- **FMT-STRUCT-012 — clarified (finding 6).**
  - A new paragraph names the places where the formatter now refuses a comment as a whole before any conversion (FMT-UNSUP-017):
    - after `return` or before the returned expression, both of which stand behind `return`;
    - before the statement's semicolon, including a single-line comment that trails the returned expression.
  - In those places the phase meets only a directive or disabled text.
  - The comment clauses stay, because SHARED-GETONLY-003 decides by the same predicate which getter blocks are kept. This follows the pattern FMT-STRUCT-013 already uses for its region clause.
  - SHARED-GETONLY-003 is added to the `Uses` row.
- **FMT-BREAK-048 — example changed (finding 9, decision 7).**
  - The output of `group y⏎by y⏎into⏎z` is now `group y by y` followed by `into z` on its own line in the clause column. Before, it was `group y by y into z`.
  - The example has an intro line: the line break in front of the continuation's `into` lies between two clauses and stays, and the one behind it joins.
  - The bullets are unchanged; they already said this.
- **Change doc — amended (finding 9).**
  - The After block of *A query clause written over several lines* is corrected the same way.
  - A sentence is added to answer 11 under *Decisions*, saying why the earlier After contradicted 2B/11A.
  - Status stays Accepted. The corrected output follows from answers 2B and 11A, so no new output is in question.

### Examples for the tests

- **FMT-BREAK-048:** the corrected example. `QueryClauseKeywordJoinTests.SpecExampleEveryKeywordGapIsJoined` must change its expected `group y by y into z` to `group y by y` + `into z` (decision 7; this is the test implementer's).
- **FMT-UNSUP-011, FMT-PIPE-013, FMT-UNSUP-017 (*These gaps only*):** the tests already use the new text (`05-test-implementer.md`), so nothing new is needed.
- **SHARED-BODY-003 (RH3207):** `RH3207…AnalyzerTests.VerifyExpressionOnNextLineIsFixedToExpressionStatement` already covers this shape, an expression on the line after `=>` fixed to a statement. No new test is needed unless the test implementer wants the example verbatim.
- **FMT-STRUCT-012:** wording only; no new example.

### Examples checked

The fixtures are in `/tmp/sa6`. `scripts/compile-fixture.sh /tmp/sa6`: 8 of 8 compile. Each formatter run was on a copy (`/tmp/sa6f`), twice, and the second run changed 0 of 5 files.

- **FMT-UNSUP-011, the changed other-side example (`u11`):**
  - It compiles.
  - `scripts/format.sh` does not refuse it and formats it. It inserts a blank line behind the multi-line `var x` statement, which is existing behavior, and the example shows no output.
  - None of its comments is in a new gap, so the change keeps it supported.
- **FMT-UNSUP-017, `Use(await t /* c */);` (`await`):** it compiles, and it is formatted unchanged and not refused. The comment is in front of `)`, which is no new gap.
- **FMT-PIPE-013 (`pipe13`):**
  - With a `Foo` declaration added, it compiles, and `scripts/format.sh` gives exactly the After. The second pass is stable.
  - As written in the spec, it is **parsed only**: `CS0103: The name 'Foo' does not exist in the current context` (`/tmp/sa6x`). The same holds for the example on `main` and for the test.
- **SHARED-BODY-003, RH3207 (`rh3207`):**
  - Input and output compile.
  - `scripts/apply-fix.sh RH3207 /tmp/sa6af/rh3207` gives "fixed (1 action, 1 iteration)" under LF and CRLF, with exactly the After.
  - This is today's code, and the change keeps it, because the example has no comment.
- **FMT-BREAK-048 (`b048in`, `b048out`):**
  - Input and output compile.
  - The output is a fixed point of `scripts/format.sh` today. This confirms that the parts the change does not join, the clause columns and `into z` at the clause column below `group y by y`, are today's layout.
  - The joins themselves are not built yet. Today the input keeps every keyword gap on its own line.
- **FMT-STRUCT-012, RH5419-004, SHARED-USING-004, SHARED-USING-009:** wording only; no example changed.
- **`scripts/test.sh --project architecture`:** 282 passed, 0 failed.

### Output questions

_None._ Every changed example shows an output that an answer covers (2B/11A for FMT-BREAK-048; 10A for the removed and swapped comment cases), or today's output of an input the change does not touch.

### Internal choices

- **FMT-PIPE-013:** I removed the member instead of swapping in another comment the converted body carries. The alternative was `int Get() => 42; // why`. Its output (`} // why`) is follow-up candidate 6 of `00-lead.md` and still unchecked, so I did not specify it. The test already removed the member.
- **SHARED-BODY-003:** I dropped the comment instead of moving it behind the `;`. The alternative was `Release()|}; // why`, which runs into the same follow-up candidate 6.
- **FMT-STRUCT-012:** I kept the comment clauses and stated the refusal, following FMT-STRUCT-013's region clause. The alternative was to delete the clauses for the refused places. I rejected that because SHARED-GETONLY-003 decides RH3209's report and fix by FMT-STRUCT-012's seams, and the analyzer does not run the precheck.

### Follow-up candidates

_None_ beyond `00-lead.md` 1 to 8.

## thoenissen/Reihitsu#1905

### Changed requirements

- **RH5419-004 — clarified (finding 7).**
  - The line break in front of `this` that the formatter keeps is now only "one between the type and an explicit interface name".
  - A bare line break on either side of the `.` that ends an explicit interface specifier, such as `I.⏎this`, is added to the line breaks that do not withhold the fix (FMT-BREAK-052).
  - A comment next to that `.` is added to the places where the formatter refuses the indexer and the fix is withheld (`int I. /* c */ this[`, FMT-UNSUP-017, SHARED-FIX-010).
  - FMT-BREAK-052 is added to `Uses`.
  - The rule page is unchanged, because these are corner cases of a withheld fix.
- **SHARED-USING-004 — clarified (finding 8).**
  - The value reading of a name, `System/* x */.IO` included, stays.
  - New sentence: formatting a document or a node refuses a directive whose name holds a comment, a directive, or disabled text next to a `.` or `::` (FMT-UNSUP-017). The analyzer rules and the using-directive phase still take such a name by its value. The RH7201–RH7207 fixes reach that phase through `OrganizeUsingDirectivesInDocumentAsync`, which refuses no input (FMT-UNSUP-002).
  - FMT-UNSUP-002 and FMT-UNSUP-017 are added to `Uses`.
- **SHARED-USING-009 — clarified (finding 8).**
  - The example with `#pragma warning disable CS0105` in front of `.Text` stays.
  - Its intro now says that the formatter leaves the block unchanged because it refuses the input as a whole, with the directive next to the `.` of a name (FMT-UNSUP-017).
  - Report and fix are unchanged.

### Examples for the tests

- **RH5419-004:** `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` and `VerifyFixIsWithheldForALineBreakBetweenTheTypeAndAnExplicitInterfaceName` already match the new wording. No spec example was added for them.
- **SHARED-USING-004 and SHARED-USING-009:** no example changed. The formatter tests are already refusals (`UsingDirectiveCommentTextTests`).

### Examples checked

No example changed. `scripts/test.sh --project architecture` passes (see #1927).

### Output questions

_None._ The fix for `I.⏎this` follows answer 6A with RH5419-003. The refusal of a comment next to the `.` follows 9A with SHARED-FIX-010.

### Internal choices

- **SHARED-USING-009:** I kept the `.Text` example and reworded its intro instead of swapping in a directive in a gap that stays supported, such as in front of the directive's `;`. The analyzer and fix side the example pins is unchanged, and the formatter side is shown by the second example (`using⏎#pragma …⏎System.Linq;`), which is in no new gap.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1875

Nothing to do: no finding of the worklist touches FMT-BREAK-053.

## thoenissen/Reihitsu#1876

Nothing to do: no finding of the worklist touches FMT-BREAK-054 or the `stackalloc` row.

## Whole run

- **Finding 5 (decision 8):** SHARED-GETONLY-003 example B was checked against SHARED-FIX-010 and does not contradict it. SHARED-FIX-010's third bullet says that a fix that builds a node and then formats it asks about "the node it builds, … not the code it replaces". The built `B => _value /* d */;` holds no refused gap (13A'), so the fix stays offered, as the example says. Left unchanged.
- `scripts/test.sh --project architecture`: 282 passed.
