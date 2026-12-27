# Run: region-name-tabs

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1083 (`agent-filed`: goals are proposals) |
| Slug | `region-name-tabs` |
| Branch / PR | `claude/vigilant-sagan-antak7` (designated by the session) / #2517 |
| Lane | `behavior-change` |
| Audited SHA | 7907435c4c2019784eee634dae60be5bc2108605 (pass, text cleanup) |
| Next step | validator (16) on the final tree; then the run note, the deferred register (no entry), publish #2517. Issues filed: #2521, #2522 |

**Lane reason.** The issue changes intended behavior of RH5601 (diagnostic and fix) and of the formatter. All roles of the lane run; none is skipped.

**Intake check** (on `main` at 2803b10, `scripts/apply-fix.sh RH5601` and `scripts/format.sh`, tab written `→`): the goal does not hold yet.

| Input | RH5601 and its fix today | Formatter today |
|---|---|---|
| `#region Na→me`, `#endregion // Na→me` | reported, four spaces | tab kept |
| `#pragma warning disable CS1591 // a→b` | reported, four spaces | tab kept |
| `#warning a→b` | reported, four spaces | tab kept |

FMT-CLEAN-003, which the issue names, is retired; FMT-TAB-002 states the rule today.

**Clarifications.** The issue text and its one comment are agent text that reports maintainer decisions of 2026-10-18; no comment is written by the maintainer directly. The comment reports that SHARED-FIX-003 needs no exception, because a fix may change text its own rule reports.

## Maintainer answers

Batch 1 (the shape questions of `01-spec-author.md`, whose option labels these are). The maintainer took the recommended option of each:

1. **1A** — RH5601 and its fix stay unchanged for a tab in the text of a `#region` or `#endregion`; the formatter writes the same four spaces. Covers every tab in that text, also in a branch the build does not compile and behind the `#endregion` of a region without a name.
2. **2A** — on any other directive, RH5601 reports only a tab between the directive's own words or in front of its comment. A tab in a comment, the message of `#warning`/`#error`, a quoted string, or the text of a pragma the compiler does not know is neither reported nor changed (complete list). The question also stated: a tab at the end of a comment or message follows the same option, so RH5601 no longer reports it, while RH5602 still reports it and the formatter still removes it. The formatter's output for these texts is unchanged.
3. **3A** — a tab RH5601 no longer reports withholds no other fix. The general-notes sentence becomes: "A tab inside a string, a comment, or the text of a preprocessor directive, such as the message of `#warning`, does not matter, except in the name of a region."


Batch 2 (the questions and option labels of `03-skeptic.md`). The maintainer took the recommended option of each:

1. **1A** — a tab directly behind `#:` or `#!` is reported and replaced with four spaces by the fix and the formatter alike; every other tab in the text of these two directives is neither reported nor changed and withholds no other fix. Complete list; also at the top of a file-based program, where the formatter skips the whole file as today. The formatter's output is unchanged.
2. **2A** — in a branch the build does not compile, the formatter replaces a tab in a region name also on a `#region`/`#endregion` line that is text of a string in the build that compiles the branch, like on every other region line. The maintainer was told that this changes the string's value in that build, and that the existing rewriting of such lines is filed as a bug of its own.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Exception to SHARED-FIX-003 for the region name | None | The fix changes only what its own rule reports | Spec wording only | – |
| 2 | Spec author | Text behind the `#endregion` of an unnamed region | Like a region name | Answer 1A | Answered by the maintainer | – |
| 3 | Spec author | RH5601 rule page | Unchanged, unless the full draft shows a sentence of it to be wrong | Proposed by the spec author | A changed page would be listed in the change doc and asked | – |
| 4 | Spec author | A tab in front of a `#warning` message or of skipped text; a tab in front of a `//` behind skipped text | The first stays reported, the second is not reported | Answer 2A: RH5601 reports exactly the tabs the formatter replaces | Covered by the answered pattern of 2A; listed in the PR | b727f2e |
| 5 | Skeptic | The five wording repairs of `03-skeptic.md` | All taken: restore the lost word in the FMT-TAB scope; a tab at the end of a region's text is replaced, stated once; RH5601-002 states the cause instead of a list; the RH5111-007 status note; the change doc's affected requirements | They remove contradictions between requirements | The skeptic checked that no output changes | – |
| 6 | Skeptic | Issue goals: the FMT-CLEAN-003 reference, the SHARED-FIX-003 exception, "one application" | FMT-TAB-002 instead; no exception; Fix All is the one application | The requirement is retired; decision 1; the fix reports one diagnostic per tab | No output differs | – |
| 7 | Spec author | Accept the change doc | Accepted | Each of its six visible output changes has an answer of batch 1 or 2 | All answered | 7c9921c |
| 8 | Implementer | Disputed test: the file-based-program rows of `RH5601UseTabsCorrectlyDirectiveTests` fail in the test library's suppression check | The test changes | The library writes a `#pragma` above `#!`, which cannot compile; the expected diagnostics are met | The asserted diagnostics stay | – |
| 9 | Implementer | Disputed test: two tests of `TabReplacementPhaseWholeFileTests` expect a kept tab in a region name | The test changes | FMT-TAB-002 on answer 1A of batch 1 | Answered | – |
| 10 | Implementer | A new public method in `Reihitsu.Core` | Kept | The analyzer side and the formatter need one owner of the decision; no new type | Internal API | 96eaf35 |
| 11 | Repair round 1 | Cleaner and spec checker at the same time instead of in order | Yes; the spec checker runs again if the cleaner changes a file | The repair adds four test attributes; the maintainer asked for independent slow steps to run in parallel | Process only | ae53ff8 |
| 12 | Audit | Issue manager at the same time as the comment cleanup | Yes | It touches neither the code nor the pull request | Process only | – |
| 13 | Validator | Split the default run by project into two parallel lanes, against `roles/validator.md` | Yes; same seven projects, same filters, full scope | The maintainer asked to split slow suites into independent parts and run them at the same time; two lanes fit 4 cores and 15 GB | Process only | – |

## Follow-up candidates

- **issue** (damages user code on `main`; `03-skeptic.md`): the formatter rewrites a `#region`/`#endregion` line in an uncompiled branch that is text of a string in the build that compiles it. The maintainer was told it is filed; it names the region-name tab as a further symptom after this change.
- **issue** (damages user code on `main`; `13-auditor.md`, *Follow-up candidate*): the formatter deletes the name of a `#region` that starts with `//`. A bug against SHARED-REGDESC-001, FMT-REGION-007, and FMT-REGION-008. Not taken into the run as an adjacent fix: found after the audit, and independent of the tab change.
