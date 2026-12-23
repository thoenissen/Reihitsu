Role: auditor
Commit: 19df86e6fa84f7206d6c343b7ad8e1a45d3936bb
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta, round 2: `c5fb100..19df86e`. The checkout is the head; `git ls-remote origin refs/heads/main` and the merge base are both `1787428`. The diff is what handovers 16 to 19 describe: one statement and its summary in `CommentBlockLines.AddCode`, two new tests, one new row, and one optional parameter of a test helper. The scope did not grow, and the spec is unchanged. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed".

| Previous finding | Status | Evidence |
|---|---|---|
| #1 Fix All and the single fixes disagree | closed | As in `15-auditor.md`; `JoinLines` and the code fix are unchanged |
| #2 Quadratic analysis | closed | As in `15-auditor.md`; the repair adds one character read per token, no walk |
| #3 A comment below a misplaced directive counts as behind code | closed | The failing shapes of its table hold now (below) |

Harness outside the repository, removed afterwards, with the analyzer assemblies of `c5fb100` and the head built from copies of the two commits:

- 95 constructed inputs: 19 directive texts (every common directive kind, `#!`, `#:`, `#r`, an unknown one, a lone `#`, one with a comment behind it) behind `}`, `M();`, `/* a */`, an empty comment on two lines, and an interpolated verbatim string. In each, Roslyn keeps the directive as one skipped `BadToken` whose text ends with the line break, as the new summary says. `c5fb100` reports the paragraph break below each of them, the head none.
- 180,000 generated trees, most with broken code, half with documentation mode `Parse` and half with `None`, against an oracle written from RH3201-001 to RH3201-003 that reads the text and does not use `CommentBlockLines`; which comment documents a declaration it takes from the unchanged `CommentPositionUtilities`. 120,027 trees hold a token of skipped text that ends with a line break. LF, CRLF, CR, U+0085, U+2028, U+2029, and mixed line ends. `c5fb100` differs from the oracle in 4,095 trees, the head in none. In 4,095 trees the head reports fewer comments than `c5fb100`; in none does it report one that `c5fb100` does not. No analyzer threw.

## Findings

_N/A — no finding in the repair._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Code ends its line (`AddCode`, `_isBehindCode`) | last character of a token, a directive, or disabled text | RH3201-002, *follows code*: no line break outside the comments between the code and the comment | agrees on all trees above | ok |
| The same, for trivia | – | `SyntaxTriviaUtilities.EndsLine`, asked behind each trivia in `AddTriviaList` | same five characters (`LineEndingUtilities.IsLineTerminator`); both answer the same for directives and disabled text, and `EndsLine` alone still decides for line breaks and `///` comments | ok |
| Other tokens whose text ends with a line break | text of an interpolated verbatim string in front of a `{` at the start of a line, an unterminated literal | – | a further token of the literal or the end of the file follows directly, so no comment reads the value set there; such shapes were part of the generated trees | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which character ends a line | `LineEndingUtilities.IsLineTerminator`, reused | one owner |
| Which comment follows code (RH3201-002) | `CommentBlockLines`, used by the RH3201 analyzer only | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmptyLineOfACommentBlockBelowALineWithOtherContentIsNotReported` | RH3201-002: a comment below a line that ended is no comment behind code | a report of the paragraph break; `16-test-implementer.md` records 7 rows failing on `6be407a` for exactly this | `VerifyDiagnostics`: exact markup, LF and CRLF, both documentation modes; compiler errors ignored only here and in the next test, because the source cannot compile | adequate; the lone and the joined empty line are both covered |
| `EmptyLineNextToSkippedTextIsReported` | RH3201-001: the other side of the boundary | a missing report if skipped text always ended the line, or if code below a misplaced directive no longer counted | same helper | adequate |
| new row "Text between two comments on two lines" | RH3201-001, SHARED-FIX-002 | another diagnostic, or another text after the single fixes or Fix All | `VerifySingleFixesAndFixAll` | adequate |

The expected values of the new tests are decided by RH3201-001 and RH3201-002 as they stand. No existing expected value changed; the other callers of `VerifyDiagnostics` keep the framework's default, `CompilerDiagnostics.Errors`.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-005, FC-016, FC-020, FC-021, FC-022, FC-027 — the guard was compared with the oracle on both sides of its boundary, for the directive kinds, comment kinds, and literal forms above; no difference.
- FC-015 — one owner per policy (above).
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the finding's shape itself is a row, and `16-test-implementer.md` derives the values from the spec.
- FC-019 — no token gap or line join is changed.
- FC-031 — the summary of `AddCode` describes what Roslyn does and what the code does; the one of `_isBehindCode` holds again. No `TODO`, no tracker number.
- FC-044 — the text of the token is read, nothing is modelled.
- FC-046 — one indexed character per token.
- FC-004, FC-006 to FC-009, FC-018, FC-023 to FC-026, FC-028 to FC-030, FC-036, FC-045 — the code fix is unchanged; nothing is rewritten, renamed, or typed.
- FC-010 to FC-014, FC-032, FC-038, FC-039, FC-041 to FC-043 — no formatter phase or precheck shape is involved.
- FC-037 — the lane needs no text-only proof.
- FC-040 — retired.

Check 11: the statement serves a rare input class, but in code that only an analysis runs, which is outside *Special cases do not grow the source*.

## Architecture findings

_None._

## Hints

_None new._ The one on RH5034 in `15-auditor.md` stands.

## Follow-up candidates

_None new._ The one in `00-lead.md` stands.
