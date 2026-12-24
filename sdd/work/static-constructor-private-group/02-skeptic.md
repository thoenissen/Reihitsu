Role: skeptic
Commit: fea5c8e
Verdict: output question

The change is sound and small. It proceeds as specified if the maintainer picks A in question 1; nothing in the code or specs speaks against it. No intended fix or hoped-for verdict was handed to me.

## Premise

Real, and reached by a caller: the analyzers run on every compilation, and `static I()` in an interface compiles.

- Decision today: `IsPurePrivateDeclaration` in `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` reads the modifiers, and without one falls back to `DeclarationModifierUtilities.GetDefaultAccessibility`, which returns `Public` for any member whose parent is an interface. Nothing treats a static constructor on its own.
- Observed with `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike, on an undocumented `static I()`: interface gives RH8017 at the name, class gives RH8018. The location is the same.
- The basis the issue cites is not a maintainer answer. The comment on thoenissen/Reihitsu#1037 carries the agent footer. The recorded maintainer answers nearest to it do not cover it: `sdd/changes/2026-11/ordering-effective-accessibility.md` rejects "a static constructor counts as `private`", but for ordering only, because RH7110 would then contradict RH7103-009. That reason does not reach the documentation rules, so there is no conflict, and no support either.
- Severity: a rare shape. `src/` has no static constructor in an interface. The diagnostic is not lost or wrong for the user, it only changes its ID.

## Mechanism and candidates

Not a bug: SHARED-DOC-002 left the case uncovered. The deciding condition of the draft is "a `ConstructorDeclarationSyntax` whose modifiers include `static`". Axes: the containing declaration, the other modifiers, the form.

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-015, FC-016, FC-024, FC-027, FC-031. No code fix, formatter phase, or walk is involved, so the only matrix for every change that applies is *Parents of the handled node*. All outputs under LF and CRLF, undocumented constructor, declaring type documented where it matters.

| # | Input | Compiles | Today | After (draft) | Existing test |
|---|---|---|---|---|---|
| 1 | `static I()` in an interface | yes | RH8017 | RH8018 | none found |
| 2 | `static` constructor of a class, struct, record, record struct | yes | RH8018 | same | `VerifyDiagnosticForStaticConstructorsOfClassStructRecordAndRecordStruct` (RH8018); class only for RH8017: `VerifyNoDiagnosticForPrivateAndStaticConstructors` |
| 3 | `static Shape()` in a union body | yes | RH8018 | same | none found |
| 4 | `static N()` of a class nested in an interface | yes | RH8018 | same | none found |
| 5 | `static J()` of a `private` interface nested in a class | yes | RH8017 | RH8018 | none found |
| 6 | interface: `static X() => ...;`, `static extern IEx();`, attribute in front, `partial` and generic interface, header over several lines | yes | RH8017 | RH8018 | none found; same condition as 1, one of them suffices |
| 7 | interface: `static R()` with only `<remarks>` | yes | RH8017 | RH8018 | none found; the documentation check is unchanged |
| 8 | interface: `static D()` with `<summary>` | yes | none | none | none found |
| 9 | boundary: `static void Run()` in the same interface | yes | RH8020 | RH8020 | the RH8020 test with `static abstract TSelf Create()` in an interface pins the group; no new test needed for RH8020 |
| 10 | `public static C()`, `private protected static C()` in a class | CS0515 | RH8017 | RH8018 | none found |
| 11 | `public static I()` in an interface | CS0515 | RH8017 | RH8018 | none found |
| 12 | `private static I()` in an interface | CS0515 | RH8018 | same | none found |
| 13 | boundary: instance `I()` in an interface | CS0526 | RH8017 | RH8017 | none found |
| 14 | `static I(int value)` in an interface | CS0132 | RH8017 | RH8018 | none found |
| 15 | `static partial I()`, both parts, in an interface | CS0267 | RH8017 twice | RH8018 twice | none found |
| 16 | `static Other()` in an interface, and `static C()` directly in a namespace (a method still missing its return type) | CS1520 | RH8017 | RH8018 | none found |
| 17 | `static S()` in an extension block | CS9282 | RH8018 | same | none found |

Needed tests: 1 for both rules (RH8018 reports, RH8017 does not), 10, and 13. 3 and 5 are cheap additions to the same fixtures. 14 to 17 do not compile and follow from the condition; no test of their own.

Fixture of row 1, 5 and 9, reduced:

```csharp
/// <summary>Contract</summary>
public interface I
{
    static I()
    {
    }

    static void Run()
    {
    }
}

/// <summary>Outer</summary>
public class O
{
    /// <summary>Inner</summary>
    private interface J
    {
        static J()
        {
        }
    }
}
```

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8017, RH8018 (through `DocumentationAnalysisUtilities`) | must change |
| The other rule pairs that split by accessibility (RH8001 to RH8016, RH8020 to RH8029, RH8035, RH8036) | must stay; none of them handles constructors |
| `DeclarationModifierUtilities.GetDefaultAccessibility` in `Reihitsu.Core` | must stay: the ordering rules, the naming classification, and the RH2004 fix use it too, and its comment says each caller adds its own exceptions |
| Ordering rules RH7102, RH7103, RH7109, RH7110; RH2004 | must stay (SHARED-ORDACC-003, RH2004-003) |
| Rule pages RH8017, RH8018 | question 2 |
| Tests of RH8017 and RH8018 | must change; no existing expected value flips |
| Documentation comments in the code: the summary of `IsPurePrivateDeclaration` and the `Private` and `NonPrivate` values of `DocumentationAccessibilityGroup` describe modifiers only | must change where they become untrue (FC-031) |
| Formatter, CLI, Playground, code fixes, Fix All, resource texts, package README | not involved |

## Refuse option

Keep today's output and specify it: the static constructor of an interface follows the default accessibility of interface members. No production line; one sentence in SHARED-DOC-002. The requested change costs one condition in one method, no new type or mechanism, and removes an exception from the spec instead of adding one. The input class is rare, but the code is analyzer-only, so *Special cases do not grow the source* does not apply. Refusing saves almost nothing, so I recommend the change. Declaring the shape unsupported is no option: no formatter or code fix is involved.

## Output questions

Question 1 of the spec author stands. Its question 2 depends on it and need not be a question of its own: the reason for A, "no code can call a static constructor", gives RH8018 for `public static C()` too, and under B nothing changes for either input. I recommend one question that shows both inputs and the two boundaries.

**1 · RH8017 · Non-private constructors must be documented / RH8018 · Private constructors must be documented — static constructors**

Input:
```csharp
/// <summary>Contract</summary>
public interface I
{
    static I()
    {
    }

    static void Run()
    {
    }
}

/// <summary>Service</summary>
public class C
{
    // does not compile (CS0515), seen only while typing
    public static C()
    {
    }
}
```

| Declaration | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `static I()` in the interface | RH8017 on `I` | RH8018 on `I` | RH8017 on `I` |
| `public static C()` in the class | RH8017 on `C` | RH8018 on `C` | RH8017 on `C` |
| `static C()` in a class, struct, record, or union | RH8018 on the name | RH8018 on the name | RH8018 on the name |
| `static void Run()` in the interface | RH8020 on `Run` | RH8020 on `Run` | RH8020 on `Run` |

The rows are complete for static constructors. Consequence of A: a project with RH8018 turned off no longer gets a report on `static I()`; one with only RH8017 turned off gets one.

Why A: no code can call a static constructor, so it is an implementation detail in every type.

**2 · Rule pages RH8017 and RH8018 — the sentence about static constructors (only if 1 is A)**

The spec author leaves the pages alone because the interface is a corner case. The record says otherwise: thoenissen/Reihitsu#2415 added these sentences and left the static constructor of an interface out only because this change was not implemented yet, naming thoenissen/Reihitsu#1448. With A the restriction "In a class, struct, or record" has lost its reason, and dropping it shortens the pages.

Before (`main`):
```text
RH8017: In a class, struct, or record, a constructor without an access modifier, including a static constructor, is private and handled by RH8018 instead.
RH8018: In a class, struct, or record, a constructor is private when it is declared `private` or has no access modifier, which includes a static constructor.
```

After, A (recommended):
```text
RH8017: A constructor without an access modifier, including every static constructor, is private and handled by RH8018 instead.
RH8018: A constructor is private when it is declared `private` or has no access modifier, which includes every static constructor.
```

After, B: both pages unchanged.

Why A: a user who gets RH8018 on the static constructor of an interface finds the reason on the page.

## Internal choices

- **RH8017-001 and RH8018-001 define "constructor declaration" by two different type lists.** After the diff, RH8018-001 names the interface and RH8017-001 does not, so the instance constructor in an interface (row 13, does not compile) is reported by RH8017 under SHARED-DOC-002 but falls outside RH8017-001's own definition. The cause is the node, not the list: a constructor declared in the body of a type. Recommended: say that in both, with the containers left to SHARED-DOC-001, which both already reference; this also covers the union without naming it. The alternative, the lists as drafted, repeats the drift that `squad/deferred/member-container-lists-repeat-shared-doc-001.md` records for RH8020 to RH8029.
- **The rule for static constructors is stated in SHARED-DOC-002, RH8017-001, and RH8018-001.** Harmless while they agree; a shorter form that only references SHARED-DOC-002 is enough. Either is fine.
- **The change doc lists only `public static C()` as change 2.** The cause stated under *What* covers rows 11 and 14 to 16 as well; one sentence saying that any constructor declaration with `static` follows, also where C# rejects it, makes the list complete.
- **No helper in `Reihitsu.Core` answers "is a static constructor"**; `OrderingDeclarationUtilities` and RH2004 each test it inline. A third inline test of two terms is acceptable.

Question 12 (boundary stated as a list): SHARED-DOC-002 states the new boundary by its cause. Only the two type lists above are lists.

## Issue goals

- "RH8018 reports it, RH8017 never does", "change doc for SHARED-DOC-002, RH8017-001, RH8018-001": keep; the first depends on question 1.
- "Question round 4 (maintainer) decided": drop as a basis; it is agent text.
- "thoenissen/Reihitsu#1053 (rule pages; write after this change)": stale. The pages were written first, which is why question 2 exists.

## Architecture findings

_None._

## Follow-up candidates

_None._
