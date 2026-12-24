Role: auditor
Commit: a94a76af4e910dd53e591f2b5d6f1be52c0748a0
Verdict: pass, text cleanup

## Scope

Head a94a76a, base `origin/main` 59db1c6e98c9731537eb5e6e420be1e1dc5109d3 (`git ls-remote` agrees; it is the merge base, so it is merged). Delta against the published head bc0e8e3, which was audited with verdict pass:

- **What the branch adds beyond `main`.** The diff 59db1c6..HEAD against the diff 2ad336e..bc0e8e3, file by file. They differ only in the change doc, five specs, one deferred entry, the RH5111 provider, seven test files, and this folder. The four merges replayed with `git merge-tree`: the committed merges differ from the automatic ones only in the conflict files the handovers name.
- **Where the two sides meet.** No file under `src/` was changed by both sides when the merges began; the RH5111 provider is the one where the branch now takes back what `main` added. Read: the branch's whole `src/` diff, `main`'s code-fix diff, and of `main`'s `Reihitsu.Core` and formatter diffs the comment-space, joined-gap, joined-construct, region, blank-line, and precheck parts. Not read: `main`'s analyzer diffs, `TightTokenUtilities`, and the single spacing rules, which no code of the branch calls. The seams were run (below).

The three region-header tests and their cause are left out, as the prompt says. `sdd/work/rh7303-header-regions/` is tracked by `main`, not added here. `scripts/lane-check.sh behavior-change`: confirmed.

The prompt carried no intended fix, cause, or hoped-for verdict.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `squad/deferred/member-line-break-rule-three-owners.md`, line 14 | FC-031 (a text that describes the former behavior) | – | PR-introduced | It says of the whitespace a separated member copies: "(a tab stays a tab today)". The separated member copies the start of a line that begins with a member, so a tab there is one RH5601 reports, and SHARED-FIX-015 withholds the fix. Run: RH3202 on a class with the line `→int _a; public int M() => _a;` is `no-fix-offered`. The first audit did not report it | Delete the parenthesis; the rest of the sentence holds without it |

Why text cleanup: the finding is one parenthesis in a deferred-register entry. It reaches no compiled behavior, diagnostic, rule metadata, or test. A search of the register for tabs found no other untrue statement.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5111 fix for a tab (`HasTabInsideLineInFrontOfAssignment` removed) | Was: whitespace trivia from the chain's start to the assignment. Now: the whole document, in `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` | `FormattingTextAnalysisUtilities.GetReportedTabs`, which RH5601's analyzer and fix read | The new span holds the old one: every whitespace trivia with a tab is a reported tab. The provider is byte-identical to the one of 2ad336e | holds |
| Fix All of RH7303 and RH7310, which `main` moved from the batch fixer to `CreateFixAllProvider` | Each document | The sealed `RegisterCodeFixesAsync` | Both ask `MayOfferFixesAsync` | holds |
| RH6025 fix (new on `main`) | The document, through the shared base | RH5601 | A tab in the comment keeps the fix; one in the code or on a directive's line withholds it | holds |
| Kept semicolon (FMT-STRUCT-031) next to the space `main` writes at a comment (FMT-SPACE-046) | The gap between `}` and `;` | `CommentTouchUtilities` | `}/* c */;` becomes `} /* c */;`, `}// c` becomes `} // c`. `#region` in that gap: refused (FMT-UNSUP-023), no fix | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tab withholds a fix | `GetReportedTabs` (which tab), `ReihitsuCodeFixProviderBase` (whether a fix is offered); RH5202-008 is the named exception. No tab check came back with `main`; `RH5111-007` is named by no file under `src/` or `tests/` | one owner |
| Copy of a line start into code (SHARED-FIX-016) | `BlankLineCodeFixUtilities.CopyLineIndentation`. The fixes `main` added or changed copy no line start | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5111 tab class: `IndentingTabs…`, `TabElsewhereInTheCode…`, `TabInsideAnAssignment…`, `TabInFrontOfSomeAssignments…`, `TabInFrontOfTheOuterAssignment…` | A tab in the code withholds every fix of the document; a space keeps it | Any action offered; any other text with the space | `VerifyNoCodeFixIsOffered` and an exact result, LF and CRLF | adequate |
| `WrappedReceiverIndentedWithTabs…`, `TabInsideALineOfTheChain…` | The same, tab side only | Any action offered | `VerifyNoCodeFixIsOffered` | adequate; the space side is in `SpacesInFrontOfTheAssignmentKeepTheFix` |
| `TabInATextInFrontOfTheAssignmentKeepsTheFix` | A tab in a text counts as one column | Another column of `.C` | Exact result | adequate |
| RH5308 lone operator, two tests; RH6025, two tests | SHARED-FIX-015, both sides | As above | As above | adequate |
| RH7303, RH7309, RH7310: `ATabInTheCode…`, `ATabInALiteralOrAComment…`, `FixAllLeavesADocument…` | The same, and Fix All without registration | The second document changes, or loses its diagnostics | Exact states of both documents; each row asserts that it puts a tab in | adequate |
| `AnalysisCostVerifier` | Runs every action, as before | – | `GetAllDiagnosticsAsync` is now a lambda with the same call | unchanged behavior |

What `main`'s changed RH5111 tests pinned besides the tab is kept on the space side, with the same expected values. Run here (Debug): the RH5111 tab class, the lone-operator classes, RH6025, RH7303, RH7309, RH7310, and every `*TabTests` class: 782 passed; architecture: 367 passed.

## Seams run

41 fixtures, all compiling, for RH3004, RH3005, RH3202, RH3208, RH4109, RH5101 to RH5104, RH5109 to RH5111, RH5301 to RH5303, RH5305, RH5308, RH5402 to RH5404, RH5410, RH5417, RH5506, RH5513, RH6025, RH7004, RH7303, RH7310, and RH8303. Each of these rules gave at least one fix. The fixtures combine tabs in raw, verbatim, and interpolated raw strings, in comments, and at line starts inside comments with what `main` changed: joined tuple types and array brackets, wrapped property and indexer heads, a lone `?`, `:`, or `&&`, a comment that touches code, and removed regions. Each ran once with the tabs and once with one space for each tab, under LF and CRLF:

- The two results are the same apart from the tabs in all of them, as the change doc states (one tab counts as one column).
- No run is `invalid-result`, `not-converged`, or `no-progress`. In the results read (LF, with tabs), no text, comment, or directive is lost. Some fixtures end in `no-fix-offered` for a diagnostic whose code holds a comment or a region directive the fix refuses.
- One more fixture, RH5110 with text in front of a type's semicolon and spaces only, gives the same on bc0e8e3 and on this head.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — the one changed guard is wider than the one it replaces; both sides of it are tested.
- FC-004, FC-005, FC-019 to FC-022, FC-030 — the seams above; the delta changes no edit.
- FC-006, FC-023 to FC-026, FC-029, FC-036, FC-045 — the delta builds no node, renames nothing, and reads no type.
- FC-007 to FC-009, FC-018 — convergence as above; Fix All per document; no provider goes around the sealed registration.
- FC-010 to FC-014, FC-016, FC-027, FC-028, FC-044 — the delta changes no phase and no analyzer; removing the RH5111 check removes a prediction. *Tab width across formatter phases*: every cell with a tab in the code no longer reaches a fix, and those with a tab in a text were run.
- FC-015 — *Policy ownership*.
- FC-017, FC-032 to FC-035 — *Assertion adequacy*; the space sides keep `main`'s expected values, so none was taken from the changed code.
- FC-031 — finding 2; the summaries and comments the delta changes under `src/` and `tests/` describe the code.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041 to FC-043 — the delta declares no shape; `FindUnsupportedSyntax` is asked about the same nodes. FC-040 is retired.
- FC-046 — the delta adds no walk; the tab verdict is computed once per tree.

Checks 1, 9, 10, 11: SHARED-FIX-015 and SHARED-FIX-016 hold for what `main` brought. The specs name RH5111-007 only as retired. The edit outside the issue, `AnalysisCostVerifier.cs`, removes the build error `main` brought. Every changed expected value is SHARED-FIX-015, which the maintainer decided with a complete list of exceptions. No special case is added.

## Architecture findings

_None._

## Hints

- For a raw string literal indented by a tab in the receiver (`a["""…"""]?.B`, below it `.C =`), the RH5111 fix puts `.C` away from the `?`. With spaces it does the same, and the check `main` had did not refuse it. It is the shape of `squad/deferred/rh5111-wrapped-link-behind-receiver-the-layout-moves.md`, whose list of receivers does not name a multi-line raw string literal.

## Follow-up candidates

_None._
