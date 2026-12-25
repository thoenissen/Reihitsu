Role: skeptic
Commit: f31718c
Verdict: proceed

No output question. The spec draft needs three small wording changes, none of which changes visible output (*Internal choices*).

A background note that came with my prompt, of unknown author, named the outcome "withhold the fix for both inputs". I did not use it. The outcome checked here is answer 1 in `00-lead.md`.

## Premise

Real. The caller is the RH7501 code fix, single and Fix All, on a file as the user wrote it. `GetIndentationTrivia` in the code-fix provider takes the whole text between the start of the brace's line and the brace as whitespace trivia, and `CanMoveBreak` has no condition on that text except that the `break` statement does not end on that line.

`scripts/apply-fix.sh RH7501 <dir>`, LF and CRLF alike. Every fixture is the issue's class with the text below between `a++;` and the `}` of the switch. Every one compiles as input (`scripts/compile-fixture.sh`).

| # | Text from the `break` on (`⏎` is a line break) | Today |
|---|---|---|
| 1 | `break;⏎/* a */ }` | fixed, comment written twice |
| 2 | `break;⏎/* a⏎ */ }` | invalid-result |
| 3 | `break;⏎/*** a */ }` | fixed (withheld after the change) |
| 4 | `break;⏎/**/ }` | fixed (withheld after the change) |
| 5 | `break;⏎/** a */ }` | fixed (withheld after the change) |
| 6 | `break; /* a⏎ */ }` | no-fix-offered |
| 7 | `break⏎; }` | no-fix-offered |
| 8 | `break⏎; /* a */ }` | no-fix-offered |
| 9 | `break;⏎/* a */ }`, the `break` the only statement | fixed (withheld after the change) |
| 10 | `break;⏎⏎/* a */ }` | fixed (withheld after the change) |
| 11 | `break;⏎// x⏎/* a */ }` | fixed, `/* a */` written twice |
| 12 | `break;⏎/* a */}` (no space) | fixed (withheld after the change) |
| 13 | `break;⏎/* a */ } // b` | fixed, `/* a */` written twice |
| 14 | `break;⏎/* a */ }`, the comment in column 0 | fixed, comment written twice |
| 15 | `break;⏎}`, the brace in column 0 | fixed; stays offered |
| 16 | `break;⏎/* a */⏎}` | fixed; stays offered |
| 17 | `break;⏎/* a⏎ */⏎}` | fixed; stays offered |
| 18 | `break;⏎` spaces and a form feed, then `}` | fixed; stays offered |
| 19 | `break;⏎/* a⏎⏎ */ }` | invalid-result |
| 20 | `break;⏎/* a⏎*/}` | invalid-result |
| 21 | three sections: input 1, an ordinary block, input 2 | invalid-result; the ordinary section is moved correctly |
| 22 | `break;⏎/// a⏎}` | fixed; stays offered |
| 23 | a nested switch with an ordinary block inside a block that ends as input 1 | fixed, 2 iterations, the outer comment written twice |

`--diagnostics-only RH7501` reports one diagnostic on the `break` keyword for each of 1 to 20.

- SHARED-FIX-017, the gate of #2290, does not cover the case, as `01-spec-author.md` says: the brace's line stays in the result with its whole text. Withholding the fix in addition contradicts nothing there.
- The formatter does not remove the shape. `scripts/format.sh` on 1, 2, 5, and 13 keeps the comment in front of the brace on its line, and a second run changes nothing. So a user who runs the CLI first still reaches it.

## Mechanism and candidates

The fix uses the text in front of the closing brace on its line as indentation without checking that it is whitespace. Any other text there is copied in front of the moved `break`.

What can stand there, from the trivia and tokens between the `break` and the brace:

- whitespace: holds;
- a `/* */`, `/***`, `/**/`, or `/** */` comment, one or several, starting on that line or on an earlier one below the `break`: fails;
- a comment that starts on the `break`'s line and spans lines: already withheld, because it would move with the `break`;
- the `;` of the `break`: already withheld;
- a `//` or `///` comment or a directive: ends its line, so none can stand there; directives and disabled text are withheld anyway;
- skipped tokens: only with a syntax error; `apply-fix.sh` refuses the fixture (parse-error), so this is not settled by a run. The condition's cause covers it.

The condition in the draft states that cause and covers every failing member.

Siblings: I read the other fixes that take a line's start up to a token as indentation. `StatementBracesCodeFixProviderBase` refuses any character other than a space, and the RH3004 fix does not use the text unless it is whitespace. Neither holds the defect.

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-004, FC-008, FC-015, FC-016, FC-019, FC-021, FC-034.

*Trivia in a gap*, on the gap between the `break`'s `;` and the brace; "none found" means no RH7501 test holds a comment in front of a brace on its line:

| Cell | Expected | Existing test |
|---|---|---|
| no trivia but whitespace | offered | many, for example `VerifyDiagnosticWhenBreakStatementIsInsideExplicitSwitchCaseBlock` |
| `/* */` on the brace's line (1) | withheld | none found |
| `/* */` that starts on an earlier line (2, 20) | withheld | none found |
| several, mixed forms (`case 3`, `case 4` of the spec example) | withheld | none found |
| `/** */` on one line and on several (5, `case 6`), in both documentation modes | withheld | none found |
| `/*** */` and `/**/` (3, 4), in both documentation modes | withheld | none found |
| `//` on its own line above the brace | offered | `VerifyCodeFixKeepsCommentBetweenBreakAndClosingBraceInsideBlock` |
| `/* */`, on one and several lines, and `/** */`, on their own lines above the brace (16, 17, `case 3` of the offered example) | offered | none found |
| `///` on its own line above the brace (22), in both documentation modes | offered | none found |
| comment in front of and behind the brace (13) | withheld | none found; behind only: `VerifyCodeFixKeepsCommentBehindClosingBrace` |
| comment that starts on the `break`'s line and ends in front of the brace (6) | withheld | none found in this position; the form with the brace on its own line is in `NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak` |
| `;` of the `break` on the brace's line (7) | withheld | none found |
| directive in the gap | withheld | `NoCodeFixWhenAPragmaPairEnclosesTheBreak` and its neighbours |

Also to cover:

- Fix All over a document that mixes withheld and offered sections (21): only the ordinary section is corrected, the others stay byte-exact and reported. None found.
- The issue's two inputs in their exact shape, under LF and CRLF (FC-034). None found.

7 matters because the draft replaces "the closing brace is the first token on its line" with the new bullet's "no token".

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH7501 | must stay |
| Code fix RH7501, single and Fix All | must change: one more condition |
| XML summary of `CanMoveBreak` | must change: it says the closing brace is the first token on its line (FC-031) |
| Formatter | not involved; the fix does not call it |
| `Reihitsu.Core` | not involved; an existing helper decides the condition (below) |
| Spec RH7501-004, change doc | changed; wording points below |
| Rule page RH7501 | must stay (`sdd/policy.md`, *Code-fix coverage*) |
| Tests | must change |

## Refuse option

The requested change is the refuse option. It costs one condition, no new type and no new mechanism. The class is rare: RH5104 reports every such comment, and `02-spec-author.md` found no corpus file.

- Existing helper: `SyntaxTokenPositionUtilities.StartsLine` in `Reihitsu.Core` makes this decision (SHARED-BLANK-008): a token starts its line when only whitespace stands between it and the last line break in front of it, and a line break inside a `/* */` comment does not count. By reading, it answers as the draft requires for every fixture above; I did not run it. `IsFirstOnLine` next to it is not the same decision: it lets a comment stand in front.
- Declaring the shape unsupported is not an option here. The formatter handles it without a special case, and the RH7501 fix does not format through the formatter, so the declaration would delete nothing.

## Output questions

_None._ Answer 1 covers every member that changes, `/***` and `/**/` included: the question named every comment in front of the brace on its line.

## Internal choices

1. **Refer to SHARED-BLANK-008 instead of restating it.** The new bullet of RH7501-004 defines what it means that the brace starts its line; SHARED-BLANK-008 already does. Recommended: say that the closing brace starts its line (SHARED-BLANK-008), keep the explanation about comments, and add the ID to the `Uses` row. Keeping the text as it stands leaves two statements that can drift.
2. **The last bullet still reads as unconditional.** It says that a documentation comment on a line that stays in the block, and an ordinary comment behind the closing brace, do "not withhold the fix". `/** end */ }` (`case 5`) and `/* a */ } // b` (13) are withheld by the new bullet. Recommended: add "under this condition", as the draft did for the bullet on comments that span several lines.
3. **One sentence of the `Why:` is not true for every input it covers.** "Once the brace stands on a line of its own below the comment, the fix is offered" fails for a comment that starts behind the `break` (6). I ran both ways out:
   - `break; /* a⏎ */⏎}`: no-fix-offered, because the comment spans lines and would move with the `break`.
   - `scripts/apply-fix.sh RH5104` on 6 puts the comment above the `break`, not above the brace.

   Recommended: limit the sentence, and the matching one under *Why* in the change doc, to a comment that starts below the `break`'s line. The requirement itself is right for this input.

## Issue goals

- "Neither input can be turned into code that does not compile or that holds the comment twice", "RH7501-004 states the chosen output", and "code-fix tests cover both inputs under LF and CRLF": keep all three.
- The issue names two inputs. The class is wider (table above), and the draft rightly states the cause. This follows answer 1 and changes no output beyond it.
- The triage comment's guess that #2290 already covers the shape is wrong, as shown under *Premise*.
- Severity: the damage is real, since input 2 stops compiling, but the shape is rare.

## Architecture findings

_None_ beyond internal choice 1, which the spec author can settle in the draft.

## Follow-up candidates

_None._
