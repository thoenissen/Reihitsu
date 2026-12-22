Role: spec author
Commit: 99bb479
Verdict: spec written

No change doc: the output is unchanged; the spec gains the documentation-mode dependency the code already has (clarification). No rule page changes. The issue names `line-breaks.md`; the requirements are in `sdd/specs/formatter/line-breaks-statements.md`.

## Changed requirements

- FMT-BREAK-033 — Every switch section starts its own line — clarified: a `/** */` comment behind the previous token moves with the token in the modes `Parse` and `Diagnose` and stays on the previous token's line in `None`; `/**/` and `/***` are ordinary in every mode; the multi-line case per mode
- FMT-BREAK-034 — Each label of a switch section starts its own line — clarified: refers to FMT-BREAK-033 for `None`
- FMT-BREAK-035 — The first statement of a switch section starts its own line — clarified: the same, with an example per mode
- FMT-BREAK-006 — One statement per line — clarified: its sentence on a multi-line `/** */` comment behind code named no mode; it now holds for `Parse` and `Diagnose`, and `None` follows the rule for ordinary comments. FMT-BREAK-035 delegates this case to it

## Examples for the tests

- FMT-BREAK-033, example "the documentation mode decides where …": one input, one output for `Parse`/`Diagnose`, one for `None`. It holds a section, a label, and a first statement, so it also covers FMT-BREAK-034 and FMT-BREAK-035
- FMT-BREAK-035, example "a `/** */` comment behind the label, when the documentation mode is `None`": the issue's input plus a multi-line comment, one output per mode; its `case 2` in `None` also covers FMT-BREAK-006

## Examples checked

Method: a scratch program outside the repository, built on the Release build, parsed each input with `None`, `Parse`, and `Diagnose`, ran `ReihitsuFormatter.FormatSyntaxTree` twice, and printed both; `scripts/format.sh` parses only with the default mode.

- FMT-BREAK-033, mode example: all three outputs match, `Parse` equals `Diagnose`, each stable after a second pass; `scripts/compile-fixture.sh`: input and both outputs compile; `scripts/format.sh` gives the `Parse` output
- FMT-BREAK-035, mode example: the same results
- Caller (`sdd/policy.md`, *Supported inputs*): the RH5205 code fix on a statement lambda that holds `switch (x) { case 1: /** d */ A(); break; }` (one line per statement header), in a document parsed with `None` and with `Parse`, is offered and gives the two layouts of the spec
- `CSharpCommandLineParser` without `/doc` returns `DocumentationMode.None` (the statement in `Why:`). Which mode an IDE or `dotnet format` host passes was not checked, and the spec does not claim one
- `scripts/test.sh --project architecture`: 331 passed

## Output questions

_None._

## Internal choices

- Clarification without a change doc; alternative: a change doc. No output changes.
- The mode rule is stated once, in FMT-BREAK-033, and referenced by FMT-BREAK-034 and FMT-BREAK-035; alternative: a requirement of its own.
- FMT-BREAK-006 is clarified too, beyond the issue's text, because FMT-BREAK-035 delegates the multi-line case to it; alternative: leave it, which contradicts the output in `None`.

## Follow-up candidates

_None._
