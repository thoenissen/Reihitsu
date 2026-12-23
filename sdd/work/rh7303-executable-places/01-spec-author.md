Role: spec author
Commit: 4133c5e1e4cab9e751a3284f32355e65f7b10c89
Verdict: shape question

No spec, change doc, rule page, or ledger line is written yet. Three output questions decide the shape of SHARED-TYPEREGION-005 and of RH7303-001, -002, -004, and -005; the draft follows on the answers.

## Changed requirements

_None yet._ Expected to change after the answers: SHARED-TYPEREGION-005 (its example and its "In a file without top-level statements" limit), SHARED-TYPEREGION-006, RH7303-001, -002, -004, -005; to be re-read for stale text: RH7304-001 and -005, RH7310-001 and -002. A change doc is required, because diagnostics are added.

## Already decided, not asked again

- thoenissen/Reihitsu#1175 Q2 (P11, thoenissen/Reihitsu#912 round 7a): a region directive in an expression body, a field or property initializer, constructor-initializer arguments, a parameter default, or an attribute argument is inside executable code.
- thoenissen/Reihitsu#1175 Q3 (same round): for a file that holds only a region around its top-level statements, both directives are reported.
- thoenissen/Reihitsu#1175 Q1 (P1): when only one directive of a pair is reported, the fix is withheld and the diagnostic stays (RH7303-005).
- thoenissen/Reihitsu#1176 Q2: RH7304 reports nothing for a pair that has a directive in executable code (RH7304-005).
- FMT-UNSUP-023: the formatter refuses every file that holds one of the regions below. That is a decision about the formatter; it names no RH7303 report, and both issue comments that derive one from it are agent text.

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository, run under LF and CRLF through `scripts/apply-fix.sh RH7303`, `scripts/apply-fix.sh --diagnostics-only RH7303` (also RH7304, RH7305, RH7310), `scripts/compile-fixture.sh`, and `scripts/format.sh --check`. The "Before" entries below are read from the LF arms.

- Questions 1 and 2, inputs and the results after the fix: compile without errors.
- Question 3, inputs: parse; the only compiler error is CS8805, because the fixture project builds a library.
- `scripts/format.sh --check` reports `unsupported syntax` for every input of the three questions that was run through it (23 files).

## Output questions

**1 · RH7303 · Do not place regions within elements — a region inside a member or a type's header, but not in executable code**

Input:
```csharp
class C : IA,
          #region Interfaces
          IB
          #endregion
{
    void M(int a,
           #region Optional
           int b
           #endregion
          )
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended): all four directives are reported, and the fix removes each pair:
```csharp
class C : IA,
          IB
{
    void M(int a,
           int b
          )
    {
    }
}
```

After, B: not reported, as today. Only the places already decided are added: expression bodies, field and property initializers, constructor-initializer arguments, parameter defaults, and attribute arguments.

The boundary each option draws:

| Region directive | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| in a type's base list, primary-constructor parameters, type parameters, or constraints | not reported | reported | not reported |
| between a type's `class C` line and its `{` | not reported by RH7303 (an empty region there is reported by RH7310) | reported by RH7303 only | as today |
| between two attribute lists of a type or a member (`[A]`, `#region X`, `[B]`) | not reported | reported | not reported |
| between a member's modifiers | not reported | reported | not reported |
| between two parameters | not reported | reported | not reported |
| in the value of an enum member (`A =`, `#region X`, `1`) | not reported | reported | not reported |
| in the arguments of `[assembly: …]` | not reported | reported | reported |
| in a parameter's default value | not reported | reported | reported |
| above a member, in front of a type's closing `}`, around types, namespaces, or usings in a file without top-level statements | not reported | not reported | not reported |

The rows are examples, not a complete list. A's rule is: a directive behind the first token and in front of the last token of a member, or in the header of a type, an extension block, or a namespace, is reported. The regions between the members of a nested type or an extension block are not.

Why A: the rule's title says "within elements", a region in a parameter or base list groups no members, and one boundary replaces a list of places that keeps missing members. `reihitsu-format` already refuses such a file, so the user gets a diagnostic at the region to remove.

**2 · RH7303 · Do not place regions within elements — the region starts inside a member and ends directly behind it**

Input:
```csharp
class C
{
    int M() =>
        #region Value
        1;
        #endregion
}
```

This is the usual way to write a region in an expression body or an initializer: the `#endregion` can stand inside the member only when the `;` gets a line of its own.

Before (`main`): not reported.

After, A (recommended): both directives are reported, and the fix gives
```csharp
class C
{
    int M() =>
        1;
}
```

After, B: only `#region Value` is reported, and no fix is offered.

The same choice for its neighbours:

| Region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| starts in a field's initializer, ends behind the field's `;` | not reported | both reported, fix offered | only `#region` reported, no fix |
| starts in a block body, ends behind the method's `}`, no other member in between | only `#region` reported, no fix | both reported, fix offered | as today |
| starts inside member `M`, ends behind the next member `N` | in a block body: only `#region` reported, no fix; in an expression body: not reported | only `#region` reported, no fix | only `#region` reported, no fix |
| starts above a member, ends inside it | in a block body: only `#endregion` reported, no fix; in an expression body: not reported | only `#endregion` reported, no fix | only `#endregion` reported, no fix |

The rows are complete for a region with exactly one directive inside a member.

Why A: such a region encloses nothing but the rest of the member it starts in, so both directives are misplaced and can go together; B would leave the usual form of the newly reported regions without a fix.

**3 · RH7303 · Do not place regions within elements — regions in a file with top-level statements**

Input:
```csharp
#region Usings
using System;
#endregion

#region Setup
Console.WriteLine(1);
#endregion

#region Types
class D
{
    #region Fields
    int _a;
    #endregion
}
#endregion
```

| Region | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `Setup`, around statements | the `#region` is reported; the `#endregion` is not when a type or the end of the file follows it | both reported | both reported |
| between two statements | both reported | both reported | both reported |
| `Usings`, directly in front of the first statement | only the `#endregion` is reported | not reported | both reported |
| `Types`, around types behind the statements | not reported | not reported | both reported |
| `Fields`, between the members of a type | not reported | not reported | both reported |
| around usings and statements together | not reported | both reported | both reported |
| around statements and types together | only the `#region` is reported | both reported | both reported |

Where both directives are reported, the fix removes both. A's rule is: a region is reported when it holds a top-level statement or stands between two of them. B's rule is: every region in such a file is reported.

Why A: `Usings`, `Types`, and `Fields` group declarations exactly as in any other file, and B would tell the user to remove `Fields` while RH7305 asks for regions around the members of `D`. The cost of A: `reihitsu-format` still refuses such a file for `Usings`, `Types`, and `Fields`, and no rule names that region; the CLI's own message does.

## Internal choices

- **The type rules leave out a pair, not a directive.** RH7305, RH7305A, RH7308, RH7309, and RH7311 count the regions of a type. When one directive of a pair is inside a member and the other is not, the draft will exclude the pair as the compiler pairs it (FMT-REGION-003), so the remaining directive closes no other region. Facts: for a `Methods` region around `void M()`, whose block holds `#region Work` with the `#endregion` behind M's `}`, and a second method `N`, RH7305 reports the type on `main`, although `Methods` encloses both methods; with `int M() =>`, `#region Value`, `1;`, `#endregion` in place of that method, RH7305 does not report it on `main`. Alternative: exclude each directive on its own, which turns the second result into the first. This keeps a correct result and is needed under either answer to question 2, because the "ends behind the next member" row stays in both.
- **Lane and change doc:** one change doc, `sdd/changes/2026-12/`, lists the visible changes of RH7303 and the knock-on ones of RH7304, RH7305, RH7305A, RH7308 to RH7311, and any grouping rule (SHARED-REGGROUP) that reads a type's regions. Those knock-on outputs follow from the places question 1 settles and are listed with the full draft.

## Follow-up candidates

_None._
