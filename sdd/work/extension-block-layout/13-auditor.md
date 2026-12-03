Role: auditor
Commit: 3975633b539534312f9929c9fc25a5a544e9c613
Verdict: #1785: pass; #1636: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `3975633` (checked out, clean tree) on `claude/sharp-ptolemy-emr8ah`. `origin/main` `2cd52bd` is the claim commit's parent and an ancestor of the head, so it is merged. The diff is everything since the claim commit `2ae6206`.
- Full audit, no earlier audit in this run.
- The diff matches the handovers:
  - Production: 4 files, as `07-implementer.md` lists them.
  - Tests: the files `04`, `06`, and `08` list.
  - Specs and the change doc: as `01`, `03`, `05`, and `11` list.
  - The RH5404 rule page.
  - `scripts/lane-check.sh behavior-change`: confirmed.
- Fixtures for this audit are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/au/`. Every fixture compiled with `scripts/compile-fixture.sh`.

## thoenissen/Reihitsu#1785

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations get Allman braces (`DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration`, extension block added) | The node's kind and whether `OpenBraceToken` is missing | `MemberLineStartRewriter` and `LineBreakListRewriter` (typed `VisitExtensionBlockDeclaration` overrides); `EmptyTypeDeclarationSemicolonTransform` (FMT-STRUCT-017: class, struct, interface, record, union, not the extension block) | Agree. The semicolon form `extension<T>(…) where T : class;` has a missing opening brace and is skipped, and the formatter keeps it (`ConstraintClausesOfASemicolonExtensionBlockStartTheirOwnLines`). An empty braced block keeps its braces because FMT-STRUCT-017 does not name it, which is answer 3A | holds |
| RH5404 fix offered (guard `is not ExtensionBlockDeclarationSyntax` removed) | The reported `BaseTypeDeclarationSyntax`; `HasMeaningfulTriviaInFrontOfSemicolon`; `FindUnsupportedSyntax(declaration)` | The node the formatter receives: `FormatMemberOnLinesOfItsOwnAsync` formats the same member, re-found by annotation, with whitespace changes only (FC-043) | Agree. The RH5404-004 side is unreachable for a block because the analyzer skips any `TypeDeclarationSyntax` that has a semicolon, now stated in RH5404-004 | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Declarations whose braces get type layout | `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration` (the only `or UnionDeclarationSyntax` brace list in `src/Reihitsu.Formatter`). `FieldDeclarationSplitTransform:52` is a different decision (fields), and a block holds no fields | One owner. The kind-list drift across components was decided narrowly (lead decision 7) |
| Extension-block member layout | `MemberLineStartRewriter`, `LineBreakListRewriter` (unchanged) | No copy added; the brace change reuses `BracePlacer` through `NormalizeTypeBraces` |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExtensionBlockLayoutTests` (25 rows) | Exact one-pass output of FMT-BREAK-002/007/023 for a block, idempotent | Glued brace, `where` on the header line, a moved comment or directive, CRLF drift, a second-pass or per-phase change | `AssertRuleResult`: exact text, LF and CRLF, the line ending checked, second pass, `PhaseStabilityCheck` | adequate |
| `ReihitsuFormatterNodeBraceTests.ExtensionBlockTargetGetsItsBracesPlaced` | Node-level target gets the document's layout (FC-028) | `FormatNodeInDocumentAsync` or `FormatNode` differs, or the second pass changes | `AssertFormatsTarget`: both entry points, two passes, LF and CRLF | adequate |
| RH5404: the 6 rewritten tests, plus `VerifySpecificationExampleOfExtensionBlocksIsFixed`, `VerifyFixOfAnExtensionBlockWithACommentInFrontOfItsOpeningBraceKeepsTheComment`, `VerifyFixOfAnEmptyExtensionBlockHoldingACommentKeepsTheComment` | Fix offered; exact result; converges; Fix All with nested type and block diagnostics | Fix withheld, a different layout, an extra iteration, or a remaining diagnostic | `Verify(source, fixed)` (iterative and Fix All) and `VerifyCodeFixWithEndOfLine` (exact single application, line endings) | adequate |
| `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` (LF, CRLF) | The type's fix also lays out the block in one application (change 6) | Glued braces, or a remaining RH5404 diagnostic | `TryApplyCodeFixAtAsync` and exact compare, then `Verify(result)`. The source ends with a line break, so FMT-PIPE-007 detects the line ending | adequate |
| `VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass` (untagged) | One application leaves nothing for RH5404 (FC-007, FC-009) | Unchanged document, or a remaining diagnostic | `ApplyCodeFixAsync` + `Verify`. The layout is intentionally not asserted (thoenissen/Reihitsu#1446 non-goal) | adequate for its claim |
| `VerifySingleLineExtensionBlockFollowedByASemicolonIsNotReported` | RH5404-004's not-reported side | A diagnostic | `Verify(source)` | adequate |
| `RH5404…FormatterTests.VerifyFormatterFixesExtensionBlockViolations` | Formatter output is not reported by RH5404 (FC-013) | A diagnostic on the output, or a different output | `VerifyFormatter(input, fixed)` | adequate |

### Failure classes dismissed

- FC-001, FC-002: the one changed predicate inspects the node kind and the brace's presence, exactly what decides brace placement (*Guard scope*).
- FC-005: no comment guard is added or widened.
- FC-006, FC-022 to FC-025, FC-036: no rewrite of literals, identifiers, `partial`, bodies, or names. The edits are line breaks in gaps the shared `BracePlacer` already handles.
- FC-011: no loop added.
- FC-014: existing rules.
- FC-015, FC-016: see *Policy ownership*. The remaining kind lists were decided narrowly (decision 7). The record-struct gap of RH5110 is thoenissen/Reihitsu#1844.
- FC-018: no rename.
- FC-038 to FC-043: no shape declared or changed. FMT-UNSUP-023 already refuses a region directive in a block header, and `ExtensionBlockHoldingARegionGetsItsOpeningBraceOnItsOwnLine` stays outside the refused positions. FC-043 holds (*Guard scope*).
- FC-044: nothing modelled.
- FC-032, FC-033, FC-034, FC-035, FC-037: no project result reused, and no reproduction. Expected values come from spec examples, from the change doc, or from class analogs the test implementer probed on unpatched code.
- Matrices:
  - *Both sides of a removed token*: does not apply. The semicolon removal is FMT-STRUCT-031's, unchanged, and pinned for a block by `OneLineExtensionBlockFollowedByASemicolonIsLaidOut`.
  - *Documentation-comment ownership*, *Tokens that touch*, *Tab width*: no first token moves, no node is built, and no column is computed.
- Classes checked and holding:
  - FC-003, FC-004, FC-019, FC-020, FC-021, *Trivia in a gap*: the gaps header→`{`, `{`→first member, last member→`}`, and `}`→trailing. Covered by tests for `/* */`, `/** */`, `//`, `#if` with disabled text, `#pragma`, and `#region`.
  - My probes `au/in/p1`–`p5`, run through `scripts/format.sh` twice under LF and CRLF, all stable, and the CRLF output equals the LF output:
    - `#if X` with disabled text between the header and `{` puts the `{` on its own line behind `#endif`.
    - `where … /* c */ {` and `where … // c` ⏎ `{` keep the comment on the clause line.
    - `#if`/`#endif` between the clause and `{` stays in place.
    - `{}` without a space becomes two lines.
    - A `///` on the header line stays in front of the brace's line.
  - FC-007, FC-008, FC-009, FC-030: `apply-fix.sh RH5404` on `au/r5404` (a trailing `//` comment, a doc-commented block, a block behind a sibling member on its line, a generic block with `where`) fixed every input in 1 iteration per diagnostic under LF and CRLF. The nested Fix All is pinned by test.
  - FC-010, FC-012, FC-017: every formatter row checks LF and CRLF, the second pass, and per-phase stability.
  - FC-013: `apply-fix.sh` with RH5204, RH5022, RH5024, RH5025, RH5402, RH5404, RH5110, and RH6009 over the formatter output `au/f1`: `no-diagnostic` in all 10 runs of each.
  - FC-026: two blocks on one line.
  - FC-027: block namespace, file-scoped namespace, one-line class. Other parents do not compile (CS9283, CS9282).
  - FC-028: node-level target test.
  - FC-031: the summaries of `DeclarationBraceLineBreakRewriter` and `IsBracedTypeDeclaration`, and the RH5404 fix's guard comment, describe the new code.

### Architecture findings

_None new._ The skeptic's finding (separate type-kind lists) was decided narrowly under lead decision 7, and the diff follows it.

### Hints

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1636

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs`, `AnalyzeConstraintClauses` (`expectedColumn` = column of `declaration.GetFirstToken()` + 4), now reached by the new `OnExtensionBlockDeclaration`; the counterpart is FMT-INDENT-017 in the indentation phase, which places a `where` line one level deeper than the declaration's *first line* | FC-013, FC-007, FC-009 (SHARED-DIAG-010, SHARED-FIX-005) | – | same requirement (RH5110-001, extension block newly reported) | When a comment stands in front of the block's `extension` keyword on its line, the formatter's own output is reported, and the fix offered for it changes nothing. Input (`au/r5110b/a.cs`): `static class E` ⏎ `{` ⏎ `    /* c */ extension<T>(T v) where T : class` ⏎ `    {` ⏎ `        public T G => v;` ⏎ `    }` ⏎ `}`. `scripts/format.sh` and the RH5110 fix both give `    /* c */ extension<T>(T v)` ⏎ `        where T : class` (column 8, FMT-INDENT-017). RH5110 then expects column 16 (`extension` at 12, plus 4), reports again, and the fix makes no progress (`apply-fix.sh RH5110`: `no-progress`, LF and CRLF). The formatted output (`au/fs/a.cs`, `au/r5110c/s.cs`) is reported with a fix that changes nothing (`no-progress (1 iteration)`). **Class** (axes: what stands in front of the declaration's first token on its line × owner kind). Failing: a `/* */` comment (`r5110b/a.cs`, `r5110c/s.cs`) and a `/** */` comment (`r5110c/d.cs`) in front of `extension`. The same `/* */` cell fails for a nested class (`r5110b/b.cs`), a method (`r5110c/m.cs`), and a local function (`r5110c/l.cs`), which predate the run. Struct, interface, record, union, and delegate go through the same `AnalyzeConstraintClauses` and fail by the same code path (not run). Holding: nothing in front of the first token (every RH5110 extension-block test); a modifier or an attribute list as first token, where the line start is the first token (an extension block takes neither). The input is rare: a block comment in front of a declaration on its line | Refuse this class by its cause: a comment in front of the declaration's first token on that token's line. Apply it to every owner RH5110 registers, not to the extension block alone, because a block-only guard would be a second statement of the rule (FC-015). The class predates the run for the other owners, and refusing it there changes their diagnostics. The lead decides between that and a follow-up under `findings.md` |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which declarations own constraint clauses that start their own line (`GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter`, block added) | Node kind | The indentation phase (FMT-INDENT-017/032) dispatches on the clause node, every owner; the RH5110 registrations | Formatter and RH5110 now agree for the block. RH5110's missing `RecordStructDeclaration` predates the run (thoenissen/Reihitsu#1844) | holds |
| The column a `where` line must start in | RH5110: column of the declaration's first token + 4. Formatter: column of the declaration's first line + 4 | — | Disagree when anything stands in front of the first token on its line | finding 1 |
| RH5110 fix withheld (`HasMeaningfulTriviaInFrontOfSemicolon`, `FindUnsupportedSyntax`) | The declaration's own semicolon gap; the formatted declaration | `FormatMemberOnLinesOfItsOwnAsync` formats `clause.Parent`, the same node (FC-043) | Agree. Both sides of RH5110-005 are pinned for a block | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Constraint-clause owners (line break) | `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter` (single owner in the formatter) | ok |
| Constraint-clause owners (reporting) | RH5110 `Initialize` registrations; every handler calls `AnalyzeConstraintClauses` | ok. The kind lists stay separate under decision 7 |
| Column of a `where` line | `RH5110…Analyzer.AnalyzeConstraintClauses` (first token + `IndentSize`) and the indentation phase (FMT-INDENT-017, first line) | Two owners with different anchors: finding 1. It predates the run, and the run extends it to the block |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleOfExtensionBlocksIsReported`, `VerifyExtensionBlockConstraintClauseBehindALeadingCommentIsJudgedByTheCommentColumn` | RH5110-001 on both sides of the column, and SHARED-COMMENT-011 | A missing or extra diagnostic | `Verify(source)`, exact markup | adequate |
| `VerifyExtensionBlockConstraintClausesAreFixed`, `VerifyFixAllMovesTheClausesOfAnExtensionBlockAndOfAMethodInsideIt` (LF, CRLF) | Exact fix and Fix All result, including the nested method | A different layout or a remaining diagnostic | `Verify(source, fixed)` | adequate |
| `VerifySpecificationExampleOfAnExtensionBlockIsFixed`, `VerifyConstraintClauseOfASemicolonExtensionBlockIsReportedAndFixed`, `VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix` (LF, CRLF) | Exact single application, line endings kept | A second iteration needed, or a different text | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyExtensionBlockConstraintClauseTooDeepIsReportedAndFixed` | The deeper side of the column | Not reported, or not moved | `Verify(source, fixed)` | adequate |
| `VerifyBlockCommentInFrontOfTheSemicolonOfAnExtensionBlockIsReportedWithoutCodeFix` (LF, CRLF) | RH5110-005 withheld side | A fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| `RH5110…FormatterTests.VerifyFormatterFixesExtensionBlockViolation` | Formatter output is not reported (FC-013) | A diagnostic on the output | `VerifyFormatter(input, fixed)` | adequate for its input. No test has a comment in front of the declaration's first token (finding 1) |

### Failure classes dismissed

See #1785 for every class the two issues share. In addition:

- FC-002: RH5110-001's "first token of the declaration" is the predicate's span as written. The disagreement with FMT-INDENT-017's "first line" is finding 1, not an unencoded qualifier.
- FC-003: both sides of the column and of RH5110-005 are pinned. I checked the comment in front of `where` (`au/r5110/b.cs`, `/* c */ where`): fixed in 1 iteration, LF and CRLF.

### Architecture findings

_None._ Finding 1 is an analyzer/formatter disagreement (FC-013), which `findings.md` does not count as an architecture finding by itself, and it repeats no earlier audit finding of the run.

### Hints

_None._

### Follow-up candidates

_None._ Finding 1's members for owners other than the extension block predate the run. They are part of finding 1's class, and the lead decides there whether they become a follow-up.

## Whole run

- Visible output (check 10):
  - Every expected value the diff adds or changes is covered by the maintainer's answers 1A–6A (`00-lead.md`, change doc *Decisions*), or demanded by an unchanged requirement:
    - FMT-BLANK-011: the blank line above `/** e */ where`.
    - FMT-STRUCT-031: the semicolon removal.
    - FMT-REGION: the region text.
    - FMT-STRUCT-017: `class B;` in the nested-diagnostics test.
    - FMT-BREAK-003: comments behind `{`.
  - The RH5404 rule page change is change 7, covered by answer 5. No `undecided output`.
- Scope (check 9): no edit outside the run. No `TODO` and no tracker number in the added source or test lines (`git diff 2ae6206 HEAD -- src tests | rg '^\+.*(TODO|#[0-9]{3,})'`: none).
- Cost of special cases (check 11): the diff adds no guard and deletes one (the RH5404 extension-block exclusion).
- No test was re-run. The cleaner's Release build and the roles' focused results are taken as reported. Commands I ran:
  - `scripts/compile-fixture.sh`
  - `scripts/format.sh` twice on `au/f1`, `au/crlf`
  - `scripts/apply-fix.sh` RH5404 (`au/r5404`)
  - `scripts/apply-fix.sh` RH5110 (`au/r5110`, `au/r5110b`, `au/r5110c`, `au/fs`)
  - `scripts/apply-fix.sh` with the 8 rule IDs above on `au/f1`
  - `scripts/lane-check.sh behavior-change`
