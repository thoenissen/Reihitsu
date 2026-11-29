# Run: one-owner-refactors

- Slug: `one-owner-refactors`
- Branch: `claude/zealous-tesla-x5fwap` (designated by the session)
- PR: thoenissen/Reihitsu#2017 (draft claim)
- Base at claim: `origin/main` af11578c40985d76222a1bfc99dedb4eb8c5c6b7
- Lane: **behavior-change** (widened from bug-fix, decision 2)

## Issues (prompt order)

| Issue | agent-filed | Lane | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1517 | yes | bug-fix | Whitespace before a line break is removed by both the line-break phase and cleanup (FMT-CLEAN-001); move it to one owner, state FMT-BREAK-029's reach. Production paths, final output unchanged, no change doc. |
| thoenissen/Reihitsu#1519 | yes | bug-fix | Property/indexer accessor-list braces placed by two line-break rewriters; one owner, node-level formatting must place them as for a whole document. Production paths, no change doc. |
| thoenissen/Reihitsu#1654 | yes | bug-fix | Gap behind a parameter default's `=` decided by two rewriters; they differ at FMT-BREAK-015's exclusions (multi-line literal default). One owner plus a test. Production paths, no change doc. |
| thoenissen/Reihitsu#862 | yes | bug-fix | Auto-property accessor-list predicate copied in four places (two analyzers, formatter, Core); one owner in Core, outputs byte-identical. Production paths, no change doc. |
| thoenissen/Reihitsu#1937 | yes | bug-fix | One-element-per-line layout of delimited lists/patterns copied three times in indentation and in line breaks; closing-delimiter list stated twice. One implementation each, output unchanged. Production paths, no change doc. |
| thoenissen/Reihitsu#1989 | yes | bug-fix | FMT-BREAK-041 gaps inside a list element have two joiners (ContinuationJoinRewriter and ListElementInteriorJoinRewriter.IsOwnedGap). One owner, output byte-identical. Production paths, no change doc. |

All six are `agent-filed`: goals are proposals. All are ownership refactors that keep visible output; any output difference a role finds is an output question.

Roles: spec author (clarification only: the issues ask the specs to state the single owner / reach), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer clarifications (issue comments)

- The issue comments on #1937 and #1989 carry the agent footer, so they are agent text, not maintainer clarifications. Content: #1937 runs after #1935, so the unified closing-delimiter list already holds the positional pattern's `)`; the paths in the issue predate the move of the formatter sources, use the paths on `main`. #1989: the overlap is wider than the modifier gap — `ListElementInteriorJoinRewriter.IsOwnedGap` does not consult `JoinedGapUtilities`, so every FMT-BREAK-041 gap inside a list element has two joiners (e.g. the arrow in `Bar(x =>⏎x + 1)`).
- The maintainer placed all six in one 1.7.0 run (milestone triage); the batch was not proposed for a split.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Split the batch (different components)? | No split | The maintainer's triage already named these six as one "one-owner refactors" run; all share the mechanism "one owner per formatter decision" | Process only | – |
| 2 | Spec author | Change doc for #1517 (FMT-BREAK-029 reach changed)? | Keep the change doc `sdd/changes/2026-11/line-break-end-of-line-whitespace.md`; widen the lane bug-fix → behavior-change | sdd/README.md: a changed requirement needs a change doc; FMT-BREAK-029 changes the line-break phase's own output, not only a clarification | The doc lists no visible output change; only phase output (internal) changes, final output unchanged | 81353a7 |
| 3 | Spec author | #1519 goal: node-level formatting of an accessor-list target | Left to the skeptic's reachability check; spec author found no code-fix caller passing an `AccessorListSyntax` | Supported inputs | Unreached input is no visible output | – |
| 4 | Skeptic | #1519 goal: node-level accessor-list target | Dropped | No caller passes an `AccessorListSyntax` to a node-level entry point (02-skeptic lists every code-fix formatter call); `agent-filed` goal | Unreached input | – |
| 5 | Skeptic | #1519 adjacent: event accessor lists placed twice inside `LineBreakBlockRewriter` | Take in as adjacent fix | Same component and same ownership question the run changes anyway; small; output unchanged; needs a test pinning the output | Output unchanged | – |
| 6 | Skeptic | #862 fifth copy in `RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider` | In scope of #862 | It is a copy of the same predicate, the issue's purpose ("exactly one implementation") covers it; the issue's rg check is replaced by "no copy, including negated `!= null \|\|` forms" | Output byte-identical | – |
| 7 | Skeptic | #862 adjacent: `HasAttributedAccessor` copied three times, "stays inline" test copied | Follow-up | Different predicate than the issue's; keep the batch small | – | – |
| 8 | Skeptic | #1937: also unify FMT-BREAK-022's property pattern clause, parenthesized pattern, complex element initializer? | No — only the issue's three constructs; the others become a follow-up | Skeptic's recommendation; keeps scope to the issue | Output unchanged | – |
| 9 | Skeptic | #1937 closing-delimiter goal | Already met on main; no work | `CommentIndentationContributor` calls `BraceBlankLinePolicy` | – | – |
| 10 | Skeptic | #1654 "Done when": a whole-pipeline test of the multi-line literal default cannot detect a second owner | Adjusted as the skeptic wrote in 02-skeptic; keep the FMT-BREAK-016 example's test | `agent-filed` goal | Output unchanged | – |
| 11 | Skeptic | #1989: new test? | None; `ListElementInteriorJoinTests.LambdaParameterListWrappedAfterStaticModifierKeepsItsSpace` already pins it (coverage-first); retag `LambdaExpressionBodyWrappedAfterArrowIsJoined` to FMT-BREAK-041 | coverage-first.md | – | – |
| 12 | Skeptic | Change doc `line-break-end-of-line-whitespace.md` | Accepted by the lead (no visible output changes, no amendment from the skeptic); status set by spec author before the spec checker | lead.md section 4 | Lists no visible change | – |
| 13 | Skeptic | Sequencing of shared files (#1517/#1937 `LineBreakInitializerRewriter`, #1654/#1989 `IsOwnedGap`, #1519/#862 `AccessorListLayout`/`LineBreakDetection`) | One implementer agent for the whole run in the shared tree; no parallel worktrees | Avoid conflicts | – | – |
| 14 | Test implementer | Keep the rewriter-level ownership tests for #1654/#1989 (`ListElementInteriorJoinOwnershipTests`) beyond decision 11 | Keep | A pipeline test cannot tell which rewriter joins a gap; the one-owner sentences of FMT-BREAK-016/041 back the assertion; asserted output is internal (single rewriter) | Rewriter-alone output is internal | 1d61757 |
| 15 | Test implementer | `/** c */` behind `M();` with documentation comments not parsed, FMT-BREAK-029 untested | Not a follow-up; noted for the auditor only | The test implementer states it is not a defect; FMT-BREAK-029 leaves the leading-whitespace case undecided | – | – |
| 16 | Implementer | #862 home of the helper: `SyntaxNodeUtilities.IsAutoPropertyAccessorList`/`IsAccessorWithoutBody` in Core, `ConditionalGroupUnitUtilities.IsWithoutBody` moved there | Accept | The issue's goal names Core; Core already shipped in the analyzer package; no assembly is a public API | Behavior byte-identical (tests unchanged) | 5e508e3 |
| 17 | Implementer | Keep `LineBreakDetection.IsAutoPropertyAccessorList` as a one-line forwarder | Accept | It holds no copy of the predicate; existing `LineBreakDetectionTests` call it | – | 5e508e3 |
| 18 | Implementer | #1654: `IsOwnedGap` excludes every equals-value `=` gap, not only parameter defaults | Accept | Matches the owner's reach (`LineBreakAssignmentRewriter`); inside a list element only a parameter default reaches it | Output unchanged | 5e508e3 |
| 19 | Implementer | #1519: `VisitAccessorList` kept for event lists (split instead of deleted) | Accept | `EventAccessorListTargetGetsItsBracesPlaced` pins node-level event-list placement | Output unchanged | 5e508e3 |
| 20 | Auditor | Add a rewriter-alone test pinning #1519's single owner (hint) | No | Non-blocking hint; the audited tree meets the issue's purpose and output is byte-identical to main; a new test now forces a re-audit for no output gain | Internal | – |
| 21 | Auditor | `new C /** c */   { X = 1 }` (pre-existing on main) | Dropped, not a follow-up | A comment inside an object creation is a rare input class (policy, Code-fix coverage); output is stable and unrelated to the run | Unchanged from main | – |
| 22 | Auditor | RH2001 fix's accessor-body check, `ArgumentAlignmentContributor.AlignDictionaryKey` | Not copies of the run's decisions; no follow-up | Auditor: different decisions/requirements | – | – |

## Follow-up candidates

- #862 (01-spec-author): a fifth inline copy of the auto-property predicate in `RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider`, and a single-accessor test in `Reihitsu.Core/ConditionalGroupUnitUtilities.cs` that the issue's rg matches — scope candidates for #862 itself (decide after skeptic), not yet follow-ups.

- 02-skeptic: RH3004 code fix drops `static` when turning `static delegate (int x) {...}` into a lambda (RH3004-003 covers only `async`) — carries an output question, written in 02-skeptic.
- 02-skeptic: other end-of-line whitespace removers (documentation-comment phase, expression-body transforms, `TargetWriteBackUtilities`); stale `EndOfLineWhitespace` remark about node-level write-back.
- 02-skeptic: the join behind `=` in front of an assigned collection initializer's `{` is split between two rewriters.
- 02-skeptic / decision 7: `HasAttributedAccessor` copied three times; "stays inline" test copied.
- 02-skeptic / decision 8: FMT-BREAK-022 has three more implementations (property pattern clause, parenthesized pattern, complex element initializer).

## Worklist / next step

- Done: claim, draft PR, prepare.sh.
- Done: spec author (01-spec-author.md, 81353a7).
- Done: skeptic (02-skeptic.md, 6be09c4); all six proceed, no output questions.
- Done: test implementer (03-test-implementer.md, 1d61757); 29 intended failures (13 #1517, 6 #1654, 10 #1989).
- Done: implementer (04-implementer.md, 5e508e3 + b6cfdc7); all tests pass.
- Done: cleaner (05-cleaner.md, c90a9bc, clean); spec author status follow-up (06, dc5454c, change doc Accepted).
- Done: spec checker (07, e463ed7, consistent). Build green.
- Done: auditor PASS (08-auditor.md, ff05bc1). **Audited SHA: df914c809c4afdd877055aa4be6adfb3c3c60dde** (main af11578).
- Follow-ups filed (10-issue-manager.md, f44af7a): #2021 (RH3004 static, bug), #2022 (EOL removers), #2023 (split join behind =), #2024 (HasAttributedAccessor), #2025 (FMT-BREAK-022 others).
- Next: validator; issue manager done with the 5 follow-up candidates; then note, delete sdd/work, trigger commit, publish.
