Role: auditor
Commit: f7477b8be368aa8ae878eb289f8a137899be2146
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Scope

- Head: `f7477b8` on `claude/hopeful-ramanujan-pqcec9`. Checked with `git rev-parse HEAD`; the tree is clean.
- Base: `origin/main` at `268afcfff042a68f619c226a8e05464e40d7a881`. `git fetch` gives the same SHA, and it is an ancestor of HEAD, so it is merged.
- Repair delta against `91bddc0` (audit 1, `08-auditor.md`). Scope did not grow. The repair stays in:
  - `RH3103UseShorthandForNullableTypesCodeFixProvider.cs`: the new private `ContainsCommentBehindType`, one changed call, and two summaries;
  - RH3103-005: clarified, with no new ID;
  - `RH3103UseShorthandForNullableTypesTriviaTests.cs`;
  - `sdd/work/`.
- The diff is what `09`–`13` describe.
- `scripts/lane-check.sh bug-fix --base 268afcf`: confirmed.
- Probes ran with `scripts/apply-fix.sh RH3103 /tmp/aud14/fx` on HEAD: 16 fixtures, LF and CRLF, 0 line-ending drift.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `ContainsCommentBehindType` reads two places: the trailing trivia of `>`, and, when that trivia does not end the line, the next token's leading trivia up to its first trivia that ends a line. That is exactly the same-line gap that the elastic marker on `?` hands to the cleanup (see *Guard scope*). Cells a–d hold on HEAD: no fix is offered under LF and CRLF (tests, and probes `c01`, `c15`). Mode `None` is pinned for a–c and mode `Diagnose` for a and c. The members audit 1 named as holding still hold: `/* */` and `//` are withheld, and an own-line `/** */` gets the fix with its lines kept (`c07`). The other positions audit 1 said fail alike now hold: typeof, parameter, return type, cast, `as … ??`, nested type argument, qualified name, a touching comment, a multi-line documentation comment that starts on the type's line, and a doc comment followed by a block comment (`c02`–`c04`, `c06`, `c08`–`c10`, `c12`, `c13`, `c16`). All are withheld. Plain same-line output is unchanged from audit 1: `private Nullable<int>  _n  =  1 ;` → `private int? _n  =  1 ;` (`c11`). An own-line `#pragma` and an off-depth `//` stay as written (`c14`) |
| 2 | closed | The `behindType` parameter and its summary clause are removed from `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten`. The new own-line `///` row is real coverage |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Withhold for a comment behind the type on its line (RH3103-005, restated) | The trailing trivia of `>`. When that trivia does not end the line, also the next token's leading trivia up to and including the first trivia that ends a line | The gap the elastic marker on `?` hands to the cleanup (`CreateQuestionToken`): the `?`'s trailing trivia plus the next token's leading trivia, whenever the type's trailing trivia does not end the line | Agree. Roslyn ends trailing trivia only at a line break or in front of a documentation comment, and a directive must start a line. So when `>` does not end its line, the next token's leading trivia on that line can hold only a documentation comment, which the guard catches. The scan stops at the first trivia that ends a line. That keeps a `///`, which carries its own line break, on the other side of the boundary, so an own-line `///` row gets the fix (tested) | ok |
| The same boundary as the spec states it | As above | RH3103-005: "starts behind `>`, before the next token, on the line the type ends on, whichever token holds it" | Agree. Both sides are tested (FC-003): same-line rows are withheld; own-line `/* */`, `/** */`, `//`, and `///` rows get the fix | ok |
| Documentation-mode independence (FC-040) | Mode `None` puts `/** */` and `///` in the trailing trivia of `>`. `Parse` and `Diagnose` put them in the next token's leading trivia | The two reads above | Agree. Every mode is withheld. The helper applies the mode to both the analyzer run and action registration (`CreateTestDocument(..., documentationMode, ...)`) | ok |
| `GetNextToken(includeZeroWidth: true)` | The next token, including a missing (zero-width) one | The token whose leading trivia actually holds the comment | Agree in every compiling input: the token after a `Nullable<T>`'s `>` is never zero-width (an omitted array size follows `[`). They can differ only for a missing token in broken code (see *Hints*) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A comment in the same-line gap behind a token withholds a fix | `RH3103…ContainsCommentBehindType` (private, one caller, `ContainsUnsupportedComment`). `rg -n "public static bool \w*(Comment\|Gap\|SameLine\|OnLine)\w*\(" src/Reihitsu.Core` finds no same-line gap helper. `SyntaxNodeUtilities.GapContainsComment` scans the whole gap across lines, so it would refuse the own-line rows that RH3103-005 keeps. `rg "GetNextToken\(includeZeroWidth: true\)\.LeadingTrivia" src` also finds `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase:127`, a different decision on a different token | Single owner |
| A code fix's output carries no elastic trivia | Unchanged since audit 1 | Byte-identical evidence; follow-up under decision 5 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CommentBehindTheTypeIsReportedWithoutACodeFix` (now `_a`–`_e`, LF/CRLF) | The spec's withheld example: every field is reported, and no action is registered | An action for `_c`/`_d`/`_e` (observed failing before the repair, `10-test-implementer.md`) | `VerifyNoCodeFixIsOffered`: exact diagnostics plus empty actions | Strong |
| `EachCommentBehindTheTypeIsReportedWithoutACodeFix`, 10 new rows | Cells a–d one at a time, including a touching `/** c */` and cell d's directive | Same | Same | Strong |
| `DocumentationCommentBehindTheTypeWithholdsTheFixInEveryDocumentationMode` (10 rows) | Mode independence | An action in any mode | `VerifyNoCodeFixIsOffered(source, documentationMode)`. The mode reaches both the analyzer verification and the action registration | Strong. The `None` rows are characterization rows: they passed before the repair and pin the other mode |
| `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten` (16 rows, now tagged RH3103-005) | Lines behind a type that ends its line keep text, column, and line ending. The new `///` own-line row is the other side of the boundary | A withheld fix, or a re-laid or `\n`-converted line | `VerifyCodeFixWithEndOfLine`: exact raw text through `GetOperationsAsync`, plus `Verify` | Strong |

## Failure classes dismissed

Unchanged from `08-auditor.md` for everything the repair did not move. For the delta:

- **FC-001, FC-002:** the qualifier "on the line the type ends on" is now an explicit condition: the `EndsLine` early return and the `EndsLine` break. Both sides are tested.
- **FC-003:** both sides are tested, as listed under *Guard scope*.
- **FC-004, FC-019–FC-021:** the matrix *Trivia in a gap* was walked over the gap behind the type:
  - `/* */`, `/** */`, and `//`/`///` on the type's line are withheld;
  - the same comments on their own line get the fix, and the line is kept;
  - a directive cannot stand on the type's line, and on its own line it is kept (`c14`, and the existing rows).
- **FC-005:** the guard covers comments only. No directive can reach the scanned part of the gap, because when `>` does not end the line, everything before the first line break is on the type's line.
- **FC-007, FC-008, FC-009:** withheld types keep their diagnostic. Fix All uses the same single registration gate. No action is offered that changes nothing.
- **FC-031:**
  - The summary of `ContainsCommentBehindType` describes its code.
  - `ContainsUnsupportedComment` and `CreateQuestionToken` were updated: "on its line"; "because a comment there withholds the fix".
  - The test summary drops the removed parameter.
- **FC-040:** pinned in all three modes.
- **FC-044:** no computed result is modelled. The guard is a cheap check of trivia kinds and line ends.
- **FC-046:** one bounded scan of one leading-trivia list per reported type.
- **FC-006, FC-010–FC-018, FC-022–FC-030, FC-032–FC-039, FC-041–FC-043, FC-045:** the repair changes no rewrite, no formatter phase, no rename, no literal handling, and no precheck. The rewrite (`ApplyCodeFixAsync`, `CreateQuestionToken` code) is byte-identical to audit 1.
- **Check 10:**
  - Every new expected value is a withheld fix: a rare class, decisions 6 and 9.
  - The other new expected value is a kept own-line comment, which SHARED-FIX-006 decides.
  - No rule page changed.
- **Check 11:** the guard is the refusal by cause that `findings.md` asks for, not machinery.

## Architecture findings

_None._ As audit 1 noted, #1 was an instance of the structure the skeptic recorded: the fix and the workspace cleanup both own the same-line gap behind `?`. The refusal by cause keeps that gap whitespace-only in every documentation mode, so the narrow fix is sound. The structural follow-up stays under decision 5.

## Hints

- **A missing next token in broken code** (traced, not run). Take `private Nullable<int> /** c */` followed by `}`, with the declarator still being typed. In that code, the next token is a zero-width missing identifier, and the comment is leading trivia of `}`. `GetNextToken(includeZeroWidth: true)` then reads empty trivia, so the fix could be offered with the elastic marker in front of that gap. This only occurs in code with a syntax error and a documentation comment behind the type, which is rare twice over. RH3103 does not format through the formatter, so the SHARED-FIX-011 gate does not apply. `includeZeroWidth: false` would read `}` and close the case at no cost. Not a finding: uncertain, and only reached while typing.
- **The leading side depends on the documentation mode** (pre-existing on `main`, safe both ways). For `private /** c */ Nullable<int> _n;`:
  - In `Parse`, the comment is leading trivia of `Nullable`, and `ContainsUnsupportedComment` withholds the fix (probe `c05`).
  - In `None`, the comment is trailing trivia of `private`, and the fix is offered with the comment kept in place (traced).
  - No comment moves in either mode.
- **A slightly incomplete summary.** The enumeration in the `ContainsUnsupportedComment` summary ("a single-line comment") does not name a `/** */` documentation comment in the type's leading trivia, which `IsKind(MultiLineCommentTrivia) == false` also withholds. This predates the repair: audit 1 passed it, and the round only changed the last clause.

## Follow-up candidates

_None._ The candidates in `00-lead.md` stand.
