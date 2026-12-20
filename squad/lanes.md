# Lanes

The lead claims a lane at the start. The diff's paths decide whether the claim holds, not the lead's judgment: `scripts/lane-check.sh <lane>` classifies every changed path and names the narrowest lane that admits them. Every skipped role is recorded with its reason in the run's note, not in the PR.

| Lane | Spec author | Skeptic | Test impl. | Implementer | Cleaner | Spec checker | Auditor | Validator |
|---|---|---|---|---|---|---|---|---|
| Docs / text only (proven) | ✓ writes the text | – | – | – | – | ✓ | – | only if a compiled file changed |
| Wording | ✓ writes the texts | – | – | – | – | ✓ | – | ✓ |
| Specs and tests for existing behavior | ✓ writes the spec, when the run adds one | ✓ spec against the code | ✓ | – | ✓ | ✓ | – | ✓ |
| Bug fix | only for a clarification | ✓ premise check | ✓ reproduction | ✓ | ✓ | ✓ | ✓ | ✓ |
| Behavior change / new rule | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Tooling | – | – | ✓ when the tool has tests | ✓ | ✓ unless no C# or build file changed | ✓ | ✓ | ✓ |

Order: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. In the tooling lane the cleaner is skipped when the diff changes no C# file and no file the build reads — a project, solution, `.props`, `.targets`, or `.editorconfig` file — such as a diff of only Bash and Markdown: there is nothing to format or build. The validator runs the default test set, except on a diff that changes no compiled file — `scripts/verify-text-only.sh` passes and no C# file changed, so no file the build reads changed either — where it runs `scripts/test.sh --project architecture` instead, and the Analyzer project's self-hosting tests too when the diff touches a rule page or the analyzer package README, which those tests read ([`roles/validator.md`](roles/validator.md)); a C# change the proof passes as text still gets the default run, because trivia can fail the Release build; the implementer and the test implementer run focused tests only, so the validator's run is the run's one full run. In every lane, the issue manager runs once before the PR is published, when [`lead.md`](lead.md), *Follow-ups*, gives it candidates.

The lane check sorts every changed path into a category — change doc, text, wording, test, production, or tooling — by the table in [`scripts/README.md`](../scripts/README.md#the-lane-check), the one statement of which path belongs where and of the rules that turn the categories into a lane. A change doc is one the diff adds or deletes; an edit of an existing change doc is a record correction and counts as text, so it fits the docs lane, while a change doc a run writes is new and needs the behavior-change lane. In short:

- **Docs** — text alone.
- **Wording** — the resource files that hold the diagnostic titles and messages and the code-fix titles, besides text and a change doc, and no test path: a run that only changes what a diagnostic or a code fix says, and the rule pages and specs that repeat it. The spec author writes every path of the diff. When the run turns out to need a test — a new one, or an existing test that quotes a text the run changes — the diff needs a wider lane, which the lane check names, and the lead widens; the spec author has written the texts by then, and the test implementer updates or writes the tests.
- **Tests** — test paths, besides text and, without a change doc, wording. This is also the lane of a run that writes the spec of an existing rule: the spec's requirements need their covering tests in the same PR (`sdd/README.md`).
- **Bug fix** — production paths without a change doc.
- **Behavior change** — production paths with a change doc; a change doc without production or tooling paths, unless the lane check admits it to the wording lane; and a change doc next to wording and a test or tooling path. A claim of this lane without a change doc fails.
- **Tooling** — tooling paths, besides text, tests, and a change doc.

A claim may be wider than the diff — a bug that does not reproduce ends in the bug-fix lane with only a test. A `tests` or `bug-fix` claim also covers a wording diff, and since a wording diff may carry a change doc, such a claim can pass a diff that holds one; a change doc without a wording path still needs `behavior-change`. A narrower claim fails, and so does a diff no lane admits (an unclassified path, or production or wording next to tooling without a change doc). Lanes widen along two orders: docs → wording → tests → bug fix → behavior change, and docs → tests → tooling → behavior change. A docs-lane diff cannot add a requirement to an enforced spec, because the requirement needs a covering test; that run widens to tests.
