Role: auditor
Commit: 047542b1ad571e0e5c85df1fc14381022a0e5a6d
Verdict: pass, text cleanup

## Scope

Full audit of `07a9d7af...047542b1`. The checkout is the head SHA; `origin/main` is `07a9d7af` by `git ls-remote` and is merged. The diff is what the handovers describe: 168 C# files under `tests/`, `.editorconfig`, `scripts/README.md`, and the run's own folder. `scripts/lane-check.sh tooling`: confirmed. No input carried an intended fix or a hoped-for verdict.

No test was run: no finding turned on one.

**Mechanical proof, with a comparison of my own.** A Roslyn program lists every test method of `tests/` at both commits; a call of a method of the same class is replaced by that method's body, with the arguments put in for the parameters. The multisets of (class, `[DataRow]` text with display name, parameters, return type, modifiers, other attributes, reached body) are compared over all 40,374 cases of the base.

- 287 methods above 10 data rows at the base, 0 at the head. The implementers' count is 288; I did not look into the difference.
- 271 methods are split and 16 use `[DynamicData]`. The cases are equal except in the entries below, each explained.
- The 16 data sources were compiled and evaluated against the base rows: same values, types, display names, and order in every one.
- Four `OutputOf...IsNotUnsupported` tests under `Unit/Precheck` have a helper that takes the wrapped input and the parse options as parameters. The helper's body equals the base body from the `foreach` on, and the two arguments are the two former locals.
- `RuleSeverityTests` and the two self-hosting classes differ as the issue asks: the exemption and its two tests are gone, and RH2010 has a severity row.
- No test method outside the 287 changed a row, attribute, tag, or body, except the ones the exemption touches. No non-method member of the base is lost beside the exemption's.
- No inline comment was removed, no file changed its encoding or line endings, and no suppression, `TODO`, or tracker number was added.
- 210 test names disappeared. The only place outside the run's folder that names one is the `ToCamelCaseTest` filter in `AGENTS.md`, which still matches as a prefix.

**Read.** Names, summaries, tags, and rows (mostly by display name, long rows cut) of the split methods, a random sample from every slice first and then the rest. The splits follow behavior, no list is cut into numbered parts, and the names fit; finding 1 is what the summaries get wrong.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | Ten summaries, listed below | FC-031 (nearest) | – | PR-introduced | The summary of a split part claims "every kind" of something its rows cover only in part, and the original summary did not make that claim. A reader takes a case for covered that is not. | List what the rows cover instead of "every". Only the summary changes; no row, name, or tag. |

The members of finding 1. The first seven are under `tests/Reihitsu.Formatter.Test/Regression/`:

| Location | Claim | Rows | Not covered, for example |
|---|---|---|---|
| `LineBreaks/WrapByWidthOperatorTests.cs:514` | a comparison "with every kind of literal" stays behind the call | `null`, `true`, `false`, numbers | A string literal. FMT-BREAK-090 says the opposite for it: the comparison is a chain and breaks |
| `LineBreaks/ContinuationJoinTests.cs:495` | the gap behind `new` or `stackalloc` "of every kind of creation" is joined | object, array, implicit array, both `stackalloc` forms | `new` of an anonymous object, which FMT-BREAK-041 does not name |
| `LineBreaks/CodeBehindEmptyStatementTests.cs:568` | the block "of every kind of statement" | `try`, `catch`, `finally`, `do` | `if`, `while`, `for`, `using`, `lock` |
| `LineBreaks/QueryClausePositionTests.cs:147` | the header "of every kind of statement" | `if`, `while`, `do`, `using`, `lock`, `switch` | `for`, `foreach` |
| `LineBreaks/QueryClausePositionTests.cs:111` | "every kind of initializer" | collection, anonymous object, index, element, array | a member of an object or a `with` initializer |
| `LineBreaks/WrapByWidthIndexTests.cs:346` | "an operator of every kind" in an array size | `+`, `-`, a conditional, a pattern chain | logical, comparison, null-coalescing; the index test beside it has them |
| `Structural/ExpressionBodyArrowCommentTests.cs:39` | "every other kind of member the formatter converts" | local function, finalizer, operator, conversion operator | constructor (FMT-STRUCT-005), which no other part of the split has |
| `tests/Reihitsu.Formatter.Test/Regression/Spacing/QueryKeywordSpacingTests.cs:279` | `select` in front of "every kind of literal" | the string forms and a character | number, `null`, `true` |
| `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionTests.cs:560` | "every clause of a query" | `where`, `orderby`, `let`, `select` | `group`, `from`, `join` |
| The same file, `:604` | the arrow body "of every kind of member" | method, property, accessor, operator, constructor | indexer, finalizer, conversion operator |

Held in the same class, because the rows do cover the claim or the original summary already made it: the operator splits of `UnsupportedBinaryOperatorCommentTests`, `UnsupportedAssignmentCommentTests`, and `WrapByWidthOperatorTests`; `ArrayInitializerBraceInListElementTests.cs:127`; `UsingAliasEqualsJoinTests.cs:115`; `RH5104CommentsMustBeOnTheirOwnLineDirectiveTests.cs:111`; `KeptDirectiveLineTests.cs:270`; the parts that name the requirement whose list they cover.

Why text cleanup: finding 1 is confined to `<summary>` text of test methods. It reaches no compiled behavior, diagnostic, or rule metadata, and no case is missing that the base had.

## Guard scope

_N/A — the diff changes no predicate in code that ships. The one changed filter, `AnalyzerNames`, lost its exemption, and its counterpart `AnalyzerRowsMatchTheAnalyzersTheCompilerLoadsFromTheAnalyzerAssembly` compares the rows alone again, in both directions._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| RH2010 applies to this repository | `.editorconfig`, the RH2010 row of `RuleSeverityTests.EditorConfigReportsDesignRuleAsWarning`, the scan row from `AnalyzerCatalog` | ok; the test pins the setting |
| The scan exempts no analyzer | `AnalyzerSelfHostingTests`, `scripts/README.md` | ok. `sdd/changes/2026-12/test-data-row-limit.md` and the run note describe their own change and stay true |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The parts of the 271 split methods | The case reaches the assertion it reached before | A difference in the multiset comparison | the former body, inline or in a private helper | as strong as before |
| The 16 `[DynamicData]` methods | The source yields the former rows | A difference when the source is evaluated | unchanged | as strong as before |
| `EditorConfigReportsDesignRuleAsWarning("RH2010")` | `.editorconfig` sets the rule to `warning` | `none` or no entry | `AssertEditorConfigReportsRuleAsWarning`, the former body | adequate |
| The RH2010 scan row | No method above 10 rows | One such method | the shared scan | adequate; green at `c62dba99` (`07-test-implementer.md`), and only five `[Requirement]` attributes were removed since |

**Tags.** No part gained a tag. The parts that lost one were read against the requirement's text: FMT-BREAK-001, -012, -018, -022, -041, -051, -056, -094, -100, FMT-BLANK-019, FMT-INDENT-034, FMT-USING-010, SHARED-CHAIN-005, FMT-CLEAN-011, and RH5601-002. Each drop is right. Only FMT-BREAK-051 left a class altogether; five classes keep it.

## Failure classes dismissed

- FC-001 to FC-016, FC-018 to FC-030, FC-036, FC-038 to FC-046, and the class matrices — no path under `src/` changes, so no guard, trivia edit, rewrite, fix, formatter phase, precheck, or analyzer cost can.
- FC-017 — every assertion is unchanged (table above).
- FC-031 — the changed summaries and helper comments describe the new code, apart from finding 1.
- FC-032 — the last compiled change (`39375a3b`) removed attributes only; the validator runs on this tree.
- FC-033, FC-034, FC-035 — no reproduction and no new expected value beside the severity row.
- FC-037 — "attributes only" and "same cases" were shown by a syntax comparison, not by a `grep`.

Checks 9 to 11: no edit outside the scope; no expected value of a visible surface changed; no special case added.

## Architecture findings
_None._

## Hints

- "Done when" asks that the Release build reports no RH2010 diagnostic. The build loads the 1.11.0 analyzers of `binaries/`, which do not hold the rule, so a clean build shows nothing about it. The pull request has to say so (decision 3).
- `AssertFormattedOutputIsNotRefused` stands in 13 test classes under `Unit/Precheck`. In the four with the parse options parameter that I compared, the base held the same body inline, so the run added no copy; it only gave the copies one name.

## Follow-up candidates
_None._
