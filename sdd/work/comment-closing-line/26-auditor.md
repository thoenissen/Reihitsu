Role: auditor
Commit: 59316f3718dabee17af9b5a53f556cdb42ef9539
Verdict: pass, text cleanup

My session carried background messages of the user to the coordinator; I took nothing from them. The prompt held no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta of round 2, `264697e7ceb10238002663c85586bf05d43fbdc2..59316f3718dabee17af9b5a53f556cdb42ef9539`; base `origin/main` f1eb98cbdaca4f36fe003bfa64959f6a95c5fcc9 (`git ls-remote` agrees; merge base = base). `scripts/lane-check.sh behavior-change`: confirmed. Production code changes in `CreatePhaseInput` only; the evidence of 20 for the rest of `src/` holds unchanged.

The repair also edits FMT-PIPE-039, RH7101-008, and the change doc. Both requirements keep their rule and now state a case the rule already covered, with the output of `main`, so the scope did not grow and I ran no second full audit. I checked the delta against both texts in full.

**Finding 1: closed**, for every member it listed, the last row (comment behind the target, `}` as the next kept code) included.

What I ran (temporary folder and worktree, removed):

- The entry point and `FindUnsupportedSyntax`, called directly with the field as target and its type as context, as the RH7101 fix calls them, on `main`, 264697e, and HEAD: 9,000 random inputs, LF and CRLF each, of which 10,884 of the 18,000 arms hold a field the split splits. Axes: the gap behind `{` and behind every member (no comment, `/* */` over one or several lines, `/** */` over several, two comments, `//`; then a line break, blank line, one space, `/** e */` with and without a line break, `///`, a `//` line, a `#pragma`), zero to two members on each side of the target, a refused comment in a left-out or kept member or in the target, a value over two lines, a top-level and a nested type. Expected refusal and location were computed from the text, apart from the formatter.

| Compared | 264697e | HEAD |
|---|---|---|
| refused for the shape although the comment and the code behind it do not both reach the phases with nothing left out between them | 290 | 0 |
| the shape is there and not refused | 0 | 0 |
| the shape is refused at another location than the expected one | 326 (the 290 included) | 0 |
| another shape is refused at another location than on `main`, or on one side only | 0 | 0 |
| both sides format, and the text differs from `main` | 0 | 0 |

  On HEAD, the query and the entry point always agree, a refused document is returned unchanged, and no CRLF document gains a lone `\n`.
- `scripts/apply-fix.sh RH7101` on `main` and HEAD, LF and CRLF, for six fixtures with the comment behind the declaration or behind a member on its line; see *Hints*.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, XML documentation of `MapToCallerTree` and `MapPastLeftOutSpans` | FC-031 | – | PR-introduced | Both describe the copy and the spans as before the repair. `MapToCallerTree` says the copy has the node's text "apart from the members left out of it", but the copy can now also hold a line break the document does not have there. `leftOutSpans` is described as "the full spans" of the members left out, but `CreatePhaseInput` shortens the first span of a side by the character of that line break. The parameter text of `CreatePhaseInput` was updated, these two were not. | State in both what `CreatePhaseInput` states: the spans are without the characters a line break of the copy stands in for. |

Why finding 2 is text only: it is confined to two XML documentation comments of private methods; the code they describe computes the right locations (table above).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A line break is added in front of the target's side (`firstKeptIndex > 0` and `EndsOnClosingLineOfComment`) | the trailing trivia of the type's `{` | `FindCommentWithCodeBehindClosingLine`, which walks on into the leading trivia of the next kept token | Same comment test and same line-end test. Only the trailing trivia of `{` can hold such a comment there: what follows it up to the first kept member is left out. Where the next kept token brings a line break of its own, the copy holds two; the gap is not written back, and the output is that of `main` | agrees |
| A line break is added behind the target's side (`lastKeptIndex < Count - 1` and the same test) | the trailing trivia of the last kept member | same | Same reasoning, with the type's `}` as next kept token | agrees |
| No break where nothing is left out | the two index conditions | FMT-PIPE-039, third bullet, last sentence | A comment in front of a kept member or of `}` still refuses; tested on both sides | agrees |
| A location is moved past the left-out text (`MapPastLeftOutSpans`) | spans shortened by one at their start | the text the copy lacks | A position behind the added break moves by the member's length less one, one in front of it not at all | agrees |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Trivia ends on the closing line of a comment over several lines | `SyntaxTriviaUtilities.EndsOnClosingLineOfComment`; read by `CreatePhaseInput`, `UsingTrailingTriviaBuilder`, `BlockWrapTriviaUtilities` | one owner |
| What the phases receive for a split field | `CreatePhaseInput`; read by `FindUnsupportedSyntax` and `FormatContext` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The nine new tests of `ReihitsuFormatterFieldSplitTests` | a left-out member neither causes nor moves a refusal; a comment whose code reaches the phases refuses | a refusal, another text, a changed second pass; for the other side, no refusal or another location | exact text and span, LF and CRLF, second pass | adequate; 15 rows fail without the repair (22) |
| The six new tests of `RH7101DoNotCombineFieldsTypeShapeTests` | the fix is offered and writes the same as `main`; it stays withheld where a kept member holds the shape | no action, another text, more than one Fix All iteration; an action on the other side | exact text, `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate; see *Hints* for a member only the formatter tests cover |
| `AssertRefused` (changed helper) | the location is the shape's | another span | converts the shape's line breaks; the older callers pass one line | not weakened |

Every new expected value is demanded by FMT-PIPE-039, RH7101-008, SHARED-FIX-017, or answer 1.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-041, FC-043 — *Guard scope*; both sides run, and the query agrees with the entry point.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the added break is on the braces of a copy, and neither brace is written back; no output differs from `main`.
- FC-006 to FC-009, FC-018, FC-030, FC-036, FC-045 — the fix's own code is unchanged, and its results equal those of `main`.
- FC-010, FC-011, FC-012 — the tests run a second pass; no loop added. The break is LF in a CRLF document too; the phases convert it, and the document's line ending is detected on the document's root, not on the copy.
- FC-013, FC-014, FC-022 to FC-029 — no rule, literal, or node kind decides anything in the delta; `FormatNode` and whole-document formatting do not reach `CreatePhaseInput`.
- FC-015, FC-016 — *Policy ownership*; the front and the back of the target are the only two places where members are left out.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; expected values come from the specs and `main`.
- FC-031 — finding 2; `CreatePhaseInput` itself is described correctly.
- FC-032, FC-037 — no such claim is relied on.
- FC-038, FC-039, FC-040 — the precheck and the phases are unchanged.
- FC-042 — the added code does not handle the shape; it keeps the copy from holding one the document does not have there.
- FC-044 — no guard models a computed result.
- FC-046 — two reads of one trivia list per call.
- Check 11 (cost of special cases) — no finding. The input is rare, but withholding the fix would not do: RH7101-008 forbids that dependence, and its `Why:` records that the maintainer wants it. The code is the cheap check of trivia `sdd/policy.md` allows, without a new type or a prediction.

## Architecture findings

_None._

## Hints

- The branch behind the target is reached by the RH7101 fix, contrary to what the last row of the class table in 20 and the test selection in 22 suggest. SHARED-FIX-017 withholds the fix only where the comment's line changes. In `int c, d; void M()⏎{⏎} /* p⏎q */ /** e */⏎int a;` and in `int c, d = F(1,⏎2); /* p⏎q */ /** e */⏎int a;` it does not (an indentation change does not count). `main` and HEAD both fix these; by reading, 264697e withheld them. So the branch is needed. The formatter tests fail without it, but no RH7101 test holds such an input; a row of the first form would be enough if the tests are touched again.

## Follow-up candidates

_None._
