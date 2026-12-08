Role: spec checker
Commit: 3d41b19
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. No spec covers the tooling, so checks 1 to 4, 7, and 8 have nothing to check against.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| none | | | | |

## Checked
1. Change doc: ok. The diff changes tooling, documentation, and squad text, with no intended behavior of a shipped surface. It needs no change doc and adds none.
2. Specs match the diff: ok. The diff touches nothing under `sdd/specs/`, and no spec states the tooling. `scripts/README.md` (table row, example line, `### Diagnostics only`, `### Implementation`) and the header of `scripts/apply-fix.sh` match the implemented option, output lines, summary line, status table, and 0/2 exit codes as the implementer and test implementer handovers state them. The README's code-fix-mode text stays true.
3. IDs: ok. No requirement was added, and `sdd/specs/requirement-ids.txt` is untouched.
4. Code owners: ok. No spec header is touched, and the diff changes no `sdd/specs/README.md` owner.
5. User documentation: ok. No rule page is affected. The squad text (`lead.md` sections 3 and 5, `skeptic.md`, `spec-author.md`, `issue-manager.md`) agrees with the README and names the same option.
6. Open questions: ok. There are no spec author or skeptic handovers. The handovers carry no open output question, and the follow-up candidates are none.
7. Requirements covered: not applicable. The diff does not touch `sdd/specs/`, so I did not run the architecture project. The implementer's and test implementer's handovers record that run as 282 passed.
8. Test tags: not applicable. The test implementer's table lists no requirement, since no spec covers the tooling, and the new tests carry no `[Requirement]` tag.
9. Nothing left behind: ok. `sdd/work/` holds only `apply-fix-diagnostics-mode`, this run's directory, which the lead deletes before publishing.
