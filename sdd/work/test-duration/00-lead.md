# 00-lead — test-duration

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2342 — analyze the Analyzer and Formatter test duration and move slow suites out of the default run where they fit |
| `agent-filed` | yes — goals, "Done when" items, and the proposed steps are proposals |
| Labels | maintenance, tests, agent-filed |
| Slug | `test-duration` |
| Branch | `claude/charming-turing-bkue2p` (designated by the session) |
| Draft PR | thoenissen/Reihitsu#2351 |
| Lane | tooling |

## Intake check

No script runs this issue's input: its goal is a test-run duration and the composition of the default test run, not a formatter output, a diagnostic, or a text. No intake check; recorded here as `sdd/lead.md` section 3 requires.

## Lane and reason

Tooling. The issue changes how the test suites run: the default test run's composition (`scripts/test.sh`, `scripts/README.md` *The default test run*, `Reihitsu.ArchitectureTests`), CI workflows under `.github/workflows/`, test project files, and shared test infrastructure under `tests/`. None of these is production code; the lane check classifies `.github/**`, `scripts/**`, and `*.csproj` as tooling and `tests/**` as test, which the tooling lane admits. No visible surface (`squad/maintainer.md`) is touched.

Roles: test implementer (the default-run selection has tests: `TestScriptProjectSelectionTests`), implementer, cleaner (C# and build files change), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).

## Maintainer's clarifications

None in the issue's comments. The issue body states that the maintainer named moving tests out of the default run into their own CI workflow (as `Reihitsu.SelfHosting.Test` was moved) explicitly as an option.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Order of the tooling lane: the issue's first step is a profile whose result decides what the run changes, and the test implementer cannot derive tests before that is known | The implementer runs first for a measurement pass only (profile, figures, and a recommendation; no change committed besides its handover); the lead then decides the run's goals, and the lane continues in its order from the test implementer | The tests depend on which suites move and what is shared; a measurement is not a test or a fix | Only test infrastructure and CI are concerned | — |

## Follow-up candidates

_None yet._

## Worklist

- [x] Claim, draft PR, `scripts/prepare.sh`
- [ ] Implementer: measurement pass → `01-implementer-profile.md`
- [ ] Lead: decide the run's goals from the profile
- [ ] Test implementer
- [ ] Implementer
- [ ] Cleaner
- [ ] Spec checker
- [ ] Auditor
- [ ] Validator
- [ ] Publish

## Next step

Spawn the implementer for the measurement pass.
