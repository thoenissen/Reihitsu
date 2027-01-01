Role: auditor
Commit: a1a0a1d15b3ffa19c8fc39d1a62c6d7240dba7e8
Verdict: findings

## Scope

Full audit of a1a0a1d against `origin/main` 909710e (confirmed with `git ls-remote`, merged: it is the merge base). The diff is what the handovers describe. `scripts/lane-check.sh bug-fix`: confirmed. The prompt carried no intended fix, cause, or hoped-for verdict.

Runs: `scripts/apply-fix.sh RH2005` over 24 own fixtures (LF and CRLF agree everywhere), `scripts/compile-fixture.sh` on input and result of each suspicious one with and without `NEVER`, and one two-document experiment in a worktree outside the repository (removed).

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH2005FieldsMustBePrivateCodeFixProvider.IsPublicAccessNeededAsync`, `names` (line 223) | FC-044, FC-016, FC-020 | – | same requirement (behavior older than the run, which its requirement forbids) | The guard looks only for the names the declaration declares **in the analyzed build**. When a conditional directive inside the declaration lets another build declare another or a further field, that field becomes `private` too, its named argument is not looked for, and the result reports CS0617 in that build. RH2005-007 covers "any field the declaration declares", "in another build" too; SHARED-FIX-003 forbids the result in every build; SHARED-FIX-009, second bullet, asks for the refusal. Counterexample and members below | Refuse this class by its cause: withhold the fix when a conditional directive (`SyntaxTriviaUtilities.IsConditionalDirective`) stands inside the declaration behind its first modifier, up to and including the trivia in front of its `;`. RH2005-007 states it, with an example and tests. Do not reconstruct the other build's names |

### Finding 1: counterexample and class

```csharp
using System;

public class MyAttribute : Attribute
{
    public int A
#if NEVER
        , B
#endif
        ;

#if NEVER
    [My(B = 1)]
#endif
    public void M()
    {
    }
}
```

`apply-fix.sh`: `fixed` (`private int A`). Input compiles in both builds; the result with `NEVER` defined: `error CS0617: 'B' is not a valid named attribute argument`.

Axis: what the conditional group inside the declaration writes. Every row was run; each input compiles in both builds, the fix is offered, and the result fails with `NEVER` defined.

| Member | Result with `NEVER` |
|---|---|
| a further declarator at the end, as above | CS0617 |
| a further declarator at the end, with `[My(B = 1)]` in active code, where `B` is a property in the analyzed build (`#else` / `; public int B { get; set; } private int _c`) | CS0617 |
| a further declarator behind an initializer: `public int A = 1` / `#if NEVER` / `, B = 2` / `#endif` / `;` | CS0617 |
| the name: `public int` / `#if NEVER` / `Value` / `#else` / `Other` / `#endif` / `;` with `[My(` / `#if NEVER` / `Value = 1` / `#endif` / `)]` | CS0617 |
| type and name: `public` / `#if NEVER` / `int Value` / `#else` / `string Text` / `#endif` / `;` | CS0617 |
| a whole declaration behind the shared `public`: `public` / `#if NEVER` / `int Value; public` / `#endif` / `int Other;` | CS0617 |
| only the comma, the second name in active code: `public int A` / `#if NEVER` / `,` / `#else` / `; private int` / `#endif` / `B;` | CS0617 |
| the same cause outside the type (RH2005-004): first member, with `c.B` in an excluded method of another class | CS0122 |

Between two declarators (`A,` / `#if NEVER` / `B,` / `#endif` / `C;`): fix offered; not compiled separately.

Facts for the choice of the refusal:

- Adding the identifiers of the declaration's excluded text to `names` is not enough: the comma member writes no name in excluded code.
- A conditional initializer (`public int Value` / `#if NEVER` / `= 1;` / `#else` / `= 2;` / `#endif`) is `fixed` today and correctly so. The suggested refusal withholds it as well; by place it cannot be told apart from the member behind an initializer.
- No test of `RH2005FieldsMustBePrivateAnalyzerTests` expects a fix for a field with a conditional directive in that span (searched for one). No corpus hit: the corpus holds no reported field (01-skeptic.md), so the class is rare.

Members of the run's own class that hold: the three spec cases in every spelling; contextual keywords as names (`value`, `record`, `async`, `field`, `await`, `nameof`, `where`), active and excluded; `#pragma` between the name and `=` and behind a name in excluded code; the argument directly behind `{`; a closing `)]` in a branch; an attribute of the next type directly behind `}`, of a primary constructor's parameter, and of a type around the field's type (outside the body, fix stays); the attribute class's base chosen by an `#if` in the same file.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Found reference is a named argument (`IsNamedAttributeArgument`) | the token at the reference; parent `NameEquals` in an `AttributeArgument` | `IsInsideBody` decides every other reference | disjoint: outside always withholds, inside only this position | ok |
| Active name of another build (`CanAnotherBuildSetFieldInAttribute`) | attribute argument lists that touch `{`..`}` of each declaration, in the name's file | the excluded-code filter | same next-token test; the directive in front of the next token is the active side of "end of the excluded text" | ok |
| Excluded name (filter on `HasExcludedCodeOccurrenceAsync`) | each name and the next token of its disabled text, which Roslyn ends at every directive line | the unfiltered overload | inside the body narrowed, outside unchanged | ok |
| Which names are looked for (`names`) | declarators of the analyzed build | the declaration the fix rewrites, which can declare others in another build | narrower than the decision | finding 1 |
| `HasConditionalDirective` extracted from `CanAnotherBuildRequireField` | whole file | – | same predicate as before the extraction | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Names in excluded code | `ExcludedCodeUtilities` alone; callers: `CasingRenameSafetyUtilities`, RH2001 (both the overload without a filter, unchanged result), RH2005 | one owner |
| Conditional directive kinds | `SyntaxTriviaUtilities.IsConditionalDirective`, reused | one owner |
| Whole file holds a conditional directive | RH2005's `HasConditionalDirective`; RH2001 checks single gaps, not the file | one owner |
| Position of a named attribute argument | RH2005 alone; the other `NameEquals` uses decide layout, casing, or a given argument name | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 10 no-fix tests on active arguments in a file without a directive (place, spelling, generic, derived, nested, field itself, two declarators, other document) | no action for the reported field | an action is registered or applied | `VerifyNoCodeFixIsOffered`; `Verify` with equal test and fixed state for two documents, which fails when a fix is offered (my experiment shows that failure) | adequate |
| 10 tests on another build (alias, conditional name, active name with excluded `=`, excluded argument, excluded name, attribute class or `readonly` in one build, other document) | no action without and with `NEVER` | as above, in either build | `VerifyNoFixIsOfferedInEitherBuild`, or `Verify` | adequate |
| 5 tests that the next token decides, not the meaning (other attribute in a file with a directive, also in another document, value in front of a directive, excluded assignment, excluded declaration) | RH2005-007, second and third case | the fix is offered | as above | adequate |
| 12 tests that the fix stays (value, `NameColon`, other attribute class, other directives, other file, outside the type, `+=`, `==`, longer name, comment, literal) | exact result text | no fix, or another text | `VerifyCodeFixWithEndOfLine`, `Verify` | adequate; both sides of each boundary are pinned |
| 2 Fix All tests and `GetFixAllScenario` | the others corrected in one iteration, the named field still reported | a changed or unreported `Value` | `Verify` with `NumberOfFixAllIterations = 1`, `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | adequate |
| none for finding 1 | – | – | – | missing, part of finding 1 |

Every test runs under LF and CRLF. Expected values come from RH2005-007, not from the code.

## Failure classes dismissed

- FC-004, FC-005, FC-019, FC-021, FC-022, FC-026, FC-030, FC-036, FC-018: the rewrite is unchanged, only the registration condition; text in comments and literals is no identifier token (tested).
- FC-006: finding 1 is its one member; no further in-type position needs `public` (the skeptic's list, traced).
- FC-007, FC-008, FC-009: an offered fix still removes its diagnostic; `private` cannot change another field's answer, since names and references stay.
- FC-001, FC-002, FC-003: guard table and boundary tests, apart from finding 1.
- FC-015: policy table. FC-017, FC-033, FC-034, FC-035: assertion table; the issue's input is the first test.
- FC-023, FC-024, FC-027: run or pinned (`@Value`, `V\u0061lue`, contextual names, `partial`, nested, every attribute target).
- FC-025, FC-028, FC-029, FC-045: no such construct. FC-010 to FC-014: no formatter phase and no layout.
- FC-038 to FC-043: no unsupported shape is declared or checked.
- FC-031: the changed summaries, the remarks, and the two comments describe the new code; the old method name is gone from the tree. No `TODO`, no tracker number.
- FC-032: the cleaner's Release run is on the last compiled change. FC-037: not a text-only change.
- FC-046: per reported field, one walk over each body and one over the directives of its file, next to the whole-file token walk and the reference search the fix already makes per field; no recursion, nothing in the analyzer.
- Matrices: *Parents of the handled node* covered by the 46 rows; *Cost on the analyzer path* as FC-046; the others do not apply.

Check 10: every new "no fix" value follows from SHARED-FIX-003 or is the refusal of a rare class (00-lead.md, rows 3, 4, 6), which is no output question. Check 11: no machinery; 115 added production lines, no new type. Check 9: no edit outside the scope.

## Architecture findings

_None._

## Hints

- The cell of follow-up row 1 whose attribute brackets only an excluded branch writes still gives CS0617 (`fixed` today). It is recorded and decided, so it is no finding here.
- The pull request's `Review notes` have to name the refused harmless classes: an excluded assignment or initializer of the field in its own type, and `[Other(Value = 1)]` in a file with a conditional directive, such as `[DataMember(Name = "x")] public string Name;`.

## Follow-up candidates

1. **RH2005: a named argument inside the type sets the field only in another build, because a directive in another file decides the attribute class.** The file that holds the name has no conditional directive, so RH2005-007 judges it by its binding. Two forms, both run as a two-document test: the fix is offered; with `NEVER` defined the input compiles and the result reports CS0617. Damages user code: the fix result does not compile. `no corpus hit`. Same cause as 00-lead.md, row 1, whose text names neither form, so that issue has to list them: a conditional `global using Sub = MyAttribute;` / `global using Sub = OtherAttribute;` in the other file, and

```csharp
// File 1
using System;

public class MyAttribute : Attribute
{
    public int Value;

    [Sub(Value = 1)]
    public void M()
    {
    }
}

// File 2
using System;

public class SubAttribute :
#if NEVER
    MyAttribute
#else
    Attribute
#endif
{
#if !NEVER
    public int Value { get; set; }
#endif
}
```
