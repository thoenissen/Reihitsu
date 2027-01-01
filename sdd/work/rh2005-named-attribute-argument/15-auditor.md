Role: auditor
Commit: cbf0fc34b4abbb85191c22de99e5118aa6aa8518
Verdict: findings

## Scope

Repair delta: cbf0fc3 against a1a0a1d, the head of the first audit (07-auditor.md). `origin/main` is 909710e (confirmed with `git ls-remote`) and is the merge base. The diff is what handovers 09 to 13 describe: one production file, one new test class, RH2005-008 with its ledger line, and three clarified sentences. The repair did not grow into another surface. `scripts/lane-check.sh bug-fix`: confirmed. The prompt carried no intended fix, cause, or hoped-for verdict.

Runs: `scripts/apply-fix.sh RH2005` over 24 own fixtures (LF and CRLF agree everywhere), `scripts/compile-fixture.sh` on input and result with and without `NEVER`, and one mutation run in a worktree outside the repository (removed).

### Earlier findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every row of its member table, and the group between two declarators (`A,` / `B,` / `C;`), gives `no-fix-offered` under LF and CRLF |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `RH2005FieldsMustBePrivateConditionalDirectiveTests`, rows of `VerifyNoFixIsOfferedForAConditionalDirectiveAnywhereInsideTheDeclaration` | FC-003, FC-017 | – | PR-introduced | No test pins the lower boundary of the span, "behind its **first** modifier". The code is right; no test holds a conditional group that lies wholly between two modifiers of the analyzed build. With `Modifiers[0].Span.End` replaced by `Modifiers.Last().Span.End`, all 401 RH2005 tests pass, and the fix is offered for the input below and damages it | Add a row, LF and CRLF, whose group stands between two active modifiers, such as `public\n#if NEVER\n        int B; public\n#endif\n        static int {\|RH2005:A\|};` |

### Finding 2: the input that the tests miss

```csharp
using System;

public class MyAttribute : Attribute
{
    public
#if NEVER
        int B; public
#endif
        static int A;

#if NEVER
    [My(B = 1)]
#endif
    public void M()
    {
    }
}
```

At cbf0fc3: `no-fix-offered`, as RH2005-008 demands. With the mutation: `fixed`, the first `public` becomes `private`; the input compiles in both builds, the result reports CS0617 with `NEVER` defined.

Members of the boundary, by where the group stands among the modifiers:

| Member | Pinned |
|---|---|
| in front of the first modifier, with and without an attribute list | yes, fix stays |
| behind the only active modifier, in front of the type | yes |
| behind the last of two active modifiers (`public static` / `#if`) | yes |
| between two active modifiers, the second no accessibility modifier | **no** |
| between two active modifiers, the second `public` (`static` / `#if` / `public`) | yes, RH2005-005 also refuses it |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Another build can declare other fields with the declaration's `public` (`CanAnotherBuildDeclareOtherFields`) | end of the first modifier to the start of the `;`, trivia of every token in it | RH2005-008; the rewrite, which changes the modifiers only | same span. All conditional directives and disabled text count; disabled text stands there only next to a directive. A directive in front of the first modifier or behind the `;` lies outside, and there every other build that holds this `public` reads the same tokens up to the `;` | ok |
| Directive next to a later accessibility modifier (`HasCommentOrDirectiveNextToLaterAccessibilityModifier`) | gaps next to that modifier, comments and every directive kind | the new guard | overlap in conditional directives only; both withhold | ok |
| Names looked for (`names` in `IsPublicAccessNeededAsync`) | declarators of the analyzed build | the new guard, which runs in front | the declarations that can declare others no longer reach it | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Conditional directive within a span | `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary`, reused unchanged; other callers are formatter transforms and `CouldBracesChangeAnotherBuild` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 3 spec examples (further field, other name, only the comma) and the one without references | no action, diagnostic reported | an action is registered | `VerifyNoCodeFixIsOffered`, two of them in either build | adequate |
| `...AnywhereInsideTheDeclaration` (22 rows) | the same, for every place | as above | as above, in either build | finding 2; the other places adequate |
| `...OnlyPartlyInsideTheDeclaration` (8 rows) | each of the four directive kinds counts alone; the upper boundary | as above | `VerifyNoCodeFixIsOffered` | adequate |
| 3 fix-stays tests (around the declaration, attribute list, other directives and directive text) | exact result text | no fix, or another text | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyFixAllSkips...` and `GetFixAllScenario` | neighbours corrected, the middle field as written and reported | a changed or unreported middle field | `Verify` with one Fix All iteration, `ApplyCodeFixesAtInOrderAsync` | adequate |

## Failure classes dismissed

- FC-001, FC-002, FC-005, FC-020, FC-044: guard table; the refusal reads the cause, not the other build. Run: group in a type argument list, behind a comment, empty group, `#if` with a true condition, pointer field, record, nested type: no fix. `#region`, `#line`, a directive in a neighbouring declaration, directives around documentation comment and attribute list: fix stays.
- FC-004, FC-006 to FC-009, FC-018, FC-019, FC-021 to FC-026, FC-030, FC-036: the rewrite is unchanged; the repair only withholds more.
- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043, FC-045: no formatter phase, no layout, no unsupported shape, no type reading.
- FC-015: ownership table. FC-016: finding 1's members, all run. FC-027: the places include lambda body and nested initializer.
- FC-031: the new summary and the changed one describe the code. No `TODO`, no tracker number.
- FC-032: the cleaner's Release run is on the last compiled change. FC-033 to FC-035: the counterexample itself is the first test; expected values come from RH2005-008. FC-037: not a text-only change.
- FC-046: one iterative walk over the trivia of one declaration per reported field, in front of the reference search.
- Matrices: *Trivia in a gap* by the rows and runs above; *Picking the last element* (here the first of several modifiers) gives finding 2; *Cost on the analyzer path* as FC-046; the others do not apply.

Check 10: every new "no fix" value is the refusal of a rare class (00-lead.md, row 10), which is no output question; every "fix stays" value follows from RH2005-008 and is today's output. Check 11: 17 lines, no machinery. Check 9: no edit outside the scope.

## Architecture findings

_None._

## Hints

- The pull request's `Review notes` have to name this refused class too: a writable public field whose initializer, type, or modifiers alone depend on the build.

## Follow-up candidates

1. **RH2005: a brace that an excluded branch writes inside the type's body changes which type holds the field or its reader.** Same cause as 00-lead.md, row 2 (`IsInsideBody` judges by the braces of the analyzed build), whose text names only excluded code that closes the body and reads the field itself. Two more forms, so that issue has to list them. Older than the run: `main` decides both the same way. Both run: fix offered; the input compiles in both builds, the result reports CS0122 with `NEVER` defined. Damages user code: the result does not compile. `no corpus hit`.

```csharp
// The excluded branch opens a nested type around the field
public class C
{
#if NEVER
    public class N
    {
#endif
    public int A;
#if NEVER
    }

    public int Read(N n) => n.A;
#endif
}
```

```csharp
// The excluded branch closes the type, and active code reads the field
public class C
{
    public int A;
#if NEVER
}

public class D
{
#endif
    public int Read(C c) => c.A;
}
```
