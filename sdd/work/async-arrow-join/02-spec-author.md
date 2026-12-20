Role: spec author
Commit: 32f19cc
Verdict: spec written

I wrote this draft on the maintainer's answers 1A and 2A and on decision row 1 of `00-lead.md`: FMT-BREAK-026 is widened, and there is no separate requirement. The prompt carried no intended fix or hoped-for verdict, so there was nothing to ignore. The change doc is `sdd/changes/2026-12/async-arrow-join.md` (`Status: Draft`).

## Changed requirements

- FMT-BREAK-026 — The arrow of an expression-bodied member is on one line with the code in front of it and with its expression — changed. It is widened from property, indexer, and accessor to all nine declarations that can hold an expression body: method, local function, constructor, finalizer, operator, conversion operator, property, indexer, accessor. I checked that set against the Roslyn 5.13 `SyntaxFactory` overloads that take an `ArrowExpressionClauseSyntax`.
  - The requirement is decided by the arrow the phase receives, "whatever kept the body". FMT-STRUCT-008/025/007 and the FMT-PIPE-035 kept part are named only as explanation.
  - "The token in front of the `=>`" is the last token of the head, which can be a constraint clause or a constructor initializer.
  - Only the two gaps at the arrow are joined.
  - Disabled branches stay as written (FMT-PIPE-002).
  - The `Uses` row gained FMT-PIPE-002, FMT-PIPE-014, FMT-PIPE-035, FMT-STRUCT-004, FMT-STRUCT-005, FMT-STRUCT-007, FMT-STRUCT-008, and FMT-STRUCT-025. The intro sentence of `line-breaks-attributes-accessors.md` was updated.
- RH5110-003 — The fix puts each constraint clause on its own line — changed. In *Behind the last clause*, an expression body's `=>` on a later line now joins the line on which the last clause ends (FMT-BREAK-026). There is a new example, and `Uses` gained FMT-BREAK-026.
- FMT-BREAK-031 (`line-breaks.md`) and FMT-PIPE-014 (`pipeline.md`) — the wording of their pointer to FMT-BREAK-026 was updated. Neither decision changes.

No requirement ID was added, so the ledger is unchanged. The code owners are unchanged too: `PropertyLayoutLineBreakRewriter` stays the owner. If the implementer moves the join to another type, the code owners row and `sdd/specs/README.md` follow.

No rule page changes: RH5110's page shows no expression body on a later line, and no rule reports the new joins (P11).

## Examples for the tests

- FMT-BREAK-026 has four new examples. Each new "after" is not built yet:
  - `async` alias method and local function, wrapped in front of the arrow, behind it, and across a blank line;
  - a `??` wrap inside the expression stays;
  - conditional group around a method, constructor, finalizer, operator, and conversion operator (`DEBUG` undefined);
  - head over several lines: constraint clause, multi-line parameter list, constructor initializer.

  The existing property and accessor examples are unchanged.
- RH5110-003: a new example, an expression body on a later line, written one level deeper and written further right. It mirrors the existing test `VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow` in `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests`. That test asserts today's `where T : class⏎        => 1+2;` and will fail once the join is built, so the test implementer updates it to the new example.

## Examples checked

All example blocks were extracted into `/tmp/aaj2/ex/`.

- FMT-BREAK-026, all six example pairs: I ran `scripts/compile-fixture.sh /tmp/aaj2/cmp`. Every input and output compiles (14/14, the RH5110 files included).
- FMT-BREAK-026, every output: I ran `scripts/format.sh` twice on a copy (`/tmp/aaj2/exB`). Every output is unchanged, so each output's unchanged parts agree with today's formatter.
- FMT-BREAK-026, every input: I ran `scripts/format.sh` on a copy (`/tmp/aaj2/exA`).
  - The two existing pairs match.
  - In the four new pairs, today's result differs from the example's output only in the gaps at the joined arrows. The disabled branches and the head line breaks are unchanged.
  - Today the `??` line of the neighbouring example lands at column 22. The expected column, 37, comes from the property analogue in the earlier probe: one level past the column behind `(`, measured the same way.
- RH5110-003: `scripts/apply-fix.sh RH5110 /tmp/aaj2/fx`, under LF and CRLF, gives today's result `where T : class⏎        => 1+2;` (and the same for `N`). That is the change doc's "Before". The "After" is not built. Formatting the "After" as a whole document converts both bodies into blocks, as the example's closing sentence says.
- The change doc's "Before" blocks are the real `main` output from the same runs. That includes the `_x = 0` that today is indented to column 12 behind the constructor initializer's `=>`.
- `scripts/test.sh --project architecture`: 331 passed.

## Output questions

_None._ Questions 1 and 2 are answered. The change doc lists two visible changes that the answers cover without the maintainer having seen them. I recommend that the lead record them as covered by the 2A pattern rather than ask again:

- **The head over several lines.** The arrow joins behind a constraint clause on its own line, behind a constructor initializer on its own line, and behind the `)` of a multi-line parameter list. 1A's wording, "a wrap directly in front of the `=>` is joined", decides this.
- **The RH5110 fix.** The fix keeps any method's expression body as a part of the layout-only mode. Its arrow then reaches the line-break phase and joins behind the last clause. This applies to non-`async` methods too: `int M<T>()⏎    where T : class => 1+2;`. 2A's "whatever kept it" covers it. RH5110-003 already said that this gap is laid out as the formatter lays it out.

If the lead reads either case as outside the answers, it becomes an output question with options "join" or "keep as written". The change doc already holds its input, Before, and After.

## Internal choices

- The token in front of the `=>` is defined as the last token of the head, rather than "the declaration's line" as FMT-BREAK-026 said for properties. The alternative would have to say which line of a head over several lines counts.
- The reasons a body is kept are named in FMT-BREAK-026 only as explanation, with "a body kept for any other reason is laid out alike". The alternative was a closed list keyed on FMT-STRUCT-025 and FMT-STRUCT-007, which decision row 1 rejects.
- The only code fix whose result I found changing is RH5110. I searched the code-fix providers that pass a member to the formatter:
  - RH5113 does not report the semicolon of an expression-bodied member (its non-goal).
  - RH3202 and RH3208 are withheld for FMT-STRUCT-025 members, and RH3202, RH3203, RH3205, RH3206, and RH3207 do not report FMT-STRUCT-007 members.
  - The other fixes either format nodes below the member or format a member they convert.

  I did not run every fix provider, so a test failure elsewhere could still show another one.
- I left `sdd/formatter-architecture.md` alone. Its `LineBreakPhase` row never named the property arrow join, so nothing in it goes stale.

## Follow-up candidates

_None._
