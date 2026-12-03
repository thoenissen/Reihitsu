Role: spec author
Commit: 68b31ec
Verdict: shape question

No spec diff or change doc yet. The answer decides which rules the change covers and how far they reach, so the draft waits for it (`spec-author.md`, *Before the full draft*). My prompt carried no intended fix or suspected cause.

## Changed requirements

_None yet._ What the answer would change:

- A for question 1 or 2: a new requirement in `sdd/specs/analyzer/RH7103.md` and/or `RH7110.md` ("the members of an extension block are compared among themselves"), a clarification of SHARED-ORDACC-002 (members in an extension block default to `private`), and a change doc under `sdd/changes/2026-12/`. SHARED-ORDACC-005 stays as written: the block itself is not compared with the members around it.
- B for both: no spec change. The run's result is the decision, recorded in a change doc or as a non-goal in RH7103/RH7110.

## Examples for the tests

_None yet._

## Examples checked

Fixtures are in `/tmp/ebmo/`, outside the repository. Each was run with `scripts/compile-fixture.sh` and, where the rule has a fix, `scripts/apply-fix.sh` (LF and CRLF).

- Question input `rh7103/01-issue.cs`: compiles. `apply-fix.sh RH7103`: no-diagnostic.
- Same members in a class, `rh7103/02-class.cs`: compiles. `apply-fix.sh RH7103`: fixed in 1 iteration. `Zero` moves in front of `Twice`, separated by a blank line. That is the layout option A predicts in the block.
- Option A's fixed outputs, `after/01-issue-fixed.cs` and `after/05-default-acc-fixed.cs`: both compile, and `apply-fix.sh RH7103` gives no-diagnostic on them.
- `rh7103/03-two-blocks.cs`, `04-property.cs`, `05-default-acc.cs`, `boundary/01-class-and-block.cs`, `boundary/02-class-and-block-access.cs`: all compile. `apply-fix.sh RH7103`: no-diagnostic on each.
- RH7110 has no code-fix provider, so `apply-fix.sh RH7110` cannot run ("no code fix provider declares 'RH7110' as fixable"). For `rh7110/01..04` and `boundary/02`, "not reported" on `main` comes from the code, not from a run. `RH7110MembersMustBeOrderedByAccessibilityAnalyzer` registers only class, struct, interface, record, record struct, and union. In the containing class it gives the extension block no accessibility group (`OrderingDeclarationUtilities`, SHARED-ORDACC-005). All four fixtures compile.
- Default accessibility in an extension block, `defacc/01.cs`: calling `3.Twice()` from another class, where `Twice` has no modifier, gives CS1061 (no accessible extension). So C# makes such a member `private`.
- Rules the issue names that cannot be in question:
  - RH7102 and RH7109 compare fields. A field or `const` in an extension block is CS9282 "This member is not allowed in an extension block" (`invalid/01-field.cs`).
  - RH7104 needs a `partial` type declaration. `public partial extension(int value)` is CS0267 and CS0106 (`invalid/02-modifier-on-block.cs`).
  - RH7105 and RH7106 already report and fix members inside an extension block on `main`. Their registration (`ModifierOrderingUtilities.CheckedDeclarationKinds`) is by member kind. `apply-fix.sh RH7105` on `rh7105/01.cs`: `static public int Zero()` becomes `public static int Zero()`. `apply-fix.sh RH7106` on `rh7106/01.cs`: `internal protected` becomes `protected internal`, in code that does not compile anyway (CS9302: protected member in an extension block).

## Output questions

Questions 1 and 2 are the shape. Question 3 is the boundary that matters if either one is answered A. The complete list of rules in question is RH7103 and RH7110. The other five rules the issue names cannot report anything new in compiling code (see *Internal choices*).

**1 · RH7103 · Static elements must appear before instance elements — members of an extension block**

Input:
```csharp
public static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;

        public static int Zero() => 0;
    }
}
```

Before (`main`): not reported.

After, A (recommended): `Zero` is reported, as in a class, and the fix moves it:
```csharp
public static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;

        public static int {|RH7103:Zero|}() => 0;
    }
}
```
gives, after the fix:
```csharp
public static class E
{
    extension(int value)
    {
        public static int Zero() => 0;

        public int Twice() => value * 2;
    }
}
```
Under A, a member with no accessibility modifier counts as `private`, as C# makes it. Input `int Twice() => value * 2;` followed by `private static int Zero() => 0;` reports `Zero`, and the fix gives:
```csharp
public static class E
{
    extension(int value)
    {
        private static int Zero() => 0;

        int Twice() => value * 2;
    }
}
```
Members of different accessibility are not compared, as in a class: `private int Twice()` followed by `public static int Zero()` is not reported.

After, B: not reported (unchanged).

Why A: a reader sees an extension block's static members (`int.Zero()`) and instance members (`3.Twice()`) exactly as a type's. RH7105 and RH7106 already check the same members.

**2 · RH7110 · Members must be ordered by accessibility — members of an extension block**

Input:
```csharp
public static class E
{
    extension(int value)
    {
        private int Twice() => value * 2;

        public int Thrice() => value * 3;
    }
}
```

Before (`main`): not reported.

After, A (recommended): `Thrice` is reported, as in a class. There is no fix.
```csharp
public static class E
{
    extension(int value)
    {
        private int Twice() => value * 2;

        public int {|RH7110:Thrice|}() => value * 3;
    }
}
```
Under A, `int Twice() => value * 2;` with no modifier counts as `private`, so `Thrice` is reported for that input as well.

After, B: not reported (unchanged).

Why A: the accessibility order a class follows reads the same way inside an extension block.

**3 · RH7103 and RH7110 (if 1 or 2 is A) — which members of an extension block are compared**

Input:
```csharp
public static class E
{
    private static int Seed() => 1;

    extension(int value)
    {
        public int Twice() => value * 2;
    }

    extension(int)
    {
        public static int Zero() => 0;
    }
}
```

Before (`main`): not reported.

After, A (recommended): not reported. A block's members are compared only with members of the same block. They are not compared with another block's members, even one with the same receiver type, and not with the class's own members (`Seed`). Only the example in question 1 or 2, inside one block, is reported.

After, B: the blocks of one class are compared as one list. `Zero` is reported by RH7103 because an instance member of another block comes before it. RH7103's fix offers nothing here: a member cannot be moved between blocks, since the receiver would change.
```csharp
public static class E
{
    private static int Seed() => 1;

    extension(int value)
    {
        public int Twice() => value * 2;
    }

    extension(int)
    {
        public static int {|RH7103:Zero|}() => 0;
    }
}
```

Why A: each block is its own declaration with its own receiver. The rules already check each type declaration, and each part of a partial type, on its own. A report across blocks could not be fixed.

## Internal choices

- Drop RH7102, RH7104, RH7105, RH7106, and RH7109 from the run's scope. Recommended, because nothing visible changes for compiling code:
  - RH7102 and RH7109 would need fields, which an extension block cannot hold (CS9282).
  - RH7104 would need a `partial` block, which C# rejects (CS0267).
  - RH7105 and RH7106 already report and fix members inside a block on `main` (runs above).
  - The issue is `agent-filed`. For these five rules its premise was "read from code and not run", and it does not hold. The alternative, registering the block kind in those rules too, would add code that is reached only in code that does not compile.
- If the answer is A: SHARED-ORDACC-002 gets the extension block as a third containing kind (default `private`). The alternative is a requirement in each rule's spec. ORDACC-002 already owns default accessibility for every containing kind.

## Follow-up candidates

_None._
