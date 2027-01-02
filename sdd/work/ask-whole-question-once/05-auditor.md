Role: auditor
Commit: a3ff171abdb419ef86caa92ce37fb80934802d12
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit of `git diff origin/main...HEAD`. Head a3ff171abdb419ef86caa92ce37fb80934802d12; base c5c7e88dc13f3b114d14ecad8ff763617ea8f77d, which is `refs/heads/main` on the remote and merged. Every changed path is Markdown: `squad/**`, `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/README.md`, `sdd/templates/follow-up-issue.md`, two `.claude/commands/` files, one new change doc, and the run's working folder. The diff is what the handovers describe. `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Points 1 to 7 of the issue are all addressed; the departures (decisions 2, 5, 6, 8 in `00-lead.md`) are recorded in the change doc.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `squad/maintainer.md`: line 16 (definition of "in question"), line 29 (the standing offer resolves a question), escalation 3 (line 52); `squad/lead.md` line 99; `squad/findings.md` line 11 | FC-001, FC-016 | – | PR-introduced | The change makes an accepted standing offer one of the ways an output question is resolved, and defines "in question" as not resolved in any such way. After the acceptance no output question the offer covers is therefore in question, and every rule that uses "in question" as its condition flips. Two members then give a wrong result. (a) Escalation 3 applies only when the lead cannot drop the goals "without putting a visible output in question". Case: the spec author hands over a shape question, the maintainer answers it with `Rest: as recommended`, and the skeptic's full run ends in `do not make the change` for a goal that changes output. Nothing is in question, so `lead.md` line 99 has the lead drop the issue alone, while the offer's text promises "I still ask about … an issue that should not be implemented". (b) *Scope* lets an adjacent fix join the run when "it puts no visible output in question". After the acceptance, an adjacent fix that changes output meets the condition; on `main` it becomes a follow-up candidate. The offer's text does not name that reach. Members that hold, since the lead deciding is the intended result: a changed goal (`squad/README.md` line 69, `lead.md` line 100), a wrong test or spec (`lead.md` line 103, `implementer.md` line 42), repairs (`lead.md` line 157, `repairs.md` line 3), a structural change (`findings.md` line 33). Declaring a shape unsupported holds too, because the offer does not cover it. | Let the offer decide who answers a question, not whether an output is in question; or word escalation 3 and the *Scope* condition on a change of visible output that no requirement and no answer of the maintainer decides |
| 2 | medium | `sdd/asking-the-maintainer.md`, example of *A batch asks the whole question at once* (lines 90 to 97) | – (check 1 and 7: a statement about the code that does not hold) | – | PR-introduced | The example is the only pattern of the new form, and two of its four rows state an output of `main` that the code does not give. Row 4, `int Get() => _value; // c`, is given as "fixed, comment kept" and as the boundary of the class; `scripts/apply-fix.sh RH3202` reports `no-fix-offered` under LF and CRLF, so the boundary is not where the example puts it. Row 3, an `#if` in place of the comment behind `=>`, is given as "no fix offered"; the method is not reported at all (`no-diagnostic`, as SHARED-BODY-001 states for a directive between `=>` and the expression). Rows 1 and 2 hold. Row 3 also breaks item 3 of the same section: its input spans lines, yet no code block shows it below the table. | Take the rows from a run of the fix, with a boundary row that is really fixed (`int Get() => _value;`, or a comment on a line of its own behind the method), and show row 3 below the table or replace it |
| 3 | low | `squad/findings.md` line 14 | FC-015 | – | PR-introduced | "a shape to be declared in a change of its own becomes a follow-up that carries the answer" is the wording the change replaced in `squad/lead.md`, *Follow-ups* ("It reports the answer, and the run that takes it still asks escalation 10"). The two places now differ on what the follow-up's answer is worth, and `findings.md` still reads as if it were settled, against *Issue intake*. | Bring the clause in line, or point to *Follow-ups* |
| 4 | low | `squad/maintainer.md`, *The standing offer*: the offer's text and *What it covers* | FC-002 | – | PR-introduced | Escalation 10 is asked in the same message as the output questions, and the offer stands at the end of that message. For an escalation 10 the answer leaves unnamed (`1A. Rest: as recommended`), the text says both that the lead takes its recommendation for "every question this message leaves unanswered" and that it "still ask[s] about … declaring a shape unsupported". The bullet decides the first reading ("every question of that message the answer does not name"), but the maintainer sees only the quoted text, and the recommended option there is usually to refuse whole files. | Say in the quoted text which of the two holds for this message, and that the last sentence is about later questions, if that is meant |
| 5 | low | `squad/maintainer.md`, offer text ("whose goal already holds, or whose goal contradicts an accepted change doc"); `squad/lead.md` line 53 ("Under an accepted standing offer, you do not ask the three close questions above … no role works on the issue") | – (check 7: a case the rule names cannot occur) | – | PR-introduced | The three close questions come from the intake check alone (escalation 4, `lead.md` section 3), which runs once, before the lane is picked and before any role. The offer is made at the end of a batch of output questions, which needs a role's handover, and holds for one run. So no run following the playbook reaches these questions with an accepted offer. The offer text, which the maintainer has to read whole, lists two cases it can never cover, and section 3 carries a dead branch. The two cases of the test implementer (not reproduced, no concrete scenario) can occur and hold. | Drop the two cases from the offer, and the sentence from section 3, or name how the offer can be accepted before the intake check |
| 6 | low | `squad/maintainer.md`, *It closes no issue*; `squad/lead.md`, *Not reproduced* (line 116) | FC-002 | – | PR-introduced | *Not reproduced* has three options: request the evidence from the author, accept and close, continue anyway. Under an accepted offer the lead takes its own recommendation, but only the recommendation to close is given a result. What the run does when the lead recommends to request the evidence is not stated: it can neither wait for an answer nor write to the issue. | State the result for that option as well, for example the same as for a recommended close, with the evidence named in the PR |
| 7 | low | `sdd/README.md` line 110 (*Change docs*, `Status`) | – (a reference that points at the wrong text) | – | PR-introduced | "decided as the bullet above states": the bullet above is the one on the `Header`; the one that is meant, on `Visible output changes`, stands two bullets up. | Name the bullet: "as the bullet on `Visible output changes` states" |

Findings 1 and 4 to 6 change what agents do, so the verdict is not `pass, text cleanup`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is a visible output in question? | `maintainer.md` line 16: everything *Ask unless an example decides it* names, the offer included | Escalation 3, `findings.md` *Scope*, and the other users listed in finding 1 | No, for two of them | finding 1 |
| Does the offer cover a question? | `maintainer.md`, *What it covers*: 4, 6, 9, 11 and output questions | The offer's text; `lead.md` sections 3, 4, 5, 8, *Numbers*, *Never*; `policy.md` line 26 | Yes for the covered numbers; refusing a file (10) and withholding a fix (9) are kept apart everywhere | ok, except findings 4 to 6 |
| Is a shape question's table checked first? | `lanes.md`, `lead.md` sections 4 and 5, `maintainer.md`, `skeptic.md`, `spec-author.md`: a lane that runs the skeptic | The lane table: behavior change and tests run both roles; docs and wording run no skeptic | Yes | ok |
| When is a change doc `Accepted`? | `sdd/README.md`, *Change docs* | `spec-checker.md` check 1, `spec-author.md` step 1, `lead.md` line 91 | Yes | ok, except finding 7 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Weight of issue text and of `agent-filed` | `sdd/policy.md`, *Issue intake*; pointers in `squad/README.md`, `lead.md` line 17, `spec-author.md`, `skeptic.md`, `issue-manager.md`, `coordinator.md`, `follow-up-issue.md` | one owner; no place still calls goals binding. `findings.md` line 14 is finding 3 |
| When an output question is resolved; the sister rule | `squad/maintainer.md`, *Ask unless an example decides it* | one owner |
| The standing offer | `squad/maintainer.md`, *The standing offer* | one owner |
| The form of a batch | `sdd/asking-the-maintainer.md` | one owner |
| The table check | `squad/roles/skeptic.md` | one owner |

## Assertion adequacy
_N/A — the diff adds and changes no test._

## Failure classes dismissed
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046 — the diff holds no C#, script, or build file, so no guard, rewrite, fix, or formatter phase changes. No class matrix applies for the same reason.
- FC-003, FC-017, FC-032 to FC-035 — no test, fixture, or compiled result changes.
- FC-031 — no source comment changes.
- FC-037 — no text-only proof is claimed for the run; the lead asked for the full audit because of the two `.claude/commands/` files.

Checks 8 to 11: no `TODO`, no tracker number in source; no edit outside the scope of the issue; no visible output and no rule page changes; no production code. Every relative link and anchor in the changed files resolves (checked by script over all process Markdown files).

## Architecture findings
- Behind finding 3: `squad/findings.md`, *Scope*, and `squad/lead.md`, *Follow-ups*, both state what a follow-up carries for a shape the maintainer chose to declare in a change of its own. One rule in two places; the change updated one.

## Hints
- `squad/lead.md` line 128 says that every batch shows the whole class in one table; `sdd/asking-the-maintainer.md` exempts a question with only one case. The link settles it.
- The note form in `squad/notes/README.md` has no place for an accepted standing offer (`Kind` is an output question or an escalation number). A process review that measures the risk the change doc names cannot tell from a note which runs decided under the offer.

## Follow-up candidates
_None._
