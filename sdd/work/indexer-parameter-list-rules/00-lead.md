# Lead — RH5106 and RH5107 on an indexer's parameter list

- **Issue:** thoenissen/Reihitsu#1650 (`agent-filed`: its goals are proposals; its one comment is agent text too)
- **Slug:** `indexer-parameter-list-rules`; branch `claude/vigilant-cerf-ya2gw4`
- **Lane:** behavior change — the issue names an output question about two rules' diagnostics. Every role of the lane runs; none is skipped.

## Intake check

The goal does not hold on `main` (9d4b0ff). `scripts/apply-fix.sh --diagnostics-only`:

- `int this[int a⏎, int b] => a;` — RH5106, RH5107, RH5105, RH5108, RH5109 silent; RH5419 reports the whole indexer. The same list of a method is reported by RH5107.
- An indexer with an accessor list, `]` on its own line below the last parameter — RH5106 silent, no other of these rules reports it.

`scripts/format.sh` joins both lists onto one line (FMT-BREAK-058), so the issue's "Before" output is outdated, as its comment says. With `// first` behind the first comma, the formatter keeps one parameter per line and puts `]` behind the last parameter. A comment between a parameter and the comma behind it is unsupported syntax: the file is left unchanged.

The specs of RH5105, RH5106, RH5107, RH5108, and RH5109 name an indexer's list as a non-goal today. No change doc was found that records a maintainer decision about it.

## Maintainer answers

First batch (shape questions 1 to 4 of `01-spec-author.md`, same labels), asked and answered on 2026-12-24: 1A, 2A, 3A, 4A.

- 1A — RH5105 to RH5109 all check the parameter list of an indexer with accessors, as they do for a method; the fixes write the formatter's layout (one line). A list with one parameter per line and its commas last is not reported.
- 2A — An indexer with an expression body stays with RH5419 alone; the five rules do not report it.
- 3A — A list the formatter keeps on several lines is reported as for a method; no fix is offered when the list holds a comment, a directive, or disabled text.
- 4A — The RH5105 and RH5106 titles, messages, and code-fix titles say "parenthesis or bracket", as the table in question 4 gives them.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One change doc for all rules the answers name, or one per rule | One | They share one cause | Structure of the record only | 6c123b0 |
| 2 | Spec author | Where the shared decision stands | SHARED-JOIN-004 and SHARED-JOIN-005, referred to by the five specs | One statement instead of five copies | Spec ownership only | 6c123b0 |
| 3 | Spec author | Rule pages name indexers with accessors | Accepted as drafted | They describe what answers 1A, 3A, and 4A decided | Covered by those answers | 6c123b0 |
| 4 | Skeptic | S1 and S2: the rule pages and entry 4 of the change doc leave out the list that stays on several lines; the change doc leaves out the fix RH5105-005 withholds | Correct both, and accept the change doc with that amendment | The texts then match what the answers decided | Outputs decided by 1A and 3A; only their description changes | spec author's amendment |
| 5 | Skeptic | The issue's own example has an expression body, so RH5106 and RH5107 still do not report it | Keep `Closes`; state the difference in the PR | The issue asks a question, and it is answered | Decided by 2A | PR text |
| 6 | Skeptic | One shared check for which indexer lists the five rules check, or a copy per rule | One shared check | Five copies of one rule can drift apart | Structure only | implementer |
| 7 | Skeptic | Take the deferred cleanup `parameter-list-parent-policy-names-every-owner` into the run | Yes, as an adjacent fix; the lead deletes the register entry with the run's note | Small, in a component the run changes, and it changes no diagnostic; existing tests of RH5105 and RH5106 cover the owners | No diagnostic changes | implementer |
| 8 | Implementer | Two private formatter helpers moved unchanged to `Reihitsu.Core` (`SyntaxNodeUtilities.GetOpeningToken`, `GetClosingToken`), so the diff touches Core and `LineBreakListRewriter` | Accept, without a new Core test | The alternative is a second copy; the analyzer, code-fix, and formatter tests pin both list kinds (`squad/coverage-first.md`) | The formatter's code and output are unchanged | a4fb0be |
| 9 | Spec checker | Repair round 1: `Decisions` of the change doc leaves out that the fixes write the formatter's one-line layout (1A) | Spec author adds it, together with the merge of `main` (1ff316b) and its conflict in `line-breaks-lists-expressions.md` | Same requirement; one pass over the same files | Decided by 1A | spec author's commits |
| 10 | Audit | `main` moved to 62a9563 (RH5308) after the audit; it adds other methods to `SyntaxNodeUtilities.cs`, which this run also extends | Do not merge or audit again; rely on CI, which builds the pull request merged with `main` | No textual conflict; independent additions to one file, no shared spec or test | RH5308 and the five rules share no output | – |

## Follow-up candidates

None yet.

## Next step

Full audit passed on f2a1b7a405d3d0f2c7fe703d33a0467c280f0ae8 (12). Validator (`13-validator.md`), then section 8. Delete the register entry of decision 7 with the note. No issue manager: no follow-up candidate.
