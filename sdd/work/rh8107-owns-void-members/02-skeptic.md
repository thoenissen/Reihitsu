Role: skeptic
Commit: 382c7eabf9ba0c62759c0b7f2c2c53bf3dfe3e54
Verdict: output question (otherwise proceed as drafted)

## Premise

Real. An analyzer reaches the case in every build and in the IDE; the input is ordinary compiling code.

- Code: RH8106 and RH8107 register the same kinds (`DocumentationAnalysisUtilities.ReturnValueOwnerKinds`) and read the same first documentation comment; only RH8107 asks `IsVoidReturnType`. RH8106 has no return-type condition.
- Run: fixtures `Kinds.cs` and `Several.cs` below, `scripts/compile-fixture.sh` (2 compiled, 0 with errors), then `scripts/apply-fix.sh --diagnostics-only` for each rule, LF and CRLF alike. Every `void` member with an empty top-level `<returns>` got both diagnostics; both were on the same span whenever that element was the first.
- The advice contradicts: RH8106 has no fix and asks for text; with text, RH8107 still reports (RH8107-001).

The spec author's claim "every `void` member that loses an RH8106 diagnostic keeps an RH8107 diagnostic" holds per member: `GetFirstDocumentingTag` returns the first result of the same `GetDirectTags` call RH8106 uses, whenever that list is not empty. It does not hold per element, see `Output questions` 1.

No conflict with the formatter: no phase judges the content of documentation comments, so SHARED-DIAG-010 and FC-013 are not involved. No unchanged requirement demands an RH8106 diagnostic on a `void` member: RH8106-001 on `main` excludes them from its coverage.

## Mechanism and candidates

_N/A_ as a bug. The deciding condition is the return type: `PredefinedTypeSyntax` with the `void` keyword, over the four kinds of `ReturnValueOwnerKinds`.

## Breaking inputs

Classes that can reach the change: FC-003 (both sides of the return-type boundary), FC-015 and FC-016 (`IsVoidReturnType` is the shared owner; no private copy is needed), FC-031 (the XML summary of the RH8106 callback, "Analyze a declaration with a return value", is already right for the new behavior). FC-046 does not apply: one constant-time check.

Matrices: *Parents of the handled node* applies; the member's container changes nothing in either analyzer, confirmed for class, interface, and extension block. *Picking the last element* applies only if question 1 is answered B, because this change alters no picking.

Results on `main` (RH8106 / RH8107), one `/// <summary>` line above each:

| Member | Documentation | RH8106 today | RH8107 today | RH8106 expected | Existing RH8106 test |
|---|---|---|---|---|---|
| `delegate void D1()` | `<returns/>` | yes | yes | no | none found |
| `void M();` in an interface | `<returns/>` | yes | yes | no | none found |
| `void I1.M()` explicit | `<returns> </returns>` | yes | yes | no | none found |
| `partial void P();` | `<returns/>` | yes | yes | no | none found |
| `async void A()` | `<returns/>` | yes | yes | no | none found |
| `void operator +=(int)`, `void operator ++()` | `<returns/>` | yes | yes | no | none found |
| `void B()` with a `/** */` comment | `<returns></returns>` | yes | yes | no | none found |
| `void X()` in `extension(C c)` | `<returns/>` | yes | yes | no | none found |
| `void Upper()` | `<Returns/>` | yes | yes | no | none found |
| `void F()` | `<returns>Nothing</returns>`, `<returns/>` | second | first | no | none found |
| `void G()` | `<returns/>`, `<returns/>` | both | first | no | none found |
| `void N()` | `<remarks><returns/></remarks>` | no | yes | no | top-level only, `int` member |
| `void S()` | `<example><returns/></example>` | no | no | no | not needed |
| `Task T()` | `<returns/>` | yes | no | yes | `VerifySpecificationExampleReportsReturnsElementsWithoutText` (`LoadAsync`) |
| `X G<X>()`, `ref int R(ref int r)` | `<returns/>` | yes | no | yes | not needed: same branch as `Task` |
| `unsafe void* Allocate()` | `<returns/>` | yes (spec author's run) | no | yes | none found; the one shape that is close to the `void` boundary |

To cover: the RH8106-003 example as it stands. It holds a delegate, a method, an operator, several elements, `Task`, and `void*`. The other containers and modifiers take the same branch and need no test of their own. The two change-doc inputs are pinned on the RH8107 side for a single element (`VerifyCodeFixRemovesEmptyReturnsElement`); no RH8107 test holds two `<returns>` elements in one comment.

A `void` conversion operator cannot be written: `public static explicit operator void(C3 c)` gives `error CS1547` and `error CS0590`, and the runner reports `parse-error`. No test is needed for it.

RH8107's fix on both fixtures: `fixed (1 action(s), 9 iteration(s))` for each, LF and CRLF; `4 fixed, 0 invalid-result`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8106 analyzer | must change |
| RH8107 analyzer | must stay (changes only with answer B to question 1) |
| RH8107 code fix, Fix All | must stay |
| RH8105 analyzer | must stay; it already excludes `void` |
| `Reihitsu.Core`, formatter, CLI, Playground | not involved |
| `DocumentationAnalysisUtilities` | must stay; `IsVoidReturnType` already makes the decision |
| Spec RH8106, ledger, change doc | must change (done); the change doc needs the amendment under `Internal choices` |
| Rule page RH8106 | question 2 |
| Rule page RH8107, titles, messages, package README | must stay |
| RH8106 tests | must change (added) |

## Refuse option

Leave both diagnostics: costs nothing, but contradicts the maintainer's recorded decision and keeps the contradicting advice. The requested change is one condition that uses an existing helper: no new type, no new mechanism. Refusing is not worth it. Declaring a shape unsupported is no option, because the formatter is not involved.

## Output questions

The core case, one empty `<returns>` on a `void` member of any kind, is **resolved** by the recorded answer ("RH8107 owns void members, RH8106 skips them") and must not be asked again.

Two visible changes of the change doc are not clearly decided by it.

**1 · RH8107 · Void return value must not be documented — several `<returns>` on a `void` member**

Why it is open: the answer states no reason, and the maintainer was shown a single element. With RH8106 silent, an empty element after the first loses its only diagnostic. A later recorded answer (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, for thoenissen/Reihitsu#1270) chose one RH8106 diagnostic per element, and that change doc rejects the alternative because "the elements after the first would stay unmarked only because of their position". That is what happens here. The open question thoenissen/Reihitsu#1709 asks the RH8107 half; it is planned for 1.11.0, this issue for 1.10.0, so a release with the gap would ship in between. The change doc and the spec author's handover do not mention the later answer.

RH8106's own output is the same in both options: it reports nothing on `void` members.

Input:
```csharp
/// <summary>Service</summary>
public class C
{
    /// <summary>Runs</summary>
    /// <returns>Nothing</returns>
    /// <returns/>
    public void Run()
    {
    }
}
```

Before (`main`): RH8107 reports the first element, RH8106 the second.
```csharp
    /// {|RH8107:<returns>Nothing</returns>|}
    /// {|RH8106:<returns/>|}
```

After, A (recommended): only the first element is reported; the second one is reported by RH8107 once the first is removed.
```csharp
    /// {|RH8107:<returns>Nothing</returns>|}
    /// <returns/>
```

After, B: RH8107 reports both elements.
```csharp
    /// {|RH8107:<returns>Nothing</returns>|}
    /// {|RH8107:<returns/>|}
```

Why A: two `<returns>` elements on one `void` member are rare, no member loses its last diagnostic, and RH8107's count stays one decision together with RH8202 in the planned issue. B changes RH8107-005 in this run and needs Fix All checked for two elements in one comment, also on one shared line.

**2 · RH8106 · Element return value documentation must have text — the sentence of the rule page**

Why it is open: the recorded answer decides the behavior, not the text, and no example shows the text.

Before (`main`): "This rule requires the `<returns>` tag to contain descriptive text on methods, delegates, operators, and conversion operators."

After, A (recommended): "This rule requires the `<returns>` tag to contain descriptive text on methods, delegates, operators, and conversion operators that return a value."

After, B: the sentence of today, followed by "Members that return `void` are not checked; RH8107 reports their `<returns>` tag."

Why A: the RH8105 page states the same scope in the same words, and rule pages leave exceptions out.

## Internal choices

- The change doc's decision "RH8107 owns `void` members" says the answer "covers every `<returns>` element of the member". Replace that sentence with the answer to question 1, and name the later answer of thoenissen/Reihitsu#1270 there, whichever option is chosen. Recommended before the test implementer starts.
- RH8106-003 and RH8107-001 name a conversion operator that returns `void`, which cannot be written. Recommendation: leave the wording; it follows the shared list of kinds and costs nothing.
- `void` exclusion as its own requirement (RH8106-003) or as a qualifier in RH8106-001: keep it separate, its reason differs.
- The boundary is stated by its cause, the `void` keyword as return type. `void*` and `Task` are examples of the other side, not a list that could miss a member.

## Issue goals

- "The input is reported by RH8107 only and has a regression test" — keep.
- "The RH8106 page and spec state that void members are skipped" — keep for the spec. For the page, option A of question 2 states it as scope instead of an exception; that is visible, so the answer to question 2 decides it.
- "The change doc records it" — keep, done.
- "SHARED-FIX-004 spirit" in the description — drop; RH8106 has no fix. No visible effect.

## Architecture findings

_None._ Both rules can share the existing `IsVoidReturnType`; no second owner appears.

## Follow-up candidates

_None new._ RH8107's count is already thoenissen/Reihitsu#1709. If question 1 is answered B, its RH8107 half is settled and only RH8202 remains; the issue manager should then add that to the issue.

## Fixtures

`Kinds.cs`, quoted without the `<summary>` line above each declaration:

```csharp
using System.Threading.Tasks;

/// <returns/>
public delegate void D1();

public interface I1
{
    /// <returns/>
    void M();
}

public partial class C : I1
{
    /// <returns> </returns>
    void I1.M() { }

    /// <returns/>
    partial void P();

    /// <returns/>
    public async void A() { await Task.Yield(); }

    /// <returns/>
    public void operator +=(int value) { }

    /// <returns/>
    public void operator ++() { }

    /**
     * <summary>B</summary>
     * <returns></returns>
     */
    public void B() { }

    /// <returns/>
    public Task T() => Task.CompletedTask;

    /// <returns/>
    public X G<X>() => default;

    /// <returns/>
    public ref int R(ref int r) => ref r;
}

public static class E
{
    extension(C c)
    {
        /// <returns/>
        public void X() { }
    }
}
```

`Several.cs` holds the methods `F`, `G`, `N`, `S`, and `Upper` of the table. The fixture directory is deleted.
