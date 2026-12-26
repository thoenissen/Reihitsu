Role: auditor
Commit: e172f738055ebf6aba38d2bb3b967c9a9dedd230
Verdict: pass, text cleanup

## Scope
Full audit of `de3226e85f8e84b38ba8718ec16f5d600c3771e6...e172f738055ebf6aba38d2bb3b967c9a9dedd230`. `origin/main` is `de3226e` locally and by `git ls-remote`, and is merged. The diff is what the handovers describe: the RH5104 spec, the ID ledger, one provider, one new test class. `scripts/lane-check.sh bug-fix`: confirmed.

Every "Done when" item of thoenissen/Reihitsu#2502 is met: no fix for `/** x */` and an empty `/** */` in front of a directive on their line under LF and CRLF, a regression test, the fix still offered where the result compiles, RH5104-011 in the spec.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5104CommentsMustBeOnTheirOwnLineDirectiveTests.cs`, summary of the class, lines 16-17 | FC-031 | – | PR-introduced | "Such code compiles only where documentation comments are parsed" is said of every test of the class, the offered ones included. It is false where the directive stands on a later line: `a++; /** x */` with `#pragma` on the next line compiles in every documentation mode. That is the code of `ACommentWithTheDirectiveOnTheNextLineIsMoved`, `CommentsWithTheDirectiveBehindABlankLineAreMoved`, and `GetFixAllScenario`. | Limit the sentence to a directive on the line on which the comment ends. |

Finding 1 is confined to an XML documentation comment of a test class. It cannot reach compiled behavior, diagnostics, or rule metadata.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `SeparatesDirectiveFromCode`: would removing the comment put a directive behind a token (RH5104-011) | From the end of the reported comment, in the leading trivia of the same token, to the first trivia that is not whitespace; true only for a directive that starts before the end of the line on which the comment starts | `GetCommentRemoval`: the edit. It keeps the line break of a comment that spans lines and every line break behind the comment | Agree. The removal joins a directive to a token only for a comment on one line with whitespace alone behind it. An ordinary comment in between is CS1040 in the input; a documentation comment in between stays and is judged by its own guard | holds |
| Same: the token in front is not an explicit condition (FC-002) | – | `SharesLineWithCode` in the analyzer | Agree. A one-line comment is reported only when its line holds a token, and no token can stand behind a directive on its line | holds |
| Same: tree and text | Root with documentation parsed, line from the source text | The analyzer reads the same root | Agree in every documentation mode; positions are those of the same text | holds |
| Boundary with `WouldPassCommentOrDirective` | The span in front of the comment | The new guard reads only behind it | No gap: the comment itself is the boundary | holds |

Can the removal make a directive invalid in another way (SHARED-BLANK-011)? No. The parser's "only whitespace so far on this line" state is ended by a token or an ordinary comment and restored by a line break. The fix removes no line break: that of a `///` comment stays in the text and becomes an ordinary line break, and a comment that spans lines is replaced by one. The inserted comment ends in a line break of its own.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Withhold a fix whose edit would leave a directive that is not first on its line | `SeparatesDirectiveFromCode` (RH5104); `KeepsDirectiveValid` with `IsMisplacedDirective` (RH3201) | Justified: they judge different edits. RH3201 also removes line breaks and needs the parser's answer. RH5104-011 and RH3201-010 are separate requirements |
| "Is a directive behind this" | `SyntaxTriviaUtilities.IsFollowedByDirective` (skips line breaks) | Another question; reuse would withhold fixes RH5104-011 keeps offered |
| List of the requirements that withhold RH5104's fix | RH5104-004 only; no other spec and no rule page lists them | one owner, updated |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOffered...` (7 methods) and `SpecExampleNoFixIsOffered...` | The diagnostic stays, no action is registered | A missing diagnostic or any action | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (LF, CRLF, `Parse`, `Diagnose`); the top-level test uses `VerifyNoCodeFixIsOffered` with `Parse`, LF and CRLF. Both compile the input, compare the marked diagnostics, and fail when none is reported | adequate |
| `OnlyTheLastOfThreeComments...`, `AnOrdinaryCommentInFrontOfTheLast...`, `ACommentInFrontOfTheCode...`, `ACommentThatEndsInFrontOfTheCode...` | Each application moves exactly one comment; the last one stays | Another text or diagnostic after any application, or an action on the last result | `VerifyEachFixAllApplicationWithEndOfLine`, single fix and Fix All, raw text compared; then no offer | adequate |
| `SpecExampleCommentsThatLeaveTheDirectiveBehindNoCodeAreMoved` | Fix All moves four comments in one iteration, the fifth stays | Another text, other iteration counts, an action on the result | `Verify` with fixed counts; then no offer | adequate |
| Six `...IsMoved` / `...AreMoved` tests | The fix stays offered on the other side of the boundary: comment over two lines, directive on a later line, another comment on the directive's line | No action, another text, a changed line ending | `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine`, which compile the result | adequate |

Visible output (check 10): the withheld fixes are decided by the unchanged SHARED-FIX-003 for a rare class. The expected texts of the moved comments are today's output, which RH5104-004 and SHARED-FIX-003 demand. No rule page changed.

## Own runs
`scripts/apply-fix.sh RH5104` on 13 fixtures outside the repository, LF and CRLF alike, 0 `invalid-result`:

- `no-fix-offered` as required: a form feed between comment and directive; a lambda body; a statement in front of an `else` with `#if`; a `using` directive with `#region`; an interpolated raw string that ends on the line; `a++; /** x */ a--; /** y */ #pragma` (first comment moves, second stays).
- One document with all kinds: the withheld comment stays, and the five comments around it move, one over two lines in front of `#pragma` included.
- `fixed`: a lone carriage return between comment and directive.
- Not the class, silent or withheld by other requirements: a comment behind a field (RH5104-008), a comment behind `namespace N;` that documents the type below. U+00A0 and U+2028 in the gap: `parse-error`; how the tool's shell wrote these bytes was not checked, so nothing rests on them.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-005, FC-015, FC-016, FC-019, FC-020 — traced above and in the test table; matrix *Trivia in a gap*: on the line, only a `/** */` comment in front of a directive reaches the guard, and it is withheld; on later lines the fix stays offered.
- FC-004, FC-021 — the change only withholds; it moves nothing more. `//` cannot stand in front of a directive on its line.
- FC-006, FC-022 — no rewrite changed; a raw string and an interpolated raw string in front were run.
- FC-007, FC-008, FC-009 — Fix All leaves the withheld comment and ends; no action is registered for it.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028, FC-029, FC-030, FC-032 — the formatter is not changed and this fix does not call it.
- FC-017, FC-033, FC-034, FC-035 — reproduction uses the reported shape, LF and CRLF; it failed before the fix, and expected texts were written before it.
- FC-018, FC-023, FC-024, FC-025, FC-026, FC-027, FC-036, FC-045 — no rename, identifier, declaration, token, node kind, or type is read; the guard reads trivia only.
- FC-031 — finding 1; the provider's comments describe the code.
- FC-037 — the diff changes behavior; no text-only claim.
- FC-038, FC-039, FC-041, FC-042, FC-043 — no shape is declared or checked. FC-040 is retired.
- FC-044 — the guard is a check of where a directive stands, not a model of the compiler's result.
- FC-046 — no parse and no tree walk. The guard reads one leading trivia list, and only for a comment that passes `WouldPassCommentOrDirective`, which refuses every later comment of the same line first.
- Remaining matrices — no token removed, no node built, no declaration moved, no column computed, no element picked.
- Check 11: the guard is the refusal itself, a cheap trivia check; nothing to delete.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None_ beyond the two of 02-skeptic.md, which `00-lead.md` lists. The joined tokens around a comment that touches the token in front (`return/* c */ a;`) are pre-existing, in lines this change does not touch, and not newly exposed.
