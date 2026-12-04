# Lead — rh0001-lone-surrogate

- Issue: thoenissen/Reihitsu#2048 — `agent-filed` (goals are proposals). Labels: bug, analyzer, agent-filed. Milestone 1.7.0.
- Slug: `rh0001-lone-surrogate`
- Branch: `claude/amazing-carson-hg759v` (session-designated). Draft PR: thoenissen/Reihitsu#2079.
- Lane: **behavior change**. Reason: the issue reports a crash (AD0001) but no spec decides the intended output; the run writes a new RH0001 requirement deciding whether and where RH0001 reports a lone surrogate escape, which is a visible diagnostic, so the change needs a change doc next to production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications: the issue has no comments.

## Maintainer answers

- Batch 1 (shape question, after 01-spec-author): 1A — a lone surrogate escape is reported by RH0001 as invalid JSON syntax, zero-length at the `\` of the first unpaired escape; rest of file not validated, other rules use defaults. 2A — this holds for a lone surrogate escape anywhere in the file, including text RH0001 does not otherwise read; a correctly paired escape stays valid.
- Batch 2 (before test implementer): A — a file holding both an unpaired escape and a syntax error is reported at the syntax error (today's output), whichever comes first.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Issue names four crashing analyzers; six crash (RH0001, RH2008, RH2009, RH2111, RH4009, RH8402) | Done-when covers all six; RH8402 code fix needs no change | 03-skeptic reproduced all six with AD0001 | Same RH0001 outcome per answer 1A/2A; other rules use defaults as for any malformed file | — |
| 2 | Skeptic | Spec/change-doc amendment: paired-escape examples decoded to raw characters, wrong column (spec line 330), "any mix of upper and lower case", root-string example, example with valid limit before the escape | Take all, including the optional limit example; fresh spec author (04) | 03-skeptic ran the bytes; README forbids decoded escapes | Corrects examples to the outputs answers 1A/2A already decide; escaped pair is valid on main and stays valid | — |
| 3 | Skeptic | Re-ask batch 1 because its paired-escape example was a raw character? | No: the answer's wording (unpaired escape, pair stays valid) is unambiguous | 03-skeptic | Escaped pair valid before and after | — |
| 4 | Implementer | New internal type `JsonSurrogateEscapeScanner` (split out so ConfigurationManager stays under RH2111's 500-line limit) | Keep it; not escalation 9, since it is the code of the issue's own fix (maintainer.md, item 9) | Production diff 2 files, +136/−3; no other consumers | Internal structure only | 937576e |

## Follow-up candidates

(none yet)

## Audited SHA

e7783e9e259579139ac37746809decc39f91ae77 (09-auditor: pass, base 293d967)

## Open worklist / next step

- 03-skeptic: output question (endorses the mixed-file question from 02, recommends A); amendment list → fresh spec author 04 (running).
- Batch 2 answered: A.
- 04-spec-author: amendment + batch 2 answer written, change doc Accepted (a11c45e). 05-test-implementer: tests written (568e85a), 45 new cases fail as predicted. 06-implementer: tests pass (937576e, 23ecf2b). 07-cleaner: clean (1f0fdd4; 0 files reformatted, Release 0 warnings, six classes 675/675 per its report). 08-spec-checker: consistent (5abbfd3). main not ahead; build green. 09-auditor: pass (12fd301). Next: validator (10), then publish (no follow-up candidates → no issue manager) (note skeptic's trap: C# "\uD800" literal is a real surrogate, not the JSON escape).
