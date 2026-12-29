Role: spec author
Commit: 49f2d8c
Verdict: spec written

Repair round 1, on the one finding of `07-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The finding holds. Behind `static`, the anchor is not the start of the anonymous method (`static delegate`: `delegate`; `static async delegate`: `async`), and an `async` anonymous method's block is not under `delegate`. RH5207-001's normative sentence, FMT-INDENT-031's, and the code agree with each other; only the prose below did not.

## Changed requirements

- RH5207-001 — A misplaced anonymous method block brace is reported — clarified: its `Why:` now says "under the anonymous method's anchor" instead of "under its own start". The normative sentence and the examples do not change.

Other texts with the same statement:

- `documentation/rules/RH5207.md`, *Description*: names the `delegate` keyword, or the `async` keyword of an `async` anonymous method, instead of the start of the anonymous method.
- `documentation/rules/RH5207.md`, *Why is this a problem?*: "under `delegate` or `async`" instead of "under its own `delegate`"; it no longer says that the block shows where the anonymous method begins.
- `sdd/changes/2026-12/anonymous-method-brace-rule.md`, output 6: "under the anchor of its own anonymous method" instead of "under its own `delegate`". No listed output changes.

Searched for the statement in the change doc, `sdd/specs/`, `documentation/`, and the C# and resource files under `src/`: no other place about RH5207 makes it. FMT-INDENT-031 does; see *Internal choices*.

## Examples for the tests

None; no example and no normative sentence changed.

## Examples checked

- RH5207-001 — `scripts/apply-fix.sh RH5207` on a fixture outside the repository with `static delegate`, `static async delegate`, and `async static delegate`: 2 fixed (LF, CRLF); the blocks land under `delegate`, `async`, and `async`, as the changed prose says.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed, 0 failed.

## Output questions

_None._ The rule page now states the anchor of maintainer answer 2.

## Internal choices

- The `Why:` of FMT-INDENT-031 (`sdd/specs/formatter/indentation.md`) says "Aligning its block with its own first token", which has the same inaccuracy behind `static`. It is older than this run, its normative sentence is right, and decision 1 treats the requirement as unchanged, so it is left as it is. Alternative: replace "its own first token" with "its anchor" in this run; that changes no behavior.

## Follow-up candidates

_None._
