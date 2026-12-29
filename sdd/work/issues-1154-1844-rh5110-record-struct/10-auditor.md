Role: auditor
Commit: 5a64c5a6d604462dfe8bad80d733c64f6a2a26c1
Verdict: pass (both issues)

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1154

### Scope

Full audit. Head `5a64c5a6d604462dfe8bad80d733c64f6a2a26c1` (checkout and remote branch), base `c2cfb76fc51d413c28ad79b0220c27328a4a6b01` (`git ls-remote`, an ancestor of the head). The diff is what the handovers describe: one production file (2 lines), three test files, the RH5110 spec, FMT-BREAK-023, the P11 example in `sdd/README.md`, the change doc, and `sdd/work/`.

Requirements of the issue: a change doc records the extension; RH5110-001 names record structs; the input is reported and fixed in one application; the correct form stays unreported; tests exist for both. All met.

Run for this audit, on fixtures outside the repository (13 files with `record struct`, all compile, LF and CRLF, and the same files with `record`). They cover: attribute lists on and above the header line, `partial`, `readonly`, and `file`, base lists, wrapped headers and clauses, `#if` around and behind a clause, empty bodies with a brace left of the declaration, tabs, raw and verbatim strings, `///` and `/** */` comments, several declarations on one line, comments in every gap around the clauses, three levels of nesting, and an unsupported shape.

- `scripts/apply-fix.sh RH5110`: 12 fixed, 12 no-fix-offered, 2 no-diagnostic; no non-converging or invalid result, no line-ending drift. The output equals that of the `record` twins once keyword and spans are normalized.
- `scripts/format.sh --force` twice: the second run formats 0 of 26 files. `scripts/apply-fix.sh --diagnostics-only RH5110` on the result reports only the file the formatter refuses as unsupported.
- The `Why:` of FMT-BREAK-023: a record struct behind `/* x */` after a field, and one behind `/* y */` that starts the line, are unreported and get a line for the clause; the one behind the closing line of a multi-line comment is unreported and its file is refused.
- No repository test was run again; no finding turned on one.

### Findings

_None._

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which record declarations RH5110 analyzes (`Initialize`) | `SyntaxKind.RecordDeclaration` and `SyntaxKind.RecordStructDeclaration`, all kinds of `RecordDeclarationSyntax` | Handler test `context.Node is RecordDeclarationSyntax`; code fix `GetConstraintClauses` and `HasOpeningBraceOnLastClauseLine` on `TypeDeclarationSyntax`; formatter `GenericConstraintLineBreakRewriter` on `RecordDeclarationSyntax` | All four cover both kinds; none reads the kind | holds |

The guards behind it (`IsInsideSingleLineInterpolation`, `IsDirectlyBehindCommentOrOwnLabel`, the column check) are unchanged and read no kind.

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which declarations RH5110 reports | `rg "ConstraintClauses" src` and `rg "RecordDeclaration" src`: only `RH5110…Analyzer.Initialize` | one owner |
| Which declarations the requirement names | RH5110-001; FMT-BREAK-023 now points to it. FMT-BREAK-023's own list is the formatter's coverage, not the rule's | one owner |
| Every type-declaration list covers every kind | `TypeDeclarationKindsTests` fails when Roslyn adds a kind and demands a review of every list | unchanged, covers the "whatever its kind" wording of RH5110-001 |

### Assertion adequacy

`RS` is `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineRecordStructTests`.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RS `ClausesOnTheHeaderLineAndInTheColumnOfTheDeclarationAreReportedAndFixed`, `SeveralClausesOnTheHeaderLineAreReportedOnceAndEachIsMoved`, `ColumnOfAClauseIsMeasuredFromTheFirstModifierOfANestedRecordStruct`, `ColumnOfAClauseIsJudgedBelowAnEndOfLineCommentAndADirective` | Reported spans, exact fix text, one Fix All application | A missing or extra span, other text, a second iteration | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | adequate |
| RS `SecondClauseBehindACorrectlyPlacedFirstClauseIsReportedAndFixed`, `ClauseBehindACommentThatStartsItsLineIsJudgedByTheColumnOfTheComment`, `RecordStructBehindAFieldOnItsLineIsReportedAndGetsALineOfItsOwn` | Reported span, exact fix text | As above | `VerifyCodeFixWithEndOfLine`, compares the raw text | adequate |
| RS `ClauseWithTheOpeningBraceOnItsLineIsReportedWithoutCodeFix`, `ClauseBehindACommentOnTheHeaderLineIsReportedWithoutCodeFix` | Reported, no action | No span, or a registered action | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| RS `RecordStructDirectlyBehindCommentTextIsNotReported` | No report behind comment text, whichever token owns it | Any diagnostic | `Verify`, LF and CRLF | adequate; it passed before the change and guards the unreported side |
| RS `GetFixAllScenario` | One Fix All application over a record struct, a record, and a struct | A diagnostic left, or a second iteration | `BatchCodeFixTestsBase` | adequate |
| `CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut`, 2 new rows | The comment and the semicolon stay | Other text | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyFormatterFixesRecordStructViolations` | Formatter output is the required layout and analyzer-clean | Other text, or a diagnostic on it | `VerifyFormatter` | adequate |

Visible output (check 10): every new expected value is decided by the maintainer's answer to output question 1 (changes 1 to 3 of the change doc) or by an unchanged requirement (RH5110-006, SHARED-COMMENT-011, SHARED-FIX-007, SHARED-FIX-017, FMT-BREAK-023, FMT-INDENT-017). The expected values come from the requirements, not from patched code. No rule page changes, and the page stays true.

### Failure classes dismissed

- FC-001, FC-002, FC-003 — no predicate changes; the registration covers both kinds of the node type. Both sides of the line and column boundary are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — no rewrite changes; the fixtures with comments and directives in the gaps give the results of the `record` twins and lose nothing.
- FC-006, FC-022, FC-023, FC-024 — fixtures with `readonly`, `partial`, and `file` modifiers, raw and verbatim strings, and `@` identifiers: every fix result compiles.
- FC-007, FC-008, FC-009, FC-010, FC-011, FC-012, FC-030 — converges, one Fix All application, second formatting pass changes nothing, LF and CRLF.
- FC-013, matrix *What stands in front of an anchor token* — formatter output is analyzer-clean for every supported fixture.
- FC-014 — the formatter already owns the clause (FMT-BREAK-023, FMT-INDENT-017).
- FC-015, FC-016 — tables above; the record struct was the only owner kind missing.
- FC-017, FC-033, FC-034, FC-035 — table above; the reported input is a fixture as written.
- FC-018, FC-036 — no rename.
- FC-025, FC-027, matrix *Parents of the handled node* — a type has no expression body; file, namespace, and nested positions behave alike.
- FC-026, matrix *Picking the last element* — picking the first misplaced clause is unchanged and tested with the first clause and with the second.
- FC-028, FC-029, FC-045, matrices *Documentation-comment ownership*, *Tokens that touch*, *Converted type*, *Both sides of a removed token*, *A directive in the span an ordering fix moves* — the change builds, removes, or moves no token and reads no type.
- Matrix *Tab width* — no column computation changes; the fixture with tabs is reported without a fix, as for `record`.
- FC-031 — the changed summary of `OnRecordDeclaration` names both kinds; no other comment in the analyzer or the code fix lists kinds.
- FC-032 — the last compiled change is `ccdb4df`; the cleaner's results are later, and the script runs above were made on the head.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041, FC-042, FC-043 — no unsupported shape is declared or changed (FC-040 is retired).
- FC-044 — no guard models a computed result.
- FC-046 — one more kind for a handler whose cost does not change.

### Architecture findings

_None._

### Hints

- The new test file has no UTF-8 byte order mark, although `.editorconfig` sets `charset = utf-8-bom` for `*.cs` and the other RH5110 test files in its folder have one. Nothing enforces it, and 663 of the 2675 tracked C# files have none either.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so every section above holds for it. Its output question is answered with A (`00-lead.md`, change doc *Decisions*). It asks for a rule page edit, which the run dropped (decision 4): the page names no declaration kinds and is true with the change. Findings, architecture findings, follow-up candidates: _None._

## Whole run

`scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`. No edit lies outside the run's scope.
