Role: auditor
Commit: d599b88537730eb990a18f0607040f497c524965
Verdict: thoenissen/Reihitsu#2357: findings; thoenissen/Reihitsu#2358: pass

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#2357

### Scope

Full audit. Head `d599b885`, base `origin/main` `1eda53ff` (read again with `git ls-remote`, merged into the head). `8a9bc0b8` on top adds only `09-spec-checker.md`. The diff is what the handovers describe.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `sdd/specs/formatter/horizontal-spacing.md`, FMT-SPACE-043, bullet on type declarations; `sdd/changes/2026-12/opening-bracket-spacing.md`, *An interface's parameter list*; `OpeningBracketSpacingTests.GapInFrontOfTheBracketOfATopLevelDeclarationIsRemoved`, row "Interface, which parses but does not compile" | – (check 10) | – | `undecided output` | `interface I (int a)` is kept on `main` and becomes `interface I(int a)`; `scripts/format.sh` without `--force` writes it, so the CLI reaches it (CS9122 is no syntax error). No maintainer answer covers it. Answer 1 is a complete list that names a record and a class. For a struct and a union, also absent from that list, the run asked; the question said that the two added shapes are complete, and answer 3 records "The list of additions is complete". `sdd/asking-the-maintainer.md`, *Complete lists*, says nobody extends such a list. Decision 3 extends it as an answered pattern: the reason (written like a class's and a record's) points to tight, the closed list to unchanged, so the answer does not give exactly one output, and no unchanged requirement demands the new one (FMT-SPACE-002 kept the gap). `squad/maintainer.md`, *Ask unless an example decides it*, leaves such a case to the maintainer, also for a rare shape. | Ask it as an output question: A, `interface I(int a)`, as implemented; B, kept as written. With A, only decision 3 and the change doc's `Decisions` section change, to name the answer. With B, the bullet, the decision, the rule, and the row change. |

Members of the class (an expected value outside the answered lists), all others hold: array rank specifiers, indexers, attributes, and the parameter lists of methods, constructors, destructors, local functions, operators, conversion operators, delegates, records, classes, extension blocks, and anonymous methods (answer 1); structs and unions (answer 3); fixed-size buffers and calling conventions (answer 4); a comment in the gap (unchanged FMT-SPACE-013); the RH3202 result (unchanged SHARED-FIX-007 and SHARED-BODY-003).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `OpeningBracketSpacingRule.OpensDecidedList` | The `(` or `[` and the kind of the list that owns it | `JoinedGapUtilities.GetGap`, which it calls | `GetGap` asks for the gap behind the left token first. Traced every arm for a token that can stand in front of one of these brackets (name, keyword, operator symbol, `>`, `)`, `]`, `?`, `*`): none returns another gap | holds |
| Same, a lambda with a return type | `GetGap` names its `(` too | `LambdaReturnTypeSpacingRule`, earlier in the order | One space, as FMT-SPACE-026 states | holds |
| Same, `BracketedArgumentListSyntax` of a `VariableDeclaratorSyntax` | The declarator's list | None | Without `fixed`, `int a [3];` is a syntax error (CS0650); the CLI skipped it | holds |
| Order in `SpacingPolicy` | The token pair | The 32 rules in front | None decides one of these pairs otherwise, except as FMT-SPACE-012, 024, 026, and 034 state | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which bracket opens a rank specifier, an indexer's list, or a parameter list | `JoinedGapUtilities.GetOpenBracketGap`, `GetParameterListOpenParenGap`; the rule reads them | one owner |
| Attribute argument list, calling-convention list, fixed-size buffer | `OpeningBracketSpacingRule`. `AttachedPartLineStartRewriter` and `ArgumentAlignmentContributor` name some of these nodes for line starts and columns, other decisions | one owner for the space |
| The space in front of an argument list or an element access | `ArgumentListSpacingRule` through `AttachedPartGapUtilities.StartsAttachedPart`, disjoint from the new rule | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample…` (5 tests), the three data-row tests | Exact tight output for each list, exact kept output on the other side | Any other gap, a second-pass change, or a phase that changes the output alone | `AssertRuleResult`: exact text, LF and CRLF, second pass, each phase alone | adequate |
| `SpaceBehindTheLastCommentOfTheGapIsRemoved`, `GapThatKeepsALineBreakIsLeftAsWritten` | FMT-SPACE-013 and FMT-SPACE-001 on both sides (FC-003, FC-019, FC-020) | A comment or directive moved, or a space inserted | same | adequate |
| `LaterLinesOfAWrappedListFollowTheMovedBracket`, `EveryDeclaratorOfAFixedSizeBufferFieldIsTight`, `JoinedGapAndGapWrittenOnOneLineGiveTheSameOutput` | Alignment behind the moved bracket; split; joined gap equals written gap | A stale column or a kept gap | same | adequate |
| `RH3202…VerifyFixTightensArrayRanksInTheBodyAndKeepsTheSignature` | The body is laid out, the signature kept | A tight signature or a spaced body | `VerifyCodeFixWithEndOfLine` | adequate |
| Changed tests: `ArgumentListSpacingTests`, `PrefixKeywordSpacingTests`, `AnonymousMethodAlignmentTests`, `IndexerParameterListJoinTests`, RH5203, RH5204 | New output; the removed fragments are covered in `OpeningBracketSpacingTests` | same | same | adequate |

### Failure classes dismissed

- FC-001, 002, 003, 015, 016, 044: tables above; the tests hold both sides of each condition.
- FC-004, 005, 019, 020, 021: the spacing phase edits only whitespace; a comment, a directive, or a line break in the gap is kept (tests above) or refused (FMT-UNSUP-004, 017, 024).
- FC-006, 022, 023: only whitespace in front of `(` or `[` goes, which merges no tokens; literals and the text of interpolated strings are not touched, and verbatim names have rows.
- FC-010, 012: a dense fixture of about 50 declaration, type, attribute, spread, and slice shapes, wrapped forms and raw strings included, is unchanged on the second `scripts/format.sh` pass.
- FC-013: `scripts/apply-fix.sh --diagnostics-only` for RH6005 to RH6024, RH5105, RH5203, RH5204, RH5305, and RH5306 over that output and over tight operators, pointer arrays, and anonymous methods: no diagnostic.
- FC-007, 009, 030: no code-fix code changes. RH3106 turns the tight `delegate() { }` into `delegate { }` and converges, LF and CRLF.
- FC-017, 033, 034, 035: tests above; expected texts were written before the implementation.
- FC-027, 028: nested and wrapped forms are in the rows and the fixture; the rule reads the two tokens only, and the RH3202 test covers node-level formatting.
- FC-031: the changed summaries describe the code. FC-032: the focused analyzer classes ran after the change; the full set is the validator's.
- FC-046: constant work per bracket besides a walk that `DeclaredNameSpacingRule` already makes for every token pair.
- FC-008, 011, 014, 018, 024, 025, 026, 029, 036, 037, 038 to 043, 045: no Fix All, loop, new rule, rename, member rewrite, token removal, key/value layout, text-only claim, declared shape, or type read changes.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._ Those in `00-lead.md` stand.

## thoenissen/Reihitsu#2358

### Scope

As for the other issue.

### Findings

_N/A — no finding._ FMT-SPACE-044, FMT-SPACE-040, FMT-BREAK-072, and the changed example of FMT-UNSUP-017 hold in the code; every changed expected value is decided by answer 2 or 5. Answer 2 names every slice pattern with a pattern behind it, so it covers a slice outside a list pattern (decision 6).

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `SpreadAndSliceSpacingRule` | The `..` in front of the gap and its parent | `JoinedGapUtilities.GetPunctuationGapBehind` (`JoinedGap.SpreadOrSlice`), which the join and the precheck read | Same predicate; a slice without a pattern is outside it | holds |
| `RangeOperatorSpacingRule` in front of it | A range's `..` not touched by a dot | The new rule, for the spread's `..` in front of a range's | `.. ..5` and `.. ..` are left undecided there and get one space here | holds |
| Earlier rules on a gap behind a spread's or slice's `..` | The token pair | `SingleSpaceSpacingRule` for `{` | Also one space | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `..` is a spread's or a slice's with a pattern | `JoinedGapUtilities.GetPunctuationGapBehind`. `PatternLineStartUtilities` decides line starts of a slice's pattern, another decision | one owner |
| The space behind it | `SpreadAndSliceSpacingRule`; the join writes only the minimal separator (FMT-BREAK-031) | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpreadAndSliceSpacingTests` (6 tests, 38 rows) | One space whatever follows; none behind a slice without a pattern; later lines follow | Any other gap or column, or an unstable pass | `AssertRuleResult` | adequate |
| Changed `SpreadAndSliceJoinTests`, `RangeOperatorSpacingTests`, `UnsupportedTokenAloneGapCommentTests` | The join and the range rule keep their results; the space comes from the new rule | same | same | adequate |
| RH5305 and RH3202 spread tests | The fix writes `.. xs` | A tight spread | `VerifyCodeFixWithEndOfLine` and the class's own helper, LF and CRLF | adequate |

### Failure classes dismissed

As for the other issue, on the same evidence. FC-004, 005, 019, 020, 021: a comment or directive behind the `..` is refused (FMT-UNSUP-017). FC-006: the rule only writes one space and never removes the space between two `..`. FC-012: the join runs on a line break only, so it does not undo the space.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._ Those in `00-lead.md` stand.

## Whole run

- `scripts/lane-check.sh behavior-change`: confirmed. No edit is outside the scope.
- No `scripts/build.sh` or `scripts/test.sh` run: no finding turned on one.
