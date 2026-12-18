Role: spec checker
Commit: 3edf347
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 06, the change doc, and the diff against `origin/main`.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/unused-usings-fail-every-build.md`, *What*, the "233 directives" sentence and the table's `Directives` column | The diff removes 251 `using` directive lines (implementer handover 05: 46/40/4/39/1/1/13/104/1/2 per project). The doc's 233 and its per-project column count IDE0005 diagnostics, one per run of adjacent directives. The column should be headed "Diagnostics" (or the sentence should say 233 diagnostics covering 251 directives). The file counts (202) match. Text-only fix. | spec author |

## Checked
1. Change doc: ok. The lane changes intended build behavior and adds a doc. It is `Accepted`, has no task list, and has a `Visible output changes` section ("None"), so no maintainer answer is needed.
2. Specs: finding 1. No spec is touched (`sdd/specs/` is not in the diff), and no requirement is affected ("none — process change").
3. IDs: ok. No requirement is added, and `requirement-ids.txt` is untouched.
4. Code owners: ok. No spec header is touched. The architecture project was not run, because the diff touches no spec.
5. User documentation: ok. No rule page is affected. `scripts/README.md` carries the paragraph that the change doc's *Severity* section calls for, and it is consistent with it.
6. Open questions: ok. The handovers raise no unresolved output question, and the lead's note lists none.
7. Coverage: ok. The diff does not touch `sdd/specs/`, so the architecture run is not required. `lane-check.sh behavior-change` returns "confirmed". The build-configuration tests exist in `BuildConfigurationTests.cs`, and the implementer's run shows 14 passed.
8. Tags: ok. The change has no requirement, so no test needs `[Requirement]`, and 04 says so.
9. Leftovers: ok. The only `sdd/work/` directory is this run's, which the lead deletes before publishing.

## Follow-up candidates
_None._
