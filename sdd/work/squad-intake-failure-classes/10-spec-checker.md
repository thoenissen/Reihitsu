Role: spec checker
Commit: 477f2ae
Verdict: findings

The prompt carried no intended fix or hoped-for verdict. Diff checked: `git diff 41221ca HEAD -- . ':(exclude)sdd/work'` (10 files, process text only).

## thoenissen/Reihitsu#2157
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 / 2 | `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md`, bullet "Four failure-class matrices" | The repair rewords the catalog rows FC-045 and FC-046 in `squad/failure-classes.md`: FC-045 now covers every implicit conversion and the `null` literal, and FC-046 now reads "quadratically or worse ... or faster than the code it replaces". The change doc does not mention either edit. It names only the matrices and the *audits* origin line. Low severity: the rows follow from the matrix text the doc describes. | spec author |

Intake, close-question, and lane text (`lead.md` section 3, `maintainer.md` escalation 4, `github.md` close call, `test-implementer.md` *Inputs* and *The test matrix*) match the change doc.

## thoenissen/Reihitsu#2158
No finding. The four matrices (axes, triggers, required inputs, cell conditions), the FC-013 P11 link, the SHARED-ORDER-003/-004/-005/-006/-008/-011 references, and the *audits* origin all match the change doc. All six requirement IDs exist in `sdd/specs/shared/ordering-move-safety.md`.

## Whole run
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | see above | change doc | FC-045 and FC-046 row rewording is unlisted. | spec author |

## Checked
1. Change doc: required, since the intended process behavior changes. It has no task list, `Visible output changes` says None, and `Decisions` is present. Finding 1 only.
2. Specs: no `sdd/specs/` change in the diff. The `sdd/README.md` open-questions bullet is reordered only, and it agrees with `maintainer.md`.
3. IDs: ok. No requirement IDs were added, and no FC IDs were added, renumbered, or removed.
4. Code owners: ok. The diff touches no spec header.
5. User documentation: ok. No rule page is affected.
6. Open questions: ok. When an output question is resolved is stated once, in `squad/maintainer.md` (paragraph "An output question is **resolved** ..."). The spec checker's check 6 and the auditor's check 10 only point to it. The `maintainer.md` auditor sentence ("one of the three ways the paragraph above names") counts the same three conditions and adds no new rule. `lead.md` section 5, `lead.md` section 4's table, and `sdd/README.md` point to the answered-pattern paragraph, not to a second criterion. Cross-references resolve: `#what-reaches-the-maintainer`, `#output-questions`, `#the-formatter-may-do-more-than-the-analyzers-p11`, `github.md` *Calls*, `lead.md` sections 1, 3, 4, and 5, and `test-implementer.md` *Inputs*, *The reproduction*, and *The test matrix*. Escalation 4 wording agrees across `maintainer.md`, `lead.md`, and the change doc.
7. `scripts/test.sh --project architecture` (run even though the diff touches no `sdd/specs/`): `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. This covers the markdown link and squad-note reference tests.
8. Not applicable: the diff adds no tests.
9. Only this run's `sdd/work/` directory exists. Run-note check: `grep` finds no run note or note slug named outside `squad/notes/`. The only note is `2026-12-07-gh-api-route.md`, and nothing outside `squad/notes/` mentions it. The run's own slug appears only under `sdd/work/`, plus the architecture-test fixtures with synthetic names.
