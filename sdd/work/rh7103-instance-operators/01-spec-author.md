Role: spec author
Commit: 6f000d2
Verdict: shape question

The issue's own question (A: every operator stays static; B: an operator without `static` is an instance member) decides whether the run changes RH7103-002 at all, and under B one more output question decides how far the change reaches: does it cover only the operators C# 14 lets you declare as instance members, or every operator that has no `static`? Both answers change what the rule reports, so I followed *Before the full draft*: this handover holds only the questions and their inputs. It has no spec diff, no change doc, and no rule-page edit. The full draft follows once both questions are answered.

The prompt carried no intended fix and no hoped-for verdict.

## Changed requirements

_None yet._ What the answers would change:

- A: RH7103-002 already says this. At most a clarification: an example that shows an instance compound-assignment operator is not compared. No change doc.
- B: RH7103-002 changes. The sentence "operators and conversion operators are always static" goes, and examples are added for a class, a struct, an interface, and an extension block (the extension case also touches RH7103-010's examples). A change doc in `sdd/changes/2026-12/`. RH7103-005 (the location is the operator token) and RH7103-006/008 (the fix and Fix All) stay as they are and now also apply to operators.
- Rule page `documentation/rules/RH7103.md`: no change under either answer. It does not mention operators, and under B "static members before instance members of the same kind" becomes true for operators without any exception.

## Examples for the tests

_None yet._ They come after the answers. The fixtures below are the seed.

## Examples checked

Fixtures are in `/tmp/rh7103/probe` (inputs) and `/tmp/rh7103/after` (the hand-written fix results under B). Commands run: `scripts/compile-fixture.sh` on both directories, and `scripts/apply-fix.sh --diagnostics-only RH7103 /tmp/rh7103/probe` on `main`'s code at 6f000d2.

- Today, all 11 inputs give `no-diagnostic` under LF and CRLF: 22 arms, 0 diagnostics.
- Every input compiles except `09-noncompiling.cs`, which fails with CS0558 "User-defined operator 'C.operator -(C, C)' must be declared static and public".
- Every B result in `/after` compiles except `09`, which fails with the same CS0558 error.
- The B results are written by hand from RH7103-006/008. They are not run, because nothing is built yet.

## Output questions

### 1 · RH7103 · Static elements must appear before instance elements — C# 14 instance operators

- Requirement IDs: RH7103-002, and RH7103-010 for extension blocks.
- Real output: not reported.
- Why it looks wrong: C# 14 compiles `public void operator +=(int x)` and `public void operator ++()` without `static`, so they are instance members. Today a `static` operator after one of them is not reported, while a static method after an instance method is.

Input:
```csharp
public class C
{
    public int V;

    public void operator +=(int x) { V += x; }

    public static C operator +(C a, int x) => a;
}
```

Before (`main`): not reported.

After, A: not reported (unchanged). Every operator counts as static.

After, B (recommended): `operator +` is reported, and the fix moves it in front of `operator +=`:
```csharp
public class C
{
    public int V;

    public static C operator {|RH7103:+|}(C a, int x) => a;

    public void operator +=(int x) { V += x; }
}
```

Why B: under C# 14, an operator without `static` really is an instance member, so it is ordered like every other instance member.

These further cases are all not reported today. Under A they stay not reported. Under B each is reported on the static operator's token, and the fix moves it in front of the first instance operator:

```csharp
public struct S
{
    public int V;

    public void operator ++() { V++; }

    public static S operator {|RH7103:+|}(S a, S b) => a;
}
```

```csharp
public static class E
{
    extension(C c)
    {
        public void operator +=(int x) { c.V += x; }

        public static C operator {|RH7103:+|}(C a, int x) => a;
    }
}
```

```csharp
public interface I<T>
    where T : I<T>
{
    void operator +=(int x);

    static abstract T operator {|RH7103:+|}(T a, int x);
}
```

```csharp
public class C : I<C>
{
    void I<C>.operator +=(int x)
    {
    }

    static C I<C>.operator {|RH7103:+|}(C a, int x) => a;
}
```

The fourth case is an explicit interface implementation, compared only with other explicit interface implementations.

`checked` variants work the same way. Fix All keeps the written order of the moved operators:

```csharp
public class C
{
    public int V;

    public void operator checked +=(int x) { V = checked(V + x); }

    public void operator +=(int x) { V += x; }

    public static C operator checked {|RH7103:+|}(C a, int x) => a;

    public static C operator {|RH7103:+|}(C a, int x) => a;
}
```

```csharp
public class C
{
    public int V;

    public static C operator checked +(C a, int x) => a;

    public static C operator +(C a, int x) => a;

    public void operator checked +=(int x) { V = checked(V + x); }

    public void operator +=(int x) { V += x; }
}
```

A static increment operator is in the same group as an instance compound-assignment operator, so under B the `++` below is reported:

```csharp
public class C
{
    public int V;

    public void operator +=(int x) { V += x; }

    public static C operator {|RH7103:++|}(C a) => a;
}
```

The other side of the boundary is unchanged under A and B, and none of these is reported:

- A static operator in front of the instance operator.
- An instance operator followed by a static method. It is another kind.
- An instance operator followed by a conversion operator. It is another kind.

```csharp
public class C
{
    public int V;

    public static C operator +(C a, int x) => a;

    public void operator +=(int x) { V += x; }

    public static C Create() => new C();

    public static implicit operator int(C c) => c.V;
}
```

### 2 · RH7103 · Static elements must appear before instance elements — an operator without `static` that C# requires to be static (only under B)

- Requirement IDs: RH7103-002.
- Real output: not reported.
- Why it is in question: B as the issue words it ("an operator without `static` is instance") also covers operators that C# only allows as `static`. Leaving `static` off such an operator does not compile (CS0558), but the analyzer still runs on that code while it is being edited. RH7110-005 specifies outcomes for CS0558 code too. The two readings of B give different output here.

Input (does not compile: CS0558 on `operator -`):
```csharp
public class C
{
    public C operator -(C a, C b) => a;

    public static C operator +(C a, C b) => a;
}
```

Before (`main`): not reported.

After, B1 (recommended): `static` alone decides, for every operator and conversion operator. `operator -` is an instance member, so `operator +` is reported and the fix moves it in front:
```csharp
public class C
{
    public static C operator {|RH7103:+|}(C a, C b) => a;

    public C operator -(C a, C b) => a;
}
```

After, B2: only compound-assignment operators (`+=`, `checked +=`, and every other one) and increment and decrement operators (`++`, `--`) without `static` count as instance. Every other operator, and every conversion operator, still counts as static. Not reported.

Why B1: a member is static exactly when it carries `static`, the same rule as for every other member kind. That needs no list of operator kinds, and a list could miss one that a later C# version allows as an instance member.

The B2 list of compound-assignment, increment, and decrement operators is complete for C# 14. It is the list of operators C# 14 accepts without `static`.

## Internal choices

- I stopped with `Verdict: shape question` instead of writing the full draft on the recommended answer. The alternative was a draft on B1 now, which would be thrown away or rewritten if the answer is A or B2.
- After the answers: RH7103-002 is changed, not retired and replaced, because its scope stays "which members are compared". No new requirement ID unless the answer is B2, which adds no new decision either. The alternative is a new requirement for operators.
- The rule page stays unchanged under every answer. The alternative is to add a sentence about operators, but the page names no member kind today.

## Follow-up candidates

_None._ The other callers of `OrderingDeclarationUtilities.IsStatic` were checked: the initializer and layout-field checks of the shared move guard. Operators have no initializer and no backing field, so changing how operators are classified leaves those guards' outcomes unchanged.
