Role: implementer
Commit: 046efd9
Verdict: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows the spec diff (`git diff origin/main -- sdd/specs`), the accepted change doc `sdd/changes/2026-12/declaration-head-joins.md`, and `05-test-implementer.md`. Both issues share one production change; the section for thoenissen/Reihitsu#2102 points to the section for thoenissen/Reihitsu#1829.

Every handed-over test passes except the seven test cases under *Disputed tests or scope*. Each of the seven asserts an output that a requirement outside this run's diff contradicts, or that the run's own requirement replaced. I changed no test.

## thoenissen/Reihitsu#1829

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | Two new gaps: `DeclarationTypeName` and `DeclarationHeadKeyword`. The enum summary now says that the precheck does not refuse these two gaps (FMT-UNSUP-017) and that a comment, directive, or disabled text in them keeps its line. | FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-001 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | New public `GetDeclarationOfTypeEndingWith(SyntaxToken)` gives the declaration whose type ends with the token. It covers a variable declaration; a property, indexer, or event with accessors; a method, local function, delegate, or operator; a `foreach` with one variable; a named `catch` declaration; a declaration expression; a declaration pattern; and a typed `from` or `join` range variable. It excludes a parameter, a tuple element, a lambda return type, and a conversion operator. It walks up the ancestors by span end, so the walk stays linear. `GetGapBehind` returns `DeclarationTypeName` for such a token. `GetKeywordGapBehind` returns `DeclarationTypeName` for the `var` of a `var` pattern, and `DeclarationHeadKeyword` behind `delegate`, `event`, `implicit`/`explicit`, `operator`, and `checked` of a declaration head. Class and method summaries were updated. | FMT-BREAK-056, FMT-BREAK-057 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | New constructor flag `joinsDeclarationHeads`. One run joins only the two head gaps, the other run joins every other gap. The head gaps are joined only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` is false, the same FMT-BREAK-001 guard as the `;` gap. Summary, remarks, and the `IsJoinedGap` and `SelectJoinableGaps` summaries were updated. | FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-001 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | The head-gap run of `ContinuationJoinRewriter` is now first in the phase. The other run keeps its old place. The class summary was updated. | FMT-BREAK-056 (joined head laid out as on one line: FMT-BREAK-024 accessor list, FMT-BREAK-022 patterns; FC-012) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` | Comments only. The class remarks and the `IsOwnedGap` comment now say that a declaration expression's or pattern's type/designation gap belongs to `ContinuationJoinRewriter`, and that a parameter's or tuple element's type/name gap stays here. The code needs no change: every gap `GetGap` states is already excluded. | FMT-BREAK-015 (clarified), FMT-BREAK-056 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/DeclaredNameSpacingRule.cs` | New `IsMemberType`: one space behind the return type of a method, local function, delegate, or operator, and behind the type of a property, indexer, or event with accessors. It reads `JoinedGapUtilities.GetDeclarationOfTypeEndingWith`. The class summary was updated. | FMT-SPACE-021 |

No code fix changed. RH5419 and RH5401 offer their fixes by reading the `FormatNode` result, and RH7101, RH2001, and the other formatter-backed fixes follow from the formatter. This holds as the skeptic predicted, except for RH3202/RH3205 (see *Disputed tests or scope*).

Design notes:
- **Ordering.** The head joins run before `LineBreakInitializerRewriter`. With them at the old place of `ContinuationJoinRewriter`, `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` failed: the property, positional, and list patterns were laid out as multi-line before the join. The order of the other joins (FMT-BREAK-041, -048 to -054) is unchanged. The same pattern problem exists for them today, for example `s is { Length: not⏎0 }` stays multi-line. It is not touched here.
- **Precheck.** `PrecheckPhase.GetJoinedGapReason` maps the new gaps to `null` through its default arm. So nothing new is refused, and no FMT-UNSUP change is needed (3A).

### Policy owners

- `rg "JoinedGapUtilities\.|JoinedGap\.\w" src --glob '*.cs'` finds the readers of the gap statement: `PrecheckPhase.JoinedGap.cs` (default arm, not refused), `ContinuationJoinRewriter` (joins), `ListElementInteriorJoinRewriter.IsOwnedGap` (excluded as owned), `GenericConstraintLineBreakRewriter` (reads `NameSeparator` only), and `QueryKeywordSpacingRule` (`IsQueryKeywordGap` only). The new gaps have one statement, `JoinedGapUtilities.GetGap`, and one joiner, `ContinuationJoinRewriter`.
- `rg "ReturnType.GetLastToken|Type.GetLastToken\(\)" src --glob '*.cs'` finds `LineBreakInitializerRewriter` (positional-pattern `(` gap, FMT-BREAK-043) and `LambdaReturnTypeSpacingRule` (a lambda's return type). Neither is a copy of the new helper.
- The FMT-BREAK-001 guard has one owner, `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in `Reihitsu.Core`, through the `LineBreakTriviaUtilities` wrapper. It was reused.
- `DeclaredNameSpacingRule` still keeps its own right-token switch for variable declarations, parameters, tuple elements, `foreach`, `catch`, and range variables. That switch predates this run and covers FMT-SPACE-021's set, which differs from FMT-BREAK-056's (it adds parameters, tuple elements, and recursive/list designations). For the new member kinds it reuses `GetDeclarationOfTypeEndingWith` rather than adding a second list. I report this for the auditor. It is not an architecture finding: two requirements with different sets, one reader each.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 166 insertions(+), 36 deletions(-). About 110 of the insertions are XML documentation and comments. No new type: one new public static method on an existing internal class, two enum members, and one constructor parameter.

### Deleted special cases

_N/A._ Nothing is declared unsupported (3A).

### Tests run

Release build, `scripts/test.sh --project <name>`, on 046efd9:
- `formatter`: Failed 3, Passed 8733. The three failures are disputed rows 1–3 below.
- `analyzer`: Failed 4, Passed 13897. The four failures are disputed rows 4–5 below, LF and CRLF.
- `core`: Passed 1003.
- `cli`: Passed 482, Skipped 1.
- `architecture`: Passed 282.
- `tooling`: Passed 288.
- `playground`: Passed 175.
- `LongExpressionCostTests`: three runs on the final code, Passed 12 each. A first version walked the ancestors with `GetLastToken()`, which is quadratic on a nested conditional chain. It failed three of these tests at ratios of about 16–25, against a bound of 16. Comparing span ends fixed it, and the same tests pass on `main`.
- Debug focused run, during the work: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationTypeNameJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests|FullyQualifiedName~DeclaredNameSpacingTests|FullyQualifiedName~FieldDeclarationSplitTests|FullyQualifiedName~ContinuationJoinTests"`. Every test passes except the disputed ones.

### Disputed tests or scope

1. **`ContinuationJoinTests.GapsOutsideTheListKeepTheirLineBreak`, DataRow "Between the loop variable's type and its name"** (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ContinuationJoinTests.cs:721`, `[Requirement("FMT-BREAK-041")]`).
   - Asserts: `foreach (var⏎y in a)` keeps its line break (`AssertLineBreakIsKept`).
   - Spec: FMT-BREAK-056 joins a `foreach` loop variable's type and name, and FMT-BREAK-041's *Why* and example were changed to say so.
   - Why they disagree: the row is the old "other side" cell. The test implementer missed it when sweeping existing tests (`05-test-implementer.md`). It now asserts the opposite of FMT-BREAK-056.
   - Suggested route: test implementer, remove the row. `SpecExampleInOfAForEachStatementAndStackallocJoin` already covers the joined output.
2. **`QueryClauseKeywordJoinTests.GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak`, DataRow "Between a range variable's type and its name"** (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/QueryClauseKeywordJoinTests.cs:161`, `[Requirement("FMT-BREAK-048")]`).
   - Asserts: `from int⏎v in a` keeps its line break.
   - Spec: FMT-BREAK-048 now says the gap "is not this requirement's … which FMT-BREAK-056 joins", and FMT-BREAK-056 lists a typed range variable.
   - Why they disagree: same as row 1, a stale "other side" row.
   - Suggested route: test implementer, remove the row. `TypedRangeVariableOfAJoinClauseJoinsItsName` and the spec example cover the join.
3. **`DeclarationTypeNameJoinTests.SpecExampleEveryDeclarationKindJoinsItsTypeAndName`** (FMT-BREAK-056).
   - Asserts: a blank line between `select w;` (the end of the `var q = from …` statement) and the local function `int Local()`.
   - Spec: the blank line is not FMT-BREAK-056's. The blank-line phase decides it, and no FMT-BLANK requirement inserts a blank line in front of a local function after a statement. FMT-BLANK-002 covers local declarations, and a local function statement is not one.
   - Output: with the join done, the actual output is the expected output without that one blank line. I measured that the formatter adds no blank line there for the input already written on one line: `/tmp/impl/a/b.cs`, which is `var q = from int w in xs⏎select w;⏎int Local() => 1;` with `scripts/format.sh`. FMT-BREAK-056's rule that the head is laid out as when written on one line therefore gives no blank line.
   - Why they disagree: the FMT-BREAK-056 spec example (`sdd/specs/formatter/line-breaks.md`, first example of FMT-BREAK-056) has the same blank line. So the spec example and the test share the error. The change doc says its *After* blocks were "derived from the requirements, … not built". The change doc's own first example has no local function and is unaffected.
   - Suggested route: spec author, drop the blank line in front of `int Local()` from the FMT-BREAK-056 example (or add one to its input). Then test implementer, mirror it. This fixes an example, not a visible output decision: the formatter's blank-line behavior is unchanged.
4. **`RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixJoinsTheReturnTypeAndTheNameAndSpacesANullableReturnType`** (LF and CRLF; tagged SHARED-BODY-003, FMT-BREAK-056, FMT-SPACE-021).
   - Asserts: the RH3202 fix turns `public int⏎Get() => 1;` into `public int Get()⏎{…}` and `public int?Find() => 1;` into `public int? Find()⏎{…}`.
   - Spec: SHARED-BODY-003 (`sdd/specs/shared/expression-body-conversion.md`, unchanged by this run) says the fix replaces only the body: "The rest of the member MUST stay as written (SHARED-FIX-006): everything in front of `=>`, such as … its signature … The fix does not format the member, as formatting the whole document would."
   - Code: `ExpressionBodyCodeFixUtilities.ReplaceBodyAsync` takes only the body and the gap in front of it from the formatter result. The actual output keeps `public int⏎    Get()` and `int?Find()`, as SHARED-BODY-003 requires.
   - Why they disagree: the change doc's *Code-fix results* (RH3202 example, and the principle that "every fix that formats a declaration through the formatter joins its head") contradict SHARED-BODY-003. The skeptic measured these fixes, but by `apply-fix.sh` on inputs whose head sat in front of `=>`, which they keep as written.
   - What it would take: making the tests pass means changing what SHARED-BODY-003 lets the fix touch. That is a visible code-fix output change outside the accepted spec diff, so I did not do it.
   - Suggested route: lead. Either the change doc drops the RH3202 and RH3205 examples (and RH3206, RH3208–RH3210 if they are expression-body conversions too) and the tests are reworked to the SHARED-BODY-003 output, or SHARED-BODY-003 is changed, which is an output question.
5. **`RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixJoinsTheReturnTypeAndTheOperatorKeyword`** (LF and CRLF; SHARED-BODY-003, FMT-BREAK-056).
   - Asserts: `public static C⏎operator +(C a, C b) => a;` becomes `public static C operator +(C a, C b)⏎{…}`.
   - Spec: SHARED-BODY-003, as in row 4.
   - Output: the actual result keeps `public static C⏎        operator +(C a, C b)`, as SHARED-BODY-003 requires.
   - Why they disagree: same cause and route as row 4. The change doc's RH3205 example is affected the same way.

Scope: no growth. 6 production files, all named by the skeptic's *Refuse option* (`JoinedGapUtilities.GetGap`, `ListElementInteriorJoinRewriter`, `DeclaredNameSpacingRule`) plus `ContinuationJoinRewriter`, `JoinedGap`, and `LineBreakPhase`. The one new public member is `JoinedGapUtilities.GetDeclarationOfTypeEndingWith`, on an internal class, with two consumers (`GetGap` and `DeclaredNameSpacingRule`). I report it under the scope rule; it is not a new type.

### Architecture findings

_None._

### Follow-up candidates

1. **Formatter · a gap joined by FMT-BREAK-041 inside a property, positional, or list pattern leaves the pattern multi-line** (pre-existing). `s is { Length: not⏎0 }` formats to the brace-per-line layout of FMT-BREAK-022 (measured: `/tmp/impl/b/a.cs`, `scripts/format.sh`). The reason is that `LineBreakInitializerRewriter` lays out the pattern before `ContinuationJoinRewriter` joins the gap. The same holds for `xs is [>⏎1, ..]`. FMT-BREAK-041 states that the construct is then "laid out by the requirements that lay it out when it is written on one line", so this is a candidate bug against FMT-BREAK-041. This run's head joins avoid it by running first. Rare input, and a stable output.

## thoenissen/Reihitsu#2102

### Changes

Shared with thoenissen/Reihitsu#1829. This issue's cases need nothing beyond that change:
- fields, `int` and `var` locals, and `foreach` variables are variable declarations or `ForEachStatementSyntax`;
- a comment or directive in the gap is kept by the shared guard, or refused by FMT-UNSUP-004/010 as before.

### Policy owners

Shared with thoenissen/Reihitsu#1829.

### Production diff size

Shared with thoenissen/Reihitsu#1829.

### Deleted special cases

_N/A._

### Tests run

Shared with thoenissen/Reihitsu#1829. Disputed row 1 (`foreach (var⏎y in a)`) is this issue's case. Every other test of this issue listed in `05-test-implementer.md` passes.

### Disputed tests or scope

Row 1 of thoenissen/Reihitsu#1829 belongs to this issue's `foreach` case. Nothing else.

### Architecture findings

_None._

### Follow-up candidates

_None beyond those under thoenissen/Reihitsu#1829._

## Whole run

- Production commit: 046efd9 (`src/` only). This handover is committed separately.
- Fixtures I used: `/tmp/impl/a` (local-function blank line) and `/tmp/impl/b` (FMT-BREAK-041 inside patterns). Both are outside the repository.
- The lead decides rows 4–5, which put the change doc's code-fix examples in question against SHARED-BODY-003. Rows 1–3 are a test fix and a spec-example fix.
