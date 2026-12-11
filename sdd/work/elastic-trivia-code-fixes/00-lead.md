# Lead — elastic-trivia-code-fixes

- Issue: thoenissen/Reihitsu#2194 — "Code fixes: nodes built with SyntaxFactory carry elastic trivia that a second formatter re-lays". Labels `analyzer`, `maintenance`, `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/hopeful-ramanujan-pqcec9` (session-designated). Draft PR: #2247.
- Slug: `elastic-trivia-code-fixes`.
- Lane: **bug fix**. Reason: the issue reports an observed-versus-expected difference (a fix's cleanup re-lays trivia outside the changed node: outdented directives, re-indented comment lines, emptied whitespace-only lines, `\n` in a CRLF document), confirmed for RH2001 and suspected for other fixes that build tokens with `SyntaxFactory`. A candidate shown unaffected ends as a test only, which the bug-fix claim covers.
- Roles: skeptic (premise and reachability, candidate enumeration) → test implementer (reproductions per candidate, LF and CRLF) → implementer → cleaner → spec checker → auditor → validator. Spec author: skipped unless a clarification is needed (bug-fix lane).
- Intake check: no single scripted input — the issue names a class of candidate fixes without a concrete input per fix, so no script runs its input at intake. The skeptic keeps the premise check and the test implementer reproduces per candidate.
- Maintainer clarifications: none. The only comment is an agent triage note (milestone 1.8.0, own run).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Scope of the run | Fix RH3103 only (option a). Its fix must not add a second private copy of RH2001's elastic-trivia removal: if the cause is removed by stripping elastic trivia, RH2001's removal moves to one shared owner in `Reihitsu.Analyzer.CodeFixes` used by both; otherwise the RH3103 fix builds its tokens with explicit trivia. The test-side check of the rule by its cause across all code-fix tests (option c) becomes a follow-up | Only RH3103 changes text outside its node; option c touches every code-fix test and would first need the attribute-merge commas made explicit, a different mechanism | RH3103 outputs on the line of the type stay as today (pinned by tests, SHARED-FIX-006 decides the failing cells); no other fix changes | 58b9935 |
| 2 | skeptic | RH3005 latent elastic marker | Leave it | It changes no visible text; out of the run's failing class | No output changes | — |
| 3 | skeptic | Attribute-merge commas written explicitly | Leave; part of follow-up for option c | Changes no output; a different mechanism | No output changes | — |
| 4 | skeptic | Issue goals (`agent-filed`) | Drop "elastic-trivia removal has one owner" as a prescribed mechanism (decision 1 keeps one owner if a removal is used); narrow "each candidate shown unaffected by a test" to RH3103 regression tests under LF and CRLF (single fix and Fix All), plus coverage-first pins for candidates that carry elastic trivia; candidates that create none get no test | The skeptic showed only RH3103 is affected; coverage-first | Goals changed are internal (tests, structure); PR uses Closes #2194 since the purpose is met | — |
| 5 | skeptic | Architecture finding (FC-015): the rule "a fix's output carries no elastic trivia" is stated only in comments of six fixes | Fix narrowly (decision 1); file the structural change (state it once as a SHARED-FIX requirement and check it by its cause for code fixes) as a follow-up | Refusing is not applicable; a structural change touches every code fix, beyond the components the run changes | Nothing visible | — |
| 6 | test implementer | Block comment behind the reported type is duplicated on `main` (`private Nullable<int> /* c */ _n;` → `private int /* c */? /* c */ _n;`, also with the name on the next line); safety rail (SHARED-FIX-003) in the method the run changes | Take in as an adjacent fix: the fix is withheld when the reported type's trailing trivia holds a comment (the reading of RH3103-005 "a comment outside the angle brackets" that refuses). Spec author clarifies RH3103-005 to name the trivia behind the type; test implementer adds the tests (single fix, name on same line and next line); implementer carries it out | Same method, a few lines, gets a test; a comment between a type and its name is a rare class, refused (`sdd/policy.md`, Code-fix coverage) | Withholding a fix for a rare class puts nothing in question (`maintainer.md`) | — |
| 7 | test implementer | Follow-up candidate: RH3103 withholds for `//` or own-line comments around the type outside the name span | Dropped, not a follow-up | Comments between modifiers/type and name are a rare input class; the candidate only serves it (lead.md, Follow-ups) | Nothing changes | — |
| 8 | implementer | One elastic marker stays behind the `?` when the next token is on the same line | Accept | That gap can hold only whitespace (a comment withholds the fix, a line break ends the line), so the cleanup touches only that one gap; writing it explicitly would predict the workspace formatter's spacing per following token, which `sdd/policy.md` rules out | Same-line outputs stay as pinned (`int? _n`, `int? ?? 0`) | 58b9935 |
| 9 | auditor | Audit 1 findings (`08-auditor.md`) | Repair round 1: #1 (PR-introduced, documentation comment behind the type in `Parse` mode is leading trivia of the next token, guards miss it) routed to spec author (restate RH3103-005 by the cause), test implementer (cells a–d, LF/CRLF, one `None`-mode row; plus #2), implementer. Not an architecture finding of a repeated class (first audit). #2 (low, unused `behindType` parameter) to test implementer. Hint (trailing whitespace behind a type that ends its line kept as written, input carries RH5602) goes to Review notes | Same requirement / PR-introduced | Withholding for a rare class (comment between a type and its name) puts nothing in question | — |
| 10 | auditor (repair 1) | Hints: zero-width missing next token in code with a syntax error; doc comment in front of the type differs by documentation mode (on `main`, nothing moves); summary wording | Not acted on, no follow-up | Code with a syntax error and comments between modifiers and type are rare input classes (`sdd/policy.md`); the front-of-type case moves no comment; wording passed audit 1 | Nothing changes | — |

## Follow-up candidates

- State "a code fix's output carries no elastic trivia" once as a SHARED-FIX requirement and check it by its cause across code-fix tests (FMT-PIPE-034 / `PhaseTreeRoundTrip.FindElasticTrivia` analogue); includes making the attribute-list merge (RH5502–RH5531) write its comma space explicitly and RH3005's latent marker. Source: `01-skeptic.md`, architecture finding.
- RH3005 swap moves a multi-line operand's first line but leaves its later lines in their old columns (`1 < Get(x,` / `_a)` → `_a)` stays at column 30; RH5203 reports it). Source: `01-skeptic.md`.

## Audit

- Audit 1: base 268afcf, head 91bddc0, verdict findings (#1 high, #2 low). Repair round 1 of 3.
- Audit 2 (repair 1 only): head f7477b8, verdict pass (`14-auditor.md`, efe6870). **Audited SHA: f7477b8.**
- Review notes for the PR: trailing whitespace behind a type that ends its line (`Nullable<int>···` + name on next line) is now kept as written (base removed it with CRLF drift); input carries RH5602, rare class.

## State

- Last step finished: auditor on repair 1: pass. Issue manager (`16-issue-manager.md`, d25a7c4): filed #2254 (elastic-trivia rule stated once) and #2253 (RH3005 multi-line operand).
- Next step: validator → `15-validator.md`; then publish (issue manager with 2 follow-ups, note, delete sdd/work, trigger commit, PR body).
