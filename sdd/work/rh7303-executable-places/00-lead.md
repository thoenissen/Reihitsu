# Lead — thoenissen/Reihitsu#1265

- Issue: thoenissen/Reihitsu#1265, `agent-filed`; both blockers (#1260, #1262) are closed. Both comments carry the agent footer: proposals, no maintainer clarifications.
- Slug: `rh7303-executable-places`. Branch: `claude/issue-1265-region-executable-places`. Draft PR: thoenissen/Reihitsu#2462.
- Base: `dedcf3135b256798707d15ddecea0a54cc586388`.
- Lane: `behavior-change` — the issue asks for new reports and names a change doc. Roles: all, in lane order; the issue manager only with candidates marked `issue`. None skipped.

## Intake check

Run on `main` with `scripts/apply-fix.sh --diagnostics-only RH7303`, LF and CRLF, one region pair per input:

| Input | Result |
|---|---|
| Expression body (behind the arrow) | no diagnostic |
| Field initializer elements | no diagnostic |
| Constructor-initializer arguments | no diagnostic |
| Parameter default | no diagnostic |
| Attribute argument | no diagnostic |
| Base list of a class | no diagnostic |
| Pair around the only top-level statement | `#region` reported, `#endregion` not |

The goal does not hold yet. The base list is named only by the second issue comment, not by the issue's list.

## Maintainer answers

Batch 1 (`01-spec-author.md`, *Output questions*; options as labeled there). The maintainer answered "as recommended": 1A, 2A, 3A.

- **1A** — RH7303 reports every region directive behind the first and in front of the last token of a member, or in the header of a type, an extension block, or a namespace. The table's rows were given as examples, not as a complete list. Regions between the members of a nested type or an extension block are not reported.
- **2A** — a region that starts inside a member and ends directly behind it, with no other member in between: both directives are reported and the fix is offered, also for a block body. A region that ends behind the next member, or that starts above a member and ends inside it: only the directive inside is reported, no fix. These rows were given as complete for a region with exactly one directive inside a member.
- **3A** — in a file with top-level statements, a region is reported when it holds a top-level statement or stands between two of them; both directives, and the fix removes both. Regions only around usings, only around types, and between the members of a type are not reported. The rows were given as examples.

Batch 2 (`04-spec-author.md`, *Output questions* 1 to 5; options as labeled there). The maintainer answered "as recommended": 1A, 2A, 3A, 4A, 5A. Written below as **batch 2, 1A** and so on, since the numbers repeat.

- **1A** — a region that starts in a declaration's header and ends directly behind that declaration: both directives reported, fix offered.
- **2A** — a region that holds only a part of a top-level statement: both directives reported, fix offered.
- **3A** — a region directive inside a using or extern alias directive is reported; these two kinds are the complete list.
- **4A** — the rules that read a type's regions leave a crossing region out as a pair, so the outer region ends where the compiler ends it. The header-region rows were shown as consequences of batch 1.
- **5A** — the RH7303 and RH7310 fixes leave no blank line at the start and no line break at the end of the file.

Batch 3 (asked after `main` changed the formatter at a file's end; the maintainer answered "as recommended"):

- **Batch 3, A** — where a directive of any kind ends the file after the removal, the RH7303 and RH7310 fixes remove its line break too. It replaces the sentence of batch 2, question 5, that such a directive keeps its line break.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | How are roles spawned? The first session registered none of the role agents and planned to use `general-purpose` agents; it ended before it spawned one. | Each role by its own `subagent_type`, without a model argument | A new session took the run over and registers the role agents, so the workaround has no cause any more (the maintainer confirmed it when handing the run over) | Harness only | – |
| 2 | Spec author | Are 2A and 3A stated as two new shared requirements (SHARED-TYPEREGION-007, -008) or inside -005 or RH7303? | Two shared requirements | RH7304, RH7310, and the type rules need the same line; each has its own reason | Spec structure only | 3e8b36f |
| 3 | Spec author | Continue the first spec author for the full draft, or spawn a fresh one? | Fresh | Its context had grown by about 142 thousand tokens and its cache was cold | Harness only | – |
| 4 | Skeptic | F1: the RH7309 fix moves region blocks across a region directive whose partner stands elsewhere, so that region encloses other members. | Repair in this run: RH7309-005 withholds the fix by the cause — a region directive between two consecutive blocks whose partner lies outside that span. RH7309 goes into the change doc. This covers the shapes already damaged on `main` | Safety rail; a cheap check that exists in `SyntaxTriviaUtilities.ContainsUnbalancedRegionDirectives`; the change makes more shapes reach the defect | Withholding a fix for a rare input class | – |
| 5 | Skeptic | F2: the RH7303 fix leaves a comment that stood directly above the removed `#endregion` above the next member. | Withhold the fix by the condition RH7310-005 uses, read at the `#endregion`; a comment above the `#region` needs no refusal. Share the comment check, do not copy it | SHARED-FIX-003; the sibling rule decides it the same way | Withholding a fix for a rare input class (a region RH7303 reports is rare by the policy); named in the PR's `Review notes` | – |
| 6 | Skeptic | F3, F4: the change doc misses visible changes; SHARED-TYPEREGION-007 has two open wordings. | Amend both as the findings state | The outputs follow from the leave-out of 1A | They follow from 1A and the unchanged requirements of the type rules; the rows about a header region are shown to the maintainer with question 4 | – |
| 7 | Skeptic | F5: does a `#region` without a partner leave the regions behind it top-level? | No: it counts as enclosing everything behind it, as on `main`; a directive without a partner inside a top-level statement is still reported, as on `main` | Keeps today's result and the Core test | Output unchanged | – |
| 8 | Skeptic | Architecture finding: `PrecheckPhase.StandsBetweenMembers` and SHARED-TYPEREGION-005 would own the same decision. | Change the structure in this run: one `Reihitsu.Core` helper both read, with the enum comma and the treatment of a file with top-level statements at the callers; one of the two specs refers to the other | The analyzer side would otherwise add a copy; small, no new type | No formatter output changes | – |
| 9 | Skeptic | Is a region directive between an enum member and its comma an output question? | Decided by answer 1A: not reported, as on `main`; a region that starts inside the enum member and ends in front of or behind the comma follows 2A. Listed in the PR | 1A reports behind the first and in front of the last token of a member; the comma follows the last token and is in no header | Answered pattern (1A, 2A) | 3e8b36f |
| 10 | Skeptic | The issue comments' claims that the RH7309 fix needs no guard, and that RH7303 reports every position the formatter refuses. | Both dropped | F1 disproves the first; 1A and 3A decide the second otherwise | Decided by answers and decision 4 | – |
| 11 | Spec amendment | RH7303-006 also withholds the fix for a comment directly above an empty region that is directly followed by code (extends decision 5). | Accepted | The comment would stand above code it does not describe, as RH7310-005 already refuses | Withholding a fix for a rare input class; named in the PR | 5ecda99 |
| 12 | Spec amendment | RH7303-006 as its own requirement; SHARED-TYPEREGION-005 owns the places and FMT-UNSUP-023 refers to it; a directive without a partner in front of a top-level statement counts as inside, as on `main`; RH7309-005 refuses a lone region directive between any two consecutive blocks; rule pages unchanged | Accepted as proposed | Cheap checks; an analyzer policy does not depend on a formatter spec | Output as on `main`, or a fix withheld for a rare input class | 5ecda99 |
| 13 | Tests | RH7303-006 judges each region alone: with one empty region directly inside another below a comment, both fixes are offered, and Fix All leaves the comment directly above the following code. | Refuse by the cause: the fix is withheld when only lines that hold a `#region` or `#endregion` stand between the comment and the code, whichever regions they belong to | Fix All and single fixes must agree (SHARED-FIX-002), and the comment must not move onto other code (SHARED-FIX-003); a cheap look at neighbouring lines | Withholding a fix for a rare input class | – |
| 14 | Tests | RH7303-006 does not say what a `/* */` comment over several lines directly above the directive is. | It counts as a comment, as the RH7310 check that is shared treats it today; both requirements say so | One shared check, one reading | RH7310 unchanged on `main`; for RH7303 a fix withheld for a rare input class | – |
| 15 | Tests | RH7310 pairs the whole file once per `#region` on `main` (quadratic); no cost test can measure this kind of analyzer. | The run's code pairs the directives of a file once per analysis of the file, for RH7303, RH7304, and RH7310 alike; the auditor reads it, since no test guards it | The run changes that code anyway (FC-046); an adjacent fix | Output unchanged | – |
| 16 | Spec amendment | Which lines does RH7303-006 pass over for decision 13? | Above the `#endregion`, lines with a `#region` or an `#endregion`; below it, `#endregion` lines only, as `06-spec-author.md` wrote it | A `#region` directly below would make the comment the heading of the next region | Withholding a fix for a rare input class | 4efded1 |
| 17 | Spec amendment | The RH7310 comment check looks only at the last comment of the line, so `/* a */ // b` directly above the `#region` does not withhold the fix. | Adjacent fix in this run, in the check both rules share, with a test for each rule | Few lines, in a component the run changes, cheaper here; safety of a comment | The unchanged RH7310-005 already withholds the fix | – |
| 18 | Tests | The same RH7310 comment check withholds the fix for a `/** a */` comment behind code directly above the `#region`, although RH7310-005 keeps it. | Adjacent fix with decision 17, pinned for both rules | Same check, same few lines | The unchanged RH7310-005 already keeps the fix | – |
| 19 | Implementer | The three disputed tests of `08-implementer.md`: the blank line in front of `}`, the unformatted RH7309 message, the shared signature in the cost test. | The implementer is right on all three; the test implementer corrects inputs and expectations, without weakening what each test proves | SHARED-FIX-007 removes a blank line left at the end of a body; RH7309's message is unchanged; the cost input makes the compiler's own driver quadratic | Unchanged requirements decide each output | – |
| 20 | Implementer | A `#endregion` that no `#region` opens is now reported inside an element; `main` never reported it, so decision 7's "as on `main`" was wrong for it. | The report stays; the change doc lists it, and no text claims it is as before. Named in the PR | RH7303-001 on `main` already demands a report for every `#endregion` inside executable code, each on its own, so `main` fell short of it; answer 1A gives the same for the new places | An unchanged requirement gives exactly this output. The code does not compile (CS1028) | – |
| 21 | Implementer | Fix All of RH7303 and RH7310 removes the lines of all regions in one step instead of merging single fixes; nothing pins it for RH7310. | Accepted; a test with one Fix All application over two empty regions at the end of a file pins RH7310 | Fix All gives what the single fixes give (SHARED-FIX-002) | An unchanged requirement decides it | – |
| 22 | Spec amendment | Does the change doc stay `Accepted` with the added change 21? | Yes | It lists a report an unchanged requirement demands (decision 20) | As decision 20 | 6e7c24b |
| 23 | Repair 1 | Changes 22 to 24 of the change doc: does the doc stay `Accepted`, and is the text of the RH7303 rule page an output question? | Accepted; no question. The page's text is listed in the PR | 22 follows from the unchanged RH7310-005, 23 from the unchanged SHARED-FIX-002; the page says in general words what 1A and 3A of batch 1 decided and nothing beyond it | Answered pattern (1A, 3A) and unchanged requirements | 9363a62 |
| 24 | Repair 1 | Change 23 is pinned only at the end of a file. | The test implementer pins it inside a type and inside a method body | A visible change without a test | An unchanged requirement decides it | – |
| 25 | Batch 3 spec | A final directive that stands behind the removed region, not directly in front of it: does its line break go? | It stays as written | The removal does not leave it there, and the fix leaves every other line unchanged, as for code there | RH7303-004's statement decides it; batch 3, A speaks of what the removal leaves | c56966c |
| 26 | Batch 3 | Does the cleaner run again after 17 and 18? | No | Both roles ran `scripts/format.sh` over their files, which changed nothing in the end, and the Release build has 0 warnings; the production change is +2 / -3 lines | Process only | – |
| 27 | Audit 1 | Decision 15 said that no cost test can guard RH7310. | Corrected: RH7310 is a syntax-tree action now, so the test implementer adds a cost test for it (audit finding 2) | The auditor showed that `AnalysisCostVerifier` measures it | Tests only | – |
| 28 | Repair 2 | RH7310 is still quadratic: it looks for the content of each pair from the root of the file (also on `main`, there slower). | Repaired in this run by the implementer, with the two cost tests | The run rewrote that analyzer, and decision 15 took its cost in; cheaper here than as a run of its own | Output unchanged | – |
| 29 | Repair 2 | Does the cleaner run after 21 and 22? | No | `scripts/format.sh` over the round's C# files, run again by the lead, changes nothing, and the Release build after the last code change has 0 warnings (`22-implementer.md`) | Process only | – |
| 30 | Repair 2 | The test name `RegionDirectivesInsideExecutableCodeAreReported` no longer covers the parameter-list region the run added to it. | Renamed to `RegionDirectivesInsideAnElementAreReported` by the cleaner, before the audit | Same shape as audit finding 3 | A test name | – |
| 31 | Audit 2 | Finding 6 repeats the class of finding 4 (a text left behind by the rename). An architecture finding? | No, a plain correction | One stale summary in a test; the auditor's search found no other text about the predicate, so there is no structure to change or class to refuse | A comment | – |
| 32 | Repair 3 | Do the spec checker and the cleaner run after 26? | No | The round changes only the cost verifier and one test summary: no spec, document, or requirement tag; the architecture tests, the format run, and the Release build passed (`26-test-implementer.md`), and the validator runs them again | Tests only | – |

## Follow-up candidates

None yet.

## Repair rounds

1. Spec checker, `12-spec-checker.md`: findings 1 and 2, both in the change doc, to the spec author.
2. Auditor, `20-auditor.md` (audited df80f08): finding 1 (quadratic paths) — cost tests to the test implementer, code to the implementer; finding 2 (cost test for RH7310) and 3 (test summary and name) to the test implementer; finding 4 (name of `IsWithinElementBody`) to the implementer, with the references in the tests.
3. Auditor, `25-auditor.md` (audited 2fd2558): finding 5 (the cost tests never measure the per-file reading) and 6 (stale test summary), both to the test implementer. No production change.

## Next step

The audit passed on e4e8b3e2461226e9e93a25068bf438c1b20dbef3 (`27-auditor.md`) with one comment finding (7). Cleaner on it (`28`), proof with `scripts/verify-text-only.sh --base e4e8b3e2461226e9e93a25068bf438c1b20dbef3 --head worktree`, then the validator (`29`) and publishing.
