Role: spec checker
Commit: 3410a1f9632c
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok, as the lead's decision (`00-lead.md`, decision 4; `sdd/README.md`, *When in doubt*). SHARED-FIX-021 also withholds harmless fixes that `main` offers (RH6025, RH5601, RH5602, RH8204), which is more than SHARED-FIX-003 demands; it records the gap of a refusal for a rare class (`sdd/policy.md`, *Code-fix coverage*). The same sentence of the rulebook has the pull request state the reason, and the body of #2574 is still the placeholder.
2. Specs match the diff: ok. `StandsNextToSkippedText`, the renamed filter (registration and `CreateFixAllProvider`), and the partner look of RH7303 match SHARED-FIX-021; the casing Fix All, which does not ask, reports on tokens. The seven rule specs that list what withholds their fix name it; the other affected specs are covered by "applies in addition". The changed input of the RH3201-010 test agrees with both requirements.
3. IDs: ok. SHARED-FIX-021 is the next free number, sorted; `origin/main` does not hold it, and the branch is not behind.
4. Code owners: ok (`SpecConsistencyTests` is part of the run of check 7); no owner added, renamed, or removed.
5. User documentation: ok. No rule page changes; `general-notes.md` covers a diagnostic without a fix.
6. Open questions: ok. No output question; the follow-up candidates of `01-skeptic.md` and the cleanup are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. Every added test carries the tags of the table in `03-test-implementer.md`; SHARED-FIX-021 is tagged.
9. Nothing left behind: ok. `sdd/work/` holds this run only.

## Note, no finding

`02-spec-author.md`, *Region partner*, says that an RH7310 region with text between its directives is not reported. The analyzer counts neither skipped tokens nor their trivia as content, so it looks reported (read, not run). No spec text rests on the claim: the text then stands in the same trivia as the `#region`, which is the reported position, so the fix is withheld.
