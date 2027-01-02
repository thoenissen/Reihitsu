Role: implementer
Commit: 39f0865 (the base of this repair; the repair is the commit that holds this handover)
Verdict: tests pass

Repair round 2: findings 1 to 7, the architecture finding, and both hints of `05-auditor.md`, as decisions 12 to 17 settle them. The prompt carried no intended fix or hoped-for verdict beyond those decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| squad/maintainer.md, *What reaches the maintainer* (definition of "in question", *Ask unless an example decides it*, the paragraph on the auditor) | The offer is no longer a way to resolve a question; an output it covers stays in question. A new term, **decided**, is a question that is resolved, or that the offer covers and the lead has decided on its recommendation. Escalation 3 and `findings.md`, *Scope*, need no change of their own: both use "in question", which the offer no longer changes | finding 1 |
| squad/lead.md, section 5 (batch before the tests; what is taken out of a batch), *Never* | Use "decided", or name the offer next to "resolved" | finding 1 |
| sdd/README.md, *Change docs* (`Visible output changes`), *Open questions*; squad/roles/spec-author.md (*Job*, step 1; question within the run's issues); squad/roles/spec-checker.md, check 6; squad/roles/auditor.md, check 10 | Same: these used "resolved" for what the offer also decides. Without this, the auditor would report every output decided under the offer as `undecided output` | finding 1 |
| sdd/asking-the-maintainer.md, *A batch asks the whole question at once* | New class "a comment next to the `=>`", five rows, every `main` output from a run (below). Each input and output that spans lines stands below the table; item 3 says so more exactly. The principle quoted in item 1 and the sample answer follow the new example | finding 2 |
| squad/findings.md, *Scope* | Links to `lead.md`, *Follow-ups*, which alone states what the follow-up carries | finding 3, architecture finding |
| squad/maintainer.md, the offer's text and *What it covers* | The exceptions hold "in this message and later". The bullet states it for all of escalations 2, 3, 5, 7, and 10, since any of them can stand in the same message | finding 4 |
| squad/maintainer.md, the offer's text and *What it covers*; squad/lead.md, section 3 | The two intake cases and the dead sentence are gone; the bullet says why the close questions are not covered | finding 5 |
| squad/maintainer.md, the offer's text and *It closes no issue and waits for no evidence*; squad/lead.md, *Not reproduced* and section 8, step 6 | The result of a recommendation to request evidence. A run with nothing to publish names the evidence in its final message, as for a recommended close | finding 6 |
| sdd/README.md, *Change docs*, `Status` | Names the bullet on `Visible output changes` | finding 7 |
| squad/lead.md, section 5; squad/roles/skeptic.md, question 13 and its handover section; squad/roles/spec-author.md, question within the run's issues | Point to the form, which says which question needs no table. The two role files had the same gap as `lead.md` | hint 1 |
| squad/notes/README.md, *Form*; .claude/commands/process-review.md, the figures per run | A `Standing offer` line below the question table; the review reads it | hint 2 |
| sdd/changes/2027-01/squad-asks-the-whole-question-once.md | *What* follows the above; new decisions *The standing offer replaces the stop, not the question* and *The standing offer does not cover the intake check*; the evidence case under *The standing offer closes no issue* | findings 1, 2, 4, 5, 6, hints 1 and 2 |
| squad/maintainer.md, *Decisions taken* | For a question decided under the standing offer, the column `Why nothing visible is in question` holds `standing offer` | finding 1 of `07-spec-checker.md` |

The last row is the correction after `07-spec-checker.md`, on top of bacfab3. The answered-pattern rows of the same table do not have the gap: the maintainer's answer covers such a case, so its output is not in question by the definition in *What reaches the maintainer*, and that answer is the reason the column holds.

## The table example against `main`
No path under `src` differs from `origin/main`, so the working tree gives the outputs of `main`. Each fixture was `internal class C { private int _value; … }` with the row's input as its method, in a temporary directory outside the repository, deleted afterwards. Command: `scripts/apply-fix.sh RH3202 <directory>`. LF and CRLF gave the same result.

| Row | Method in the fixture (`⏎` is a line break) | Result |
|---|---|---|
| 1 | `int Get() => /* c */ _value;` | `no-fix-offered` |
| 2 | `int Get() /* c */ => _value;` | `no-fix-offered` |
| 3 | `int Get() => // c⏎_value;` | `no-fix-offered` |
| 4 | `int Get() // c⏎=> _value;` | `no-fix-offered` |
| 5 | `// c⏎int Get() => _value;` | `fixed (1 action(s), 1 iteration(s))`: the comment stays, `int Get()⏎{⏎return _value;⏎}` |
| completeness line | `/** c */` and `/// c` on each side of the `=>` (four fixtures) | `no-fix-offered` |

`CODE-FIX RUN: 9 fixture(s) x 2 endings — 2 fixed, 16 no-fix-offered, 0 no-diagnostic, …`

The outputs under option B are a proposal in the example, which no code produces.

## Policy owners
Searched with `rg` in squad/, sdd/, .claude/commands/, .claude/agents/, AGENTS.md, and CLAUDE.md, without notes, earlier change docs, and specs, for `in question`, `standing offer`, `resolve`, `decided`, `Follow-ups`, `change of its own`, `evidence`, `table`, and `above`/`below` in the lines this change adds:
- when an output is in question, a question is resolved, or a question is decided: squad/maintainer.md, *What reaches the maintainer*
- what the offer covers and what it does to an issue: squad/maintainer.md, *The standing offer*
- what a follow-up about an unsupported shape carries: squad/lead.md, *Follow-ups*
- which question needs a table: sdd/asking-the-maintainer.md, *A batch asks the whole question at once*

## Production diff size
None; no path under src changes.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 375, Skipped: 0, Total: 375.
- After the correction, `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 375, Skipped: 0, Total: 375.
- `scripts/lane-check.sh tooling --head worktree`: LANE CHECK: confirmed — claimed tooling, diff needs tooling
- Every relative link and anchor in the changed files resolves (script).

## Disputed tests or scope
_None._ `.claude/commands/process-review.md` is a path the run had not changed yet: one clause, so that the line in the note form is read.

## Architecture findings
_None._

## Follow-up candidates
_None._
