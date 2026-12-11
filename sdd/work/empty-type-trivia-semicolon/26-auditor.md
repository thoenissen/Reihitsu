Role: auditor
Commit: ccd5db93a16875a88b3cc4c201e6dbbc94b86088
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. `⏎` is a line break below.

## Scope

- Head: `ccd5db93a16875a88b3cc4c201e6dbbc94b86088`, checked out. Base: `origin/main` = `962b68507a97ccf02a999346765886985fb5e46e` (my prompt's SHA), an ancestor of the head (merged).
- Delta against `0923017` (the audit in `20-auditor.md`): the architecture refusal of decisions 23–25 (SHARED-EMPTY-012). The diff matches handovers 21–25. Production: `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (new private `HasDocumentationCommentBehindSemicolon` in the registration guard) and `EmptyTypeDeclarationSemicolonAnalysisUtilities` (end-of-file leading-trivia read removed from `PutsWhatFollowsSemicolonAtLineStart`, brace-leading-trivia read removed from `PutsContainingClosingBraceAtLineStart`, both summaries rewritten). Tests: RH5412 only. Specs: SHARED-EMPTY-012 added, -005/-006/-009 clarified, six rule specs, structural-transforms, the ID ledger, and the change doc. The scope did not grow beyond the refusal and the formatter is untouched, so this is a delta audit.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Fixtures are in `/tmp/au26/f`. `scripts/apply-fix.sh RH5412 /tmp/au26/f --lang-version 12` (Parse mode) ran on the head. Fixture `a.cs`: `} // note⏎    ; /* a⏎    b */ /// x⏎    class E;`. `b.cs`: `}⏎#if X⏎#endif⏎    ; /// x⏎    class E;`. `c.cs`: `} // note⏎    ; /***/ class E;`. `d.cs`: `} // note⏎    ; /* a */ /// x⏎}`. Result: `no-fix-offered` for all 4 fixtures under LF and CRLF.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in `20-auditor.md`. Its cells O and P are now withheld by SHARED-EMPTY-012 (decision 23), and tests pin them in all three modes. |
| 2 | closed | Closed in `20-auditor.md`. This round does not touch it. |
| 3 | closed | Closed in `20-auditor.md`. This round does not touch it. |
| 4 | closed | Closed in `20-auditor.md`. |
| 5 | closed | Refused by cause. The listed members `e1` (`; /// x` at the end of the file) and `e2` (`; /** x */` at the end of the file) are withheld in None, Parse, and Diagnose, LF and CRLF (tests). The guard and the edit now read the same trivia: the first non-whitespace trivia of the `;`'s trailing trivia, and otherwise whether the next token is end-of-file. `PutsWhatFollowsSemicolonAtLineStart` and `IndentLineStart` agree on every input that reaches the edit. The only input on which they used to differ is a documentation comment as the end-of-file token's leading trivia, and -012 now withholds it before the edit runs. |
| 6 | closed | Decision 22 in `00-lead.md` records (a)–(c). New unrecorded values from this round: see #8. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | low | `sdd/specs/shared/empty-type-declarations.md` SHARED-EMPTY-012 (and the -006 *Behind the semicolon* sentence that points to it); the summary of `HasDocumentationCommentBehindSemicolon` | FC-002, FC-031 | – | same requirement | The spec withholds the fix when a documentation comment stands "between the semicolon and the next token **on the semicolon's line**". The code reads the `;`'s trailing trivia plus the next token's leading trivia up to the first `EndOfLineTrivia`. A line break inside a delimited comment does not stop that read. In `a.cs`, `; /* a⏎b */ /// x⏎class E;`, the `///` is on the line after the semicolon's, yet the fix is withheld (apply-fix, Parse, LF and CRLF). By trace, None and Diagnose give the same result: the `/* */` is trailing trivia in every mode, and the `///` is either the `;`'s trailing trivia (None) or `class`'s leading trivia (Parse, Diagnose). Read against the spec, SHARED-EMPTY-006 says the fix MUST be offered there, because -012 does not apply. Decision 25 accepted this behavior (rare, mode-independent, output equals `main`), but neither the spec nor the change doc states it, and the summary's "up to the first line break" does not say that a line break inside a comment does not count. This changes no compiled behavior. The lead has already decided the behavior, and only the text that records it is missing. | Spec author: state decision 25's reading in SHARED-EMPTY-012. For example: the semicolon's line is read up to the first line break outside a comment, so a delimited comment that spans lines does not end it. Optionally add `; /* a⏎b */ /// x` to the negative example. Implementer: in the summary, say "up to the first line-break trivia" (a line break inside a comment does not end the read). Text only. |
| 8 | low | `00-lead.md`, *Decisions taken*; RH5412 tests added in this round | check 10 (output recording) | #6 | same requirement | Three new expected values follow answered patterns, but no row records them. Decision 8 records only cell H (`; // tail` → `    // tail`), and decision 18's O/P are reversed. The three are: (a) `VerifyLineCommentBehindTheSemicolonAtTheEndOfTheFileKeepsTheFixInEveryDocumentationMode`: `    class D; // note⏎    // x` (3A/decision 8 at the end of the file). (b) `VerifyLineCommentWithFourSlashesBehindTheSemicolonKeepsTheFixInEveryDocumentationMode`: `    class C; // note⏎    //// x` (3A/decision 8). (c) `VerifyEmptyBlockCommentBetweenTheSemicolonAndAMemberKeepsTheFixInEveryDocumentationMode`: `    class G; // note⏎    /**/ class E;` (3A for the comment; the member stays behind it on its line, as -006 states). Each reason gives exactly one output, so no question is open. `VerifyDocumentationCommentBehindTheSemicolonWithAWhitespaceOnlyGapKeepsTheFix…` (`class A; /** x */`) needs no row, because the SHARED-EMPTY-005 sentence "A comment that followed that semicolon on its line MUST follow the new semicolon" is unchanged from `main` and demands it. Text only. | Record (a)–(c) as answered patterns in one row, as decisions 14 and 22 did. |

Why `pass, text cleanup`: #7 is spec, change-doc, and XML-summary text that describes a behavior decision 25 already took. #8 is a lead-file row. Neither reaches compiled behavior, diagnostics, or rule metadata.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| SHARED-EMPTY-012 (`HasDocumentationCommentBehindSemicolon`) | The gap: `}` trailing plus `;` leading, through `HasMeaningfulTriviaInFrontOfSemicolon`. Then `;` trailing plus the next token's leading trivia (end-of-file included, `includeZeroWidth: true`), up to the first `EndOfLineTrivia`, tested by `CommentPositionUtilities.IsDocumentationComment` (by text) | The -006 edit (`BuildTriviaBehindRemovedSemicolon`), which keeps exactly this trivia behind the new semicolon. The SHARED-EMPTY-008 gap check uses the same text predicate | The span covers both places the documentation mode can put the comment. Parse mode's structured single-line doc trivia carries its own line break, so it is not cut off before it is tested. The gap condition is the complement of the `IsWhitespaceOrLineBreak` test that `PutsWhatFollowsSemicolonAtLineStart` uses, so -009, -011, and -012 see the same gap. Swept: `////`, `/**/` (offered, tested), `/***/` (`c.cs`, withheld: starts with `/**` and is not `/**/`, as the spec says), directive gap (`b.cs`, withheld), `/* a */ /// x` on one line (`d.cs`, withheld). The span ends past the spec's "semicolon's line" when a delimited comment spans lines (`a.cs`) | #7 (text) |
| SHARED-EMPTY-011 / -006, what the removal puts at a line start (`PutsWhatFollowsSemicolonAtLineStart`) | The gap's last content (`EndsAtLineBreak`); the first non-whitespace trivia of `;` trailing; otherwise whether the next token is end-of-file | The edit's `IndentLineStart` | Same trivia, same end-of-file rule. The end-of-file leading-trivia read that was removed could only ever see a documentation comment: with whitespace-only `;` trailing trivia and no line break, only Parse/Diagnose doc trivia or the end of the file can follow. -012 withholds every such input, because the gap condition holds whenever this predicate can be true | ok (#5 closed) |
| SHARED-EMPTY-009 (`PutsContainingClosingBraceAtLineStart`) | The above, the next token is `}`, and `;` trailing is whitespace only | The -009 spec sentence ("only where nothing but whitespace stands between the two") | The predicate is now true in Parse/Diagnose for `; /// x⏎}` and `; /** x */ }` (doc trivia in the brace's leading trivia), where None gives false. Every such input satisfies -012 (the gap condition is implied by `PutsWhatFollowsSemicolonAtLineStart`, and the only non-whitespace brace-leading trivia possible there is a doc comment). The registration conjunction therefore gives the spec's result in every mode | ok (see *Hints*) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Documentation comment by text | `CommentPositionUtilities.IsDocumentationComment`. Callers: the -008 gap check, the new -012 check, RH7501's fix, and `IsDocumentingComment` | one owner, reused |
| The gap holds a comment, directive, or disabled text | `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` (`ContainsNonFormattingTrivia`). Callers: the empty-type fix base (new), RH5404, RH5110. `PutsWhatFollowsSemicolonAtLineStart` and the edit use `IsWhitespaceOrLineBreak`, the exact complement over the same two lists | one decision, consistent predicates |
| What the removal puts at a line start | `PutsWhatFollowsSemicolonAtLineStart` (guard) and `IndentLineStart` (edit), in the same file | Still two statements (15-implementer.md's justification: the formatter path stays untouched), but parity now holds on every input that reaches the edit |
| `PutsWhatFollowsSemicolonAtLineStart`, `PutsContainingClosingBraceAtLineStart` callers | Only `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (`rg` over `src`). No formatter caller, so the removed reads change no other surface | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 7 -012 withholding tests (O, P, R, K, L, e1, e2), 6 rows each | Reported, and no action in None, Parse, or Diagnose, LF and CRLF | Any registered action, or a missing diagnostic | `VerifyNoCodeFixIsOffered(source, documentationMode)` (mode applied to the analyzer run and the fix document; 22-test-implementer.md reports 42 red before the guard) | adequate |
| Cell N (`; /* x */ }`), retagged -012 | Exact output in every mode | Withheld, or a different text | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | adequate |
| H, e3, `////`, `/**/` (positive, ordinary comment) | Exact output, column of the comment, every mode | Withheld (an over-wide -012), or a wrong column | same | adequate. They cover the "ordinary comment" side of -012 (FC-003). Values recorded: #8 |
| Whitespace-only gap with `/** x */` behind `;` | -012's gap condition: offered, comment behind the new semicolon, every mode | Withheld (a guard that drops the gap condition) | same | adequate |

No test pins decision 25's input (`a.cs`). It is a withholding whose output equals `main`, so the missing pin is not a finding. #7 lets the spec author add it to the negative example.

## Failure classes dismissed

Evidence from `12-auditor.md` and `20-auditor.md` that this round does not touch is reused: FC-004/-019/-020/-021 trivia preservation (the edit is unchanged), FC-006/-024 compile, FC-013/-014 and the formatter-stability classes (the formatter is unchanged), FC-044, and FC-046.

- FC-001: the -012 span covers both trivia owners, and the end-of-file token is included. The two narrowed predicates lost only reads that -012 now covers (*Guard scope*).
- FC-002: "on the semicolon's line" is the subject of #7. "By its text" is explicit (the reused owner). "Gap holds a comment, a directive, or disabled text" is explicit (`HasMeaningfulTriviaInFrontOfSemicolon`).
- FC-003: both sides are tested: `///` vs `////`, `/** */` vs `/**/`, gap content vs whitespace-only gap, end of file vs a member vs `}`.
- FC-005: a directive gap reaches -012 through `ContainsNonFormattingTrivia` (`b.cs` withheld). A directive cannot stand behind `;` on its line.
- FC-007, FC-008, FC-009: this round only adds withholdings. The positive tests run iterative and Fix All through the base's verifier.
- FC-015, FC-016: see *Policy ownership*. The sibling kinds (RH5413–RH5416, RH5418) share the base's registration guard, so no per-kind copy exists.
- FC-017: see *Assertion adequacy*.
- FC-031: both rewritten Core summaries describe the new reads, and say that a documentation comment is left to -012. The new method's summary is loose on "first line break" (#7).
- FC-033: the end-of-file tests end without a line break after the comment (raw string literal), as the spec blocks do.
- FC-040: -012 decides by text over both trivia owners, so the result is the same in every mode (tests in all three modes). The mode-dependent answer of the -009 predicate alone is masked by -012 (*Guard scope*, *Hints*).
- FC-042, FC-043: no shape is declared, and `FindUnsupportedSyntax` is not touched.
- Check 8: no `TODO`, no commented-out code, and no tracker numbers in the added source and test lines (grep of the delta).
- Check 9: the delta touches only the two production files, the RH5412 tests, the specs, the change doc, and the run's work files.
- Check 11: -012 is a cheap withholding by cause, which is the refusal the policy prefers. The removals shrink the production code.

## Architecture findings

_None._ #5's two statements of "what the removal puts at a line start" remain, but they read the same trivia and no longer disagree on any input that reaches the edit.

## Hints

- `PutsWhatFollowsSemicolonAtLineStart` and `PutsContainingClosingBraceAtLineStart` are public Core predicates whose names state a fact. Now they answer it correctly only for inputs that -012 does not withhold. In Parse or Diagnose, `} // note⏎; /// x⏎}` makes the -009 predicate true although the brace already starts its own line (None gives false). `; /// x` at the end of the file makes `PutsWhatFollowsSemicolonAtLineStart` false although the comment would start a line. Their summaries disclose this, and their only caller applies -012 in the same conjunction, so nothing visible follows. A future caller (for example, the RH5404/RH5110 follow-up candidate) that reuses them without -012's check would inherit the mode dependence (FC-040).
- The `12-auditor.md` hint on `ApplyCodeFixAsync`'s half-edited fallback still applies, unchanged.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
