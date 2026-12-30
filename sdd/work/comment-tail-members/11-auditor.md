Role: auditor
Commit: bdd227b1559b440e20da7de709f1d7f523be1a8a
Verdict: pass

The prompt held no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of bdd227b against `origin/main` a28f32e (merge base a28f32e, `git ls-remote` equal). The one later commit, cc4955d, adds `10-spec-checker.md` only. `scripts/lane-check.sh behavior-change`: confirmed. The diff is what handovers 04 to 09 describe: 16 files under `src/Reihitsu.Analyzer.CodeFixes`, 35 test files, 8 files under `sdd/specs`, the change doc, and this run's folder.

Executed besides static tracing (fixtures outside the repository, `scripts/apply-fix.sh`, LF and CRLF, on this tree and on an export of `origin/main`):

- 2,644 fixtures for the 32 rules that separate members (the callers of `FormatMemberOnLinesOfItsOwnAsync`, the eleven attribute rules, RH7101). Axes: the changed member on either side; 16 gaps (both comment kinds, two comments, a one-line comment next to a multi-line one, no whitespace, one line, a line break behind or in front of the comment, `//`, `#pragma`, `#region`, `#if`); a brace instead of a sibling; a sibling on both sides; the comment between two other members; a type on one line; for type rules also a file, a namespace, a file-scoped namespace, and a `using` directive in front. Every cell SHARED-FIX-020 withholds has no fix; in every other cell, status and output equal those of `origin/main`. No invalid result, no missing convergence, no line-ending drift, no difference between LF and CRLF.
- 24 fixtures for enum members, extension blocks, top-level statements, nested members, and U+0085 (RH5517, RH5417, RH5505), and 4 for local functions and a delegate (RH5110, RH3208): as SHARED-FIX-020 states.
- 8 inputs with syntax errors (skipped tokens, conflict markers, an unterminated comment), through a throwaway program, for RH5113 and RH5513: see hint 1.

Issue #2074 (`agent-filed`): the code-fix part and "the specs state the comment-gap case once" are addressed; the formatter part and the shared decision for the rewriter are out of scope (`00-lead.md`, row 9; FMT-UNSUP-026). The last issue comment states the same remainder.

## Findings

_N/A — no confirmed finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `IsMultiLineCommentGap(left, right)`: the gap reaches over two lines without a separating line break | trailing trivia of `left`, leading trivia of `right` | `SharesLineWithSiblingMember` (gap on one line) in `BreakGaps` and the attribute base; `AreSeparatedByEndOfLine` | Same two trivia lists. One line, multi-line comment, and separated are disjoint and cover every gap | ok |
| `SharesLineWithSiblingMemberAcrossMultiLineComment(member)` at 14 registration sites | the gap in front of the member's first token and the one behind its last | `BreakGaps`, which reads the same two gaps and the same `IsGapToSiblingMember` | Agrees. Asked independently of the line the chain starts on, as SHARED-FIX-020 states (type on one line) | ok |
| `SharesLineAcrossMultiLineComment(list)`, member part | both gaps of the member that carries the list | `TryGetGapInFrontToBreak`, `ApplyCodeFixAsync` (gap behind) | Agrees; a list of a local function, an accessor, an assembly, or a module is no member and is passed | ok |
| The same, enum part: first list, behind a comma | the gap between the comma and the list's `[` | `HasViolationInFrontOfList`: the first list (`SpanStart` equal), any token in front but a list or a label | In an enum, the token in front is the comma or the opening brace; the brace separates no member. A later list and the gap behind the member are left out, as SHARED-ATTR-032 and SHARED-ATTR-026 lay them out | ok |
| Restriction to members in RH5110 and `ExpressionBodyToBlockCodeFixProviderBase`, to a property in RH5111 | node kind | the same type test in each fix's `ApplyCodeFixAsync` | Identical | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A gap whose only line breaks lie inside a comment | `BlankLineCodeFixUtilities.IsMultiLineCommentGap` (`rg "HasLineBreakBetween\(\|AreSeparatedByEndOfLine\("`) | one owner; the private copy became the shared method |
| A multi-line comment joins a member to a sibling | `BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment`; read by all 15 sites, and every provider that calls `FormatMemberOnLinesOfItsOwnAsync` or `BreakGap` asks it | one owner |
| Which fixes separate members | SHARED-FIX-007 (list), SHARED-ATTR-026 and SHARED-ATTR-032; SHARED-FIX-020 points to them | ok |
| The condition in the specs | SHARED-FIX-020; SHARED-GETONLY-008, SHARED-ATTR-026, SHARED-ATTR-032, RH2001-007, RH5110-006, RH5111-005, RH5113-005 refer to it | one statement |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne`, 31 classes | withheld on either side, for the comment kinds that escaped before | an action registered for any reported diagnostic | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`: exact diagnostics, every one asked, `Parse` and `Diagnose`, LF and CRLF | adequate; each provider has a row that fails without its guard |
| `NoFixIsOffered…` for file, namespace, top-level statement, extension block, type on one line, enum behind a comma | the owners of the list | as above | the same helper, or `VerifyNoCodeFixIsOffered` as a console application, LF and CRLF | adequate |
| `FixIsOffered…` (RH3202, RH5110, RH5111, RH5113, RH5412, RH5417, RH5505, RH5513, RH5517, RH5530, RH6024) | the other side of each condition | no fix, or any other text | exact fixed text, LF and CRLF | adequate |
| `FixAllLeavesAMember…`, `FixAllSeparatesAMember…` (RH5417) | a Fix All leaves the withheld member and corrects the others; single fixes give the same text | another text, or another number of iterations | `Verify` with markup in the fixed states | adequate |
| `WithholdsFix` tests of RH3209 and RH3210 | the condition SHARED-GETONLY-008 stated holds under SHARED-FIX-020 | a fix offered | unchanged; tag added | adequate |

Visible output (check 10): every withheld value is decided by answer 2A or follows it (`00-lead.md`, rows 1 to 3, 5, and 7; the change doc, *Decisions*). Every offered value equals the output on `main`, demanded by SHARED-FIX-007, SHARED-ATTR-026, or SHARED-ATTR-032. No rule page changes.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-015, FC-016, FC-019, FC-020, FC-021, FC-027 — checked, hold: tables above and the sweep.
- FC-004, FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045 — the change only withholds fixes; it writes no text, reads no type, renames nothing.
- FC-007, FC-008, FC-009, FC-030 — every fix still offered gives the output of `origin/main` and converges in the sweep; a withheld fix is not registered; Fix All registers each fix anew on the current document.
- FC-010 to FC-014, FC-028 — no formatter code and no analyzer changes; the formatter refuses the shape (FMT-UNSUP-026).
- FC-017, FC-033, FC-034 — assertion table; the tests hold the reported shape itself.
- FC-031 — the changed summaries and the comments that list a guard's reasons (RH3202, RH3203, RH5401, RH5404, RH5419, both base classes, `BlankLineCodeFixUtilities`) describe the new code. No `TODO`, no tracker number.
- FC-032 — the cleaner's Release build and test runs follow the last compiled change (b4b745e); later commits change Markdown only.
- FC-035 — withheld values come from the answer, offered ones equal `origin/main`, re-run here.
- FC-037 — no text-only claim is made.
- FC-038, FC-039, FC-041, FC-043 — no shape is declared and no `FindUnsupportedSyntax` call changes. FC-040 is retired.
- FC-042 — the guard is no second handling of FMT-UNSUP-026: the code fixes run on documents no precheck has seen, and the node they ask about does not hold the comment.
- FC-044 — the guard reads trivia that is there and models no computed result.
- FC-046 — two neighbour-token lookups for each registered diagnostic. Fix All over 500, 1,000, and 2,000 members of one class takes the same time as on `origin/main` (RH5113 26.9 s against 25.7 s, RH5513 66.4 s against 67.1 s at 2,000). See hint 2.
- The matrices on removed tokens, documentation-comment ownership, touching tokens, the last element, converted types, anchor tokens, ordering, and tab width do not apply: no such edit is added.

## Architecture findings

_None._

## Hints

1. The summary of `BlankLineCodeFixUtilities.IsMultiLineCommentGap` says only a multi-line comment can stand in such a gap; the sentence stood on `main` in another summary. In a document with a syntax error, a skipped literal that spans lines can too: for `[A] void M() { } @"a⏎b" int _z;`, RH5513 was offered and now is not. SHARED-FIX-020 withholds it as well (no separating line break, two lines) and has precedence over SHARED-ATTR-032. Nothing has to change.
2. Registering alone now walks the siblings of the member in Roslyn's `GetPreviousToken`, the cause `squad/deferred/attribute-list-fix-all-cost-many-members.md` records: asking for the fix of each of 4,000 RH5113 diagnostics in one class takes 0.45 s in total instead of 0.04 s (Debug build). One request costs about 0.1 ms, and Fix All does not change measurably.

## Follow-up candidates

_None._
