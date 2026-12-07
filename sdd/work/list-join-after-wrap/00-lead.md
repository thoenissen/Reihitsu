# Lead — list-join-after-wrap

- Issues (prompt order): thoenissen/Reihitsu#2060 (`agent-filed`), thoenissen/Reihitsu#2061 (`agent-filed`)
- Branch: `claude/squad-2060-2061-ufe4zu` (designated by the session); draft PR thoenissen/Reihitsu#2147
- Slug: `list-join-after-wrap`
- Lane: behavior-change
- Base at claim: `origin/main` 1bdd5c1

## Lane and reason

- #2060: requested changed formatter output — an argument list whose only wrap is a member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`, `M(e⏎?.B, y)`, `M(x = e.⏎B, y)`) should return to one line after the join. Today it stays one argument per line. Behavior change; the visible output is an open output question (A: one line, B: keep today's output).
- #2061: a collection expression wrapped only inside an element. The issue body records a maintainer answer: B, today's output is kept (judged on the lines as written), and states it in FMT-BREAK-022, which main now carries (merged with thoenissen/Reihitsu#2126; see FMT-BREAK-022's first bullet, "Whether one of them spans several lines ..."). What is left for this issue is to confirm that the spec requirement and regression tests cover the issue's inputs under both line endings, and add tests where they do not. On its own that is the tests lane, which the behavior-change claim admits (tests → bug fix → behavior change). The maintainer's triage put both issues in one run.
- Roles: all roles of the behavior-change lane (spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator); the issue manager before publishing if there are follow-up candidates.

## Maintainer clarifications (summarized)

- Triage, 2026-12-01 (comment on both issues, carries the agent footer, so it is a proposal under `sdd/policy.md`, *Issue intake*, though it records a maintainer decision): milestone 1.7.0; one run for both issues on the `line-breaks.md` chain; both are gaps in the "list returns to one line after a join" statement that thoenissen/Reihitsu#2055 added; if the two turn out not to share a mechanism, #2061 would move to its own run.
- #2061 body, "Maintainer answer": B — a collection expression is judged on the lines as written; a wrap only inside an element leaves it one element per line. Recommendation A not taken. Stated once in FMT-BREAK-022.

## Maintainer answers

- Batch 1 (shape question, #2060): the maintainer answered "as recommended", i.e. **1A** — an argument list whose only wrap is a member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`, `M(e⏎?.B ?? 0, y)`, `M(x = e.⏎B, y)`, `M(x =⏎e⏎.B, y)`) returns to one line; and **2A** — parameter lists (`void P(int a = K⏎.V, int b = 0)`) and attribute argument lists (`[A(K.⏎V, 1)]`) follow the same layout. The boundary inputs shown (`M(e.F⏎.G(), y)` stays wrapped, `M([e.⏎B, y], y)` keeps the collection one element per line, `M(e.G⏎(), y)` already one line) stay unchanged.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Two issues need different lanes on their own (#2060 behavior change, #2061 at most tests)? | One run in the behavior-change lane, no split escalation | The maintainer's triage put both into one run; #2061's remainder (tests) fits the wider claim along the widening order | Lane choice is internal | 322d090 |
| 3 | Spec author | Where the member-access join's effect on FMT-BREAK-012 lists is stated | The spec author's proposal: a new requirement modelled on FMT-BREAK-047, with FMT-BREAK-012 and FMT-BREAK-014's "judged once … joined" sentences naming it and a cross-reference in FMT-BREAK-020 | Follows the precedent FMT-BREAK-047 set for the assignment join, so the lists' judgment reads alike for every join | Spec structure is internal; the output is the maintainer's answer 1A/2A | — |
| 4 | Spec author | `e[e.⏎B,⏎y]` gives `e[e.B,⏎y]` then `e[e.B, y]` on the next pass: output question or demanded? | Demanded by unchanged requirements (FMT-PIPE-004 idempotency, FMT-BREAK-014): `e[e.B, y]`; no question | The only stable output FMT-BREAK-014 allows; a bug fix back to unchanged requirements | Unchanged requirements decide it | bc45283 |
| 5 | Spec author | Code-fix results that change (RH5101, RH5111, RH5308, RH5305, RH3202 fix results `M(e.B,⏎y)` → `M(e.B, y)`): separate output question? | No: covered by answer 1A — the fixes format through the formatter and show the answered layout | The answer decided the layout of the list itself, whichever surface formats it | Covered by the maintainer's answer 1A | bc45283 |
| 6 | Skeptic | Index-list holders `e?[e.⏎B,⏎y]`, `e[e⏎.B,⏎y]`, `new E { [e.⏎B,⏎y] = 1 }` fail the second pass like `e[e.⏎B,⏎y]` | Extend decision 4 to all four holders; taken into the run as part of #2060 (same component, tested) | FMT-BREAK-014 and FMT-PIPE-004 already demand the one-line result | Unchanged requirements decide it | — |
| 7 | Skeptic | Spec wording points 1–4 of 03-skeptic (third remaining-line-break case with the `.H()` example; drop the false "every other join" claim; four index-list holders in the change doc; examples/owners as FMT-BREAK-059 names them) | Take all four; routed to a fresh spec author as an amendment | The skeptic's evidence shows the draft's claims wrong or incomplete | Spec text only; outputs follow answers 1A/2A and unchanged requirements | — |
| 8 | Skeptic | Architecture finding: `LineBreakListRewriter` judges "element spans lines after the phase" three ways; the spec repeats "judged once … joined" in a dozen requirements | Change the structure only as far as the run needs it: the member-access judgment for FMT-BREAK-012 lists must have one owner shared with the existing indexer-parameter judgment of the chain joins, not a second copy. Do not change the attribute-list join (visible outside the run). Unifying the remaining judgments and consolidating the spec's repeated statement is a follow-up | A narrow fix would add a second copy of a judgment that already exists (`findings.md`, *Architecture findings*); the rest would change outputs outside the run | The attribute join's output stays as on `main`; follow-up carries it | — |
| 9 | Skeptic | #2061: inputs `new[] { x⏎+= 1, y }` and `[x.⏎GetHashCode(), y]` lack exact tests | Test implementer adds them, LF and CRLF | Issue's "Done when" asks for each input | Pins today's output, which answer B keeps | — |
| 10 | Skeptic | Follow-up 2: a `/** */` comment in front of a chain's first link inside an argument gets a blank line | Dropped, not filed | Rare input class: a comment inside an argument list is reported by RH5038 (`sdd/policy.md`, *Code-fix coverage*) | Not changed | — |
| 11 | Auditor (repair round 1) | Finding 1 (architecture): RH5109's fix lays out parameter lists itself and now disagrees with FMT-BREAK-061 (`void P(int a = K⏎.V, int b = 0, int c = 0)`); same mismatch already on `main` for FMT-BREAK-047 | Fix narrowly: RH5109's fix result stays as on `main`; the spec author records the divergence in RH5109's spec (RH5109-003 `Why:`) and corrects RH5102-003's sentence that the fix puts every argument on its own line; the structural change (RH5109's fix laying out through the formatter) is a follow-up that carries the output question | Changing RH5109's fix would change its visible result (an output question) and a structure outside the run's component; the divergence pre-exists for the assignment join | RH5109's fix result unchanged from `main`; spec text only | — |
| 12 | Auditor (repair round 1) | Finding 2: FMT-BREAK-061's "an indexer's parameter list is joined by FMT-BREAK-058 instead" reads as an exclusion; `int this[int a = K⏎.V, /* c */ int b = 0]` now becomes one line | Spec author corrects the sentence and lists the shape in the change doc | Output covered by answer 2A; text only | Covered by 2A | — |
| 13 | Auditor (repair round 1) | Hint: `IsMultiLineAfterLaterJoins` summary omits its caller `HasElementSplitSignal` | Cleaner corrects the doc comment, proven text-only | Comment accuracy (FC-031) | Comment only | — |
| 14 | Repair round 1 | Spec author's new examples (RH5109-003 `P`/`Q`, RH5102-003 inline shapes, FMT-BREAK-061 indexer-with-comment) have no tests; RH5109-003 also names FMT-BREAK-015 | Accept the FMT-BREAK-015 addition (verified divergence, text only); route the examples to the test implementer as part of round 1 | Spec examples need covering tests; outputs are today's code | Characterization of today's outputs, covered by 1A/2A and RH5109 unchanged | 648abe3 |
| 15 | Auditor 14 (pass, text cleanup) | Finding 3: RH5109-003 and the change doc cite FMT-BREAK-047 for a parameter default's `=`; owners are FMT-BREAK-015/016. Hint: RH5102 row indentation notation | Spec author corrects the citations and the notation; proven text-only against audited 412c37c, no second audit | Documentation finding only (`lead.md` section 7) | Text only | — |
| 2 | Start | GitHub MCP server not available in this session | Read issues and manage the PR through `gh api` REST | The session environment provides only `gh api` | Internal tooling | — |

## Follow-up candidates

- (03-skeptic, follow-up 1) Output question outside the run: a parameter's attribute list joined inside a list element keeps the list wrapped — `void P([A]⏎int a, int b)` → `void P([A] int a,⏎int b)`; `M(([A]⏎int a) => a, y)` stays wrapped. Options A (one line, recommended by the skeptic) / B (keep). Related test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList`.
- (03-skeptic, architecture finding; decision 8) `LineBreakListRewriter` decides whether a list element spans lines after the phase in three ways (`HasElementSplitSignal`, `IsMultiLineAfterAttributeFormatting`, `IsMultiLineAfterLaterIndexerParameterJoins`), and `line-breaks.md` repeats the "judged once … joined" list in FMT-BREAK-012, 014, 018, 039, 040, 041, 046, 047, 053, 056, 058, 059, 061, with lists that already disagree. One owner for the judgment and one statement in the spec.
- (09-auditor, finding 1; decision 11) RH5109's code fix lays out parameter lists itself instead of through the formatter, so its result disagrees with the formatter after the joins of FMT-BREAK-047 and FMT-BREAK-061 after the joins inside a parameter — FMT-BREAK-015 (`int⏎a`, `a⏎= 1`, `nameof(K⏎)`), FMT-BREAK-016 (`a =⏎1`), FMT-BREAK-061 (`K.⏎V`, `K⏎.V`); checked members per 14-auditor — e.g. `void P(int a = K⏎.V, int b = 0, int c = 0)`: fix → one parameter per line with the wrap kept; formatter → one line. (Not FMT-BREAK-047, which 09 named wrongly.) Output question for RH5109's fix result: A — format through the formatter (one line); B — keep.

## Worklist / next step

- Spec author (01, commit 9737da2): #2060 shape question (1: argument lists A/B; 2: parameter and attribute argument lists, only if 1 is A); #2061 no spec change needed (FMT-BREAK-022 already states answer B). Internal choice pending answer: new FMT-BREAK-061 modelled on FMT-BREAK-047 vs. extending FMT-BREAK-012 only.
- Batch 1 answered (1A, 2A). Spec author 02 (bc45283): FMT-BREAK-061 added, change doc `sdd/changes/2026-12/member-access-join-list-layout.md` (Draft). Lane check confirmed.
- Skeptic 03 (8541c06): #2060 proceed; #2061 proceed narrower (tests only). No output questions.
- Spec author 04 (b950277): amendment done, change doc Accepted. No output questions open before tests (the chain-layout case `M(e⏎.G().H(), y)` keeps today's output).
- Test implementer 05 (16b888f): #2060 51 formatter tests (32 fail for the right reason) + 5 code-fix tests (10 rows fail); #2061 two tests, pass. No follow-up candidates.
- Implementer 06 (08d004b): all tests pass (Debug); one file `LineBreakListRewriter.cs`, +42/-18; one chain-layout owner shared by every list kind of the run. Angle-bracket lists keep `IsMultiLineAfterAttributeFormatting` (decision-8 follow-up).
- Cleaner 07 (cd175c5): clean, Release 0 warnings.
- Spec checker 08 (0affacc): consistent, no findings. main unchanged since claim (1bdd5c1); no open output questions.
- Auditor 09 (a952f98, audited 941b03a, main 1bdd5c1): #2060 findings (1 medium architecture, 1 low text), #2061 pass.
- Repair round 1 worklist: spec author (decisions 11, 12) → cleaner (decision 13) → spec checker → auditor (repair only).
- Spec author 10 (648abe3): decisions 11, 12 done, text only.
- Test implementer 11 (603830d): decision 14 tests added, pass.
- Cleaner 12 (0a1fb2e): clean, decision 13 done, text-only proof PASS.
- Spec checker 13 (8bada0a): consistent, no findings.
- Auditor 14 (d3602f4, audited 412c37c): #2060 pass, text cleanup (finding 3); #2061 pass. Audited SHA: 412c37c.
- Spec author 15 (3ccfc25): citations fixed; text-only proof vs 412c37c PASS (lead re-ran on HEAD). No second audit.
- Issue manager 17 (55232f8): filed #2148 (param attribute list), #2149 (one owner for element-span judgment), #2150 (RH5109 fix vs formatter).
- Validator 16 running. Next: note, delete sdd/work, trigger, publish.
