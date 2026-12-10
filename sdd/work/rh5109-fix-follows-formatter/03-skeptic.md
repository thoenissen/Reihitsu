Role: skeptic
Commit: f99c1c8
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's Option A and the triage comment are agent text (see `00-lead.md`). I judged the spec diff against the maintainer's answer 1A, not against them.

Fixtures used below are under `/tmp/sk5109/` and are deleted after this run. Every input was checked with `scripts/compile-fixture.sh` (compiles). "Today's fix" means `scripts/apply-fix.sh RH5109 <dir>`: LF and CRLF alike, one action per iteration, `fixed`, with no not-converged arm once `--max-iterations` covered the number of lists. "Formatter" means `scripts/format.sh`. `scripts/apply-fix.sh --diagnostics-only RH5109` on every formatted output: `0 diagnostic(s)`.

## Premise

The premise is real, and a caller reaches it. The caller is the RH5109 code fix in the IDE, through the analyzer package, on any `ParameterListSyntax` the analyzer reports (`RegisterSyntaxNodeAction(..., SyntaxKind.ParameterList)`). `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider.cs` builds the replacement text itself: `(` + `parameters.First()` + `,⏎` + alignment + the other parameters. So it never joins inside a parameter, and its result always has one parameter per line. The lead's intake run reproduced the issue's P and Q.

The issue is not a regression, and the old RH5109-003 recorded the gap on purpose. The maintainer answered 1A, which removes that `Why:`.

The issue understates the class. The same split happens for every join the formatter makes inside a parameter, not only the four named ones. `/tmp/sk5109/fix2/b.cs`, three parameters each, with the wrap in the first parameter:

```csharp
static void Ref(ref⏎        int a, int b, int c)
static void This(this⏎        int a, int b, int c)
static void Arr(int⏎        [] a, int b, int c)
static void Nul(int⏎        ? a, int b, int c)
static void Qual(System⏎        .Int32 a, int b, int c)
static void Glob(global::⏎        System.Int32 a, int b, int c)
static void NameofOpen(string a = nameof(⏎        K), int b = 0, int c = 0)
static void Neg(int a = -⏎        1, int b = 0, int c = 0)
static void Cast(long a = (long)⏎        1, int b = 0, int c = 0)
static void TwoAttr([A]⏎        [B] int a, int b, int c)
static void Params(int b, int c, params⏎        int[] a)
static void Scoped(scoped⏎        ref int a, int b, int c)
```

- Today's fix (`--max-iterations 30`, `fixed (1 action(s), 12 iteration(s))`) keeps every wrap and puts every parameter on its own line.
- The formatter puts each list on one line: `ref int a, int b, int c`, `int[] a`, `int? a`, `System.Int32 a`, `global::System.Int32 a`, `nameof(K)`, `-1`, `(long)1`, `[A, B] int a`, `params int[] a`, `scoped ref int a`.
- `union U(System⏎    .String, int, long);` behaves the same (`/tmp/sk5109/u/d.cs`): today's fix splits it, and the formatter gives `union U(System.String, int, long);`.

Note on a trap for the test implementer: a list is reported only when two parameters *start* on one line (`SyntaxNodeUtilities.IsPartlyWrapped`). So `void M(ref⏎int a, int b)` with two parameters is not reported, and every fixture for these joins needs a third parameter.

## Mechanism and candidates

Mechanism: the fix decides the list's layout itself, from the text of the parameters, instead of letting the formatter decide it. So any line break that the formatter would remove or move inside a parameter, or in a gap between parameters, comes out differently from the formatter's result.

Dispatch: `SyntaxKind.ParameterList` with at least 2 parameters. The candidate owners, from the Roslyn types that hold a `ParameterListSyntax`:

- `MethodDeclarationSyntax`, including with a `where` clause and an expression body
- `ConstructorDeclarationSyntax`, including with a `: base(...)` initializer
- `OperatorDeclarationSyntax` (a conversion operator has one parameter and is not reported)
- `DelegateDeclarationSyntax`
- `LocalFunctionStatementSyntax`
- `ParenthesizedLambdaExpressionSyntax`, as a variable initializer, as an argument, and with `(` starting a line
- `AnonymousMethodExpressionSyntax`
- the primary constructor of a class, struct, record, or record struct (`TypeDeclarationSyntax.ParameterList`)
- the case-type list of a union

These have other syntax kinds and are not candidates: `BracketedParameterListSyntax`, `FunctionPointerParameterListSyntax`, `CrefParameterListSyntax`, and the one-parameter receiver of an extension block.

`/tmp/sk5109/fix/a.cs` and `/tmp/sk5109/u/d.cs` cover method, `(` on its own line, closing parenthesis on its own line, constructor with initializer, expression body, `where`, lambda (initializer, argument, `(` starting a line), anonymous method, local function, delegate, record, primary constructor, and union. All are reported, and the formatter lays each one out as RH5109-003 states:

- the first parameter goes behind `(`;
- `)` goes onto the last parameter's line;
- the tokens behind `)` stay outside the list (`: base(a)`, `where`, `=> a`, `{ int x=1; }`), and only the whole-document formatter moves them.

A target whose `(` starts a line keeps its column through the layout-only mode. RH5102 on `M⏎            (1, 2,⏎             3);` gives `(1,⏎             2,⏎             3);` with `(` unmoved (`/tmp/sk5109/r02/c.cs`).

## Breaking inputs

Failure classes that reach the change:

- FC-007 (convergence)
- FC-008 (Fix All)
- FC-009 (no-op action)
- FC-013 (fix vs formatter)
- FC-016 and FC-027 (sibling shapes and owners)
- FC-019, FC-020, FC-021 (trivia in gaps)
- FC-022 (literals in a moving parameter)
- FC-030 (formats more than the node)
- FC-031 (the provider's comments describe the old text rebuild)
- FC-017 and FC-033 (LF and CRLF)
- FC-041 and FC-043 (unsupported-syntax locality)
- FC-046 (cost)

**Matrix Trivia in a gap.** These are the gaps the fix now joins inside a parameter, plus the gaps between parameters. Every comment or directive cell gives a diagnostic and no fix (RH5109-004, unchanged).

- Pinned:
  - `/* */` in a gap between parameters (`VerifyFixIsNotOfferedWhenParameterListContainsComment`)
  - doc comment (`VerifyDocumentationCommentedParameterListIsNotOfferedACodeFix`)
  - `#if`/`#pragma` in a gap, and `#if` inside a default value (`VerifyConditionalDirectiveInAGapOrInsideAParameterWithholdsOnlyTheFix`, `VerifyEveryShapeOfConditionalDirectiveBetweenParametersKeepsTheReportAndWithholdsTheFix`)
  - comment in front of `(` (`VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix`)
  - comment behind `)` (`VerifyTrailingCommentAfterClosingParenthesisIsFixed`)
- None found:
  - `/* */` inside a parameter at a gap the fix now joins, on one line and on a line of its own (`void M(int /* c */⏎        a, int b, int c)`)
  - an end-of-line `//` in such a gap (`void M(int a = // c⏎        1, int b = 0, int c = 0)`, FC-021)

  Both are expected to give a diagnostic and no fix.

**Matrix Parents of the handled node.** Fix results are pinned only for methods: `VerifyIssueIsDetectedAndFixed`, `VerifyContinuationLinesAlignUnderRelocatedFirstParameter`, and `VerifyListWithParametersOnTwoLinesBelowOpeningParenthesisIsFixed`. Primary constructor, lambda, and union have analyzer-only tests (`VerifyPrimaryConstructorParameterListIsDetected`, `VerifyParenthesizedLambdaParameterListIsDetected`, `UnionCaseTypeListWithCaseTypesSharingALineIsReported`). None found for the fix result of:

- a constructor with `: base(...)`
- an expression-bodied method
- a generic method with `where`
- a lambda as an argument and with `(` on its own line
- an anonymous method
- a local function
- a delegate
- a record and a primary constructor
- a union
- an operator
- a method whose `(` starts a line

For these, only the list changes. The formatter's whole-document layout of the tokens behind `)` must not appear in the fix result.

Nesting (a parameter list inside a parameter) exists only in code that does not compile, such as a lambda as a default value (CS1736). It is rare. SHARED-FIX-013 *Nested constructs* covers it, and it needs no test.

**Cells from the new requirement**, with expected outputs derived from RH5109-003 and FMT-PIPE-035 (not built yet):

1. Each join of the list in *Premise* goes to one line. Only P, Q, R, S, T, the type argument list, and the attribute-list join are spec examples. None found for:
   - a modifier (`ref`, `this`, `params`, `scoped`)
   - an array rank, `int⏎?`
   - a qualified name or alias (`.`, `::`)
   - `nameof(⏎K)`
   - a prefix operator
   - a cast
   - a union

   `TwoAttr` keeps both lists, because the merge is a rewrite of the part's code, not a join: the expected result is `static void TwoAttr([A] [B] int a, int b, int c)`, while the formatter writes `[A, B]`.
2. Hang from a joined token (the `apart from a later line laid out from a token that such a join moves` clause). There is no RH5109 example. Input `/tmp/sk5109/u/d.cs`:
   ```csharp
       void Hang(int a, int b
                  = 1
                  + 2, int c = 0)
   ```
   Today's fix keeps `= 1` and `+ 2` in their columns. Expected, with `+ 2` keeping its offset of −2 to `1`:
   ```csharp
       void Hang(int a,
                 int b = 1
                       + 2,
                 int c = 0)
   ```
   The formatter puts `+ 2` under `1`.
3. Shift to the right (the spec examples only shift left). Input `/tmp/sk5109/g/h.cs`:
   ```csharp
       void Right(
           int a = 1 +
               2, int b = 0, int c = 0)
   ```
   Today's fix gives `void Right(int a = 1 +⏎            2,⏎               int b = 0,⏎               int c = 0)`, with `2` left where it was. Expected, with `2` moving +7 together with `int a`:
   ```csharp
       void Right(int a = 1 +
                      2,
                  int b = 0,
                  int c = 0)
   ```
4. A verbatim string default keeps its content line (FC-022, SHARED-FIX-003). Input `void Verb(int a, string b = @"x⏎y", int c = 0)`. Today's fix and the expected result agree: `void Verb(int a,⏎              string b = @"x⏎y",⏎              int c = 0)`, with `y"` in column 0. None found.
5. A raw string default that moves left but stays within the boundary. Its content and closing quotes move with it, and the literal's value is unchanged. None found; case 5 of the change doc covers only the far side of the boundary.
6. A blank line behind a comma between parameters (`/tmp/sk5109/bl/e.cs`):
   ```csharp
       void M(int a, int b,

              int c)
   ```
   Today's fix removes the blank line. The formatter keeps it (`void M(int a,⏎           int b,⏎⏎           int c)`), and FMT-PIPE-035 *Blank lines between parts* gives that gap to the phases. So the expected result keeps it. None found. A blank line in a joined gap inside a parameter (`int a⏎⏎= 1`) is removed with the join (FMT-PIPE-035).
7. A syntax error anywhere in the document: no fix offered, and Fix All leaves the document unchanged (SHARED-FIX-011). Today it is offered, because the provider does not override `FormatsThroughFormatter` (`ReihitsuCodeFixProviderBase`, line 130). None found for RH5109. RH5102 pins its own fix at `[Requirement("SHARED-FIX-011")]`.
8. Tab withholding, from SHARED-FIX-013 and change-doc case 6. Expected:
   - a tab in front of a moving later line of a parameter that spans lines: no fix;
   - a tab in front of a one-line parameter that starts a line: fix offered;
   - a tab between two tokens of a parameter: fix offered.

   None found for RH5109. RH5102 has `FixIsWithheldForATabInFrontOfALaterLineOfAnArgument` and `FixKeepsATabBetweenTwoTokensOfAnArgumentOnOneLine` to mirror.
9. An unsupported shape elsewhere in the document, such as a comment inside a variable declaration in the method body: the fix is still offered (FC-041/FC-043). None found.
10. FC-030: the member body stays as written, pinned by `VerifyFixDoesNotReformatMemberBody`. A misformatted parameter such as `1+2` keeps its spacing, as in the spec example `M`.
11. Fix All (FC-008, SHARED-FIX-002), not verified. The provider keeps `WellKnownFixAllProviders.BatchFixer`. In `/tmp/sk5109/g/h.cs`:
    ```csharp
        int M(int a, int b,
              int c, int d) => F((int x, int y,
                                  int z) => x);
    ```
    The method's fix moves the line that holds the lambda's `(`. Single fixes one after another (`apply-fix.sh`, which applies one action per iteration) give `int d) => F((int x,⏎                       int y,⏎                       int z) => x);`. A batch merge computes the lambda's fix on the original columns. I expect it to leave `int y` and `int z` 7 columns right of where they belong. I have not run it: no script runs Fix All. If the claim holds, it is a SHARED-FIX-002 defect that exists on `main` as well, because the text-based fix has the same exposure. The test implementer settles it with a Fix All test. See *Internal choices*.
12. FC-046, cost of the layout-only mode on a parameter list. Neither `ReihitsuFormatterLayoutOnlyModeTests` nor the RH5102 tests has a time-bounded test. The cells:
    - a list of a few hundred parameters sharing lines;
    - a default value nested in deep parentheses, shallow enough to avoid CS8078.

    None found.
13. LF and CRLF for each new fix test. The existing `VerifyIssueIsFixedWithCrLf` and the `DataRow("\r\n")` tests show the pattern.

**Test to change.** `VerifyListWrappedOnlyInsideAParameterKeepsTheWrapAndGetsOneParameterPerLine` pins the old RH5109-003 result. Its `fixedData` becomes the one-line result, and its `formattedFixedData` assertion becomes stability of that result. The comment in `GetFixAllScenario`, "a parameter list can never nest", describes the text-based fix (FC-031).

**Formatter level.** `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeTests.cs` has no parameter-list target, so the shape bullet of FMT-PIPE-035 that this run extends is pinned at no formatter level. I recommend one layout-only unit test with a `ParameterListSyntax` target, in its two shapes.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH5109...Analyzer` | Must stay (RH5109-001, RH5109-002 unchanged) |
| Code fix `RH5109...CodeFixProvider` | Must change: lay out through `FormatNodeInDocumentAsync` with the list and its parameters as parts, withhold for a tab per SHARED-FIX-013, and become subject to SHARED-FIX-011 |
| Fix All | Must stay offered. The provider choice is internal (see *Internal choices*) |
| `ConstructPartsCodeFixUtilities` (CodeFixes/Core) | Reused as is: `FormatAroundPartsAsync` and `HoldsTabInFrontOfALineOfAPart` already make both decisions |
| Formatter, layout-only mode | May change. FMT-PIPE-035's shape bullet now names parameter lists, and no test has run a parameter-list target through the mode. `LineBreakListRewriter.VisitParameterList` decides through `HasElementSplitSignal`/`IsMultiLineAfterLaterJoins`, with kept parts restored after each rewriter (`KeptParts.KeepAfterLineBreakRewriter`). Whether that decides on the parts as kept is for the tests to show |
| Formatter, whole document | Must stay |
| `Reihitsu.Core` | Not involved |
| Rule page `documentation/rules/RH5109.md` | The spec author kept it unchanged. "The code fix applies the one-parameter-per-line form" becomes inaccurate for the one-line result. `RH5102.md` has the same sentence and the same one-line behavior, so I list it as a follow-up for both pages, not as a must-change |
| Specs | RH5109-003 wording, see *Internal choices*. Change doc: list the omissions under *Output questions* |
| Analyzer tests | Must change (above) |
| `RH5109...FormatterTests` | Must stay |
| CLI | Not involved |

## Refuse option

The refuse option is to keep today's fix: option C, which the maintainer rejected. Its cost is zero lines, and it leaves the fix and the formatter disagreeing on every join in *Premise*. The requested change costs less code than today's: the text-building `ApplyCodeFixAsync` is replaced by a call to the existing `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, as RH5102 already does. It adds one `GetParts`, the tab guard, `FormatsThroughFormatter => true`, and optionally `FindUnsupportedSyntax`. It needs no new type and no new mechanism. A formatter change follows only if the layout-only mode mis-decides a parameter list.

Declaring a shape unsupported is not an option here: the change adds no special case for any shape. The comment and directive withholding already exists (RH5109-004) and is unchanged.

The only rare class withheld is the tab case (RH5601 reports tabs). There is no simpler option: the existing helper is the narrowest one.

## Output questions

_None open._ The visible changes below are missing from the change doc's *Visible output changes*. `sdd/README.md` requires every visible change to be listed there. In my reading each is covered by answer 1A, because its reason ("the fix lays out the list as the formatter does; each parameter keeps its code apart from the formatter's joins") gives exactly one output. The lead decides whether they are covered and tells the maintainer with the next batch.

1. **Joins the change doc does not name.** Today they split the list; after the change they give one line. They are:
   - modifiers `ref⏎`, `this⏎`, `params⏎`, `scoped⏎`
   - `int⏎[]`, `int⏎?`
   - `System⏎.Int32`, `global::⏎System`
   - `nameof(⏎K)`
   - `-⏎1`, `(long)⏎1`
   - the case-type list of a union

   `[A]⏎[B] int a` becomes `[A] [B] int a`, where the formatter writes `[A, B]`. The change doc's *What* bullet lists six joins in a way that reads as complete. It should say "such as", or list these too.
2. **A blank line behind a comma between parameters** is kept where today's fix removed it:
   ```csharp
       void M(int a,
              int b,

              int c)
   ```
3. **Syntax error elsewhere in the document:** the fix is no longer offered, where it is today (SHARED-FIX-011, unchanged, which applies once the fix lays out through the formatter). This happens to code people have open while typing. RH5102 behaves the same way, which is what the answer chose. The change doc should list it next to case 6.

## Internal choices

- **RH5109-003 wording.** "once it has made the joins inside a parameter that FMT-BREAK-012 names, such as …" restricts the joins to the ones FMT-BREAK-012 names: FMT-BREAK-015, 016, 047, 059, 061, 062. The joins in item 1 above belong to FMT-BREAK-041, FMT-BREAK-050, FMT-BREAK-052, and FMT-BREAK-054, which FMT-BREAK-012 does not name. Read literally, the sentence conflicts with its own first clause ("apart from the line breaks formatting would join inside it"), and the `Uses` row lacks those IDs.

  Recommendation: say "once it has made every join inside a parameter (FMT-PIPE-035, *Joins inside a part*), such as …", and leave `Uses` as it is. The alternative is to add FMT-BREAK-041, 050, 052, and 054 to `Uses` and the sentence. RH5102-003 has the same wording. That is a separate follow-up, not this run.
- **Fix All provider.** I recommend `DocumentOrderFixAllProvider.Create(new RH5109...Analyzer())`, as RH5102 uses. It makes SHARED-FIX-002 hold by construction for cell 11. `BatchFixer` holds only while no fix moves the line of another list.
- **`FindUnsupportedSyntax(parameterList)` in registration.** Every FMT-UNSUP shape involves a comment, a directive, or disabled text, and RH5109-004 already withholds for all three. So the call is redundant today. I recommend adding it anyway, as RH5102 does, on the same node the formatter receives (FC-043), so that a future shape without trivia cannot slip through.
- **Parts.** The parts are `parameterList.Parameters` spans, as RH5102's `GetParts`. Each parameter's attribute lists belong to its part. That is why `[A] [B]` keeps both lists.

## Issue goals

The issue thoenissen/Reihitsu#2150 is `agent-filed`. Its only goal is Option A, "the fix formats the list through the formatter". The maintainer answered it, in a form widened to the type argument list N and the multi-line parameter O. No goal to drop.

The issue's *Surface* names only the code fix. The run also touches FMT-PIPE-035, a wording change that may lead to a formatter change. That is scope, not a goal change, and no visible output follows from it beyond the items above.

## Architecture findings

**Components:** the RH5109 code fix and the formatter's line-break and indentation phases (`LineBreakListRewriter.VisitParameterList`, FMT-INDENT-012). **Shared decision:** the layout of a wrapped parameter list, both its shape (one line or one per line) and its columns. Today the fix makes that decision a second time, from text. **Inputs that show them disagreeing:** P and Q, and every input in *Premise*.

The change the run makes is the structural fix: the fix reads the formatter's result through the existing layout-only mode. It stays inside the code fix, reuses an existing helper, and adds no type and well under 100 lines, so it is not escalation 9. Once it lands, the new design predicts no phase's decision (question 10). The tab guard is a cheap check, not a prediction.

## Follow-up candidates

- Rule pages `documentation/rules/RH5109.md` and `RH5102.md`: "The code fix applies the one-parameter-per-line form" and "one-argument-per-line form" do not describe the one-line result both fixes give for a list wrapped only inside an element. Rewording a rule page is a visible change: it is the maintainer's question, carried in the follow-up issue.
- RH5102-003: the same narrowing phrase "the joins inside an argument that FMT-BREAK-012 names" (see *Internal choices*).
- If cell 11 fails, Fix All of RH5109 on `main` with `BatchFixer` violates SHARED-FIX-002 for a lambda list on a line that the fix of an earlier list moves. The provider switch in this run would close it.
