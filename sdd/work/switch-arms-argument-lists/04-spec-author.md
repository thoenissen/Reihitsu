Role: spec author
Commit: be2a30f
Verdict: spec written

This round carries the maintainer's answers 5A and 6A and `00-lead.md` Decisions rows 5 and 6 into the spec, the change doc, and the RH5206 rule page. The change doc is set to `Status: Accepted` as the lead directed. My prompt carried no intended fix, suspected cause, or hoped-for verdict. It only named the amendments, which are the lead's recorded decisions.

**One conflict to resolve (output question 7 below).** Answer 6A's exact sentence mentions the formatter. A rule page never may: `create-rule-doc` forbids it, and `RuleDocumentationConventionTests.RuleDocumentProseDoesNotMentionFormatter` failed on the page written with the answered sentence (I ran it). The page now carries the same statement without the formatter, and that test passes. The change doc lists this sentence under *Visible output changes* and records the conflict under *Decisions*.

- `scripts/test.sh --project architecture` gives 281 passed, 1 failed. The failing test is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`, and only for FMT-BREAK-059 and FMT-BREAK-060, which stay uncovered until the test implementer tags them. All three `RuleDocumentationConventionTests` pass.

## Changed requirements

- FMT-BREAK-059 — The closing parenthesis of an argument list joins the last argument — changed. It gains the counting rule in FMT-BREAK-040's one-sentence form: the removed line break counts as FMT-BREAK-039 states. That means a construct FMT-BREAK-022 decides still counts it. A list of FMT-BREAK-012, a bracketed argument list of FMT-BREAK-014, and a conditional of FMT-BREAK-018 are judged as the line they become, also inside an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer of a list element, and at every nesting depth. The *Why* records the maintainer's decision. A new example covers the interpolation-hole, bracketed-list, conditional, and collection-expression cells.
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — changed. Its element-spans sentence now also names the FMT-BREAK-059 joins.
- FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line — clarified. The list of removing joins now names FMT-BREAK-059. The behavior is the same, because the requirement already covered "whichever requirement of this phase removes it".
- RH5101-003 — The fix lays out the argument list — changed. It names the `)` placement (FMT-BREAK-059) and gains a new example, `M(⏎1, 2⏎)` → `M(1, 2);`. The `Uses` row adds FMT-BREAK-059.
- Change doc `sdd/changes/2026-12/switch-arms-argument-lists.md`:
  - `Status: Accepted`.
  - *Affected requirements* adds FMT-BREAK-014, FMT-BREAK-022, and RH5101-003.
  - *What* states the counting rule.
  - The question-5 visible change now shows all three calls of the skeptic's framing: direct, interpolation hole, and collection boundary.
  - A new visible change covers the RH5206 rule page.
  - *Decisions* records 5A and 6A in place of the open item.
  - *Alternatives* adds 5B, 6B, and "leave the collection and conditional cells unspecified".
- `documentation/rules/RH5206.md` — *How to fix it*, last sentence: "The code fix applies this layout automatically, and it also puts each arm on a line of its own."

## Examples for the tests

- FMT-BREAK-059: the new seventh example. It covers the interpolation hole and the conditional on one line, the bracketed argument list joined to `this[Bar(1), 2]`, and the collection expression in two forms (`Baz([⏎Bar(1)⏎],⏎2)` and `int[] z = [⏎Bar(1),⏎2⏎]`). These are the cells Decisions row 5 asks to lock. Its six earlier examples are unchanged.
- RH5101-003: the new example.
- The examples listed in `02-spec-author.md` stand unchanged.

## Examples checked

- FMT-BREAK-059, new example:
  - The input and output compile: `scripts/compile-fixture.sh`, 1 of 1 each.
  - The output equals today's `scripts/format.sh` output of the `(` analog input (`Bar⏎(1)` in place of `Bar(1⏎)`). A second pass changes nothing.
  - Today's output of the example's own input differs from it only in the `)` joins and in the layout they decide: the interpolation and the outer list are wrapped, the indexer stays wrapped, and the conditional is spread.
- Change doc, question-5 section:
  - The input and the after compile.
  - The before is today's `scripts/format.sh` output.
  - The after equals today's output of the `(` analog, and it is idempotent.
- RH5101-003, new example:
  - `scripts/apply-fix.sh RH5101` reports it, and today's fix gives `M(1, 2⏎  );` for LF and CRLF. That is 2 fixed and no parse-error.
  - The expected result differs only in the `)`. It compiles, and today's formatter leaves it unchanged apart from the final newline.

## Output questions

**7 · RH5206 · Switch expression braces should be anchored — rule page *How to fix it*, the wording of answer 6A**

Answer 6A chose this last sentence: "The code fix lays the switch expression out as the formatter does, which also puts each arm on a line of its own." Rule pages never mention the formatter, because users run the analyzer without it, and `RuleDocumentationConventionTests` fails on that sentence.

Before (`main`): "… — the rule never asks you to split arms apart. The code fix applies this layout automatically."

After, A (recommended, and what the page now holds): "… — the rule never asks you to split arms apart. The code fix applies this layout automatically, and it also puts each arm on a line of its own."

After, B: the answered sentence as written, with the convention test and `create-rule-doc` changed to allow it.

Why A: it says what 6A asked the page to say, that the fix splits arms, and it keeps the page within the convention every rule page follows. Neither the spec nor the tests depend on the answer, so the run can continue.

## Internal choices

- FMT-BREAK-012 keeps its explicit FMT-BREAK-059 enumeration from the earlier draft beside the new sentence in FMT-BREAK-059. The enumeration is the list's own statement, and the sentence states the rule for every construct. The alternative was to drop the enumeration and rely on the sentence alone.
- FMT-BREAK-022's list of removing joins also names FMT-BREAK-059. This goes beyond row 6, but it only makes explicit what "whichever requirement" already covers. The alternative was to leave it implicit.
- FMT-BREAK-046 (array initializer) is not named in the new sentence. It already judges "on the lines the other requirements leave", and FMT-BREAK-040's sentence, the form row 6 asks for, does not name it either.

## Follow-up candidates

_None new._ The candidates in `00-lead.md` stand.
