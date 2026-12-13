Role: implementer
Commit: see the commit that adds this file (parent 934e149)
Verdict: tests pass

Text repair of the auditor's findings 1–4 (`05-auditor.md`) and its hint on dropped versus registered rare candidates, per decision 8 in `00-lead.md`. Markdown only; no C# file, no test. Inputs: `00-lead.md`, `02-implementer.md`, `05-auditor.md`, and the owner files named below. My prompt carried no intended fix beyond the auditor's suggestions; I re-derived each edit from the owning file.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/lead.md` | Routing row "an output question about a case within the run's issues": the "decided instead" sentence now points at `maintainer.md`, *What reaches the maintainer* (a question it does not put in question), instead of naming only the answered pattern. *Never* bullet: "decide yourself an output question that `maintainer.md`, *What reaches the maintainer*, puts in question". Section 5: the rare-shape take-out applies "before you ask an output question — in a batch or at once", so the at-once routes (escalation 1, the auditor's "undecided visible output" row) are covered too; "left in the batch" became "left in a batch" | Finding 1 (and the at-once member of its class, see below) |
| `squad/lead.md` | *Follow-ups*: the drop now covers a candidate "whose only remedy is to make code within the scope of *Special cases do not grow the source* handle a rare input class that the section refuses"; a candidate that reports or questions what the code does with a rare shape today is not dropped, the filter decides it | Hint (dropped vs registered) |
| `squad/deferred/README.md` | Intro: a candidate the lead drops (`lead.md`, *Follow-ups*) is not kept here (pointer only). Rule title "Nothing is dropped without the maintainer" → "No entry is dropped without the maintainer", so it no longer contradicts the lead's drop | Hint |
| `sdd/changes/2026-12/squad-deferred-register.md` | The two "nothing is dropped without the maintainer" phrases now say "no entry is dropped", matching the register README | Hint (record correction of this run's change doc) |
| `squad/roles/issue-manager.md` | Step 1: "a cleanup that `findings.md`, *Architecture findings*, sends to the register" replaces "a cleanup with no defect", so process, script, and tooling cleanups are filed. *Required reads* adds *Cleanups are not follow-up issues* in `findings.md`, which step 1 now applies | Finding 2 |
| `.claude/commands/coordinator.md` | *Placement*: "a cleanup that `squad/findings.md`, *Architecture findings*, sends there" | Finding 2 |
| `squad/lanes.md` | The issue manager runs "when `lead.md`, *Follow-ups*, gives it candidates" — pointer, no restated trigger | Finding 3 |
| `squad/maintainer.md` | *Rare shapes are the lead's*: the restated filter conditions are dropped; the link to *Follow-up filter* stays | Finding 4 |
| `squad/README.md` | *Rules for every role*: the restated facts after the *Follow-up filter* link are dropped | Finding 4 |

## Policy owners
- Who decides an output question: `rg -n "answered pattern covers|decide an output question" squad` — owner `squad/maintainer.md`, *What reaches the maintainer*; `lead.md` routing row, *Never*, and section 5 now point at it.
- Cleanup rule: `rg -n "a cleanup" squad .claude sdd/policy.md` — owner `squad/findings.md`, *Cleanups are not follow-up issues*; issue manager and coordinator now qualify the cleanup by it.
- Follow-up filter: `rg -n "no corpus hit|damages no user code"` outside `sdd/work`, notes, and changes — only `sdd/policy.md`, *Follow-up filter*.
- Issue-manager trigger: `lead.md` §8 step 3 and *Follow-ups*, `issue-manager.md` *When you run*; `lanes.md` now points.
- Drop vs register: `lead.md` *Follow-ups* owns the drop; `squad/deferred/README.md` points at it. `sdd/changes/2026-11/*` mention the older drop rule as history and stay unchanged.

## Production diff size
No change under `src`. Delta of this round: 8 Markdown files, 14 insertions, 13 deletions.

## Deleted special cases
_N/A._

## Tests run
- `scripts/verify-text-only.sh --base c1e0b57 --head worktree`: `TEXT-ONLY PROOF: PASS — base=c1e0b57 head=worktree — 10 changed file(s) (10 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` (the 10 include `00-lead.md` and `05-auditor.md` committed since c1e0b57).
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~SquadDeferredReferenceTests|FullyQualifiedName~SquadNoteReferenceTests"`: Passed 27, Failed 0 (new links resolve; no entry or note referenced).

## Disputed tests or scope
- **Beyond the listed members of finding 1:** section 5's rare-shape take-out said "before you send a batch", which left the at-once routes (escalation 1, and the routing row "Auditor: undecided visible output — an output question, asked at once") able to send a rare-shape question to the maintainer. I widened the sentence to every output question asked. Revert that one sentence if the lead prefers the narrower repair.
- **Change-doc wording:** I edited this run's own change doc (two phrases) to match the renamed register rule; it is a record correction, text only.
- Not done: the auditor's other hints (register README lane class; `rg` the register for a deleted slug on promotion) were not on the worklist.

## Architecture findings
_None._

## Follow-up candidates
_None._
