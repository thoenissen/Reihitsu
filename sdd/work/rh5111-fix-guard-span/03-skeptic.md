Role: skeptic
Commit: f9d0ce4
Verdict: output question

The verdict is `output question` for one reason only: declaring a shape unsupported is an option here, and policy requires it to be escalated (escalation 10). I recommend against declaring it. Apart from that, the spec diff is sound: proceed on reading B as specified. Two other points need the lead: three existing tests that the spec author did not list flip (*Breaking inputs*), and the gap behind the `=` now has two owners (*Architecture findings*).

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Premise

The issue is real, and a caller reaches it.

- **Caller and path.** The IDE code fix is the caller. RH5111 reports the issue's input, an initializer below its `=` that holds a comment (RH5111-002). `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.RegisterCodeFixesCoreAsync` then skips registration through `ContainsJoinBlockingTrivia`, which checks `InteriorContainsCommentOrDirective` over the whole assignment, property, parameter, or enum member, and `ContainsCommentOrDirective` over a variable declarator's full trivia.
- **Fix today.** `scripts/apply-fix.sh RH5111 /tmp/sk5111/a` on f9d0ce4 gives fixture `01-issue.cs` (the issue's input, verbatim from the change doc's first example) `no-fix-offered` under LF and CRLF.
- **Formatter today.** `scripts/format.sh` on a copy joins it to `Inner = { // c`, with `X = 1` in column 24 and `}` in column 20, and is idempotent on a second pass. The issue's claim holds.
- **Severity.** The newly offered class is not rare. Comments inside an initializer, a lambda body, or a `with` initializer that is assigned below its `=` are ordinary code. Today all of them show RH5111 without a fix, while the CLI corrects them.

## Mechanism and candidates

This is a behavior change, not a bug. The guard's scope is wider than the decision it protects (`sdd/policy.md`, *Code-fix coverage*, "the defect there is the guard's scope").

**Dispatch.** The candidates come from `GetFormattingNode` and the analyzer's registrations:

| Construct | Defining type | Context the fix asks `FindUnsupportedSyntax` about |
|---|---|---|
| Assignment | `AssignmentExpressionSyntax` (kind `SimpleAssignmentExpression`, not under an `EqualsValueClauseSyntax`) | `FluentChain.GetOutermostChainNode` |
| Variable declarator | `VariableDeclaratorSyntax` | `declarator.Parent.Parent`: local declaration, field, event field, `for`, `using`, or `fixed` statement |
| Property | `PropertyDeclarationSyntax` | The property |
| Parameter | `ParameterSyntax` | The parameter list, including lambda, indexer, and record lists |
| Enum member | `EnumMemberDeclarationSyntax` | The enum declaration |

**The span is the same for every construct kind.** For all five kinds, "the target's last token" in the new RH5111-005 is the token in front of the `=` (RH5111-001). The guarded span is therefore the gap from that token to the `=` plus the gap from the `=` to the value's first token. A property without an accessor list has no initializer without a syntax error, which SHARED-FIX-011 already withholds.

## Breaking inputs

**Failure classes that reach the change:**

| Class | Why it applies |
|---|---|
| FC-001 | The narrowed guard. The region it no longer covers is decided by the precheck and by the formatter's non-destructiveness. |
| FC-002, FC-005, FC-016 | Each construct kind, and directives as well as comments. |
| FC-003 | Both sides of the boundary. |
| FC-008 | Fix All over nested constructs. |
| FC-019, FC-020, FC-021 | Trivia in the gaps. |
| FC-028 | Node-level vs document output. |
| FC-031 | `ContainsJoinBlockingTrivia`'s XML summary describes the old scope. |
| FC-040 | `/** */` in Parse and None documentation modes. |
| FC-042 | A guard that duplicates a declared shape. See *Architecture findings*. |
| FC-043 | The node the fix asks the precheck about. Unchanged by this run, and it matches SHARED-FIX-010 for all five kinds. |

**Matrices that apply:**
- *Trivia in a gap* applies to both gaps the guard inspects.
- *Parents of the handled node* applies to the declarator, whose parent decides FMT-UNSUP-004's span.
- *Both sides of a removed token* does not apply: the fix removes line breaks, not tokens.

**Where the "after" results come from.** The spec author's scratch copy `/tmp/rh5111/repo` (not committed) implements reading B: its guard checks the trivia between the token in front of the `=` and the token behind it. I used it only as a probe. Every "fixed" result below was also compared with `scripts/format.sh` on f9d0ce4, run twice: each construct's layout equals the whole-document layout, and the second pass changes nothing. Under FC-035, the test implementer derives expected values from the spec and `format.sh`, not from that copy.

**Probe commands:**
- Today: `scripts/apply-fix.sh RH5111 <dir>` on f9d0ce4.
- Reading B: the same command run from `/tmp/rh5111/repo`.
- Compile check: `scripts/compile-fixture.sh <dir>`. Every fixture below compiles.

### 1. Existing tests that flip (the spec author listed only the first)

- **`VerifyConditionalDirectiveInTheJudgedSpanOrInsideTheValueWithholdsOnlyTheFix`** (RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests). `other` now gets the fix, as the spec example states.
- **Three tests in `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.cs`**, each tagged RH5111-005:
  - `VerifyNoFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentLineInFrontOfTheWrappedMember`
  - `VerifyNoFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentBehindTheBinding`
  - `VerifyNoFixIsOfferedForAnAssignmentBehindAConditionalAccessWithADirectiveInFrontOfTheWrappedMember`

  The comment or `#pragma` in each stands inside the target (`.B … .C`), outside the gaps. Under B, each is `fixed` in 1 iteration under LF and CRLF, and each result equals `format.sh`. Fixtures `/tmp/sk5111/c/21–23` are the tests' sources, with classes `A` and `D` exactly as in the tests. Only the body of `M` differs between them:

```csharp
// 21: before                // 21: after (fix = format.sh)
        a?.B                         a?.B
          // c
          .C =                        // c
            5;                        .C = 5;
// 22: a?.B // c ⏎ .C = ⏎ 5;  ->  a?.B // c ⏎ (col 9).C = 5;
// 23: a?.B ⏎ #pragma warning disable CS0168 ⏎ .C = ⏎ 5;  ->  a?.B ⏎ #pragma … ⏎ (col 9).C = 5;
```

  In each result, `.C` moves to column 9, under the `?`, as RH5111-006 states. In 21 the fix also inserts a blank line above `// c`, inside the reported assignment. FMT-BLANK-011 decides that line: a comment on its own line behind a token that opens nothing gets one blank line. The comment is interior to the formatted node, so SHARED-FIX-006 (*Blank lines*, *Leading trivia*) is not violated. The input of 21 already lacks the blank line that RH5020 asks for. The change doc's *Visible output changes* does not show this case. I recommend adding 21 there, because it is the one newly offered fix that adds a line.

- **No other test asserting no fix changes.** I read every `VerifyNoCodeFixIsOffered`/`Assert.IsEmpty(actions)` in the four RH5111 test files. Every other one has its trivia in a gap, or is refused by the formatter. One test is named `VerifyCommentedAssignmentIsReportedWithoutCodeFix`, but its comment sits in the gap in front of the `=`, so it keeps its outcome.
- **Not run as a test suite.** I could not run the RH5111 tests against the scratch copy: `scripts/test.sh` there stops on RH4125 in the scratch guard. This list therefore comes from reading the assertions, plus the `apply-fix` probes above.

### 2. Trivia in the gaps (the guard keeps withholding): every member and its coverage

| Gap | Trivia | Assignment | Declarator | Property | Parameter | Enum member |
|---|---|---|---|---|---|---|
| In front of `=` | `//` at end of line | none found | `VerifyCommentedAssignmentIsReportedWithoutCodeFix`, `VerifyCommentOrPragmaInEveryWrappedGap…` (`y`) | `VerifyCommentedPropertyInitializerIsReportedWithoutCodeFix`, `…EveryWrappedGap…` (`Q`) | `VerifyRegionDirectiveOrCommentInTheWrappedGap…` | `…EveryWrappedGap…` (`A`) |
| In front | `/* */` on the line | none found | FMT-UNSUP-004 (`int b /* c2 */ = 1`) | none found | none found | none found |
| In front | `///` on its own line | none found | `VerifyDocumentationCommentedAssignmentIsNotOfferedACodeFix` | none found | none found | none found |
| In front | `/** */`, Parse and None modes (FC-040) | none found. Probe `35`: `x /** c */⏎= 1;` gives `no-fix-offered` under B, Parse mode | none found | none found | none found | none found |
| In front | `#if`/`#endif` with and without disabled text | none found | `VerifyEveryShapeOfConditionalDirective…`, `VerifyDeclaratorWithConditionalDirectiveInFront…`, `VerifyFixAllJoinsOnly…` | none found | none found | none found |
| In front | `#pragma` | `…EveryWrappedGap…` (`z`) | `…EveryWrappedGap…` (`x`, together with `/* t */`) | none found | none found | none found |
| In front | `#region` pair | `VerifyRegionDirectiveOrCommentInTheWrappedGap…` | none found | none found | none found | none found |
| Behind `=` | any (also refused by FMT-UNSUP-020) | `VerifyCommentedAssignmentExpressionIsReportedWithoutCodeFix`, `…EveryWrappedGap…`, `…RegionDirectiveOrComment…` (own-line `//`), `VerifyCommentOrPragmaInFrontOfTheBraceOfAMemberSettingInitializer…` | `VerifyDeclaratorWithConditionalDirectiveBehind…` | none found | `VerifyCommentedParameterDefaultIsReportedWithoutCodeFix` | `VerifyNoFixIsOfferedForAnEnumMemberBesideACommentBehindASiblingsEquals` (sibling) |

Cells to add where "none found" (FC-002, FC-005, FC-016):
- for each kind, a directive in front of the `=`;
- `/* */` on the line in front of the `=`, for one kind other than the declarator (FMT-UNSUP-004 refuses the declarator anyway);
- `/** */` in front of the `=`, under both documentation modes.

How many of these are needed depends on the internal choice under *Architecture findings*. If the guard covers only the gap in front of the `=`, the behind-gap rows are pinned by FMT-UNSUP-020 tests and need no new RH5111 test.

### 3. Outside the gaps (newly offered): every member probed

Each result below is under B, LF and CRLF, 1 iteration. Each construct equals `format.sh`, and every comment, directive, and disabled-text line keeps its text. "Today" means on f9d0ce4.

| # | Fixture (input → fix under B) | Today | Pinned by |
|---|---|---|---|
| 01 | The issue's case → `Inner = { // c` | no fix | spec example (combined), change doc |
| 02 | `int a = 1,⏎#pragma warning disable CS0219⏎    b⏎    = 2;` (local, second declarator) → `b = 2;`, pragma kept | no fix | none found |
| 14 | `int⏎#pragma warning disable CS0414⏎    x⏎    = 1;` (field) → `x = 1;` | no fix | change doc (local variant) only |
| 15 | `int⏎#if NEVER⏎    y = 0,⏎#endif⏎    x⏎    = 1;` (local, disabled text before the name) → `x = 1;`, disabled text kept | no fix | none found |
| 30 / 31 | `for (int⏎#pragma …⏎ i⏎ = 0; …)` and `using (var⏎#pragma …⏎ s⏎ = new System.IO.MemoryStream())` → `i = 0` / `s = new …` | no fix | none found |
| 32 | `event Action /* c */ E⏎    = null;` → no fix (FMT-UNSUP-004 covers event fields) | no fix | none found (spec example covers locals) |
| 04 | `[Obsolete] /* c */ int P { get; set; }⏎    = 5;` → `[Obsolete] /* c */⏎int P { get; set; } = 5;` (the formatter puts the attribute on its own line) | no fix | none found |
| 05 | `int P { get { // c⏎ return field; } set; }⏎    = 5;` (multi-line, `field` keyword) → `} = 5;` | no fix | none found |
| 19 | `Dictionary<int, /* v */ string> P { get; set; }⏎    = new();` → one line | no fix | none found |
| 07 | `void M([NotNull /* c */] string a⏎           = "")` → `string a = "")` | no fix | none found |
| 41 | `[Obsolete /* c */] A⏎    = 1,` (enum member) → `[Obsolete /* c */] A = 1,` | no fix | none found |
| 40 | `A⏎    = 1 /* c */ \| 2,` (enum member) → `A = 1 /* c */ \| 2,` | no fix | none found |
| 06 | `A⏎    = 1⏎#if X⏎    \| 2⏎#endif⏎    ,` → no fix (FMT-UNSUP-009 refuses the enum) | no fix | none found |
| 33 | `r with {⏎ P =⏎ 1 /* c */ + 2 }` → `P = 1 /* c */ + 2` | no fix | none found |
| 16 | `a =⏎ () =>⏎ {⏎#if DEBUG⏎ M();⏎#else⏎     M();⏎#endif⏎ };` → `a = () =>`, active `M();` re-indented, disabled `M();` kept | no fix | none found |
| 18 | field `List<int> L⏎ = new()⏎ { // first⏎ 1,⏎ 2, // second⏎ };` → `L = new()` laid out as by `format.sh`, including the formatter's removal of the trailing comma | no fix | none found |
| 10 | `c⏎ = new C⏎ {⏎ /// doc⏎ P = 1⏎ };` (Parse mode) → `c = new C`, `///` kept in place | no fix | none found |
| 11 | `A[/** i */ 0]⏎    = 1;` (Parse mode) → `A[⏎  /** i */ 0] = 1;` (see *Follow-up candidates*) | no fix | none found |
| 13 | `F(⏎#if DEBUG⏎ 0⏎#else⏎ 1⏎#endif⏎ ).P⏎ = 3;` → active `1` and `)` in column 10, excluded `0` unchanged in column 12 | no fix | none found (spec author's indexer variant is in a follow-up) |
| 03 | outer `c⏎ = new C⏎ {⏎ P // c⏎ = 1⏎ };` → outer joined to `c = new C`; inner stays reported without a fix | no fix | none found |
| 42 | outer `c⏎ = new C { P⏎ = F(1, // c⏎ 2) };` → one application of the outer fix also lays out the inner (`P = F(1, // c` / `2)` aligned) | no fix | none found; Fix All over this nesting (FC-008) also none found |
| 12 / 09 | a lambda value holding `int /* t */ y = 1;` / an active `#region` pair → no fix (FMT-UNSUP-004 nested, FMT-UNSUP-023) | no fix | none found |
| 34 | `(int a⏎ = 1, /* c */ int b = 2) => a + b` → fixed (the comment was already outside the parameter) | fixed | not a change |

Every fixture is in `/tmp/sk5111/{a,b,c,d,e}`. These directories are deleted after this handover, so the inputs are written out above. The `⏎` marks a line break, and indentation follows `format.sh`'s input shape.

### 4. Cells for the test implementer

These are the cells I recommend; the test implementer applies `coverage-first.md`:

- the four flipping tests above, with their new expected outputs;
- one outside-gap cell per construct kind, for both a comment and a directive. Candidates:
  - 02 or 15 (declarator directive or disabled text before the name);
  - 04 or 07 (property or parameter attribute comment);
  - 41 (enum member);
  - the spec's combined example for assignments;
- the boundary pair for each kind (FC-003): the same comment in the gap (withheld) and beside it (offered);
- 03 (an outer fix offered while a nested construct with a gap comment stays withheld);
- a Fix All test over 03/42-like nesting (FC-008);
- one FC-040 cell, `/** */` in front of the `=` under Parse and None modes.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH5111AssignmentsMustHaveProperLineBreaksAnalyzer` | Must stay. Its comment at lines 127–128 stays accurate. |
| Code fix `ContainsJoinBlockingTrivia` and its XML summary | Must change. The summary describes the old declarator/interior scope (FC-031). |
| Code fix registration through `FindUnsupportedSyntax(GetFormattingContextNode(...))` | Must stay. It is the SHARED-FIX-010 check the spec now leans on, and it matches FC-043 for all five kinds. |
| `ApplyCodeFixAsync`, `GetFormattingNode`, `GetFormattingContextNode` | Must stay. |
| Fix All (`BatchFixer`) | Must stay. Tests cover the new nesting (FC-008). |
| Formatter (every phase, the precheck) | Not involved. Every newly offered result equals whole-document output. |
| `Reihitsu.Core` | Not involved, unless the implementer reuses `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (*Refuse option*). |
| Rule page `documentation/rules/RH5111.md` | Not involved. It does not describe when the fix is withheld, and `general-notes.md` covers it. |
| Spec `sdd/specs/analyzer/RH5111.md` RH5111-005 | Changed by the spec author. See *Internal choices* and *Architecture findings*. |
| Change doc `sdd/changes/2026-12/rh5111-fix-guard-span.md` | Changed. I recommend adding the conditional-access case 21. |
| Tests | Must change: the four flipping tests, plus the new cells above. |

## Refuse option

- **Refusing (A, keep today's guard).** This option is closed: the maintainer chose B over it. Its cost would be zero production lines, but it leaves RH5111 without a fix on common code that the CLI corrects.
- **The requested change.** It rewrites one private predicate, about 5–10 production lines, and adds no new type and no new mechanism. The narrowed check is a cheap syntactic check of the trivia between two tokens.
- **An existing helper.** `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(anchorToken, movedToken)` in `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` already decides one gap: a comment (documentation comments included), a directive, or disabled text in the anchor's trailing or the moved token's leading trivia. It is the formatter's own join guard. Called with the token in front of the `=` and the `=`, it decides the gap in front. Called again with the `=` and the token behind it, it decides the gap behind.
- **Declaring a shape unsupported.** This is an option, so policy requires escalation 10 (*Output questions* below). I recommend not declaring it.
  - **Shape:** a comment (`//`, `/* */`, `///`, `/** */`, every documentation mode), a preprocessor directive, or disabled text between the token in front of an assignment operator, or in front of the `=` of a property initializer, a variable declarator, an enum member, or a parameter default, and that operator or `=`. It covers the trailing trivia of that token and the leading trivia of the operator. It is the in-front mirror of FMT-UNSUP-020, and it excepts nothing.
  - **Special cases it would delete:**
    - RH5111-005's own fix guard, so that SHARED-FIX-010 decides both gaps;
    - FMT-BREAK-001's refusal in the joins of FMT-BREAK-016 in front of an assignment operator or a declaration's `=`. `sdd/changes/2026-11/assignment-and-arm-comment-unsupported.md` lists that refusal under *Checked and kept* because "the gap in front of the operator is not part of the shape".
  - **What it would refuse.** Whole files, including the `#if`-selected initializer that people occasionally write. `format.sh` formats fixture `60` today, and RH5111 reports it without a fix:
    ```csharp
    class C
    {
        private static readonly string Endpoint
    #if DEBUG
            = "http://localhost:5000";
    #else
            = "https://api.example.com";
    #endif
    }
    ```
    It would also refuse a one-line `x /* c */ = 2;`, which `format.sh` leaves unchanged today (fixture `50`).
- **Narrower option.** Drop the gap behind the `=` from RH5111's own check and leave it to FMT-UNSUP-020 through SHARED-FIX-010. Nothing visible changes. See *Architecture findings*.

## Output questions

**1 · RH5111 · Assignments must have proper line breaks — declare a comment or directive in front of an `=` unsupported (escalation 10)**

Input:
```csharp
class C
{
    private static readonly string Endpoint
#if DEBUG
        = "http://localhost:5000";
#else
        = "https://api.example.com";
#endif

    void M()
    {
        int x;
        x /* c */
            = 1;
        x /* c */ = 2;
    }
}
```

Before (`main`): the CLI formats the file and leaves all three constructs as written. RH5111 reports `Endpoint` and `x /* c */⏎= 1` with no fix offered.

After, A (recommended): unchanged from before.

After, B: the input stays unchanged.
- The CLI reports: `<file>(<line>,<col>): unsupported syntax: a comment or directive in front of an assignment operator or the = of a declaration. The file was left unchanged.`
- No fix is offered on that code, from any rule whose fix formats a node that holds the shape.
- The shape would be declared in a change of its own, not in this run.

Why A: declaring the shape would refuse whole files, including the occasionally written `#if`-selected initializer, to delete one small guard. The earlier declaration of the gap behind the `=` deliberately kept this gap supported.

Special cases it would delete: the RH5111 fix's own check for a comment in front of the `=`, and the line-break phase's refusal to join an `=` onto its target across a comment.

## Internal choices

- **The second paragraph of RH5111-005 reads as a complete list.** "Anywhere else … whatever kind of construct is reported: inside the target in front of its last token, inside the value behind its first token, in a property's accessor list, in front of the construct, and behind it." Probed positions fall outside that list: a property's attribute list or type (04, 19), a parameter's attribute (07), and an enum member's attribute (41). Each sits in front of the target, which is neither the target nor "in front of the construct". Both readings give the same output under B. I recommend making the list explicitly open ("such as") or dropping it, because the principle is "outside the two gaps".
- **The spec says "trivia from the end of the target's last token".** For every kind this is the token in front of the `=`. Saying so once in the spec would make the boundary mechanical. This is optional and changes no output.

## Issue goals

The issue is `agent-filed`. Its goals:
- **"The maintainer has chosen A or B":** met (B).
- **"With B, RH5111-005 states the narrower guard":** met by a4e5ae6.
- **"A test covers the example":** stays.

The maintainer's answer widened the issue's "comment" to comments, directives, and excluded code, for every construct kind. The answer overrides the issue text, and no goal is dropped. The issue's side remark, that the input was not reported before RH5111 learned to report initializers below their `=`, is history and needs nothing.

## Architecture findings

**One rule now stated in two places: the gap behind the `=`.**
- **Components:** RH5111-005 (spec, and the fix's own guard) and FMT-UNSUP-020 (precheck), reached through SHARED-FIX-010.
- **The decision they share:** whether the RH5111 fix is withheld for a comment, directive, or disabled text between the `=` and the value.
- **Why the precheck always decides it already.** For all five construct kinds, the context node the fix asks `FindUnsupportedSyntax` about holds that whole gap. FMT-UNSUP-020 refuses it for every assignment operator and every equals-value clause, in every documentation mode.
  - Fixture `51` (`x = /* c */⏎1;`): `format.sh` reports `unsupported syntax: a comment or directive behind an assignment operator or the = of a declaration`.
  - The existing behind-gap tests in table 2 are withheld by both owners.
- **Why this run raises it.** This is FC-042: a guard that serves only a declared shape survives in a code fix and a spec clause. When FMT-UNSUP-020 was declared, it kept RH5111-005's guard only for the gap in front of the `=`. Now that this change narrows the guard to the two gaps, the gap behind the `=` is the duplicate. The spec author kept it deliberately so the requirement reads as self-contained (`02-spec-author.md`, *Internal choices*).
- **My recommendation:**
  - The fix's own check covers only the gap in front of the `=`.
  - RH5111-005 states the gap behind the `=` by reference to FMT-UNSUP-020 and SHARED-FIX-010, and `Uses` gains FMT-UNSUP-020.
  - The withheld outputs are identical either way, so nothing visible is in question. The change stays within the components the run already changes.

## Follow-up candidates

- **The spec author's `#if`-in-indexer-target candidate is wider than RH5111.** The same layout appears with an invocation target (13) and with an `#if` group in a value's argument list (the spec's own `x` example, where `2` moves to column 18 and the excluded `3,` stays in column 14).
  - **The general behavior:** where a directive keeps the formatter from joining a wrapped list, the formatter aligns the active elements and the closing delimiter, but leaves the excluded lines in their columns.
  - Without the directive, `format.sh` joins the same lists to `F(1` and `A[0]` (`/tmp/sk5111/g`).
  - Whole-document formatting gives this layout. It is formatter behavior, not RH5111's, and the shape is rare. If filed, it belongs to the formatter, framed by the formatter's handling of disabled text, not to RH5111.
- **Formatter: a `/** */` comment inside an expression is put on a line of its own (Parse mode).**
  - **Input:** `A[/** i */ 0] = 1;`. Whole-document formatting gives `A[` and then `  /** i */ 0] = 1;`, which is fixture 11's result in both `format.sh` and the fix under B.
  - Whether the result differs under DocumentationMode `None` (FC-040: the CLI against an IDE that does not parse documentation) is unverified. I did not run that mode.
  - Outside this run's issue, and rare. As an output question: (a) keep it; (b) treat a `/** */` inside an expression like `/* */`.
  - **Recommendation:** (b). The comment documents no declaration there.
