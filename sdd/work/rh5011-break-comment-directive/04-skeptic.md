Role: skeptic
Commit: 2fb64830af94f1bb942a84e26f6124e12f533ef3
Verdict: proceed

Full pass on the spec diff and the change doc. The boundary the draft draws is right and complete. One spec sentence needs a correction that changes no output (*Internal choices*, own 1); the test implementer needs the cells under *Breaking inputs*.

The spawn prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Premise

Real. `StatementShouldBeFollowedByABlankLineAnalyzerBase<TStatement>.OnStatement` exempts a directive only when `SyntaxTriviaUtilities.IsFollowedByDirective` finds it as the first trivia behind the semicolon that is neither whitespace nor a line break, so any comment ends the exemption. Caller: the analyzer itself, on any document; it also runs on formatter output.

It is no bug against RH5011-002 as on `main`, which states exactly that, so the behavior-change lane fits. It does contradict SHARED-DIAG-010: the formatter keeps the shape, and the rule goes on reporting it.

Evidence, 26 fixtures (`m/`), all compiling, each with one comment shape between `break;` and a directive, in 8 places: {`#pragma`, `#if` with a true condition, `#if` with a false one, `#if`/`#else`} x {a statement follows, a `case` label follows}.

- `scripts/apply-fix.sh --diagnostics-only RH5011 m`, LF and CRLF: every one of the 8 places is reported in every fixture.
- `scripts/format.sh --force` twice (LF; the second pass changes nothing), then the same diagnostics run. The fixtures split without a rest:

| Shape between `break;` and the directive (`⏎` = line break) | After formatting | Draft RH5011-002 |
|---|---|---|
| `// c`; `/* c */`; `/// c`; `/** c */`; `/* x */ // c`; `/* a⏎b */`; `/* a⏎b */ // c`; `/** a⏎b */`; `/** a⏎b */ /// c⏎/// d`; `/// c⏎/// d`; `/* x */ /// c⏎/// d`; `/* a⏎b */ /* c⏎d */` | all 8 still reported | not reported |
| on a line of its own: `// c`; `/* c */`; `/// c`; `/** c */`; `/* a⏎b */` | none reported | reported |
| `// c⏎// d`; `/// c⏎// d`; `// c⏎/// d`; `/** c */⏎/// d`; `/// c⏎/** d */`; `/* a⏎b */⏎// d`; `/// c⏎//// d`; `/// c⏎/// d⏎// e`; `/** a⏎b */⏎/// d` | none reported | reported |

So the draft exempts exactly the shapes the formatter keeps, and reports exactly those the formatter changes. RH5020 draws the same line: on the unformatted fixtures it reports all 8 places of every shape in rows 2 and 3 and none of row 1. So does the RH5011 fix: with `a++;` instead of a directive behind the comments, it puts its blank line behind the comments of row 1 and in front of the own-line comment in rows 2 and 3, in one iteration.

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Classes that can reach the change: FC-002, FC-003, FC-005, FC-013, FC-016, FC-017, FC-019, FC-020, FC-021, FC-031 (the summary of `OnStatement` and the tests' comments), FC-033.

Matrix *Trivia in a gap* (the changed condition inspects the gap): every row of the table under *Premise*, under LF and CRLF. *Parents of the handled node*: below. The other matrices of *Matrices for every change* do not apply: no token is removed, no declaration moved, no type read, no column computed; the walk covers the trivia of one gap.

Cells to cover, "pinned" naming an existing test in `RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzerTests`:

1. **Not reported** - each shape of table row 1 in front of a directive. None found; `VerifyFixInsertsBlankLineBelowCommentSpanningBreakLineBeforeDirective` pins `/* a⏎b */` as reported and has to change (`01-spec-author.md`, row 4, option A).
2. **Reported** - each shape of table rows 2 and 3 in front of a directive, with the fix's output. None found with a directive.
3. **RH5011-007 in front of a directive keeps a fix test.** The test in 1 is the only one in which the fix inserts below a spanning comment with a directive behind it. The shape that stays reported is `/* a⏎b */⏎// d⏎#pragma ...`; observed: the blank line goes between `b */` and `// d`, one iteration, LF and CRLF.
4. **Directive kinds**: `#pragma`, `#if`, `#else`, `#endif`, `#region`. Without a comment pinned for `#region` and `#pragma` (`VerifyNoDiagnosticForBreakStatementFollowedByDirective`, `VerifyBreakBeforeClosingBraceOrDirectiveIsNotReported`); with a comment none found.
5. **Documentation mode `None`** - a `dotnet build` without `GenerateDocumentationFile` runs analyzers with it (`sdd/policy.md`, *Supported inputs*), and SHARED-COMMENT-001 and SHARED-COMMENT-013 demand the same verdict. There a `///` or `/** */` comment behind `break;` is trivia of the semicolon instead of the next token, and each `///` line is a comment of its own, so these differ in the tree and not in the verdict. None found with a directive:
   - not reported: `/// c`; `/** c */`; `/// c⏎/// d`; `/// stray` in front of a directive and a class with its own documentation;
   - reported: `/// c⏎// d`; `// c⏎/// d`; and above all `/// <summary>Text</summary>` and `/** <summary>Text</summary> */` in front of a directive and a class without documentation of its own, where the comment documents the class although it is the semicolon's trivia.
   `ApplyDocumentationModeNoneToTestProject` in the same class sets the mode.
6. **The documentation boundary** (top-level statements). Reported today and under the draft: `break; /// <summary>T</summary>⏎#pragma ...⏎` in front of a class, a record, an enum, a delegate, or an attributed class; the same with `/** */`; with `/* x */` in front of the `///`; as three `///` lines; with `// note` between the directive and the class (an ordinary comment that only follows does not detach). Not reported under the draft: a `///` comment in front of a directive and a namespace, a local function, another statement, or a class with its own documentation; and `// c` in front of a directive and a class. None found. All 15 fixtures show only CS8805 and are reported today.
7. **Next-token axis**, `// c` and a directive in front of `}`, `else`, and the `while` of a `do`: not reported today, as before. Pinned without a comment (`VerifyNoDiagnosticForBreakStatementBeforeClosingBrace`, `VerifyBreakBeforeElseOnNextLineIsNotReported`); the comment does not reach that decision, so no new test is needed.
8. **Blank line in the gap** - a blank line in front of or behind the directive: not reported. Pinned for the line behind a `#pragma` below a comment (`VerifyNoDiagnosticWhenEmptyLineFollowsPragmaDirectiveBelowComment`).
9. **Parents of the `break`** with `break; // c⏎#pragma warning disable CS0168⏎a++;`, all reported today, none under the draft: the body of an `if`, of an `else`, of a `for`, a labeled `break` statement (`x: break;`), and `break outer;`. None found with a comment; one embedded body, `break outer;`, and the switch section are enough, since the parent does not enter the decision.
10. `break; // c⏎a++;`, no directive: stays reported. Pinned (`VerifySeparateLineFixInsertsBlankLineBelowBreakLine`).

A directive behind a comment's end on the same line (`b */ #pragma ...`) is no cell: it is an error in C#, and no requirement is about it.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `StatementShouldBeFollowedByABlankLineAnalyzerBase<TStatement>` | must change; RH5011 is its only subclass |
| `SyntaxTriviaUtilities.IsFollowedByDirective` (Core) | must stay; the statement blank-line code fixes use it for another question, and `SyntaxTriviaUtilitiesTests` pins that a comment ends it |
| RH5011 code fix | must stay; where the diagnostic stays, its output is right already |
| Fix All | not involved; it reruns the analyzer |
| Formatter | must stay; it already keeps every newly exempt shape |
| RH5020, RH5104 | not involved; both stay as they are |
| Rule page `RH5011.md` | must stay; it says nothing the change makes false |
| Specs RH5011-002, RH5011-007, FMT-BLANK-006 | changed in the draft; RH5011-001 see *Internal choices* |
| Tests | must change: one existing assertion, new cells above |

## Refuse option

Leaving today's behavior costs nothing and keeps a diagnostic in formatted code, against SHARED-DIAG-010; it would need an exception there. The decided option A rules it out. The class is rare: RH5104 (on by default) already reports every comment behind a `break`, in all 12 shapes of table row 1, and `git grep` finds no `break;` with a comment behind it in `src/`. So the severity is low, but the cost is too: one condition in one analyzer base, no new type, and the limit on special cases does not cover code only an analyzer runs (`sdd/policy.md`). Nothing to declare unsupported.

Existing helper that makes the same decision: `CommentLineUtilities.CountLeadingTriviaOnPreviousLine` (Core, SHARED-COMMENT-013; RH5020's analyzer uses it). It decides for the next token's leading trivia, documentation included; it says nothing about a comment that is the semicolon's own trailing trivia, which in the mode `None` can be the documentation of a declaration (cell 5). `DocumentingCommentUtilities.IsOrdinaryComment` decides that part in every mode.

No simpler option with the decided output.

## Output questions

_None._ Every output above is decided by question 1, option A, or is unchanged.

## Question tables

_N/A._ The table of question 1 was checked in `02-skeptic.md`; the fixtures of this pass found no further row.

## Internal choices

Own:

1. **RH5011-001 does not cover the input RH5011-002 now sends to it.** RH5011-002 says that a `break` whose comment documents the declaration below the directive "is reported as RH5011-001 states", and its example marks it. RH5011-001 asks only for "another statement or the next section of its switch statement", and a class behind top-level statements is neither. The code reports it, also without comment and directive: `while (true)⏎    break;⏎class C⏎{⏎}` is reported and fixed today; a namespace was run only with `/// c` and a directive in front of it, and is reported there too. Recommendation: RH5011-001 names a declaration that follows the top-level statements as a third kind of following code, and RH5011-007's "the next token, a statement or a switch label" follows it. Alternative: leave it and let the example stand alone; the requirement then does not demand its own example. Question 14: `no` - the code already reports these inputs, and question 1, row 9, decided the one the run touches.

Question 12 (boundary as a list): the requirement states its cause, the first line break outside a comment, and not comment kinds. The sentence "Every other comment ..." adds the other side and leaves no member out: every shape in the table falls on the side the formatter's result gives.

Of the spec author's:

2. RH5011-002 changed instead of a new requirement - `no`: structure only.
3. RH5011-002 states the end of the line itself - `no`: it gives the verdict of SHARED-COMMENT-013 for `///` and `/** */` and of RH5011-007 for the end of a spanning comment, shown by the identical split of formatter, fix, and RH5020 above.
4. The rule page stays - `no`: none of its statements becomes false.

## Issue goals

_None_ to drop. The issue's "with or without the comment" is narrower in its example than the decided option (all kinds of comments) and its words could be read wider (a comment on a line of its own, which stays reported). Its input and its purpose are met, so `Closes` is right.

## Architecture findings

_None._

## Follow-up candidates

_None._
