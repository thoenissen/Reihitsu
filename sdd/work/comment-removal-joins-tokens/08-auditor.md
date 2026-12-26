Role: auditor
Commit: 87bdf65105b2a1ba19b31064c80efb48c1177cdb
Verdict: pass

The launch prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head 87bdf65105b2a1ba19b31064c80efb48c1177cdb against base e0543537f76a6b1d59703548e154be34f8074f4e. `git ls-remote origin refs/heads/main`, `origin/main`, and the merge base are all that SHA, the working tree is clean, and the diff is what the handovers describe. `scripts/lane-check.sh bug-fix`: `confirmed — claimed bug-fix, diff needs bug-fix`.

Requirements of thoenissen/Reihitsu#2504, all addressed:

- No RH5104 result joins the two tokens, under LF and CRLF, single fix and Fix All: RH5104-012 and the guard `SeparatesTokensThatWouldMerge`.
- The forms the issue lists as fixable stay fixable: pinned by tests and by the sweep below.
- The exception is recorded: as RH5104-012, named from RH5104-004 (decision 2 and 7 in `00-lead.md`).
- No second copy of RH3201's `KeepsTheTokensApart`.

Executed, all outside the repository:

1. **Guard against the parser.** A throwaway program walked every token pair of all 2605 files of `src/`, `tests/`, and two dense syntax samples. For each of the 2107 distinct pairs (token kinds, literal form, parents) with whitespace between them, it removed that whitespace, parsed the whole file again, and compared tokens and tree with `TokenSeparationUtilities.WouldMergeIntoOneToken`: 485 pairs merge, 0 disagreements. For the 1,174,895 pairs that already touch, the helper never says they merge, so it refuses no pair that reads right. Pairs with interpolated-string text are left out, because no comment can stand next to that text. Five pairs of one file (`tests/Reihitsu.ArchitectureTests/Sdd/SpecHeader.cs`) first looked different under `SyntaxFactory.AreEquivalent`; their node kinds, child counts, and token texts are identical, so the comparison uses those.
2. **The fix end to end.** `scripts/apply-fix.sh RH5104` on 170 fixtures, LF and CRLF, in one call: 228 fixed, 100 no-fix-offered, 12 parse-error (six fixtures I wrote wrongly), 0 invalid-result, 0 not-converged, 0 line-ending-drift. Every withheld fixture was read; each holds at least one pair that merges. `scripts/compile-fixture.sh` on the same directory: 161 compile; the rest are the six above and three with an unrelated error.
3. **The way out the `Why:` names.** `scripts/apply-fix.sh RH6025` on the withheld fixtures: it separates every one, apart from the gaps behind a prefix operator (`-/* c */ -b`, `-/* c */ --b`, `+/* c */ +b`, `+/* c */ ++b`), as the `Why:` says.

## Findings

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Do the tokens touch without the comment | From the end of the token in front to the comment, and from the comment over spaces and tabs to the token behind, up to the end of the comment's line | `GetCommentRemoval`, which decides what is removed; both skip with `SkipTrailingHorizontalWhitespace` up to the same line end | Agree. The guard answers "touch" only in the removal's last branch (code on both sides, one line). A form feed, a no-break space, a second comment, a line break, or a directive between the tokens stays in the text and also fails the guard's position test | holds |
| Does a comment that spans lines keep its line break | `commentSpan.End > commentLineEnd` | `startLine != endLine` in `GetCommentRemoval` | Agree for every reported comment; a comment never ends directly behind a line break other than a `///` one, which has no code behind it on its line | holds |
| Would the two tokens read differently | The two tokens, each with its lexical unit | The parser on the whole document | Agree on 2107 distinct pairs (item 1) | holds |
| Which token stands in front of the comment | `GetTokenInFrontOfComment` | Its two earlier inline copies, now callers | Token-identical extraction | holds |
| First or last token of the file | `GetPreviousToken` or `GetNextToken` returns no token | – | Position 0 never equals the position behind the comment; `/* c */ class A` and `class A { }/* c */` at the end of the file run without an error | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether two touching tokens read as other tokens | `TokenSeparationUtilities.WouldMergeIntoOneToken` in `Reihitsu.Core`, used by the RH5104 fix, `ExpressionBodyToBlockConverter`, `LineBreakTriviaUtilities`, and RH3002 | one owner, reused |
| Whether removing comments keeps the tokens apart | RH5104: the owner above, for the reported comment alone; RH3201: private `KeepsTheTokensApart` over `RewriteParseUtilities.ParsesAsWritten`, for every comment between the tokens | justified: RH3201-006 and RH5104-012 demand different scopes (decisions 3 and 6), and the two mechanisms agree on every pair (item 1) |
| Which spaces leave with the comment | `SkipTrailingHorizontalWhitespace` in the provider, for the removal and the guard | one owner in the rule; the copies in other rules are in the deferred register (`horizontal-whitespace-skip-copies.md`) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOfferedForACommentThatAloneSeparatesReturnFromAName`, `NoFixIsOfferedWhereTheTokensOfAStatementWouldReadDifferently`, `NoFixIsOfferedForTwoCommentsOnOneLineThatEachSeparateOperators` | The diagnostic stays and no action is offered | an action, or a missing report | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`: marked diagnostics, LF and CRLF, `Parse` and `Diagnose` | as strong as the guarantee; seen failing before the change |
| `SpecExampleNoFixIsOfferedWhereTheTokensWouldReadDifferently` | The same for the spec example, `/** */` included | the same | the same in every documentation mode | as strong as the guarantee |
| `ACommentBetweenTokensThatReadTheSameSideBySideIsMoved`, `SpecExampleCommentsBetweenTokensThatStillReadTheSameAreMoved` | The guard gives up no safe pair | no action, or another text | exact text, LF and CRLF; the spec example also with Fix All in one iteration | as strong as the guarantee |
| `SpecExampleTheLastCommentBetweenTheTokensStays`, `WhitespaceBetweenTwoCommentsDoesNotKeepTheTokensApart`, `OnlyTheLastOfThreeCommentsBetweenTheTokensStays`, `OnlyTheCommentBetweenTokensThatReadTheSameLeavesASharedLine` | Each application moves what is safe; the last comment stays | another text after an application, or an action on the last result | `VerifyEachFixAllApplicationWithEndOfLine`, then the withheld helper | as strong as the guarantee |
| `FixAllLeavesACommentWhoseFixIsWithheldBetweenTheOthers` | One Fix All equals the two single fixes and leaves the middle comment | a third fix, or a second Fix All iteration | `Verify` with fixed iteration counts, then the withheld helper | as strong as the guarantee |
| `WhitespaceInFrontOfTwoCommentsKeepsTheTokensApart`, `TwoCommentsBetweenTokensThatReadTheSameAreMoved`, `ACommentThatSpansLinesBehindAnotherCommentIsMoved`, `ACommentBehindOneThatSpansLinesIsMoved` | The other side of each boundary with two comments | a withheld fix, or another text | `VerifyEachCodeFixWithEndOfLine`, exact text | as strong as the guarantee |
| `ACommentWithTheNextTokenOnALaterLineIsMoved`, `ACommentWithADirectiveInFrontOfTheNextTokenIsMoved`, `ACommentWithThePreviousTokenOnAnEarlierLineIsMoved`, `AFormFeedBehindTheCommentKeepsTheTokensApart` | Tokens that do not touch never withhold the fix | a withheld fix | `VerifyCodeFixWithEndOfLine`, exact text | as strong as the guarantee |
| `RH5104CommentsMustBeOnTheirOwnLineCodeFixCostTests` (both) | Deciding the fix costs no reparse per diagnostic | a ratio above 20 for eight times the size; a guard that reparses gave 61 | `LinearCostVerifier`, with the number of offered fixes asserted | holds for what it states; the long single list is under *Hints* |

## Failure classes dismissed

Checked against the change and holding:

- FC-001, FC-002, FC-003 — *Guard scope*; both sides of every condition are pinned.
- FC-006, FC-022, FC-023 — items 1 and 2; verbatim, raw, interpolated, `$$` raw, Unicode-escape, and `@` forms included.
- FC-004, FC-005, FC-019, FC-020, FC-021 — matrix *Trivia in a gap*: none, `/* */`, `/** */`, a directive (RH5104-011 on the same line, a later line here), `//` behind the comment, and own-line cells all hold. The guard only withholds, so it can drop nothing.
- FC-007, FC-008, FC-009, FC-026 — the sweep converges; the second comment of a gap is withheld by RH5104-007 until the first has left, so one Fix All pass never removes both.
- FC-015, FC-016 — *Policy ownership*; the removal has one call site.
- FC-017, FC-033, FC-034, FC-035 — *Assertion adequacy*; the reproduction is the issue's own input, and expected values come from the spec.
- FC-027 and *Parents of the handled node* — the guard works on tokens; item 1 covers every parent pair of the corpus, item 2 statements, patterns, queries, holes, members, and directives of the compilation unit.
- FC-031 — the summaries of the new members and of the two changed methods describe the code.
- FC-044 — the guard asks the lexer about the text it would write and models no result.
- FC-046 — no recursion and no parse of the document; the list-length axis is under *Hints*.

Cannot reach the change:

- FC-010 to FC-014, FC-028, FC-029, FC-030, FC-032, and the tab matrix, *What stands in front of an anchor token* — no formatter code changes and the fix does not call the formatter's phases.
- FC-018, FC-036 — nothing is renamed. FC-024, FC-025, FC-045 — no member kind, type, or body form is read.
- FC-038 to FC-043 — no unsupported shape is declared or checked.
- FC-037 — the diff is not claimed to be text only.
- *Both sides of a removed token*, *Tokens that touch once elastic trivia is removed* — no token is removed or built; the token pairs of the latter are covered by item 1. *Documentation-comment ownership*, *Picking the last element*, *Converted type and declared type*, *A directive in the span an ordering fix moves* — no such decision changes.

Checks 8 to 11: no `TODO`, no tracker number, and no commented-out code in the source; no edit outside the run's scope; every changed expected output is demanded by SHARED-FIX-003 (withheld, a rare class) or RH5104-004 (moved, as on `main`), so no output is undecided; the refusal is a cheap check with no new type.

## Architecture findings

_None._

## Hints

- **The guard shares the existing cost of a long single list.** `tokenInFront.GetNextToken()` walks the list around the token, so deciding the fix for every comment of one list of n arguments (`1/* c */,` per line) grows faster than linearly in the guard too. Measured on this head for 2000 and 8000 comments: the whole decision 255 ms and 4315 ms, the guard's part about 38 ms and 574 ms. This is not a finding: by reading, the path on `main` already does the same walk per diagnostic (`IsListElement` calls `GetNextToken` on the same token) and grows at the same rate, and the guard is about 13 % of the time. It belongs to the candidate already recorded in `00-lead.md`, whose entry should name the guard as one of the places. Whoever takes that up can find the token behind with `root.FindToken` at the position behind the removed spaces, which does not walk the list.

## Follow-up candidates

- None new. The cost candidate of `04-test-implementer.md` is confirmed: it damages no user code, has no corpus hit, and gains the guard as a place (*Hints*).
