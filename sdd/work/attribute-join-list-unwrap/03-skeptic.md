Role: skeptic
Commit: f907d8d
Verdict: proceed

Checked against the spec diff and change doc on the branch (`git diff origin/main...HEAD`), answers 1A and 2A in `00-lead.md`, and the code that decides the layout today. My prompt carried no intended fix or hoped-for verdict. The issue's "Surface" paragraph names a cause. I checked it against the code below and did not take it as given.

All fixtures were written to `/tmp/sk/...`, outside the repository. Every one compiles with `scripts/compile-fixture.sh` unless noted. Outputs come from `scripts/format.sh` on a copy, and a second pass changed nothing ("Formatted 0 of N file(s)"). `/tmp/sk/ixc` is a CRLF copy of `/tmp/sk/ix`, and once its CRs are removed its output is byte-identical to the LF output. The code is unchanged from `main` (f487f27): the branch diff touches only `sdd/`.

## Premise

The premise is real. Whole-document formatting (`reihitsu-format`, `scripts/format.sh`) reaches it, and so does the RH5101 code fix, which formats the argument list through `ReihitsuFormatter.FormatNodeInDocumentAsync` (`RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider.cs:36`).

The issue's two inputs give its "Today's output" (lead intake check). I checked the same shape on every parameter-list kind `LineBreakListRewriter.VisitParameterList` reaches (`/tmp/sk/in/K1Kinds.cs`). Each input has a line break only behind a parameter's attribute list, and each one is wrapped one parameter per line today:

```csharp
    public static C1 operator +([A]
        C1 a, C1 b) => a;
    public abstract void I([A]
        int a, int b);
    static void E2(int s, [A]
        params int[] b) { }
    void F([A]
        int a = 1, int b = 2) { }
    void G([A]
        int a, [A]
        int b, int c) { }
    void H(int a, int b, [A]
        int c) { }
    void J([A]
        ref int a, int b) { }
    static void E([A]
        this int a, int b) { }          // in a static class
struct S1([A]
    int a, int b);
class P1([A]
    int a, int b);
record struct R1([A]
    int a, int b);
    public D1([A]
        int a, int b) : base(a, b) { }
    void M([A]
        int a, int b);                  // interface member
    partial void M([A]
        int a, int b);
```

Today's output, for example: `public static C1 operator +([A] C1 a,⏎C1 b)`, `static void E2(int s,⏎[A] params int[] b)`, `void G([A] int a,⏎[A] int b,⏎int c)`, `struct S1([A] int a,⏎int b);`, `record struct R1([A] int a,⏎int b);`, `partial void M([A] int a,⏎int b);`.

**Mechanism (code reading, confirmed by the outputs above).** `LineBreakListRewriter.EnsureSeparatorsHaveEndOfLine` splits a parameter, argument, or attribute-argument list when `HasElementSplitSignal` is true. That method judges each element with `IsMultiLineAfterChainLayout`, which applies only the chain layout. The line break behind `[A]` is removed later in the same pass, by `AttributeTargetFormattingRewriter` (`LineBreakPhase.CreateRewriters`, line 55, after `LineBreakListRewriter` at line 50). So the element still spans lines when the list is judged. Index lists (`CanSafelyCollapseBracketedArguments`) and indexer parameter lists (`VisitBracketedParameterList`) judge the same element with `IsMultiLineAfterLaterJoins`, which applies attribute formatting first. That is why they already ignore this line break.

The issue's "Surface" claim that the attribute-argument list is affected cannot be reached. `[A(([B] int a) => a, 1)]` does not parse as a lambda with a parameter attribute (`scripts/compile-fixture.sh /tmp/sk/aa`: CS0119 `'B' is a type, which is not valid in the given context`, CS1729). An anonymous method's parameter attribute is CS7014 (01-spec-author.md). Neither can hold the shape, and nothing changes for them.

## Mechanism and candidates

This is a behavior change, but the mechanism is stated because the candidates come from it. A list that `LineBreakListRewriter` judges with `HasElementSplitSignal` counts any element that still spans lines after the chain layout, including a line break that `AttributeTargetFormattingRewriter` removes later in the same pass. The lists that judge with `IsMultiLineAfterLaterJoins` do not count that line break.

Dispatch, from `LineBreakListRewriter`'s visitor overrides:

- **`VisitParameterList` (`ParameterListSyntax`)**: the parameter lists of a method (including abstract, interface, and partial members), a constructor, an operator (a conversion operator has one parameter, so nothing to split), a local function, a delegate, a parenthesized lambda, an anonymous method (unreachable, CS7014), and the primary constructor of a class, struct, record, or record struct. An extension block has one receiver parameter, so nothing to split. In scope.
- **`VisitArgumentList` (`ArgumentListSyntax`)**: invocation, `new T(...)`, `new(...)`, constructor initializer `: this(...)`/`: base(...)`, and a primary-constructor base `: B(...)`. In scope when an element holds such a lambda.
- **`VisitAttributeArgumentList`**: unreachable, as shown above.
- **`VisitBracketedParameterList`** (FMT-BREAK-058) and **`VisitTypeParameterList`** (FMT-BREAK-014): already joined, unchanged.
- **`VisitBracketedArgumentList`** (index list, FMT-BREAK-014): its own judgment is already right, but its output changes when it holds a lambda with **two or more** parameters, because the lambda's parameter list changes inside it. See finding 2 below.
- Constructs around a lambda that FMT-BREAK-012 does not lay out:
  - conditional expression and tuple: already one line today;
  - object initializer and switch expression arms: always expanded, unchanged;
  - array initializer: already joined (`/tmp/sk/ctl`);
  - collection expression: judged on the lines as written (FMT-BREAK-022), and wraps today also for `[(int⏎a) => a, x => x]`, so it stays as the spec says.

### Findings on the spec diff and change doc (for the spec author; none changes an output that is in question)

**1. FMT-BREAK-062's third bullet, and the matching "Unchanged" bullet of the change doc, overstate what counts.** They say a line break inside an attribute list, including one "in its attribute argument list", counts and wraps the parameter list. For a line break that another join of the phase removes, today's output is one line (`/tmp/sk/in/K4Inside.cs`):

```csharp
    void P1([A(
        1)] int a, int b) { }
    void P2([A(1
        )] int a, int b) { }
```

Both give `void P1([A(1)] int a, int b)` and `void P2([A(1)] int a, int b)` today. The `(⏎1` is joined by FMT-BREAK-012's single-line rule for the attribute argument list. The `1⏎)` is joined by FMT-BREAK-059, which FMT-BREAK-012 already names as a join that does not count. The line breaks the phase **keeps** do count, and wrap the list today, as the bullet says:

- `[⏎A]`, `[A⏎]`, `[param:⏎A]`, and `[A(1)⏎]` all keep their line break and give one parameter per line (same file, P3 to P6);
- the spec's own `[A(1,⏎2)]` and `[A,⏎B]` behave the same way.

The bullet should name only the line breaks the phase keeps inside the list (its examples are right). As written, a test derived from it would assert a wrap that today's code does not produce, and no answer asked for that. A side note on FMT-BREAK-012: its enumeration of joins does not list the join behind the opening parenthesis of a nested single-line list, although the code applies it. That is the drift thoenissen/Reihitsu#2146 is about (Follow-up candidates).

**2. An index list holding a lambda with two parameters changes its output, but neither the change doc nor FMT-BREAK-062 says so.** `/tmp/sk/ix/Ix.cs`, LF and CRLF:

```csharp
    int this[Func<int, int, int> f, int b] => b;

    void N(int y)
    {
        var v = this[([A]
            int x, int z) => x, y];
    }
```

Today: `var v = this[([A] int x,⏎int z) => x, y];`. The lambda's parameter list is wrapped, so the index list cannot be joined and is left as written. Under FMT-BREAK-062 plus the unchanged FMT-BREAK-014 ("judged on the element as this phase leaves it"), the output becomes `var v = this[([A] int x, int z) => x, y];`. Exactly one output follows, and answer 1A covers it ("every list around such a lambda at any depth"). Two text gaps remain:

- FMT-BREAK-062's lambda paragraph names only "every list FMT-BREAK-012 lays out", not FMT-BREAK-014's index lists;
- the change doc's *Visible output changes* lacks this case.

The spec author's checked neighbour `this[([A]⏎int a) => a, y]` has one parameter, so it does not change. `scripts/apply-fix.sh RH5307 /tmp/sk/ix2`: no diagnostic on either the input or today's output, so no FC-013 issue.

**3. Five existing tests change their expected value, not one.** All five are decided by 2A, or by 1A for the last one:

- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsStillWrapsTheParameterList` (FMT-STRUCT-029's old second example: `P`, `Q`, `S` become one line; `R` was already one line);
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsARecordParameterList` (`record R2([A]⏎[property: B] [C] int X, int Y)`: lists of different targets plus a merge);
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALocalFunctionParameterList`;
- `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (the one the change doc names);
- `ListElementAttributeLayoutSinglePassTests.ParameterListSplitBySplitAttributeListsStaysSplit` (no requirement tag; `void M([A]⏎[B] int x, int y)`).

Their names state the old behavior. The change doc says "The test ... changes its expected value" for the lambda test only.

I found these by scanning `tests/**/*.cs` for a parameter whose attribute list ends a line and is followed by a comma, or by a lambda's `) =>` and a comma. The other hits are unaffected:

- the indexer-lambda tests of `ListElementAttributeLayoutSinglePassTests`: one lambda parameter, list already joined;
- `RecordParametersWithSplitAttributeListsStayOnePerLine`: line breaks between parameters;
- `ParameterAttributeTargetLayoutTests.PropertyTargetedAttributesOnBrokenPositionalRecordParametersAreJoined`: line break between parameters;
- the `...MergedInOnePass` tests: one parameter;
- the `ParameterContinuationLineAlignmentTests` comment cases: one parameter, or a comment in the gap.

## Breaking inputs

Failure classes that reach the change: FC-003, FC-004, FC-005, FC-010, FC-016, FC-017, FC-019, FC-020, FC-021, FC-027, FC-028, FC-032, FC-034, FC-046.

These do not reach it:

- **FC-013**: RH5102, RH5109, and RH5307 report neither layout. `scripts/apply-fix.sh RH5102|RH5109 /tmp/sk/fx` and `RH5307 /tmp/sk/ix2` give `no-diagnostic` under LF and CRLF.
- **FC-038 to FC-043**: no shape is declared.
- **FC-006 and FC-022 to FC-026**: the change only removes a line break in a gap the phase already joins.

Matrices whose condition holds:

- *Trivia in a gap*, for the gap FMT-BREAK-062 reads. Its guard is the gap from `]` to the next token.
- *Parents of the handled node*, for the parameter list and for a lambda as a list element.
- *Cost on the analyzer path*: the code fixes reach the formatter, and the judgment walks the descendants of every element that holds attribute lists.

*Both sides of a removed token* does not apply, because no token is removed.

### Trivia in the gap behind a parameter's attribute list

Every cell has two parameters. An empty cell needs a new test. Expected output, per FMT-BREAK-062 and FMT-BREAK-001:

| Cell | Input (in `void P(... , int b)`) | Today (`/tmp/sk/in/K3Trivia.cs`) | Expected | Pinned by |
|---|---|---|---|---|
| none, line break | `[A]⏎int a` | wrapped | one line | none found; spec example 1 |
| none, blank line | `[A]⏎⏎int a` | `void P6([A] int a,⏎int b)` | one line | none found |
| `/* */` on `]`'s line | `[A] /* c */⏎int a` | `[A] /* c */⏎int a,⏎int b` | unchanged | none found (single-parameter tests only) |
| `/* */` on its own line | `[A]⏎/* c */⏎int a` | `[A]⏎⏎/* c */⏎int a,⏎int b` (blank line from FMT-BLANK-011) | unchanged | none found |
| `/* */` leading the type | `[A]⏎/* c */ int a` | wrapped | unchanged | none found; spec example 4 `T` |
| `/** */` | `[A] /** c */⏎int a` | `[A]⏎⏎/** c */⏎int a,⏎int b` (documentation-comment relocation) | unchanged | none found |
| `//` end of line | `[A] // c⏎int a` | wrapped | unchanged | none found; spec example 4 `S` |
| `#if DEBUG`/`#else` with disabled text | see `P4` | the active `#else` branch `long a,⏎int b)` wrapped, the disabled branch kept | unchanged | none found |
| `#pragma` | `[A]⏎#pragma warning disable CS0168⏎int a` | wrapped | unchanged | none found |
| directive between two lists | `[A]⏎#if true⏎[B]⏎#endif⏎int a, int b` (`/tmp/sk/dl/Dl.cs`) | `[A]⏎#if true⏎[B]⏎#endif⏎int a,⏎int b`, not merged | unchanged | none found (the single-parameter `RecordParameterTypeAfterDisabledAttributeListStaysAligned` pins the alignment only) |

The last cell is the one the earlier tests left out (FC-020, a directive between attribute lists). No test checks it with two parameters.

### Inside the attribute list (FC-003, the other side of the boundary)

| Input (`void P(<x> int a, int b)`) | Today (`/tmp/sk/in/K4Inside.cs`) | Expected | Pinned by |
|---|---|---|---|
| `[A(⏎1)]` | one line | one line (finding 1) | none found |
| `[A(1⏎)]` | one line | one line | none found |
| `[A(1,⏎2)]` | wrapped | unchanged | none found; spec example 4 `P` |
| `[A,⏎B]` | wrapped | unchanged | none found; spec example 4 `Q` |
| `[⏎A]`, `[A⏎]`, `[param:⏎A]`, `[A(1)⏎]` | wrapped, line break kept | unchanged | none found |
| `[A,⏎D] [B]` (merged) | wrapped | one line | `LineBreakBetweenMergedListsStillWrapsTheParameterList` (`S`, changes) |

### Parents and positions (FC-016, FC-027)

- **Parameter-list kinds.** Every row of `K1Kinds.cs` above should become one line. The spec's example 1 covers the delegate, record, constructor, method with `ref`, a later parameter, the line break behind `(`, and the local function. Not covered by any test or spec example: operator, abstract or interface or partial method without a body, class and struct primary constructor, record struct, `params`, `this` modifier, default value, and two attributed parameters in one list (`G`). Pinned by: none found.
- **Lambda as a list element** (`/tmp/sk/in/K2Lambda.cs`). Today wrapped:
  - `class D2() : B2(([A]⏎int a) => a, 1);` gives `B2(([A] int a) => a,⏎1)`;
  - `: this(([A]⏎int a) => a, 1)`;
  - `new C2(([A]⏎int a) => a, y)`;
  - `new(([A]⏎int a) => a, y)`;
  - `M(([A]⏎int a) => a, y)`.

  All should become one line. Already one line today and unchanged: the conditional branch, the tuple element, `return ([A]⏎int a) => a;`, the nested lambda body `x => ([A]⏎int a) => a`, and the array-initializer element. The collection expression, object initializer, and switch arm keep their own layout. Pinned by: none found, except `M(...)` (the changing lambda test, merged variant).
- **Multi-parameter lambda in an index list**, finding 2: `this[([A]⏎int x, int z) => x, y]`. Pinned by: none found.
- **Attribute join plus another join in one element** (`/tmp/sk/cb/Cb.cs`). Today `M(([A]⏎int a) => a⏎.ToString(), s⏎.Length)` gives `M(([A] int a) => a.ToString(),⏎s.Length);`, and `void P([A]⏎int⏎a, int b)` gives `void P([A] int a,⏎int b)`. Both should become one line. Pinned by: none found.
- **Boundaries that stay wrapped.**
  - A line break between parameters, `void R([A]⏎int a,⏎int b)`: spec example 4 `R`, also `RecordParametersWithSplitAttributeListsStayOnePerLine`.
  - A lambda's own attribute list, `M([X] ([A]⏎int a, int b) => a, y)` (`/tmp/sk/dl/Dl.cs`). Today: `M([X]⏎([A] int a,⏎int b) => a,⏎y);`. Expected: the argument list stays wrapped, because the formatter writes the line break behind `[X]`, and the lambda's parameter list becomes `([A] int a, int b) => a`. Pinned for the lambda's own list only, by `ArgumentLambdaMergedAttributeListSplitsArgumentsInOnePass` and `MinimalApiAttributedLambdaSettlesInOnePass`.

### Entry points and code fixes (FC-028, FC-032)

`scripts/apply-fix.sh` on `/tmp/sk/fx/F1.cs`, LF and CRLF:

- **RH5101** `M(⏎([A]⏎int a) => a, x)`: fixed today to `M(([A] int a) => a,⏎x);`. Must become one line. Pinned by: none found (no RH5101, RH5110, or RH5111 test holds a parameter attribute).
- **RH5105, RH5106, RH5107**: their fixes edit only their own tokens. They leave `[A]⏎int a` as written, so their output does not change. Not involved.
- **RH5523 and RH5524 fixes** already give one line (01-spec-author.md). They do not reach `LineBreakListRewriter` (`TargetAttributePlacementCodeFixProviderBase`).

Per FC-032, the analyzer-test results of RH5101, RH5110, and RH5111 must be re-run after the formatter change, not carried over.

### Cost (FC-046)

The axis is the nesting depth of argument lists around a lambda with two attributed parameters: `M(x0 => M(x1 => ... N(([A]⏎int a, int b) => a, 1) ..., 1), 1)` (`/tmp/sk/deep/D{25,50,100}.cs`). Today `scripts/format.sh` takes 1.96 s, 2.12 s, and 2.41 s for depth 25, 50, and 100, against 1.46 s for an empty class. The cell holds if the deep end stays in that range after the change.

### Idempotency and line endings (FC-010, FC-017)

Every changed expected value is checked under LF and CRLF with a second pass. Today's outputs are stable under both (`/tmp/sk/ix`, `/tmp/sk/ixc`).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase`: `LineBreakListRewriter` judgment of FMT-BREAK-012 lists | Must change |
| `LineBreakPhase`: `AttributeTargetFormattingRewriter` (the join itself, FMT-BREAK-027) | Must stay |
| `LineBreakPhase`: index-list and indexer-parameter-list judgment (FMT-BREAK-014, FMT-BREAK-058) | Must stay. Its output changes only through finding 2 |
| `StructuralTransformPhase`: `AttributeListMergeTransform` (FMT-STRUCT-029) | Must stay (decision 3) |
| Other formatter phases, `PrecheckPhase` | Not involved |
| Node-level entry points of `ReihitsuFormatter` | Not involved (no entry-point change; question 10: no prediction) |
| Code fixes RH5101, RH5110, RH5111 (and any fix whose formatted node holds such a list) | Output changes through the formatter; code must stay |
| Code fixes RH5523, RH5524, RH5105, RH5106, RH5107 | Must stay; output unchanged |
| Analyzers RH5102, RH5109, RH5307, RH5523, RH5524 | Must stay; no diagnostic changes (observed above) |
| Fix All | Not involved |
| `Reihitsu.Core` | Not involved |
| Rule pages | Not involved |
| CLI | Not involved beyond the formatter's output |
| Tests | Five expected values change (finding 3); new tests for the cells marked "none found" |
| Spec and change doc | Amend: findings 1 and 2, and the test list of finding 3 |

## Refuse option

- **Leave the construct as written (option 1B, keep today's wrap).** It costs zero production lines, but the maintainer rejected it with answers 1A and 2A. The class is uncommon, though not exotic: authors write `[property: X]⏎Type Name` in record primary constructors, but usually with a line break between parameters too, which keeps one parameter per line in every option. Refusing is no longer open.
- **The requested change.** No new mechanism is needed. The judgment the index and indexer-parameter lists already use (`IsMultiLineAfterLaterJoins`, which applies `AttributeTargetFormattingRewriter` and then the chain layout to the element) already ignores this line break. I found no helper in `src/Reihitsu.Core` that decides "element spans lines after this pass": `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists` takes property declarations only, and it ignores line breaks *inside* attribute lists, which the boundary must count.
- **Declare a shape unsupported.** The candidate shape is a comment, directive, or disabled text between the `]` of a parameter's attribute list and the token behind it. It is not an option, because it would delete no special case. The change needs no guard for that gap: FMT-BREAK-001's general rule keeps the line break. I found no parameter-specific comment guard in the indentation contributors (`rg "attribute ?list" src/Reihitsu.Formatter/Pipeline/Indentation`: only member, accessor, and local-function owners). A shape that deletes nothing is not declared (`sdd/policy.md`).
- **A narrower change** (method parameter lists only, or no lambdas): answer 1A rules it out.

## Output questions

_None._ Finding 2's output follows the unchanged FMT-BREAK-014 together with answer 1A. Finding 1's cases keep today's output under the unchanged FMT-BREAK-012 and FMT-BREAK-059 and the reason of answer 1A. Every other cell above follows 1A, 2A, or an unchanged requirement (FMT-BREAK-001, FMT-BREAK-012, FMT-BREAK-022, FMT-BLANK-011).

## Internal choices

- **Finding 1, wording.** Narrow FMT-BREAK-062's third bullet (and the change doc bullet) to "a line break this phase keeps inside an attribute list". Recommended. No output changes, and today's one-line output of `[A(⏎1)]` and `[A(1⏎)]` stays. The alternative is to keep the text, which reads as demanding a wrap there that no answer decided. If the lead reads that as a new output rather than a wording slip, it becomes an output question.
- **Finding 2, wording and change doc.** Extend FMT-BREAK-062's lambda paragraph to the index lists FMT-BREAK-014 joins, and add the case to *Visible output changes*. Recommended. The output is decided either way.
- **Finding 3.** Name all five tests in the change doc. The test implementer renames the four `...Wraps...` and `...StaysSplit` tests to state the new outcome. Recommended; internal.
- **FMT-STRUCT-029's "MUST keep one line break" (decision 3).** I agree it changes no output for parameters and type parameters. It still decides something for a `param:` or `typevar:` list on another owner, where FMT-BREAK-027 leaves the placement unspecified, so it is not dead text.

## Issue goals

- **Option A**: kept, decided by answer 1A.
- **"Open point" (merged lists)**: decided by answer 2A.
- **"Surface" paragraph**: overstated. Attribute-argument lists cannot hold the shape (see *Premise*). The issue only names this paragraph; it sets no goal on it, and correcting it changes no output.
- **The issue's motivation**: lists the indexer parameter list as a sibling that already joins. That holds. It does not mention the element-access index list with a multi-parameter lambda (finding 2), which changes too. Nothing to drop.

## Architecture findings

The decision "does a list element span lines once this line-break pass is done" has three judgments inside `LineBreakListRewriter`:

- `HasElementSplitSignal` with `IsMultiLineAfterChainLayout` for argument, attribute-argument, and parameter lists;
- `IsMultiLineAfterLaterJoins` for index lists and indexer parameter lists;
- `IsMultiLineAfterAttributeFormatting` for angle-bracket lists.

The spec restates which joins count in FMT-BREAK-012, 014, 058, 061, and now 062. This issue's defect is a direct instance: the first and second judgments disagree on the attribute join. The run adds one more statement, FMT-BREAK-062 plus the extended FMT-BREAK-012 enumeration.

The structural change is already filed: thoenissen/Reihitsu#2149 (one owner in code) and thoenissen/Reihitsu#2146 (one statement in the spec). The triage comment on thoenissen/Reihitsu#2148 put this run before both. My recommendation is to fix narrowly, without adding another private judgment of the decision, and leave the unification to those two issues.

## Follow-up candidates

- **Extend thoenissen/Reihitsu#2149.** Its body names `IsMultiLineAfterLaterIndexerParameterJoins`. The code now has `IsMultiLineAfterLaterJoins`, used by both index lists and indexer parameter lists. It also describes `HasElementSplitSignal` as "as written, or after attribute formatting", which this run changes. The issue should be updated after the run.
- **Extend thoenissen/Reihitsu#2146.** FMT-BREAK-012's enumeration of joins that do not count leaves out the join behind the opening parenthesis of a nested single-line list (`void P([A(⏎1)] int a, int b)` is one line today), and it gains FMT-BREAK-062 in this run. No output question; same drift that issue describes.
