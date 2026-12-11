Role: auditor
Commit: 91bddc0fcec298cde4a1211569126f0d7fde2d67
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## Scope

- Head: `91bddc0` on `claude/hopeful-ramanujan-pqcec9`. Checked: `git rev-parse HEAD`, and a clean tree.
- Base: `origin/main` at `268afcfff042a68f619c226a8e05464e40d7a881`. `git fetch` gives the same SHA, and it is an ancestor of HEAD, so it is merged.
- Full audit (first audit of the run).
- The diff matches the handovers:
  - production: `RH3103UseShorthandForNullableTypesCodeFixProvider.cs` only, +28/−3;
  - spec: RH3103-005;
  - tests: the new `RH3103UseShorthandForNullableTypesTriviaTests.cs`;
  - `sdd/work/`.
- `scripts/lane-check.sh bug-fix --base 268afcf`: confirmed.
- Probes ran with `scripts/apply-fix.sh RH3103` on HEAD and on a worktree at the base SHA, under LF and CRLF. Fixtures were in `/tmp/aud2194`. The worktree was removed afterwards.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3103UseShorthandForNullableTypesCodeFixProvider.cs`: `ContainsUnsupportedComment` (the new trailing-trivia check) and `CreateQuestionToken` (the `EndsLine` check); `sdd/specs/analyzer/RH3103.md` RH3103-005 | FC-001, FC-002, FC-040, FC-004, FC-020, FC-021 | – | PR-introduced (cells a–c); same requirement (cell d) | See *Finding 1* below | Refuse this class by its cause (below) |
| 2 | low | `RH3103UseShorthandForNullableTypesTriviaTests.FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten` | FC-017 | – | PR-introduced | The `behindType` parameter is `""` in all 14 rows. Its `<param>` and the method summary ("keeps the text behind the type on its line") claim a coverage that no row gives. Under RH3103-005 a comment there now withholds the fix, so only whitespace could stand there, and no row has it | Drop the parameter and the summary clause, or give it a real row. A whitespace row would pin the output in *Hints*, so that output would first need a decision |

### Finding 1

**Where the comment goes.** In the default documentation mode (`Parse`, which the test harness and `apply-fix.sh` use; `Diagnose` lexes alike), Roslyn's lexer never puts a documentation comment into trailing trivia. Trailing trivia ends in front of `/** ... */` or `///`, and the comment becomes leading trivia of the next token.

So for `Nullable<int> /** c */ _a`:
- the closing `>` has the trailing trivia `[Space]` and no line break;
- the comment is leading trivia of `_a`.

**What the two guards then do.** Both guards read only that trailing trivia:
- `ContainsUnsupportedComment` finds no comment, so the fix is offered.
- `EndsLine` is false, so the `?` gets an elastic marker.

The code action's cleanup then lays out the whole gap behind `?`. That gap includes the next token's leading trivia.

**Observed on HEAD**, through `apply-fix.sh`. Each cell is shown as input → output:

- **(a)** `private Nullable<int> /** c */ _a;` → `private int?` / `/** c */ _a;`. The comment moves to a new line in column 0.
- **(b)** `private Nullable<int> /** c */` / `              _b;` → `private int?` / `              /** c */` / `              _b;`. The comment moves to its own line.
- **(c)** `private Nullable<int> /// c` / `              _b;` → `private int?` / `              /// c` / `              _b;`.
- **(d)** Cell (b) with `    #pragma warning disable CS0169` and `          // off depth` between the comment and the name: the `#pragma` moves to column 0, and `// off depth` moves to column 14.

All four cells also report `[line-ending-drift]` under CRLF: the cleanup writes `\n`.

**On the base:**
- Cells a–c keep the comment on the type's line (`int? /** c */ _a;`, `int? /// c`), under LF and CRLF.
- Cell d already outdented the directive.

**Which requirements break:**
- SHARED-FIX-003: a comment is moved away from the code it stands with.
- SHARED-FIX-006 and SHARED-FIX-008: the lines behind the type are re-laid, and the line ending changes.
- RH3103-005: its prose says a comment "behind the type, between it and the token that follows" withholds the fix. Its rule text names only "the trailing trivia of the reported name's closing `>`", and that misses a documentation comment.
- FC-040: with `DocumentationMode.None`, the same text is an ordinary comment in the `>`'s trailing trivia, and the fix is withheld (traced, not run). The outcome therefore depends on the documentation mode.

**Members that hold:**
- `/* c */` behind the type, with the name on the same line or the next line: withheld.
- `//` behind the type: withheld.
- `/** */` on a line of its own between the type and the name (`>` trailing trivia ends its line): fix offered and the lines kept. This is the row "Off-depth documentation comment line".
- Every documentation-comment cell under `DocumentationMode.None`: traced as withheld.
- Same-line gaps with whitespace only, in 23 type positions: identical to the base (see *Failure classes dismissed*, FC-006).

**Every position fails alike.** All positions share the one call site, so `typeof(Nullable<int> /** c */)` and the other positions fail the same way.

**Suggested change: refuse this class by its cause.** Withhold the fix when the gap between the type and the next token holds a comment on the type's line. That is:
- a comment in the trailing trivia of `>`, as today;
- or, when that trailing trivia does not end the line, any comment in the leading trivia of `typeSyntax.GetLastToken().GetNextToken()`.

The spec author restates RH3103-005 by that cause: "between the type and the token that follows, on the line of the type", whichever token's trivia holds the comment.

Tests needed:
- cells a–c, under LF and CRLF;
- one row with `DocumentationMode.None`, using the `VerifyNoCodeFixIsOffered(source, documentationMode)` overload.

This also restores the premise of `00-lead.md` decision 8: that the same-line gap holds only whitespace.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Withhold for a comment behind the type (RH3103-005, decision 6) | `typeSyntax.GetTrailingTrivia()`: the trailing trivia of the closing `>` | RH3103-005 prose: the gap "between it and the token that follows". In `Parse` mode that gap also holds the leading trivia of the next token when no line break comes first | Disagree for a documentation comment starting on the type's line | #1 |
| Withhold for a comment behind the type, vs. the trivia `NormalizeTypeArgumentTrivia` collects | Same span | `NormalizeTypeArgumentTrivia` collects block comments of `typeArgumentList.DescendantTrivia` behind the type argument, including the `>`'s trailing trivia | Agree: whatever that collection would duplicate is now withheld (probe: a multi-line `/* a`/`b */` behind the type was duplicated on the base and is withheld on HEAD) | ok |
| Explicit `?` vs. `?` with a trailing elastic marker (`CreateQuestionToken`) | `typeTrailingTrivia.Any(EndsLine)` | The gap the elastic marker hands to the cleanup: the `?`'s trailing trivia plus the next token's leading trivia | Agree only while the next token's leading trivia is empty when no line break comes first. A documentation comment there in `Parse` mode breaks it | #1 |
| `EndsLine` boundary itself | `EndOfLineTrivia`, or a trivia ending in a line break | Roslyn ends trailing trivia at the first line break, so the type ends its line iff `EndsLine` holds. A directive cannot stand in trailing trivia | Agree. Both sides are tested (same-line rows; next-line rows) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| A code fix's output carries no elastic trivia | `RH2001...CodeFixProvider.RemoveElasticTrivia` (lines 393, 463, 501); comments in RH3001, RH3003, RH3004, RH3006, and RH8201; `RH3103...CreateQuestionToken`, which builds explicit trivia and keeps a deliberate same-line `ElasticMarker` (line 73). Found with `rg -n "ElasticMarker\|RemoveElasticTrivia\|IsElastic\|ElasticSpace" src` | Pre-existing multiple statements, recorded as the skeptic's architecture finding; follow-up under decision 5. The diff adds no second removal (decision 1 holds) |
| RH3103 comment withholding | `ContainsUnsupportedComment`, the only owner; `CanApplyCodeFix` is its single call site | ok, but its span is short (#1) |
| Spacing between `?` and the next token on the same line | The workspace cleanup, through the elastic marker (decision 8) | Single owner. Its premise fails for #1 |
| Unlisted `SyntaxFactory` builders (class check) | `rg -l "SyntaxFactory\.(Token\|Identifier\|...)\("` also lists RH3104 (`ParseExpression(...).WithTriviaFrom`), `DeclarationModifierUtilities`, `GetOnlyMemberExpressionBodyRewriteUtilities`, and `StringInterpolationUtilities`, which the skeptic did not name. Each builds explicit trivia or parses text, so none carries elastic trivia | No further member of the run's class |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixKeepsTheLinesBehindAFieldTypeThatEndsItsLineAsWritten` (14 rows) | Directive, comment, and whitespace-only lines behind the type keep their text, column, and line ending | Any re-laid column, or `\n` in a CRLF document | `VerifyCodeFixWithEndOfLine`: exact raw text through `GetOperationsAsync` (cleanup included), plus `Verify` | Strong. Dead `behindType` parameter (#2) |
| `...ReturnType...`, `...ParameterType...`, `...ConditionalDirective...LocalType...`, `...PropertyType...`, `...TypeInTypeof...`, `...AsWithAWrappedCoalesce...` | Same, per parent | Same | Same | ok |
| `FixKeepsTheLinesInFrontOfAFieldTypeThatStartsItsLineAsWritten` | Leading side kept | Re-indented type line | Same | ok |
| `FixAllKeepsTheLinesBehindSeveralTypesThatEndTheirLinesAsWritten`; base `FixAllCorrectsEveryDiagnostic` | Fix All in one iteration equals the sequential single fixes, exact text | Any difference, or a second iteration | `VerifyFixAllInOneIterationWithEndOfLine` (raw sequential fixes plus Fix All with `NumberOfFixAllIterations = 1`); `BatchCodeFixTestsBase` | ok |
| `FixWritesOneSpaceBetweenTheShorthandAndTheNameOnItsLine` (6 rows) | One space for a gap of 0, 1, or 2 | `int?_n`, `int?  _n` | `VerifyCodeFixWithEndOfLine` | ok |
| `FixKeepsTheShorthandApartFromATouchingCoalesce` | `int? ?? 0` compiles | `int??? 0` | `VerifyCodeFixWithEndOfLine` (the verifier compiles the fixed state) | ok |
| `CommentBehindTheTypeIsReportedWithoutACodeFix`, `EachCommentBehindTheTypeIsReportedWithoutACodeFix` | Reported, and no action registered | An action is offered | `VerifyNoCodeFixIsOffered` (`Parse` mode) | Strong for `/* */` and `//`. No row for a documentation comment, and none in `None` mode (#1) |
| `FixKeepsACommentInFrontOfTheClosingBracketOfATypeThatEndsItsLine` | `/* b */` inside the brackets keeps the fix; the name's line is kept | Withheld, or a re-laid name line | `VerifyCodeFixWithEndOfLine` | ok (FC-003 other side) |
| `FixAllLeavesATypeWithACommentBehindItAndFixesTheOthers` | Fix All skips the withheld type and keeps it reported | `_b` rewritten or duplicated | `Verify` with `MarkupMode.Allow` and one iteration | ok |

## Failure classes dismissed
- **FC-003:** both sides are tested for `EndsLine` and for the comment guard.
- **FC-005:** directives cannot stand in trailing trivia. A directive inside the type is withheld by the existing `IsDirectiveOrDisabledTextTrivia` check.
- **FC-006** (matrix *Tokens that touch once elastic trivia is removed*):
  - Type argument and `?`: no type argument of `Nullable<T>` ends in a token that merges with `?`.
  - `?` and the next token on a later line: separated by the line break.
  - On the same line the cleanup still decides the gap. I probed 23 positions on HEAD against the base and the outputs were identical, under LF and CRLF:
    - the name behind two spaces and behind a tab; `[]`; `)` of a cast; `>` of a type argument list and of a generic method call; a tuple element; a conditional `?`; a property's `{` behind its name; `*`;
    - an implicit and an explicit operator `(`, an indexer `this`, a delegate, a function pointer, `out` (parameter and declaration), a lambda return type, `new int?[3]`, `sizeof`, `foreach`, a local function, `Func<int?>`.
  - The gap of 0, 1, or 2 spaces in front of a name and a touching `??` are pinned by the run's own tests.
  - The cleanup touched only the gap behind `?`: `private Nullable<int>  _n  =  1 ;` → `private int? _n  =  1 ;`.
- **FC-007:** `Verify` re-analyzes. No other rule is touched beyond the trailing-whitespace hint below.
- **FC-008:** BatchFixer is tested over three fields, with a withheld one in the middle.
- **FC-009:** no action is offered that changes nothing.
- **FC-010–FC-012, FC-028, FC-038–FC-043:** no formatter phase is changed and no formatter entry point is called. No unsupported shape is declared.
- **FC-013, FC-014:** RH3103 is not a layout rule, and no formatter phase rewrites `Nullable<T>`.
- **FC-015, FC-016:** see *Policy ownership*. The sibling class was enumerated by the skeptic, and I extended the check to the four unlisted `SyntaxFactory` users.
- **FC-018, FC-036:** no rename.
- **FC-022, FC-023, FC-025, FC-026, FC-029:** no literals, identifiers, expression bodies, re-resolved tokens, or key/value layout are involved.
- **FC-024:** the fix replaces a type node only.
- **FC-027:** parents are covered by the 23-position probe and by the per-parent tests.
- **FC-030:** the fix replaces only the type node. The cleanup's reach is limited to the gap behind `?`, except for #1.
- **FC-031:** the summaries of `CreateQuestionToken` and `ContainsUnsupportedComment` describe the new code. `NormalizeTypeArgumentTrivia` is unchanged and still accurate.
- **FC-032:** I re-ran nothing that a later compiled change could invalidate. Every probe ran on HEAD's build.
- **FC-033:** the helpers go through `GetOperationsAsync`, cleanup included, and compare the raw text with its line endings.
- **FC-034:** the skeptic's fixtures are reproduced verbatim (return type, parameter, local `#if`).
- **FC-035:** the expected values follow SHARED-FIX-006 and SHARED-FIX-008 (the input with only `Nullable<T>` replaced).
- **FC-037:** not a text-only claim.
- **FC-044:** no compiler result is modelled.
- **FC-045:** no type reading changed.
- **FC-046:** one `Any` over a trivia list per reported type, with no walk.

## Architecture findings

No new one.

Finding #1 is an instance of the structure the skeptic recorded ("two formatters own the same gaps", `01-skeptic.md`). Under decision 8, the code fix and the workspace cleanup both own the gap behind `?` on the same line. The fix decides the gap by reading the `>`'s trailing trivia. The cleanup lays out the whole gap, the next token's leading trivia included. A documentation comment in `Parse` mode lies in the part only the cleanup sees.

Refusing the class by its cause (a comment anywhere in that gap on the type's line) keeps the gap whitespace-only, so the narrow fix stays sound. The lead decides under `findings.md`.

## Hints

- **Trailing whitespace behind a type that ends its line (rare class, output changed by the PR).**
  - `private Nullable<int>···` / `        _n;`:
    - On the base, the cleanup removed the whitespace: `private int?` under LF, and under CRLF with `[line-ending-drift]`.
    - On HEAD, it is kept: `private int?···`, under LF and CRLF.
  - The same holds for a tab.
  - The input already carries RH5602 on that whitespace, so the class is rare (`sdd/policy.md`). The SHARED-FIX non-goals leave a diagnostic of another rule in the changed code unspecified, and keeping it is "leaving as written".
  - SHARED-FIX-007 could be read to cover the `?`'s trailing trivia (SHARED-FIX-008 counts trailing trivia as part of the changed code). I report it as a hint so the PR can name the class under `Review notes`, not as a defect.
- **Cell d of #1 was already broken on the base**, through the elastic marker on the `?`. Cells a–c were not.

## Follow-up candidates

_None._ The two candidates already in `00-lead.md` stand. Nothing new outside the run.
