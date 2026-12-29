Role: spec author
Commit: 49f2d8c
Verdict: spec written

Repair round 1, on the one finding of `07-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The finding holds. Behind `static`, the anchor is not the start of the anonymous method (`static delegate`: `delegate`; `static async delegate`: `async`), and an `async` anonymous method's block is not under `delegate`. RH5207-001's normative sentence, FMT-INDENT-031's, and the code agree with each other; only the prose below did not.

## Changed requirements

- RH5207-001 — A misplaced anonymous method block brace is reported — clarified: its `Why:` now says "under the anonymous method's anchor" instead of "under its own start". The normative sentence and the examples do not change.
- FMT-INDENT-031 — An anonymous method's block aligns like a block lambda — clarified (decision 9 of `00-lead.md`): its `Why:` now says "with its anchor" instead of "with its own first token". The normative sentences and the examples do not change.

Other texts with the same statement:

- `documentation/rules/RH5207.md`, *Description*: names the `delegate` keyword, or the `async` keyword of an `async` anonymous method, instead of the start of the anonymous method.
- `documentation/rules/RH5207.md`, *Why is this a problem?*: "under `delegate` or `async`" instead of "under its own `delegate`"; it no longer says that the block shows where the anonymous method begins.
- `sdd/changes/2026-12/anonymous-method-brace-rule.md`, output 6: "under the anchor of its own anonymous method" instead of "under its own `delegate`". No listed output changes.

Searched for the statement in the change doc, `sdd/specs/`, `documentation/`, and the C# and resource files under `src/`: no other place about an anonymous method makes it.

## Examples for the tests

None; no example and no normative sentence changed.

## Examples checked

- RH5207-001 — `scripts/apply-fix.sh RH5207` on a fixture outside the repository with `static delegate`, `static async delegate`, and `async static delegate`: 2 fixed (LF, CRLF); the blocks land under `delegate`, `async`, and `async`, as the changed prose says.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed, 0 failed.

## Output questions

_None._ The rule page now states the anchor of maintainer answer 2.

## Internal choices

_None._ The one raised here before, the `Why:` of FMT-INDENT-031, is decided (decision 9) and done.

## Follow-up candidates

_None._
