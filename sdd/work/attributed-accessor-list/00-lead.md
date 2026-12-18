# Lead — attributed-accessor-list

Issues: thoenissen/Reihitsu#1552 (agent-filed), thoenissen/Reihitsu#2059 (agent-filed). Both are output questions on FMT-BREAK-024 (`sdd/specs/formatter/line-breaks.md`): when an accessor list that carries an accessor attribute stays on its declaration's line.
Branch: `claude/nice-rubin-t9tc2m` (session-designated). Draft PR: #2323. Base at claim: 42be213.
Slug: `attributed-accessor-list`.

## Lane

Behavior change. Both issues request changed formatter output (and a possible rewording of FMT-BREAK-024); the change is a visible output change, so a change doc is expected. One shared mechanism (FMT-BREAK-024 accessor-list layout in `LineBreakPhase`), so one run.
Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when candidates are marked `issue`. None skipped.

## Intake check (scripts/format.sh on main 42be213, fixtures in /tmp/intake)

- #1552: goal does not hold. `X P { [A] get; set; } = new X { A = 1 };` expands the accessor list (`{`, `[A]`, `get;`, `set;`, `}` each on a line, then `} = new X` with the initializer). Without `[A]`: `X P { get; set; } = new X` stays on one line, initializer below.
- #2059: goal does not hold. The wrapped-`this` indexer is joined and keeps `{ [A] get; }` on its line; the `[[A]\n int a]` indexer is joined to `int this[[A] int a]` but its list is laid out over lines. Matches the issue's "Today's output".

## Maintainer clarifications

- Triage comment on #2059 (carries the agent footer, so agent text under *Issue intake*; superseded by the maintainer's answers in this run): milestone 1.8.0, one run together with #1552 because they share the open question on FMT-BREAK-024, after #2058 (closed).
- Later agent comment on #2059 (agent text, not a clarification): FMT-BREAK-058 now joins wrapped indexer parameter lists, so more indexers reach the question; not run against the two readings.

## Maintainer answers

- First batch (questions 1 and 2 of 01-spec-author.md): the maintainer chose the recommended options, 1A and 2A. 1A: on a property, an initializer that spans lines never counts; the attributed accessor list stays on the property's line, the initializer is laid out as without the attribute, `[A, B]` stays merged, and RH5530/RH5531 stop reporting code written as that output. 2A: the declaration is judged on the lines the formatter gives it; every declaration it joins onto one line keeps its list on that line (only the `long` indexer of question 2 changes); a wrap a comment keeps stays laid out.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Questions 1 and 2 of 01-spec-author.md hold no corpus hit: decide as rare shapes, or ask? | Ask both as the first batch | The maintainer triaged both issues as one open question for them to decide (triage comment on #2059), so the case passes the follow-up filter's "maintainer asked for it" and is not a rare shape under maintainer.md | Nothing decided; the maintainer decides the visible output | — |
| 2 | Spec author 02 | Comment-kept break in front of `=` (`int V { [A] get; set; } // v` then `= 1;`) | List stays on the declaration's line | Follows answer 1A's reason (nothing after the list counts); rare shape, no corpus hit | Answered pattern of 1A; rare shape decided by the lead, listed in PR Review notes | a439a0b |
| 3 | Spec author 02 | RH5527, RH5528 and every rule using SHARED-ATTR-006/-014 change with RH5530/RH5531 | Change together | Answer 1A: the rules must not ask for a layout the formatter decided against; one shared requirement; rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 4 | Spec author 02 | RH5531 newly reports the second list of `[A] [B]` on such a property (merge, as the formatter does) | Report it | Follows 1A (`[A, B]` stays merged; analyzer follows formatter); rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 5 | Spec author 02 | RH5111 fix result changes because it formats the whole property | Accept | Fix result follows the formatter output 1A decided; rare shape | Answered pattern of 1A; rare shape, listed in PR Review notes | a439a0b |
| 6 | Spec author 02 | New conditions inside FMT-BREAK-024 vs new ID; rule pages RH5527/28/30/31 unchanged | As recommended | Keeps test tags; pages stay true | Internal | a439a0b |
| 7 | Skeptic 03 | Change doc understates #2059: every head wrap joined by a rewriter that runs after the accessor-list layout (FMT-BREAK-027, FMT-BREAK-019/-061 joins: wrapped member access in a default value or attribute argument, several wrapped parameter attribute lists, `long` case with end-of-line comment after the list) | Amend the change doc's *What* and visible output changes to state the class by its cause | Follows answer 2A; rare shapes, no corpus hit | Answered pattern of 2A; listed in PR Review notes | c0b1a2c |
| 8 | Skeptic 03 | Architecture finding: `AccessorListLayout.Apply` and `AttributeTargetFormattingRewriter.ShouldKeepAccessorListsSingleLine` both decide whether an attributed accessor list stays on the declaration's line, on different trees; under 2A the deciding join happens after the layout | Change the structure in this run: one owner of the decision, taken on the tree after the head joins, with no prediction of later rewriters' joins (FC-044). Refusing is not enough: answer 2A fixes the output for the class, and a narrow fix in the layout would add a prediction. Escalation 9 if the change exceeds ~100 production lines or adds a new type | Refusal contradicts a maintainer answer; narrow fix adds a prediction | Output fixed by answer 2A | 1a8102d |
| 9 | Skeptic 03 | `documentation/rules/RH5531.md` *How to fix it* contradicts the rule under 1A | Spec author rewords the page; overrides decision 6 for this page only (RH5530.md stays) | Page must state the rule as answered | Follows answer 1A; listed in PR | c0b1a2c |
| 10 | Skeptic 03 | Directives (`#if/#else/#endif` with disabled text, `#pragma`), `/* */` and `/** */` comments in the `}`→`=` gap; raw-string initializer (content lines move under the opening quotes as without the attribute) | Answered pattern of 1A, recorded beside decision 2 | 1A's reason gives one output; rare shapes | Answered pattern; listed in PR Review notes | c0b1a2c |
| 11 | Skeptic 03 | Analyzer and formatter read one decision through the shared Core helper | Keep one statement for both (as the spec diff does) | No second statement of the rule | Internal | a439a0b |
| 12 | Auditor 09 #1 | A line break inside an accessor attribute's argument that the phase joins (FMT-BREAK-019/-061 chain join, e.g. `int P1 { [A(int.` / `MaxValue)] get; set; }`): HEAD keeps the list on the line, main lays it out; spec and change doc wrongly say breaks inside the list count | Answered pattern of 2A: only a line break the phase keeps inside the list counts. Repair round 1: spec author rewords the FMT-BREAK-024 bullet and the change doc (*What stays*, 2A paragraph) and adds the case to *Visible output changes*; test implementer adds tests (chain-joined property and indexer, plus one case joined before the layout). No code change asked | 2A's reason (the same declaration written without the wrap keeps its list on its line) gives one output; rare shape, no corpus hit, no damage. The RH5530 fix judging code as written (SHARED-ATTR-006) and converging by moving `get` down is the same as for the other 2A joins and stays | Answered pattern of 2A; listed in PR Review notes | f9df171, 03770ca |
| 13 | Auditor 09 #2 | Stale summary of `AttributeTargetFormattingRewriter.StandsInOneLineProperty` | Cleaner updates it in repair round 1 | FC-031 | Comment only | 6296a0e |
| 14 | Auditor 09 hint | Rewriter modes encoded as nullness of `_accessorListLayout` | No change; not a finding | Readability hint only; both modes tested | Internal | — |
| 15 | Auditor 14 #3 (repeats #1; architecture finding) | A line break behind an accessor's `param:`/`typevar:` attribute list, or between two such lists (`int P1 { get; [param: A]` / `set; }`, also indexer, initializer, `init`, merges, `[param: A]` / `get;`), is joined by the accessor-attribute placement after the layout decision counted it; FMT-BREAK-024 and the change doc state it the other way | Refuse the class by its cause: the declaration is judged before the phase places and merges the accessors' attribute lists (FMT-BREAK-027, FMT-BREAK-032); such a line break counts, the list is laid out (main's output, unchanged). Spec author states it in FMT-BREAK-024 and the change doc beside the decision-12 pattern; test implementer pins it. No code change. Escalation 10 not an option: declaring the shape would delete no special case | findings.md: a repeated class is refused first; rare shape (no corpus hit), no damage; following 2A here would grow production code for a rare shape | Output identical to main; rare shape decided by the lead, listed in PR Review notes | f82cfb8, df82dd9 |
| 16 | Auditor 19 #4 | Stale `<remarks>` of `AccessorListLayout.ApplyToAttributedAccessorList` (says it runs after every join in the declaration) | Cleaner rewords it to the spec's judging point; proven with `verify-text-only.sh --base fb662b5`; no second audit if the proof passes | Audit passed with a comment finding only (lead.md section 7) | Comment only | 5420b87 |

## Follow-up candidates

- Blank line inserted between an accessor list's `}` and a comment line in front of the initializer's `=`, without any attribute (`int G1 { get; set; }` / `/* g */` / `= 1;`). From 03-skeptic.md. No damage, no corpus hit → `register` (fails the follow-up filter).
- In a laid-out attributed accessor list, a line break in front of an accessor's `;` (`get` / `;`) and line breaks inside an accessor attribute's brackets (`[` / `A]`, `[A` / `]`, `[return:` / `A]`) are kept. From 14-auditor.md. No damage, no corpus hit, same on main → `register`.
- In a laid-out accessor list, `[param: A]` / `[return: B]` / `set;` gives `[param: A] [return: B]` on one line then `set;`, though FMT-BREAK-027 wants the `return:` list on its own line; identical on main, stable. From 19-auditor.md. No damage, no corpus hit → `register` (structural cause: placement decides only the gap behind each list).

## Worklist / next step

- Done: spec author 01 (shape question for both issues).
- Done: first batch answered (1A, 2A).
- Done: spec author 02 (change doc `sdd/changes/2026-12/attributed-accessor-list.md`, Draft; spec diff). Decisions 2-5 taken as answered pattern / rare shapes.
- Done: skeptic 03 (proceed both; decisions 7-11).
- Done: spec author 04 (amendment, change doc Accepted, RH5531.md). No output questions open before the test implementer.
- Done: test implementer 05 (a9791ac; 25 formatter + 21 analyzer tests fail for the issues' differences, none existing).
- Done: implementer 06 (1a8102d): 48 added / 18 removed code lines, no new type → escalation 9 not reached. FC-046 note: one more tree walk (auditor).
- Done: cleaner 07 (a00ad4e, clean).
- Done: spec checker 08 (10f3f9c, consistent). main not ahead; Release build green.
- Done: auditor 09 on d5d0dfd (base 42be213): #1552 pass; #2059 finding #1 (high, same requirement); whole run #2 (low, comment).
- Repair round 1: spec author 10 done (f9df171).
- Repair round 1: test implementer 11 done (03770ca, all pass).
- Repair round 1: cleaner 12 done (6296a0e, clean; text-only proof of row 13).
- Repair round 1: spec checker 13 done (cc6f1a2, consistent).
- Repair round 1: auditor 14 on f40618c: #1, #2 closed; #3 repeats #1's class → architecture decision row 15 (no repair round used).
- Architecture repair: spec author 15 done (f82cfb8).
- Architecture repair: test implementer 16 done (df82dd9, 10 tests pass).
- Architecture repair: cleaner 17 done (clean).
- Architecture repair: spec checker 18 done (5b8fc36, consistent).
- Audit 19 of fb662b5 (base 42be213): pass, text cleanup (#4). AUDITED SHA: fb662b5.
- Cleaner 20 done (5420b87): TEXT-ONLY PROOF: PASS base=fb662b5 → no second audit. Post-proof baseline for the publish diff check: 5420b87.
- Now: validator on the final tree; then publish. → cleaner → spec checker → auditor (on f40618c..HEAD) → validator. → cleaner (incl. #2) → spec checker → auditor (repair only) → validator.
- Next: accept change doc after skeptic; status-only follow-up sets Accepted; then test implementer (no output questions open unless skeptic raises one).
- Next: route answers to the spec author (continue or fresh) for change doc + spec diff (FMT-BREAK-024/-027/-032; SHARED-ATTR-006/-014 under 1A), then skeptic.
