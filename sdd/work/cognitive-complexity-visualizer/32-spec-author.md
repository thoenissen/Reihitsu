Role: spec author
Commit: a43447a
Verdict: spec written

PLAY-024 is rewritten to the fifth batch's rule. The change doc stays `Accepted`. No code or test was touched. The prompt names the maintainer's answer and decision 24, which the task is; no other fix, cause, or hoped-for verdict was handed to me.

## Changed requirements
- PLAY-024 — A line says that a total can differ — changed: an unknown name anywhere in the code, and one operator or self-call that the compiler does not resolve and that no exception names. Four exceptions, each read off the reported type or the written form
- PLAY-022 — The totals are those RH2009 computes for the code alone — clarified: the sentence about the unknown type of an expression is gone; only the old PLAY-024 used it

Also changed: the change doc (*What*, section 5, two decisions, one rejected alternative) and line 5 of `documentation/cognitive-complexity.md`.

## Examples for the tests
All of PLAY-024. New or moved: `Compared`; `Mark` with and without its `using`; the cost block (`Same`, `Text`, `Load`, `OnLoad`); the block without an unknown name (`Text`, `Empty`); `And`, `Late`; the exception "cannot be a `bool`" with both sides (`Flag`, `Number`, `Chain`, `Day` / `Date`, `Based`, `Generic`, `Unknown`); `Next`; `Chosen` (needs its two helper methods). Each other method stands on its own.

## Existing cases whose result changes
Found by running `ComplexityUnknownTypeTests` and the other complexity tests against a throwaway build of the rule in a copy outside the repository: 25 rows fail, all from "no line" to "line". No total changes, and no row loses its line.

| Test method in `ComplexityUnknownTypeTests` | Rows that now show the line | Rows that stay |
|---|---|---|
| `SpecExampleUnknownNameThatChangesNoTotalShowsNoLine` | `Text`, `Same`, `Load` (the class has an unknown base and field) | `Count`, `Flag`, `Find` |
| `UnknownNameThatChangesNoTotalShowsNoLine` | "too many arguments" | the other nine |
| `ValueOfATypeParameterInScopeShowsNoLine` | all 8 | – |
| `RecursionWithAnArgumentOfAKnownTypeShowsNoLine` | "written type argument that does not fit", "type parameter that does not fit" | the other two |
| `RecursiveGenericCallWithAKnownTypeAsAnOperandShowsNoLine` | "operand", "variable", "foreach", "inside a local function", "generic local function", "variable in a generic local function", "written type argument", "known argument next to an unknown one" | "compared with a number" |
| `RecursiveGenericExtensionMethodAsAnOperandFollowsItsArgument` | "value of the type parameter", the same "by the class", "written type argument" | the other two |

Spec examples whose result changes: `Same`, `Text` (next to an unknown name), `Load`. `Text` in a class without any unknown name keeps no line.

Cases without a test that change in the same direction: the members the auditor's tables list as failing with a missing line. I ran 23 forms of findings 3 and 4, not every member: each shows the line with the rule, and `(f[0] & f[1]) != 0` and `var a = f[0]; a & 4` show none. `base.M(…)`, and an operand of a declared class or struct, change too.

## Examples checked
- Every PLAY-024 example, whole and each method alone, in the throwaway build: total and line as the spec says (`Chosen` only whole). The build as it is today differs from the spec for `Mark`, `Same`, `Text` (next to an unknown name), `Load`, `OnLoad`, `Date`, `Based`, and `Generic`: these are the failing tests until the change is built.
- `scripts/compile-fixture.sh`: the `partial class C` example compiles. The others are parsed only, with intended errors: CS0246 and CS0103 on undeclared names, CS1061 on their members, CS1579 in `Mark`, CS1503 in `Text`, CS0815 in `Empty`, CS0019 in `Based`.
- `scripts/format.sh`: only the final line break differs; `NodeCollection` was changed to the formatter's `;` form afterwards.
- With the unknown types declared, a compiler probe confirms the project side of `Compared`, `Mark`, `Chosen`, `Based` (all resolve as the text says), `Number`, `Chain`, `Day`, `Load`, `OnLoad`, and `Late`.
- `scripts/test.sh --project architecture`: 368 of 368, before the change of `NodeCollection` to the `;` form.

What the compiler (the Roslyn of the Playground build) reports, by a probe outside the repository:

| Shape | Symbol of the operator or call | Reported type |
|---|---|---|
| operator with an undeclared or uninferred operand (`f[0] & s`, `!f & s`, `f < f & s`, `t & s`, `this[0] & s`, `d() & s`, `await v & s`) | none | error type for the operator |
| `(o.X == 1) & (o.Y < 2)` | none | `bool` for both operands, so two `bool` do not prove that the operator is resolved |
| `Id(o.X)`; `M(o.X, …)` in a generic `M<T>` | none | the type parameter `T` |
| `var a` that cannot be inferred | – | an error type named `var` or without a name; neither is an undeclared type of the code |
| `d & a` with `dynamic d` | a symbol, reason `LateBound` | `dynamic` |
| `d & o.X` with `dynamic d` | none | `dynamic` for the left operand |
| `c.M(s)`, `base.OnLoad(e)`, `t.M(t)` | none, no candidate | error type |
| `M(f[0], f)`, `Text("a")` | none, with candidates | the return type |
| `Pick(Id(o.X))`, overloads for `object` and `bool` | `Pick(object)` | `int` |

## Output questions
One; it does not block. The spec holds option B, the literal rule.

**1 · Playground · the line about unknown types at a call on `base`**

Input, the output shows this code; `Window` is not declared:
```csharp
using System;

class C : Window
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
    }
}
```
Built today: `OnLoad: total 0`, no line. PLAY-024.

After, A (recommended): no line. A fifth exception, "a call on `base`".

After, B: `OnLoad: total 0` and the line. This is what the answered rule gives word for word.

Why A: overrides that call `base` are common, also where the base class comes from a package, and such a call never reaches the method itself. The check reads one word of the code, so there is no doubt. The fifth batch did not show this price.

The other prices without a doubt about the total (`_order.Load(id, true)`, `(a & b) & order.IsPaid`) stay under the rule in both options.

## Internal choices
- Unknown name anywhere in the code, not in the member: the answer says "the code uses", and finding 3 comes from a base class far away. Alternative: only in the member, which misses `Mark`.
- "Cannot be a `bool`" is the built-in types and known enums. A class or struct can have a conversion to `bool`, a type parameter can be a stand-in; both are in doubt, so the line shows. Alternative: every known type but `bool`, which misses `flags & strict` with an unknown base.
- An operator with an operand that cannot be a `bool` is such an operand itself (`order.Flags & 4 | order.More`), as today.
- Reported types and resolved calls are taken as reported (`Chosen`), as decision 22; today's output is the same. Alternative: look for unresolved calls below the operand, which is the model again and does not see through variables.
- `var value = null` is no unknown name, because its declaration is found. A check for "any name without a type" would call it one; three existing rows of `VariableWithoutATypeShowsTheLineOnlyWithAnUnknownName` pin this. In the throwaway build, the compiler's errors for a missing or ambiguous name (CS0246, CS0103, CS0234, CS1061, CS0117, CS0104, CS0400) gave every expected result.
- `~order.Kind` keeps the line (in doubt), as today.

## Follow-up candidates
_None._
