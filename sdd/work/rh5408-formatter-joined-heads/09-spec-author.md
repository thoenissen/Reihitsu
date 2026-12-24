Role: spec author
Commit: 56f7038
Verdict: change doc written

Repair of findings 1 and 2 of 08, both in `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`. Both concern the change doc that thoenissen/Reihitsu#2120 and thoenissen/Reihitsu#2124 share. The prompt carried no intended fix beyond decision 20 of `00-lead.md`.

- Finding 1: new entry *The rule pages say what counts (maintainer)* under `Decisions`. It names the answers the texts of section 7 follow: 1A and 2A of batch 1 for RH5401 and RH5419, 5A for RH5408.
- Finding 2: FMT-BREAK-059 added to `Affected requirements`, in the group whose owner reference changed. The whole list was compared, section by section, with the requirements that differ between `origin/main`'s merge base and this commit: FMT-BREAK-059 was the only one missing, and no listed requirement is unchanged. SHARED-JOIN-002 differs only in the blank line in front of the new SHARED-JOIN-003 and is not listed.

## Changed requirements

_None._ No spec, rule page, or resource text changed.

## Examples for the tests

_None._

## Examples checked

_None._ No example changed. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.

## Output questions

_None._

## Internal choices

- The RH5408 page also names the modifiers, the type, and the name as parts of the line. Question 1 of 01 named only the pages of RH5401 and RH5419 for its option A, and decision 20 repeats that. The change doc says so and derives the sentence from the same answer, which reports the head in all three rules. The alternative is to leave the sentence out of the page, which would then not say why a wrapped head is reported.

## Follow-up candidates

_None._
