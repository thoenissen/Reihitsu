# Lead — deconstruction-local-declaration

- Issues: thoenissen/Reihitsu#1095 — `agent-filed` (goals are proposals). Milestone 1.9.0.
- Slug: `deconstruction-local-declaration`
- Branch: `claude/lucid-bohr-fns4ou` (designated by the session); draft PR #2378.
- Lane: **behavior change**. The issue asks for changed behavior of RH5029, RH5021, and the formatter's blank-line phase (FMT-BLANK-002), with a change doc first.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

## Intake check

Run on `main` at fbb4eb8 with the issue's input (`a++; var (b, c) = t; var d = b + c; M(d, t);` in a method):

- `scripts/format.sh`: inserts a blank line between `var (b, c) = t;` and `var d = b + c;`, and one between `var d = b + c;` and `M(d, t);`; none between `a++;` and `var (b, c) = t;`.
- `scripts/apply-fix.sh --diagnostics-only RH5029`: reports `var d` (line 7) only.
- `scripts/apply-fix.sh --diagnostics-only RH5021`: reports `M(d, t);` (line 8).

The goal does not hold yet — the run goes on. No accepted change doc contradicts it.

## Background (summarized)

The issue records a decision on Q1 of thoenissen/Reihitsu#1001 (an open-question issue from the RH5029/RH5021 spec work): reading B — a deconstruction declaration (`var (b, c) = t;`, `(int e, int f) = t;`) counts as a local declaration for RH5029, RH5021, and the formatter's blank-line rule, which share the predicate. With the input above, reading B means RH5029 reports `var (b, c)`, `var d` follows a declaration and is not reported, and the blank line separates `a++;` from the run of declarations. The issue also names "also observed" shapes from #1001: `var b = a; var (c, d) = t;` (today exempt from RH5021 as an assignment) and a statement such as `M(c + d, t);` directly after a deconstruction (today not reported by RH5021). It refers to thoenissen/Reihitsu#1087, where RH4117 owns every variable a deconstruction declares. The decision comment on #1001 carries the agent footer, so it is treated as part of the agent-filed proposal; the visible output changes still go to the maintainer as output questions before the test implementer.

## Maintainer answers

- Batch 1, Q1 (mixed deconstruction `(var h, f) = t;`): **B** — a deconstruction counts as a local declaration when its left side declares at least one variable; the mixed form counts too. Reason given: declarations are to be made to stand out, so the mixed form is separated as well.
- Batch 1, Q2 (discard-only left side `var (_, _) = t;`): **B** — it counts as a declaration because of its `var (…)` form; RH5029 and RH5021 report it and the formatter separates it.
- Batch 2, Q1 (empty statement / multi-line comment on the shared line, through FMT-BREAK-006): **A** — treated like a local declaration statement in the same place; line broken behind `;` / `*/` and the blank line inserted, as the change doc shows.
- Batch 2, Q2 (labeled deconstruction `L: var (b, c) = t;`): **A** — unchanged from `main`; not a local declaration.
- Batch 2, Q3 (rule-page sentence on RH5029 and RH5021): **A** — add the sentence as the change doc quotes it.
- Change doc accepted by the lead; its draft matches every answer. Status set to Accepted by a status-only spec-author follow-up before the spec checker.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Do other expression statements that declare a local (`out var` argument, pattern variable such as `_ = o is int n;`) count as local declarations too? | No: write them as non-goals of RH5029 and RH5021; they stay expression statements | The issue and #1001 Q1 name only deconstructions; their output does not look wrong | Their output stays as on `main` | 7174316 |
| 2 | spec author | `(var _, f) = t;` (a declared discard in a mixed tuple) | Counts as a local declaration | Answered pattern: Q2 B counts a left side by its declaration syntax, not by whether it binds a variable, and Q1 B counts a left side that holds any declaration; the declaration syntax gives exactly one output. Listed in the PR | Follows Q1 B and Q2 B | 7174316 |
| 3 | spec author | Where the shared predicate is stated | New SHARED-BLANK-009 in `sdd/specs/shared/blank-line-spacing.md`, referenced by RH5029-001, RH5021-001/002, FMT-BLANK-002 | One statement of the rule, so the analyzers and the formatter cannot drift | Spec structure only | 7174316 |
| 4 | spec author | One sentence on the RH5029 and RH5021 rule pages | Keep; it is part of the change doc's visible output changes asked before the test implementer | The pages describe what counts as a declaration | Asked with the batch before the test implementer | 7174316 |
| 5 | skeptic | Architecture finding (FC-015): what counts as a local declaration is decided in three places (`BlankLineSpacingPolicy` by statement kind, RH5029 registration + `IsRelevant`, RH5021 `IsRelevant`) | Change the structure in this run: one predicate in `Reihitsu.Core` (`BlankLineSpacingPolicy`), deciding from the statement rather than its kind, used by both analyzers and both formatter phases that read the policy | A narrow fix would change three copies of one rule (findings.md: the narrow fix would itself keep the second statement); stays within components the run changes; small, no new type | Structure only; outputs are those SHARED-BLANK-009 states | (implementer) |
| 6 | skeptic | Labeled deconstruction `L: var (b, c) = t;` | Not a local declaration; output unchanged from `main`; test on each side | SHARED-BLANK-009 counts an expression statement; a label hides every other statement kind the same way | Output stays as on `main` | (spec amendment) |
| 7 | skeptic | Two consequences through FMT-BREAK-006 (empty statement in front of a deconstruction; multi-line comment starting on the previous line) | Amend the change doc's visible output changes; ask with the batch before the test implementer | They are visible output changes of the change | Asked | (spec amendment) |
| 8 | spec author | Skeptic's note on a repeated gloss of SHARED-BLANK-009 in RH5021-002 and FMT-BLANK-002 | Leave for the spec checker's check against `sdd/README.md` | Spec wording only | Nothing visible | — |
| 9 | implementer | `RequiresBlankLineForStatementKind` takes the previous statement instead of its kind (row 5); one Core test helper's call breaks | Route the call-site edit to a fresh test implementer; no assertion changes | The test implementer owns tests | Internal API; no expected value changes | a096b38 |
| 10 | spec checker | Two findings (restated SHARED-BLANK-009 definition in FMT-BLANK-002, RH5021-001/002, RH5029-001; change doc's `Affected requirements` misses FMT-SPACE-024 and FMT-BREAK-056 examples) | Repair round 1: route both to a fresh spec author; cleaner skipped for this round (Markdown only); spec checker again | Same requirement, PR-introduced | Spec text only; examples unchanged | (repair) |
| 11 | auditor | Hint 1: RH5029's registered statement kinds repeat the kinds `IsLocalDeclaration` accepts | Cleanup → deferred register | A rule stated in two places (findings.md, cleanups go to the register) | Nothing visible changes | — |
| 12 | auditor | Hint 2: formatter test `DeconstructionDeclarationsInASwitchSectionAreSeparated` runs after the switch-brace phase, so it judges block statements | No change; Core and analyzer tests cover the switch section | Non-blocking; coverage exists | Nothing visible | — |

## Follow-up candidates

- RH5029 registration repeats the statement kinds `BlankLineSpacingPolicy.IsLocalDeclaration` accepts (`13-auditor.md`, hint 1) — `register` (cleanup: one rule stated in two places).

## State

- Last step: spec author `01-spec-author.md` handed over a shape question (mixed deconstruction `(var h, f) = t;`); asked as the first batch, with a neighbour on a discard-only left side.
- Spec author `02-spec-author.md`: spec written (7174316), change doc Draft. Lane check confirmed behavior-change.
- Skeptic `03-skeptic.md`: proceed (8d97967); amendment + architecture finding decided (rows 5-7).
- Spec author `04-spec-author.md`: amendment written (1e4dc9d).
- Batch 2 asked (before the test implementer): Q1 FMT-BREAK-006 consequences, Q2 labeled deconstruction (row 6), Q3 rule-page sentence. Answered 1A, 2A, 3A.
- Test implementer `05-test-implementer.md`: tests written (739750b); failures are the expected ones.
- Implementer `06-implementer.md`: tests pass (a096b38), one test call-site to adapt.
- Test implementer `07-test-implementer.md`: call site adapted (0243bae).
- Cleaner `08-cleaner.md`: clean (5ac6dd5).
- Spec author `09-spec-author.md`: change doc Accepted (98077ee).
- Spec checker `10-spec-checker.md`: findings (f83d7d4). Repair round 1 of 3.
- Spec author `11-spec-author.md`: both findings repaired (8956899).
- Spec checker `12-spec-checker.md`: consistent (cf8e3c5).
- Merged origin/main (82ad10a, tooling only) as 091144b; Release build green.
- Auditor `13-auditor.md`: pass. Audited SHA: 06d4eaf (handover commit a9e7983).
- Next: validator.
