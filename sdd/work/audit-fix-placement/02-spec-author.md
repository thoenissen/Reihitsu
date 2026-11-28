Role: spec author
Commit: 1771b78
Verdict: spec written

The lane is bug-fix, and every edit is a clarification. Each one states a withheld fix or a construct left as written for a rare class, which SHARED-FIX-003, FMT-PIPE-003, or FMT-STRUCT-024 already demand, or it writes down existing output the maintainer confirmed (answer 1B). No change doc. Rule pages are unchanged: withheld fixes are covered by `general-notes.md`.

My prompt named no intended fix or verdict beyond the lead's recorded decisions.

## Changed requirements

- SHARED-BRACE-003 — The fix is withheld where it cannot wrap the body as written — clarified (decision 7, decision 1).
  - The sentence "a directive between two lines of a body below its header do[es] not withhold the fix" is narrowed.
  - New bullet *A directive inside the body whose partner stands outside it*. It covers a `#pragma warning`, `#nullable`, or `#line` directive (any form) inside the body while a same-kind directive stands anywhere outside the body. It also covers a conditional directive whose group does not lie wholly inside the body, and a `#region`/`#endregion` whose partner is outside.
  - Directives are compared by kind, not paired.
  - The *Why* is extended, and there are two new examples (pragma split, conditional group ending behind the body), each with its counter-case.
- SHARED-BODY-005 — No fix where the new braces would split a directive pair — added. Same kind comparison over the span from the expression's first token through the `;`. The formatter still converts (FMT-STRUCT-007). SHARED-BODY-003 now says "Where SHARED-BODY-004 or SHARED-BODY-005 applies". `Uses` gains SHARED-BRACE-003 and SHARED-FIX-003.
- RH7310-005 — No fix where a comment above the region would stand with the code below it — added (decision 3). The fix is withheld when a comment starts the line directly above `#region` with no blank line between, and the line directly below `#endregion` holds more than whitespace. `Uses` gains SHARED-FIX-003.
- FMT-STRUCT-003 — A body with directives is not braced — clarified (decision 5, answer 2A). No braces when a conditional directive inside the body (between two of its tokens) belongs to a group that does not lie wholly inside the body. A wholly-inside group is braced. A region inside the body is refused earlier by FMT-UNSUP-023.
- SHARED-FIX-003 — A fix that could break the code is withheld — clarified (answer 1B). New sentence in *Comments and directives in place*: the header comments FMT-USING-009 and FMT-USING-012 keep at the top of a reordered using block stand with the block, not with its first directive, even with no blank line. New RH7203 example. `Uses` gains FMT-USING-009 and FMT-USING-012.
- `requirement-ids.txt`: SHARED-BODY-005 and RH7310-005 inserted.

## Examples for the tests

- SHARED-BRACE-003: the two new RH5406 examples.
  - Withheld: pragma pair split at the end; split at the start (disable above `if`, restore inside); `#nullable`; a conditional group ending behind the body; a region whose `#endregion` is behind the body.
  - Fixed: lone disable (already pinned by `FixIsOfferedForADirectiveBetweenTwoLinesOfABodyBelowItsIf`) and a balanced group inside the body.
  - RH5407 `else` forms per the skeptic's list.
- SHARED-BODY-005: the RH3202 examples.
  - Withheld: split at the end, split at the start, `#nullable`.
  - Fixed: lone disable, and a pair wholly around the member.
  - The A1 shape once per rule RH3203, RH3205–RH3208.
- RH7310-005: the withheld example and the blank-line-below example. The text names two more sides that keep the fix: a trailing comment on the line above, and a blank line between the comment and `#region`.
- FMT-STRUCT-003: the group-ends-behind example (not braced) and the balanced-group example (braced). These are formatter regression tests.
- SHARED-FIX-003: the RH7203 header example is already pinned by the `CodeFixKeepsNamespaceIndentationBelowAHeader` tests, which may gain a `[Requirement("SHARED-FIX-003")]` tag.

I ran every example with existing behavior on 1771b78:
- `apply-fix.sh` for RH3202, RH5406, RH7310, and RH7203 gave the stated outputs.
- `format.sh` on the balanced-group example gave the braced output shown.
- The withheld inputs are fixed today. That is the bug, and it proves they compile and are reported.

`scripts/test.sh --project architecture`: one failure, `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH7310-005 and SHARED-BODY-005. This is expected. The test implementer's tagged tests close it in this PR.

## Output questions

_None._

## Internal choices

- Kind comparison instead of pairing (decision 1) is written into the spec as the guard's scope. A same-kind directive anywhere outside the span withholds the fix, also when it is unrelated or the directives inside are balanced among themselves. The alternative is to leave the scope unstated. Rejected: the over-refusal would then read as an oversight.
- The `#line` kind includes every form (`#line N`, `#line hidden`, `#line default`, and the span form). The alternative is `#line` without qualification. The implementer has to check both `LineDirectiveTrivia` and `LineSpanDirectiveTrivia`.
- RH7310's comment case is stated in RH7310-005 only. SHARED-FIX-003's list of ways to move a comment away (move code, move comment, put code between) is not widened to "remove the directive line it stands with". The alternative, widening the shared rule, would reach RH7303 and other removals beyond this run.
- FMT-STRUCT-003 states only the conditional case of decision 5. A `#pragma warning`/`#nullable` pair inside an `if` body that the formatter splits by bracing stays unspecified, as before. The formatter does that today, and FMT-PIPE-003 is not violated. The alternative was to write it down as allowed, analogous to FMT-STRUCT-007. I left it out because no decision covers it.
- Code owners are unchanged. The shared Core helper of decision 4 does not exist yet; the implementer adds its type name to the owning spec's `Code owners` if it gets its own type.

## Follow-up candidates

- Possible spec/code mismatch in RH7310-004 (observation, outside the issue). For `int _a;` ⏎ blank ⏎ `// c` ⏎ `#region M` ⏎ `#endregion` ⏎ blank ⏎ `int _b;`, the fix keeps the blank line below the `#endregion`: output `// c` ⏎ blank ⏎ `int _b;`. RH7310-004 says the blank lines after the region are removed "for a region between two sibling declarations". Whether the comment line counts as "belonging to another member" decides whether RH7310-004 applies. The output follows SHARED-FIX-007's removed-directive-line rule and looks right. Only RH7310-004's wording may need the comment case. This is spec wording, not visible output; low priority.
