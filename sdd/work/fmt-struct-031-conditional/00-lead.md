# Lead — fmt-struct-031-conditional

- Issue: thoenissen/Reihitsu#2239 — `agent-filed` (goals are proposals), labels `bug`, `formatter`.
- Branch: `claude/upbeat-meitner-p5mjag` (session-designated). Draft PR: thoenissen/Reihitsu#2262.
- Slug: `fmt-struct-031-conditional`.
- Lane: **bug-fix**. Reason: the issue reports an observed-versus-expected difference — the formatter's output no longer compiles in the build that defines the conditional symbol — against unchanged requirements (FMT-STRUCT-031 with FMT-STRUCT-017 and FMT-PIPE-003). The spec author runs only to state the condition in FMT-STRUCT-031 (a clarification); no change doc expected.
- Roles: spec author (clarification) → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Maintainer clarifications: the only comment is an agent triage comment (milestone 1.8.0, own run); no maintainer clarification.

## Intake check

`scripts/format.sh` on `main` (c20d397), fixtures in `/tmp/intake`: the first input of the issue, h01, and h04 reproduce the issue's "Today's output" exactly. The goal does not hold yet; the run goes on.

## Maintainer answers

- Batch 1 (asked after 01-spec-author.md): question 1, the column of a kept semicolon behind a closing brace — A (brace's column, recommended) or B (one level deeper). **Answer: A** ("as recommended"): a kept semicolon stands in the closing brace's column; the output of the asked input equals the input. Also told the maintainer that decision 3 (FMT-STRUCT-017 case left unchanged) is taken into the run; no objection.
- Batch 2 (asked after 03-skeptic.md, before the test implementer): question 2 — RH5110/RH5404 fix on an empty type with `#if X⏎;⏎#endif` behind it: A keep braces (recommended) / B withhold fix; question 3 — escalation 10, declare a directive between `}` and `;` unsupported: A declare / B do not (recommended). **Answer: "as recommended"** — question 2: A, the RH5110/RH5404 fixes keep the braces (same result as whole-document formatting); question 3: B, the shape is not declared unsupported. (In chat they were numbered 1 and 2.)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Which keep condition FMT-STRUCT-031 states | The spec author's three-part condition (01-spec-author.md, *Internal choices*), not the issue's proposed SHARED-EMPTY-007 condition; the issue's goal of one shared condition is dropped for that class | The issue's condition would keep the semicolon in `}⏎#if !X⏎;⏎#endif`, which the maintainer's answer 9 in `sdd/changes/2026-12/type-semicolon-removal.md` removes | Every output it changes broke a build (FMT-PIPE-003); the answered case keeps its output | pending |
| 2 | Spec author | A type with members whose gap holds disabled text | Keep the semicolon | Telling disabled `;` from disabled code needs reading disabled text; FMT-PIPE-003 leaves unprovable rewrites unchanged; rare class refused by its cause | Leaving a construct as written for a rare class (`maintainer.md`) | pending |
| 3 | Spec author | FMT-STRUCT-017 breaks the `X` build with no semicolon removed (`class E⏎{⏎}⏎#if X⏎;⏎#endif` → `class E;⏎#if X⏎;⏎#endif`) | Adjacent fix, taken into the run | Same mechanism, same component, small, gets a test, the CLI reaches it | Brings the output back to FMT-PIPE-003; the output equals the input | pending |
| 4 | Spec author | Change doc | A change doc is written: answer 1A adds a new FMT-INDENT requirement (new column rule), recorded as the doc's decision; lane widens to behavior-change if the lane check requires it | A new requirement with its own column rule is new behavior | The visible output is decided by answer 1A | pending |
| 6 | Spec author | Lane | Widened bug-fix → behavior-change | The change doc (decision 4); lane check confirms behavior-change | Internal | 9f44da4 |
| 7 | Spec author | Keep condition 3 though not needed for safety | Keep | Every shape with an `#else` group comes out unchanged; dropping it gives an empty type a mixed result | Leaves a rare shape as written | 9f44da4 |
| 8 | Spec author | Visible output changes in the change doc: an open question? | None in question: each restores a build FMT-PIPE-003 requires, or leaves a rare shape as written / withholds a fix for a rare class (decisions 1, 2) | — | `maintainer.md`: restoring an unchanged requirement and refusing a rare class put nothing in question | 9f44da4 |
| 9 | Skeptic | Condition 3 | Keep (confirms 7); spec author adds `}⏎#if X⏎#else⏎;⏎#endif` to the change doc's *Rare shapes left as written* | Same output whichever build parses the input | Rare shape left as written | pending |
| 10 | Skeptic | One statement of the rule | The keep condition is stated relative to SHARED-EMPTY-007's and built on its existing helpers; the FMT-STRUCT-018 clause sits in the helper formatter and fixes share | `findings.md`: one rule in one place | Internal | pending |
| 11 | Skeptic | Issue's wrong spec path and empty-type-only scope | Ignore; nothing visible | — | Internal | — |
| 12 | Implementer | FMT-STRUCT-018 node-level reach vs `FormatNode`'s contract (pipeline.md:503, FMT-PIPE-024) | `FormatNode` keeps its contract (reads nothing behind the node); FMT-STRUCT-018's *Outside the formatted node* bullet is narrowed to the entry points that see the document (`FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`); FMT-PIPE-024 gets a row for the new fact; the `FormatNode` leg of the disputed test is kept with the converted output the spec's counter-example states (`class C<T>⏎    where T : class;`), so it pins the boundary (amended after 07-spec-author.md) | Answer 2A concerns the code fixes, which format through `FormatNodeInDocumentAsync`; `FormatNode` has no document | Answer 2A's outputs unchanged; no caller passes such a node through `FormatNode` | pending |
| 13 | Implementer | Scope: two public Core members, one internal helper, node-level flag (+283/−48, no new type) | Accept | Part of the issue's own fix; below escalation 9 | Internal | dc5ec82 |
| 14 | Test implementer | The FMT-PIPE-024 "context" cell for `FormatNodeInDocumentWithContextAsync` has no test | Accept as not covered | 08-test-implementer.md shows no output can depend on it (only the target is written back) | Internal | d21306a |
| 15 | Auditor (13) | Finding #1: a conditional group ending inside the declaration lets another build read the `}` differently; the semicolon is removed (also on `main`) | Repair round 1 in this run, not a follow-up: it is the issue's own requirement (FMT-STRUCT-031: no build configuration changes meaning) and the change doc claims it. Refuse the class by its cause (`findings.md`): keep the semicolon when a conditional directive stands in the trivia of any token of the declaration after its first token, the closing brace's leading trivia included; an empty type then keeps its braces through FMT-STRUCT-018 | Cheap syntactic check; evaluating which brace another build reads would be FC-044 machinery | Leaving a rare construct as written (a semicolon behind a type's brace whose body holds a conditional directive); declaring the shape is covered by answer 3B's reason (a cheap local check suffices, declaring refuses whole files) | pending |
| 16 | Auditor (13) | Finding #2: dead disabled-text branch in `KeepsBracesForAnotherBuild` | Repair round 1: drop it | PR-introduced dead code | Internal | pending |
| 17 | Spec author (14) | Change doc status after the repair amendment | Stays Accepted | Decision 15 puts no visible output in question | Internal | 89bfc8c |
| 5 | Lead | Continue the spec author or spawn fresh | Fresh | Its context growth 72.5k with a cold cache, above the 50k mark | Internal | — |

## Follow-up candidates

- The formatter keeps `/* c */ ;` when a comment starts the line in front of a declaration's semicolon (FMT-SPACE-001), and RH6003 reports it; exists on `main` (`delegate void D()⏎    /* c */ ;`); milestone Backlog. Source: 13-auditor.md.
- RH5404 fix removes a nested type's semicolon (`class H { class I⏎{…}⏎;⏎}`) while RH5404-003 says a member's body stays as written; spec author recommends rewording the spec to match the code. Source: 02-spec-author.md.

## State

- Last step: spec author handed over `shape question` (01-spec-author.md); batch 1 asked.
- Last step: 02-spec-author.md, change doc written (Draft); lane behavior-change.
- Last step: 03-skeptic.md (output question); batch 2 asked.
- Last step: batch 2 answered.
- Last step: 04-spec-author.md — answers carried out, change doc accepted by the lead (Status: Accepted, 5bd3f6c).
- Last step: 05-test-implementer.md — tests written (9794e14); 41 formatter + 19 analyzer tests red as expected.
- Last step: 06-implementer.md — test disputed (FormatNode leg); decision 12.
- Last step: 07-spec-author.md — spec part of decision 12 done (d2d6a11).
- Last step: 08-test-implementer.md — test part of decision 12 done (d21306a).
- Last step: 09-cleaner.md — clean (0 warnings, no format changes).
- Last step: 10 spec checker consistent; merged main 4350724 (68b9798, conflict resolved by 11-spec-author); 12-cleaner clean; build green.
- Last step: 13-auditor.md — findings #1 (high), #2 (low). Audited SHA e8608472.
- 14-spec-author.md done (89bfc8c). 15-test-implementer.md done (dc88216): 26 formatter + 7 analyzer red as expected.
- 16-implementer.md done (26a7e04): all projects green.
- 17-cleaner clean (e4ab313); 18-spec-checker consistent (ran concurrently with the cleaner, saw no 17; the cleaner changed nothing, so accepted). Next: auditor on the repair (19), then validator (20).
- 19-auditor: pass. **Audited SHA 85135def3b2625adb302e7caf7bc0eae2acfc765.** Next: validator (20) and issue manager (21, the two follow-up candidates) in parallel; then note, delete sdd/work, trigger, PR.
- 21-issue-manager: filed #2273 (RH6003 / comment before semicolon) and #2274 (RH5404-003 wording).
- Repair round 1 worklist: spec author (14) — FMT-STRUCT-031 *Another build* + change doc *Why* for decision 15; test implementer (15) — tests for the auditor's fixtures a1, a2, c1, c2, c3 and the holding side; implementer (16) — decisions 15, 16; cleaner (17); spec checker (18); auditor on the repair (19); validator (20).
