Role: spec author
Commit: d6bda31
Verdict: spec written

Amends the draft from 769874b. It follows maintainer answer A (one judgment per variable) and decision row 7 in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Files:
- `sdd/specs/analyzer/RH2009.md`: changes RH2009-002 and RH2009-007.
- `sdd/changes/2026-11/rh2009-initializer-lambdas.md`: now `Status: Accepted`. Its per-variable decision is now recorded as the maintainer's answer A, with both sides of the boundary. The `Up`/`Down` case is added under *Unchanged*, and the summed-declaration reading is added under *Alternatives considered*.

No rule page or scoring-guide change. `documentation/cognitive-complexity.md` already says, since 769874b, that each field of a declaration with several variables is scored on its own. RH0001's wording and the rule title stay, per row 7.

## Changed requirements

- RH2009-002 — The members judged — changed (wording). The exception is now explicit in both sentences that the skeptic named:
  - It MUST NOT judge a member that RH2008-004 leaves out, "except by its initializer". RH2009-007 judges every field, property, and event that has an initializer, `{ get; } = …` included.
  - A property with an accessor list is not judged itself, "except a property with an initializer, which RH2009-007 judges by that initializer". Its accessor and initializer complexities are not summed.
  - No visible output changes.
- RH2009-007 — An initializer is judged like an expression body — changed:
  - The *One member per variable* bullet now states the answer: each variable gets its own score and its own diagnostic on its own identifier (RH2009-006), with no summing across the declaration. It names both sides of the boundary (`Handlers` gets 18 and is reported; `Up`/`Down` get 9 each and are not reported).
  - A new example, `Up`/`Down` without a `reihitsu.json`, is placed before the `Clamp`/`Sign` example. Its prose also states that two separate declarations are not reported.

## Examples for the tests

RH2009-007: all examples, including the new `Up`/`Down` example. RH2009-005 and RH2009-006 stay as they were in 02.

## Examples checked

- RH2009-007 `Up`/`Down`. The example block was extracted verbatim to `/tmp/claude-0/-home-user-Reihitsu/68db5b8d-7de0-566c-8612-90c10b5af296/scratchpad/fx4/updown/updown.cs`.
  - `scripts/compile-fixture.sh`: compiles.
  - Scratch runner (`.../scratchpad/runner/run.cs`) at limits 15 and 8: not reported today. That is unchanged, and it matches the example's "after".
- Equivalence check for the "after" scores. The same lambdas written as two expression-bodied properties are in `.../scratchpad/fx4/eq/eq.cs`.
  - It compiles.
  - At limit 15: not reported.
  - At limit 8: `Up` 9 and `Down` 9, each reported on its own name. This confirms 9 each and no summing.
- The other examples are unchanged since 02 and were checked there.
- `scripts/test.sh --project architecture`: 280 passed, 1 failed. The failure is `RequirementCoverageTests` ("RH2009-007: no test covers it"). It is expected until the test implementer tags RH2009-007, and it is the same as in 02.

## Output questions

_None._ The maintainer answered the per-variable question (A).

## Internal choices

- RH2009-002 wording: the exception is spelled out inline in both sentences, pointing to RH2009-007. The alternative was a separate sentence after the RH2008-004 reference; it was not chosen because it leaves the literal contradiction in place.
- The boundary is shown by one new example (`Up`/`Down`, not reported) against the existing `Handlers` example (reported). A duplicate `Handlers` block was not added. The "two separate declarations" side is stated in prose, not as a third block, because its output equals the `Up`/`Down` output.

## Follow-up candidates

_None_ beyond the Playground visualizer already in `00-lead.md`.
