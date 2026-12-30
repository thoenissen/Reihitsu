Role: spec author
Commit: ef6f441
Verdict: change doc written

Amendment for decision 3. Change doc: `sdd/changes/2026-12/switch-section-directive-reach.md`, now `Accepted` on the lead's instruction. Spec: `sdd/specs/formatter/switch-case-braces.md`. No prompt text pointed at a fix in the code.

## Changed requirements

- FMT-SWITCH-010 — A section whose braces a directive could break is left unbraced — changed. New fourth condition: the section directly declares a local (FMT-SWITCH-014's definition) or directly owns a labeled statement, and a conditional directive stands anywhere between the braces of the switch. The third condition no longer says that a section it does not cover "is braced"; it says that section does not meet this condition. `Why` extended.
- FMT-SWITCH-011, FMT-SWITCH-014 — titles unchanged — clarified: a `goto` or a use in code the build does not compile does not trigger them (so the whole switch is not left alone); FMT-SWITCH-010 decides the one section. This is today's behavior of both guards. In FMT-SWITCH-014, the sentence in front of the example of a local used only in its own section now says "a switch without a conditional directive".
- No new or retired ID, `Uses` unchanged, ledger unchanged.

Change doc: title now "A switch section whose braces could break another build is left unbraced" (file name kept); new output change 5 with two inputs (code fixes are now 6); one new decision, one renamed; one new rejected alternative.

## Examples for the tests

FMT-SWITCH-010, three new examples behind those of `01-spec-author.md`:

- a local and a label used in a later section; other side: a local in a nested block;
- code directly behind the section that uses its `out var`; other side: a section without a declaration;
- other side: a `#pragma` in the switch, conditional directives only in front of and behind the switch.

Change doc input 4: the second pass must change nothing.

## Examples checked

`scripts/format.sh` twice, and `scripts/compile-fixture.sh`, each file as written and with `#define X`:

- All three inputs and all three outputs of the spec compile in both builds.
- Today's output of the first two does not compile with `X` (CS0103 for `y` and `z`, CS0159 for `again`; a CS0163 follows from the label). With a field `y` and a `break` in place of the `goto`, it compiles with `X`, so `y = 4;` writes the field.
- Third example: the output is today's output, stable.
- First two examples: not built yet. Their braced sections are today's output, their unbraced ones today's output of the same section in a switch that a cross-section `goto` leaves unbraced (FMT-SWITCH-011). That output is stable.
- Skeptic's remark on idempotency confirmed: a second run over today's output of change doc input 4 adds braces to the body of `while (true)` in section 3. It is in the change doc.
- No older example in `sdd/specs` is stale: the switches there that hold a conditional directive and a declaration (`blank-lines.md`, `RH7501.md`) have braces already.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- "Anywhere between the braces of the switch" instead of "elsewhere in the switch": one inside the section is refused by the second condition already, so the result is the same and the check simpler.
- A conditional directive between `)` and `{` of the switch, or behind its `}`, does not count: code there is outside the switch block, so the section's names do not reach it.
- `sdd/formatter-architecture.md` left alone again; the `SwitchCaseBracePhase` row names the guards, so the implementer updates it with the names the code ends up with.

## Follow-up candidates

_None._
