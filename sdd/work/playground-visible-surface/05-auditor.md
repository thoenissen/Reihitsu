Role: auditor
Commit: 2e6db0240bbfcec724468441ca5c3e0b09113c06
Verdict: findings

## Scope
Full audit. Head 2e6db02 (checked out, clean tree); base `origin/main` c20d397cb3fdd79185fb73ca0b17ef0b1540c224, confirmed by `git ls-remote origin refs/heads/main` and merged into the head (`git merge-base --is-ancestor`). The diff against the base is the six process files the handovers name (`squad/maintainer.md`, `squad/roles/auditor.md`, `squad/roles/spec-author.md`, `sdd/asking-the-maintainer.md`, `sdd/README.md`, `sdd/templates/change.md`) plus `sdd/work/playground-visible-surface/`; nothing under `src/` or `tests/`. It matches `01-implementer.md` and `03-implementer.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The verdict is `findings`, not `pass, text cleanup`: the finding concerns the rule text that is this run's whole deliverable and an unmet "Done when" item of thoenissen/Reihitsu#2217. The cleanup route (`squad/lead.md`, section 7) has no second audit, and `verify-text-only.sh` proves nothing about Markdown, so the repaired rule would go unchecked.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `squad/maintainer.md:10` | FC-002, FC-015 | – | same requirement | The new entry closes the Playground surface to a list: "what it shows for an input: the formatted output, the highlighting, the error marks, and the messages". The sibling entries use the same "— <list>" form to bound their surface (CLI: "options, exit codes, and messages"), so this list reads as complete. Under it, a change to the page outside those four items is internal, and the lead decides it under *Decisions taken*. That includes the issue's own example: a run that disables the "Format" button or shows a busy indicator while Format runs. The issue's "Done when" asks that "a change to what the page shows is an output question". Class: the user-visible behavior `sdd/specs/playground/playground.md` specifies, requirement by requirement. **Fail** (outside the four items): the page text above the editors (PLAY-001); the layout and controls, i.e. panes, "Format" button, read-only output, spell checking (PLAY-002); the example shown on load (PLAY-003); when the output changes (PLAY-004); the footer version and header link (PLAY-007); no wrapping, horizontal scroll, and the output pane's tab stop (PLAY-012); the issue's busy indicator or disabled button, which no requirement covers yet. **Hold**: formatted output (PLAY-003 output, PLAY-005); highlighting (PLAY-010, PLAY-011); messages (PLAY-006, PLAY-008, PLAY-009, PLAY-013, PLAY-015); error marks (PLAY-014). The five repetitions name only "the Playground page" without the narrowing, so the rule's owner is narrower than every copy of it. A change doc written from `sdd/README.md:104` would list a disabled button as a visible output change, while `squad/maintainer.md` makes it internal. `01-implementer.md` says the four items "follow the visible behavior playground.md specifies", but the spec specifies the failing members too. No row of `00-lead.md` *Decisions taken* records the narrowing. | Name the page as a whole in the owner, so every member above is in question. For example, "the Playground page — what it shows and how it responds: its text, controls, and layout, the formatted output, the highlighting, the error marks, and the messages", optionally excluding what the spec's *Non-goals* leave out (styling, the framework's loading and error screens). Or drop the qualifier. The owner re-derives the wording. Keep the repetitions consistent with it. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a change to the Playground page a visible output, so it is in question? | `squad/maintainer.md:10`: four items, what is shown "for an input" | `sdd/README.md:104`, `sdd/templates/change.md:20`, `sdd/asking-the-maintainer.md:33`, `squad/roles/spec-author.md:39`, `squad/roles/auditor.md:41`: "the Playground page", unqualified. Also the scope statement of `sdd/specs/playground/playground.md`: "what it shows, when it formats, and what it does with input it cannot format" | No. The owner leaves out the controls, layout, page text, version, trigger, and wrapping, which the counterparts and the spec include | Finding #1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The list of visible surfaces (what reaches the maintainer) | Owner `squad/maintainer.md:3-10`. Repetitions: `squad/roles/auditor.md:41`, `squad/roles/spec-author.md:39`, `sdd/asking-the-maintainer.md:33`, `sdd/README.md:104`, `sdd/templates/change.md:20`. Search: `rg -i "CLI behavio\|end user sees\|visible surface\|visible output\|code-fix result"` over the tree, without `sdd/work`, `sdd/changes`, `squad/notes`, `sdd/specs`, plus `--hidden` over `.claude` and `.github` (hits there only in the issue templates' option list, not the list). Every other hit names one surface or says "what an end user sees" without a list | Every repetition names the page, so FC-016 holds. The owner and the repetitions differ in the page's scope: finding #1. The list is still stated six times; see *Architecture findings* |

## Assertion adequacy
_N/A — the diff adds or changes no test. The changed files are process Markdown that no test reads, and no link target changed._

## Failure classes dismissed
- FC-001, FC-003, FC-044: no code predicate or guard changed. The decision rule in the text was traced as a guard instead (*Guard scope*), which is finding #1 (FC-002).
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046: no C# file, formatter phase, analyzer, code fix, precheck, or analyzer-path helper changed (`git diff --stat origin/main...HEAD` lists only Markdown under `squad/` and `sdd/`), and all class matrices for code changes are out of reach.
- FC-016: checked. Every repetition of the list names the page, including the one the spec checker's finding 1 added (`squad/roles/spec-author.md:39`).
- FC-017, FC-033, FC-034, FC-035: no test added or changed.
- FC-031: no method changed. The prose around each edited sentence still describes the edited list: the paragraph after the list in `squad/maintainer.md` is surface-neutral, and check 10 in `squad/roles/auditor.md` stays consistent.
- FC-032: no compiled change, so no stale project result.
- FC-037: no `.cs` file changed, so no text-only proof is needed.

## Architecture findings
One rule stated in more than one place (`squad/findings.md`, *Architecture findings*, third cause). The decision "which surfaces are visible" is owned by `squad/maintainer.md` and restated as a list in five other files (see *Policy ownership*). It reaches this run twice:
- the first implementation missed one copy (`02-spec-checker.md`, finding 1);
- the owner's new entry has a different scope from the five copies (finding #1).

One structural option stays within the files the run already changes: the five copies point to `squad/maintainer.md`'s list instead of restating it. That change is small (five sentences) and adds no type. The lead decides between that change, a narrow fix of finding #1, or a follow-up.

## Hints
- The output-question form in `sdd/asking-the-maintainer.md` (*Output questions*, items 2 to 4) requires a `csharp` block for the input and for each option's *After*. `squad/roles/spec-author.md:39` and `squad/roles/skeptic.md:86` also ask for outputs "in C#". A change to the Playground page's controls or display, such as the issue's disabled button or busy indicator, has no C# input or output to show. The same gap already exists for CLI exit codes and options. The run makes the page an output-question surface but does not change the form, so the form has no shape for such a question. Not a finding of the run: the issue does not ask to change the form, and an asker can show the page state in plain text. It is a candidate for a follow-up.

## Follow-up candidates
- The output-question form and the "in C#" instructions in `squad/roles/spec-author.md:39` and `squad/roles/skeptic.md:86` give no shape for a visible output that is not C#: a Playground control or display state, a CLI exit code or option. Structural cause: none. It is a gap in one owner (`sdd/asking-the-maintainer.md`) that two role files repeat.
