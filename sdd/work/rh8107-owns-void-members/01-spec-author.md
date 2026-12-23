Role: spec author
Commit: e9b235273fc67938ed6b6bee709cd0b4cba20617
Verdict: change doc written; spec written

The draft of commit a3c50f0f was checked claim by claim against the issue, the decision comments on thoenissen/Reihitsu#1196 and thoenissen/Reihitsu#912, both analyzers, and the rulebook. It is kept with these corrections: the RH8106-003 example gains a `void` member with several elements, RH8106-003 states that its silence does not depend on whether RH8107 reports the element, and the change doc shows its first "before" as code and states the reach of the maintainer's answer.

## Changed requirements

- RH8106-001 — A `<returns>` element without text is reported — changed: limited to declarations that return a value; its coverage sentence no longer leaves `void` members open.
- RH8106-003 — A member that returns `void` is not reported — added.
- RH8107 — no requirement changes; RH8106 now lists RH8107-001 under `Uses`.
- Change doc: `sdd/changes/2026-12/rh8107-owns-void-members.md` (`Draft`).
- Rule page: `documentation/rules/RH8106.md`, one sentence of the description ("... that return a value").
- No diagnostic or code-fix text changes.

## Examples for the tests

- RH8106-003 (needs a covering test; no RH8106 test holds a `void` member today).
- The two inputs of the change doc, whose expected values name RH8106 and RH8107 together.

## Examples checked

Every example was extracted to its own file with the span markup removed; `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only RH8106` and `RH8107`, LF and CRLF alike.

- RH8106-001 (both blocks), RH8106-002 — compile; the RH8106 diagnostics are the marked spans.
- RH8106-003 — parsed only: `error CS9401: Unsafe or safe declaration modifiers may only appear if compiling with /unsafe` at `Allocate`, the only error; the test needs unsafe code allowed (`ApplyAllowUnsafeToTestProject`). Today RH8106 reports the two marked spans and also the four empty elements on `void` members, which is the change; RH8107 reports the first element of each of the four `void` members.
- Change doc, one element — compiles; both rules report 9:9-9:19, as "before" shows.
- Change doc, several elements — compiles; RH8107 reports the first element of `F` and `G`, RH8106 every empty one, as "before" shows. `scripts/apply-fix.sh RH8107` removes all four elements in 4 iterations, so the second element of each member is reported once the first is gone.
- "Every `void` member that loses an RH8106 diagnostic keeps an RH8107 diagnostic" — read in the code: both analyzers register the same node kinds, take the first documentation comment, and use the same top-level search; RH8107 reports its first match.
- `scripts/test.sh --project architecture` — 366 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH8106-003: no test covers it". It passes once a test is tagged `RH8106-003`.

## Output questions

_None open._ The change doc lists three visible changes. "RH8107 owns void members, RH8106 skips them" gives exactly one output for each:

- One empty element on a `void` member — the case the maintainer was shown.
- Several elements on a `void` member — not shown to the maintainer then. An empty element after the first has no diagnostic until the first is removed; today RH8106 reports it. The change doc holds the input, before, and after.
- The sentence on the RH8106 page.

## Internal choices

- The `void` exclusion is a requirement of its own (RH8106-003), because its reason differs from RH8106-001's; alternative: a qualifier inside RH8106-001.
- "Returns `void`" means the `void` keyword as return type, the boundary RH8107-001 and RH8107-002 already use; a pointer to `void` and `Task` stay with RH8106. Any other boundary leaves members to both rules or to neither.
- The RH8106 page says "that return a value" instead of naming RH8107 or an exception, in the wording of the RH8105 page. The RH8107 page is unchanged.

## Follow-up candidates

_None._ RH8107 reporting only the first of several `<returns>` elements is already asked in thoenissen/Reihitsu#1709 (open, milestone 1.11.0). Its option A would give the second element of the several-elements case an RH8107 diagnostic. This run does not depend on it.
