# Lead — rh0001-duplicate-keys

- Issue: thoenissen/Reihitsu#1867 — RH0001: a setting written twice in one section of `reihitsu.json` (unconfirmed). Label `agent-filed`: premise and goals are proposals.
- Slug: `rh0001-duplicate-keys`
- Branch: `claude/gifted-meitner-1x2zli` (session-designated); draft PR thoenissen/Reihitsu#2042
- Lane: behavior-change. Reason: the issue asks whether RH0001 should report a key written twice in one section — a possible new diagnostic case (visible output) that no spec decides, plus a spec change to `sdd/specs/analyzer/RH0001.md`. The claim may be wider than the final diff (option B could end as specs + tests).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates.

## Issue summary

Premise (derived from reading `ConfigurationManager`, not run): a key written twice in one section is not reported by RH0001 and the later value replaces the earlier one. Question to the maintainer: A — report the second occurrence as an invalid setting; B — leave it, the later value wins silently, and the spec states that. Done when: the "before" is confirmed by a test, then the answer is written into the RH0001 spec and, for A, implemented with a covering test.

Issue comment (agent text under the maintainer account — a proposal, not a clarification): the parser already reads with `Utf8JsonReader`, so detecting a duplicate key per section would be cheap; the output question should be re-asked with that cost.

## Maintainer answers

- Batch 1 (shape question from 01-spec-author.md), answered `1A, 2A`:
  - 1A: report a name written twice in any object of the file — a setting repeated in a section and a section repeated at the root — on the second name, with "The '<section>.<setting>' setting appears more than once." / "The '<section>' section appears more than once." Neighbours as shown: unknown names keep their unknown diagnostics only, case-differing names are not repeats, repeated array entries are not reported, JSON-escaped spellings of the same name are repeats.
  - 2A: the repeated occurrence is ignored as a whole (its value is not checked); the first occurrence takes effect.

- Batch 2 (questions (a)-(d) of 04-spec-author.md, asked as 1-4), answered `1a 2a 3a 4a`:
  - (a) A: reserved `copyright.fileName` written twice keeps the reserved diagnostic at each occurrence; no "appears more than once".
  - (b) A: a name repeated inside an unknown section, a wrong-typed value, or an array entry is not reported.
  - (c) A: a section written a second time is ignored as a whole — only the section repeat is reported; nothing inside it is reported or takes effect.
  - (d) A: the first occurrence takes effect even when invalid; a later valid one is ignored (defaults apply, RH4009 has no list, `copyrightText` also gets "is required and must not be empty").

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Keep the issue's separate "before" characterization test? | Drop it; the new RH0001-008/009 tests fail on `main` and the premise was confirmed by running the probes | `agent-filed` goal made redundant by the evidence | No visible output: it only removes a test | — |
| 2 | skeptic | RH0001-002 ("all problems reported") vs RH0001-009 (later section not validated) | Spec author names RH0001-009 as the exception in its wording | Two requirements must not contradict each other | Spec wording only; the output is the one asked as question (c) | f027e01 |
| 5 | batch 2 | Accept the change doc | Accepted after the skeptic and amendment; spec author sets `Status: Accepted` and records batch 2 in `Decisions` | lead.md section 4 | Answers recorded | f027e01 |
| 3 | skeptic | Change doc lists RH8402 effects only for copyright inputs, misses three 2A consequences | Spec author completes the change doc's visible output changes; they go into the batch before the test implementer | A change doc lists every visible output change | Not decided here: the new entries are asked in the batch | f027e01 |
| 4 | skeptic | Lone UTF-16 surrogate escape crashes `GetConfiguration` (AD0001) | Follow-up candidate, not an adjacent fix | Its fix puts a visible output in question (which diagnostic replaces the crash) and is outside the issue's class | — | — |

## Follow-up candidates

- A lone UTF-16 surrogate escape in `reihitsu.json` (e.g. `"x\uD800"`) makes `GetString()` throw `InvalidOperationException`, which `GetConfiguration` does not catch: RH0001, RH2008, RH4009, RH8402 fail with AD0001. Carries the skeptic's output question (recommended: report invalid JSON syntax at the escape). Source: `03-skeptic.md`.

## Audited SHA

577ec2f770452186f9c37f90199a43b9e230b970 (audit pass, no findings; base 2857c20)

## Open worklist / next step

- Next: continue spec author with the answers for the full draft (02), then skeptic.

- 01 spec author: shape question (two output questions: what is reported; which occurrence takes effect). Premise confirmed by running. Asked as the first batch; waiting for the maintainer.
- 02 spec author: spec written (57e776c): RH0001-008, RH0001-009, SHARED-LIMIT-001 changed, change doc Draft, rule page. Open output questions for the batch before the test implementer: (a) `copyright.fileName` repeated; (b) repeated name inside a non-section value; (c) 2A applied to a repeated section (unknown setting inside the second section no longer reported; `"design": 1` repeat reports only the repeat) — the answer named only settings, so this is asked, not read. Next: skeptic (03).
- 03 skeptic: proceed (06a00c8). Decisions 1-4. Next: spec author amendment (04) for decisions 2-3, then the batch before the test implementer: (a), (b), (c) with the boundary neighbour, plus every change-doc visible output change not covered by 1A/2A.
- 04 spec author: amended (599431a). Batch 2 asked: questions (a)-(d) from 04-spec-author.md, numbered 1-4 in chat. Waiting for the maintainer.
- Batch 2 answered 1a 2a 3a 4a. Next: spec author (05) records answers in change doc Decisions + Status Accepted; then test implementer (06).
- 05 spec author: answers recorded, change doc Accepted (f027e01). Next: test implementer (06).
- 06 test implementer: tests written (abc2ec7), 48 fail on main as predicted. Next: implementer (07).
- 07 implementer: tests pass (0192da2, handover 69dff75). Two RH2008 warnings in ConfigurationManager for the cleaner. Next: cleaner (08).
- 08 cleaner: clean (aea7c07), Release 0 warnings. Next: spec checker (09).
- 09 spec checker: consistent (095359f). Next: before auditor (merge main, build), auditor (10).
- 10 auditor: pass, no findings (40892be). Hints only, not routed. Next: validator (11), then issue manager for the follow-up candidate, note, publish.
- 12 issue manager: follow-up filed as thoenissen/Reihitsu#2048 (14d2c68). Waiting for validator (11).
