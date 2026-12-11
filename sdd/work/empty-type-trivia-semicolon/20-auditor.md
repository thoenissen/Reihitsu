Role: auditor
Commit: 09230178bccbbe5d5ac357e5e95ce995b7c605b3
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. `⏎` is a line break below.

## Scope

- Head: `09230178bccbbe5d5ac357e5e95ce995b7c605b3`, checked out. Base: `origin/main` = `962b68507a97ccf02a999346765886985fb5e46e` (`git ls-remote` agrees with my prompt), an ancestor of the head (merged).
- Repair delta against `dd23b8a` (the audit in `12-auditor.md`), repair round 1, decisions 15–21. The diff matches handovers 13–19. Production: `EmptyTypeDeclarationSemicolonAnalysisUtilities` (new `PutsWhatFollowsSemicolonAtLineStart`, `PutsContainingClosingBraceAtLineStart` rebuilt on it), `BlankLineCodeFixUtilities.LineBeginsWithMember` (extracted verbatim, made public), and `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (SHARED-EMPTY-010 and -011 guards). Tests: RH5412 analyzer tests only. Specs: SHARED-EMPTY-005/-006/-009 clarified, -010/-011 added, six rule specs, the structural-transforms `Why:`, the ID ledger, and the change doc. Scope did not grow beyond the round's findings, so this is a delta audit.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Fixtures are in `/tmp/au2066r` (outside the repository). `scripts/apply-fix.sh RH5412 … --lang-version 12` (Parse mode) ran on the head. The trivia owners per documentation mode come from the scratch Roslyn 5.12 dump in `/tmp/au2066tool`, run on the same fixtures.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member it listed holds. `s01` (`; /* x */ }`), `s02` (`; /** x */ }`), and `s03` (`; /// x⏎}`) are offered with the spec's output and are pinned in None, Parse, and Diagnose, under LF and CRLF (cells N, O, P). The guard now reads both the semicolon's trailing trivia and the `}`'s leading trivia. The summary of `PutsContainingClosingBraceAtLineStart` describes that check. One member its enumeration did not name fails: see #5. |
| 2 | closed | SHARED-EMPTY-010 names the class. The test is retagged and covers cells A, B, and C. The withholding is now an explicit kind check, ahead of `FindUnsupportedSyntax`. |
| 3 | closed | SHARED-EMPTY-011 refuses the class through the extracted SHARED-FIX-007 owner. `s05` and its type-header variant are withheld (tested). Other members were swept in `/tmp/au2066r/m11`. Withheld, as the spec says: the line begins with a previous member's `}` (`a.cs`), and the line begins inside a multi-line comment (`c.cs`). Offered with the right column: a global statement in front (`b.cs`, column 0, top level), a comment in front (`d.cs`), and an enum in front (`e.cs`). |
| 4 | closed | Decision 14 records the listed tests. New unrecorded values from this round: see #6. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `EmptyTypeDeclarationSemicolonAnalysisUtilities.IndentLineStart` (called from `BuildTriviaBehindRemovedSemicolon` with the fix's `lineStartIndentation`), against `PutsWhatFollowsSemicolonAtLineStart`. SHARED-EMPTY-006, *Behind the semicolon* | FC-040, FC-001, FC-015 | #1 | same requirement | **The failing member:** a documentation comment behind the semicolon at the end of the file, on an indented declaration line. `    class A⏎    {⏎    } // note⏎    ; /// x⏎` (`/tmp/au2066r/eof/e1.cs`) gives `    class A; // note⏎/// x` in Parse mode (apply-fix, LF and CRLF), with the comment in column 0. `/** x */` (`e2.cs`) gives the same column 0. In Parse and Diagnose modes the comment is the end-of-file token's leading trivia (dump: `leading of ''@4,0: SingleLineDocumentationCommentTrivia`). `IndentLineStart` reads only the semicolon's trailing trivia, which is whitespace only, and at the end of the file it writes no indentation. In None mode the comment is the semicolon's trailing trivia (dump), so the same path as `; // x` (`e3.cs`) gives `    // x`, column 4. The output therefore depends on the documentation mode. That breaks the round's own sentence in SHARED-EMPTY-006: "read from the text, the same in every documentation mode … whether the parse makes it the semicolon's trailing trivia or the next token's leading trivia", together with its MUST that the comment starts in the declaration line's indentation. The guard added in this round, `PutsWhatFollowsSemicolonAtLineStart`, does count this case as "put at the start of a line" (the end-of-file token with non-whitespace leading trivia), so the guard and the edit now state the same decision differently at the end of the file. **Members that hold:** a documentation comment behind `;` with a next token that is not end-of-file (`}`: cells N, O, P, tested; a member: `f.cs` `; /** x */ class E;` gives `    /** x */ class E;`); an ordinary comment at the end of the file (`e3.cs`); a member behind (`e4.cs`); any mode where the declaration line has no indentation (nothing to write). No test pins an end-of-file cell. The input is rare: the last declaration of a file, indented, with a gap comment and a documentation comment behind the semicolon. | This repeats #1's class (Parse mode attaches a documentation comment behind `;` to the next token, and the semicolon-removal code reads only the semicolon's trailing trivia), so the lead decides it as an architecture finding. Refuse by cause: withhold the fix when what stood behind the semicolon is leading trivia of the end-of-file token, which is a one-line extension of the existing guard. The other option removes the second statement: the edit asks the same predicate the guard asks (`PutsWhatFollowsSemicolonAtLineStart`) whether to write the indentation. Either way, pin the end-of-file cell in None, Parse, and Diagnose. |
| 6 | low | `00-lead.md`, *Decisions taken*; RH5412 tests added this round | check 10 (output recording) | #4 | same requirement | The new expected values below follow answered patterns, but no row records them. Decision 18 records only cells N, O, and P. (a) `VerifySpecificationExampleOfDeclarationWhoseRemovalPutsNothingAtALineStartOrWhoseLineBeginsWithAnAttributeKeepsTheFix`: `namespace N { class A; // note⏎}` follows 1A/2A. `[Serializable]⏎    class B; // note⏎    class E;` follows 3A (the column of `class E`), and the attribute line follows the fix's unchanged formatting of the node. (b) `VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix`: `    class X;⏎    class A; // note⏎    class E;` follows SHARED-FIX-007 (unchanged, pinned elsewhere) and 3A. (c) `VerifySpecificationExampleOfRegionAroundTheDeclarationAndItsSemicolonKeepsTheFix`: `#region R⏎class D; // note⏎#endregion` follows 1A's shown neighbour, with lines outside the declaration unchanged (SHARED-FIX-006). Each reason gives exactly one output, so I see no open question. This is text only and cannot reach compiled behavior. | Record (a)–(c) as answered patterns in one row, as decision 14 did. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| SHARED-EMPTY-009 (`PutsContainingClosingBraceAtLineStart`) | The gap (through `PutsWhatFollowsSemicolonAtLineStart`), the semicolon's trailing trivia, the next token (`}`), and that brace's leading trivia, all whitespace only | The edit `BuildTriviaBehindRemovedSemicolon`, which puts `;`-trailing plus next-token-leading trivia in front of the brace | Agree in all three modes: a comment between `;` and `}` is in one of the two lists in every mode (dump), and the edit then starts the line with the comment | ok |
| SHARED-EMPTY-011, "what follows the `;` lands at a line start" (`PutsWhatFollowsSemicolonAtLineStart`) | The gap's last content (`EndsAtLineBreak`, shared), the first non-whitespace trivia of `;` trailing, and otherwise the next token including zero-width tokens: not end-of-file, or end-of-file with non-whitespace leading trivia | The edit's `IndentLineStart` (`;` trailing only; end-of-file means write nothing) | Agree except at the end of the file with a documentation comment as the end-of-file token's leading trivia (Parse/Diagnose) | #5 |
| SHARED-EMPTY-011, "the line begins with a member" (`LineBeginsWithMember`) | The line of `declaration.SpanStart`: its first token, the comments in front of it that start on the line, and member ancestors starting at that token in the same list | The column source `GetLeadingWhitespace(line of typeDeclaration.SpanStart)`, and SHARED-FIX-007's `FormatMemberOnLinesOfItsOwnAsync`, which uses the same helper now | Same line, same owner. Extraction is verbatim (old inline code vs. new method, compared) | ok |
| SHARED-EMPTY-010 (`HasRegionDirectiveInFrontOfSemicolon`) | `}` trailing plus `;` leading, by `SyntaxTriviaUtilities.IsRegionDirective` | The FMT-UNSUP-023 precheck (`PrecheckPhase.RegionInsideMember`), and `FindUnsupportedSyntax(original declaration)` behind it | The gap is the only place in the declaration's trivia that the rebuild moves out. No other FMT-UNSUP shape names the `}`/`;` gap (headings and the FMT-UNSUP-017 table checked) | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The line begins with a member (SHARED-FIX-007) | `BlankLineCodeFixUtilities.LineBeginsWithMember`. Callers: `FormatMemberOnLinesOfItsOwnAsync` and the empty-type fix base. The statement-level `TakeWhile(statement => …)` at `BlankLineCodeFixUtilities.cs:498` is a different decision (statements), pre-existing | one owner |
| What the removal puts at a line start | `PutsWhatFollowsSemicolonAtLineStart` (guard) and `BuildTriviaBehindRemovedSemicolon`/`IndentLineStart` (edit), both in `EmptyTypeDeclarationSemicolonAnalysisUtilities` | Two statements. 15-implementer.md justifies them (the formatter path stays untouched), but parity fails at the end of the file (#5, architecture section) |
| Region directive kind | `SyntaxTriviaUtilities.IsRegionDirective`, reused | one owner |
| The gap's two trivia lists | private `GapInFrontOfSemicolonContains` (fix base); the same concatenation in `HasConditionalBoundaryInFrontOfSemicolon` and `HasMeaningfulTriviaInFrontOfSemicolon` (pre-existing) | an idiom over the same two lists, not a policy copy |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Cells N, O, P (`Verify…KeepsTheFixInEveryDocumentationMode`, 3 × 6 rows) | The exact output text in each documentation mode, after iterative and Fix All runs; also the raw application in Parse mode | A withheld fix in any mode, a different column, or a line-ending drift | new private `VerifyCodeFixWithEndOfLineAndDocumentationMode` (`Verify` with `ApplyDocumentationModeToTestProject`) | adequate for the cells it holds. The end-of-file cell is missing (#5) |
| `VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix` | No action for cells A, B, C | Any registered action | `VerifyNoCodeFixIsOffered` | adequate. It does not tell the kind check apart from `FindUnsupportedSyntax`, and does not need to, since both produce the required output |
| `VerifySpecificationExampleOfRegionAround…KeepsTheFix` | Exact output, LF/CRLF | A withheld fix or a different text | `VerifyCodeFixWithEndOfLine` | adequate |
| -011 negative tests (namespace header, type header) | No action, LF/CRLF, with a member and a comment behind | Any action | `VerifyNoCodeFixIsOffered` | adequate |
| -011 positive tests (spec example; member in front) | Exact output, including the column of what follows the `;` and the SHARED-FIX-007 separation | A withheld fix, column 0, or no separation | `VerifyEachCodeFixWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | adequate |

## Failure classes dismissed

Evidence from `12-auditor.md` that this round did not touch is reused: FC-004/-019/-020/-021 trivia preservation, FC-006/-024 compile, FC-007/-008 convergence and Fix All, the formatter classes, and FC-044.

- FC-002: the new qualifiers ("on its line", "nothing but whitespace between", "line begins with a member") are explicit conditions. The first is the subject of #5 at the end of the file.
- FC-003: -011's "a member in front of it in the same list" side is tested (`class X; class A`). Swept: an enum and a global statement in front (offered); a previous member's `}` and a multi-line comment from the line above (withheld).
- FC-005: directives in the gap feed `EndsAtLineBreak` unchanged. Region directives go through -010.
- FC-007, FC-008, FC-009: apply-fix over 10 fixtures × 2 endings in this round: every offered fix converged in one iteration, with 0 invalid results and 0 line-ending drifts.
- FC-013, FC-014: the formatter is unchanged (`lineStartIndentation == null` never reaches `IndentLineStart`).
- FC-015: see *Policy ownership*.
- FC-017: see *Assertion adequacy*.
- FC-027 / *Parents*: -011 decides the parent shapes. Top level, a namespace, and a nested class hold. A header on the same line is withheld.
- FC-031: the changed summaries and the inline comment at registration match the code. The `SplitTriviaAroundRemovedSemicolon(…, string)` summary ("at the end of the file nothing is written") describes the code accurately, including #5's behavior.
- FC-040: the guards are mode-independent (the gap and both sides of the `;` are read in both lists). The edit is not, at the end of the file (#5).
- FC-042, FC-043: no shape is declared. -010 now decides by kind instead of by the unsupported-syntax answer about a different node.
- FC-046: one line lookup and one ancestor walk per diagnostic.
- Check 8: no `TODO`, no commented-out code, and no tracker numbers in the changed source and tests (grep of the delta).
- Check 11: the -010 kind check serves a rare class but is itself a withholding, four lines over a shared helper (decision 20). It is not a cost a refusal would remove.

## Architecture findings

`EmptyTypeDeclarationSemicolonAnalysisUtilities` states one decision twice: does removing the semicolon put what stood behind it on its line at the start of a line? The guard `PutsWhatFollowsSemicolonAtLineStart`, added in this round for SHARED-EMPTY-011, reads the semicolon's trailing trivia, the next token, and the end-of-file token's leading trivia. The edit, `BuildTriviaBehindRemovedSemicolon` → `IndentLineStart`, reads only the semicolon's trailing trivia and treats the end of the file as "nothing behind". The two disagree on `    ; /// x` or `    ; /** x */` at the end of the file in Parse and Diagnose modes (#5). This is also the second audit finding of the class #1 named, where Roslyn's placement of a documentation comment behind `;` is read only from the semicolon's trailing trivia.

## Hints

- The `12-auditor.md` hint on `ApplyCodeFixAsync`'s half-edited fallback still applies, unchanged.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
