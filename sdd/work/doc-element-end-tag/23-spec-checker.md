Role: spec checker
Commit: 24a8170
Verdict: consistent

Scope: `git diff fa99e59 -- . ':(exclude)sdd/work'` (the repair). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. No new change doc is due; the accepted one names the FMT-DOC-019 exclusion in its bullet under *What*, in the same terms as the spec. The exclusion is decision 24 of the lead (rare class), so `Decisions` records no maintainer answer for it, and none is claimed.
2. Specs match the diff: ok, see note 1. Members 3 and 4 follow from "The line is read as it is laid out" in FMT-DOC-019; the wait in `BuildChanges` adds no behavior of its own. The excluded case was run with `scripts/format.sh` on a fixture outside the tree, after the code repair: the lines keep the attribute line's indentation, as the exclusion says, and a second run changes nothing.
3. IDs: ok. None added, retired, or renumbered.
4. Code owners: ok. No owner added, renamed, or removed (`HasTagSpanningLines` is a member of an existing owner).
5. User documentation: ok. The repair touches no rule page, rule, or code-fix output shown on one.
6. Open questions: ok. 18 has no output question; 18 to 22 have no follow-up candidate.
7. Coverage and consistency: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368". No new requirement.
8. Test tags: ok. The tags of the 9 new test methods match the tables of 19 and 21; 18 names no example for the tests. Run: `DocumentationMovedLineIndentationTests` 16 passed; RH8307 77 passed.
9. Leftovers: ok. `sdd/work/` holds this run only. The deletion of the deferred entry and the `register` entries are still the lead's at publishing.

## Notes for the lead (not findings)
1. `MaximumNormalizationRounds` and FMT-PIPE-004: as 20-implementer.md records, a chain of 70 joined elements with wrapped start tags, or 35 nested levels with one wait each, still needs a second run, which FMT-PIPE-004 does not allow for. The chain shape settled in one run before this repair. Decision 25 accepts the limit and does not name these sizes. I read this as a safety bound on an input nobody writes, not as something to write into a spec.
