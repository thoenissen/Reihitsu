Role: spec author
Commit: 0706901
Verdict: shape question

Three output questions decide the shape of the draft: whether the requirement is one principle shared by four rules or one RH7103 case, and how the two declaration forms that cannot carry an accessibility modifier — static constructors and explicit interface implementations — take part. I wrote no spec diff and no change doc yet. Once the questions are answered, I write the change doc and the spec diff in one pass.

Inputs read: thoenissen/Reihitsu#968 with both comments, the decision comment on thoenissen/Reihitsu#926 (Q1) that the issue cites, `00-lead.md`, the specs RH7102, RH7103, RH7109, RH7110, RH2004, SHARED-DOC-002, and the rule pages of the four rules. My prompt carried no intended fix.

Facts the questions rest on:

- Today, `OrderingDeclarationUtilities.GetAccessibilityGroup` maps a declaration without an accessibility modifier to a group of its own. RH7102, RH7103, and RH7110 use it, and RH7109 uses a variant that counts an interface member without a modifier as public. RH7110 skips every member without a modifier. Its rule page (`documentation/rules/RH7110.md`, line 28) states this on purpose: "Members without an explicit accessibility modifier are ignored, because their effective accessibility depends on the declaring type. RH2004 asks for the missing modifier separately."
- In a class, struct, record, or union, RH2004 already reports every member that could carry a modifier and has none (RH2004-001). The exceptions are partial methods (RH2004-002), static constructors and explicit interface implementations (RH2004-003), and members declared directly in an interface (RH2004-004). So the new diagnostics in a class fall on code that already has an RH2004 warning. The forms RH2004 does not report are interface members, static constructors, explicit interface implementations, and partial methods.
- The thoenissen/Reihitsu#926 comment that records "Q1 — Decision: bug fix" (the issue's "Expected Behavior", static constructor included) carries the Claude Code footer. Under `sdd/policy.md` (*Issue intake*) it is agent text and not a maintainer answer, so I treat it as a proposal. If the lead holds that it relays a maintainer decision, it settles Q2 as option A and Q1 at least for RH7103.
- I could not observe RH7110 by running it, because `apply-fix.sh RH7110` stops: "no code fix provider declares 'RH7110' as fixable". Its "Before" lines are derived from `RH7110MembersMustBeOrderedByAccessibilityAnalyzer`, which skips any member whose accessibility group is None. The "Before" lines of the other three rules come from `scripts/apply-fix.sh`.

## Changed requirements

None yet.

## Examples for the tests

None yet.

## Examples checked

- Every input below: `scripts/compile-fixture.sh` reports that each one compiles (6 fixtures, 0 with errors).
- RH7102, RH7103, RH7109 on the same fixtures: `scripts/apply-fix.sh RH7102|RH7103|RH7109 <dir>` reports `no-diagnostic` for each input, under LF and CRLF.
- The issue's own first example: `apply-fix.sh RH7103` reports only `_d` and moves it in front of `_a`, as the issue says. Its constructor example reports nothing.

## Output questions

**1 · RH7102, RH7103, RH7109, RH7110 — a member without an accessibility modifier**

The rules are RH7102 (Constants must appear before fields), RH7103 (Static elements must appear before instance elements), RH7109 (Readonly elements must appear before non-readonly elements), and RH7110 (Members must be ordered by accessibility). The list is complete: RH7104 is not affected. Touches RH7102-001, RH7103-001, RH7103-003, RH7109-001, RH7110-001, and the RH7110 rule page.

Input:
```csharp
public class C
{
    int _a;
    public int D;
    private const int K = 1;
    private static int _b;
    private readonly int _c;
}

public interface I
{
    static int Count;
    public const int Max = 1;

    void Run();

    public static void Create()
    {
    }
}

public interface J
{
    private void Helper()
    {
    }

    void Run();
}
```

Before (`main`): none of the four rules reports anything. `RH2004` reports `_a`.

After, A (recommended) — all four rules group a member without a modifier by the accessibility the language gives it: private in a class, struct, record, record struct, or union, and public in an interface:
```csharp
public class C
{
    int _a;
    public int {|RH7110:D|};
    private const int {|RH7102:K|} = 1;
    private static int {|RH7103:_b|};
    private readonly int {|RH7109:_c|};
}

public interface I
{
    static int Count;
    public const int {|RH7102:Max|} = 1;

    void Run();

    public static void {|RH7103:Create|}()
    {
    }
}

public interface J
{
    private void Helper()
    {
    }

    void {|RH7110:Run|}();
}
```
The RH7110 rule page loses its sentence about members without a modifier being ignored. RH7109 changes only in classes, because in interfaces it already works this way.

After, B — RH7103 only, as the issue's text asks: `_b` and `Create` are reported, and nothing else.

After, C — RH7102, RH7103, and RH7109, while RH7110 keeps ignoring members without a modifier as its rule page states: `K`, `_b`, `_c`, `Max`, and `Create` are reported, and neither `D` nor `J.Run` is.

Other side of the boundary: a member that states its modifier is grouped as today under every option. A `partial` method without a modifier counts as private under A and C, because the language makes it private.

Why A: the reason the issue gives applies to all four rules, and an ordering rule that groups `int _a;` apart from `private int _c;` asks for an order that C# does not see.

**2 · RH7103 Static elements must appear before instance elements / RH7110 Members must be ordered by accessibility — a static constructor**

A static constructor cannot carry an accessibility modifier. Touches RH7103-002, RH7103-003, and RH7110-001/-002.

Input:
```csharp
public class C
{
    public C()
    {
    }

    static C()
    {
    }
}
```
and its reverse:
```csharp
public class C
{
    static C()
    {
    }

    public C()
    {
    }
}
```

Before (`main`): neither rule reports either input.

After, A (recommended, and what the issue proposes) — RH7103 compares a static constructor with every instance constructor, whatever their accessibility, and RH7110 does not compare a static constructor with anything:
```csharp
public class C
{
    public C()
    {
    }

    static {|RH7103:C|}()
    {
    }
}
```
The reverse is not reported.

After, B — a static constructor counts as private for both rules: the first input is not reported, and the reverse is reported by RH7110:
```csharp
public class C
{
    static C()
    {
    }

    public {|RH7110:C|}()
    {
    }
}
```

After, C — as today: neither input is reported.

Why A: a type has at most one static constructor, and it runs before every instance constructor. B would flag the common `static C()` before `public C()` layout and push the static constructor between the public and the private instance constructors.

**3 · RH7103 Static elements must appear before instance elements / RH7110 Members must be ordered by accessibility — an explicit interface implementation**

An explicit interface implementation cannot carry an accessibility modifier. Touches RH7103-003 and RH7110-001.

Input:
```csharp
using System;

public class C : IDisposable
{
    void IDisposable.Dispose()
    {
    }

    public void Close()
    {
    }

    private static void Log()
    {
    }
}
```
and:
```csharp
using System;

public class C : IDisposable
{
    void IDisposable.Dispose()
    {
    }

    public static void Create()
    {
    }
}
```

Before (`main`): neither rule reports either input.

After, A (recommended) — an explicit interface implementation takes part in neither rule's comparison, as today: neither input is reported.

After, B — it counts as private:
```csharp
using System;

public class C : IDisposable
{
    void IDisposable.Dispose()
    {
    }

    public void {|RH7110:Close|}()
    {
    }

    private static void {|RH7103:Log|}()
    {
    }
}
```
The second input is not reported.

After, C — it counts as public: the first input is not reported, and in the second, `Create` is reported by RH7103 (`public static void {|RH7103:Create|}()`).

Why A: callers reach the member only through the interface, so neither "private" nor "public" describes it. Other specs already set it apart (SHARED-DOC-009, the casing groups), and B would flag the common layout that puts explicit implementations first.

## Internal choices

- Once Q1 is A or C, the grouping becomes one shared requirement that each rule references under `Uses`, rather than four restatements. I recommend a new shared spec `sdd/specs/shared/ordering-accessibility.md` (prefix `SHARED-ORDACC`), because `shared/ordering-move-safety.md` covers move safety, not grouping. The alternative is a new SHARED-ORDER requirement in `ordering-move-safety.md`.
- Destructors and operators without a modifier get no requirement. A type has at most one destructor, and an operator without `public` does not compile (CS0558), so no output changes for either.
- The issue proposes comparing the two helpers and deciding whether they can share one definition. That is an implementation question and is not in the spec.

## Follow-up candidates

_None._
