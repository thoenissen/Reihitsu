Role: spec checker
Commit: HEAD of branch at the check (the commit adding this file follows 8b59ced)
Verdict: consistent

Repair round 1, after decision 21. My prompt carried no intended fix, suspected cause, or verdict; none was used. Read: `00-lead.md`, `18`-`20`, the diff `18bb8a7..HEAD` (specs, change doc, tests) and the specs.

## thoenissen/Reihitsu#2250

No change since the last check; FMT-BREAK-070/071 untouched. No findings.

## thoenissen/Reihitsu#2232

Finding 1 of 18 is repaired: RH5403-003 and RH3208-003 now name the refusal condition as a comment "in the gap directly in front of the anchor — no token between the comment and the anchor" and "whatever stands in front of the comment", which is the code's reading (`HasCommentInFrontOfLabelAnchor`). RH5403-003 gains the offered-side example `/* x */ c++; L: if (a) { c++; }` (braces under `L`, markup `{|RH5403:{|}` as the file's other examples); RH3208-003 names `/* x */ c++; L: int F() => 1;` in its paragraph; FMT-PIPE-041 and the change doc say "directly in front of". No requirement added or retired, no ID change, change doc stays `Accepted`, no visible output change added (the case keeps today's output). Both new tests (`FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel` for RH5403-003, `FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement` for RH3208-003) carry their requirement and match the 20 table.

## Whole run

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. ok — change doc still required and `Accepted`; `Visible output changes` and `Decisions` present; no new visible change.
2. ok — finding 1 of 18 repaired; specs match the diff; format followed.
3. ok — no ID added this round.
4. ok — `scripts/test.sh --no-install --project architecture`: `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331`.
5. ok — no rule page affected.
6. ok — no output question open; escalation 10 stays the lead's before publishing; follow-ups are in `00-lead.md`.
7. ok — result quoted above; every new active requirement has a covering `[Requirement]` test.
8. ok — new tests tagged per the 20 table; the spec author's examples (RH5403-003 new example, RH3208-003 `/* x */ c++; L: int F()`) each map to a tagged test.
9. ok — `sdd/work/` holds only this run's directory.
