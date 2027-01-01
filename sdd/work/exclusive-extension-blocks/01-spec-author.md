Role: spec author
Commit: 56fb2a9987abac5237b4793946866a4297c91897
Verdict: shape question

No spec, change doc, or ledger line is written yet. The answers below decide the shape of the requirements (which members, which location, per part or per type).

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Inputs are fixture files outside the repository. Every rule ID the analyzers declare (372) was run with `--diagnostics-only` of the apply-fix runner, LF and CRLF; every run ended with its summary line, none with an analyzer failure. `scripts/compile-fixture.sh` reported every input and the corrected file below as `compiles`.

- Question 1 input: no rule reports the mix. The rules that do report something concern other subjects: documentation (RH8###), regions (RH7305, RH7305A), file name (RH4001), the empty one-line class form (RH5412), the line break at the file's end (RH5603).
- Member-kind table: a fixture with one member of each row, run the same way. **The issue's premise "no diagnostic for any of the three members" holds for the field, the classic extension method, and a nested `static` class, but not for nested types in general:** RH2101, RH2104 to RH2108, and RH2110 already report every nested type except a `static` class.
- The table's member kinds are complete: a static class cannot declare an instance constructor, a finalizer, an indexer, or an operator, and an extension block needs a top-level, non-generic, static class (CS9283). A fixture with the four forbidden kinds fails to compile.
- A block cannot hold a constant, a field, or a nested type (same fixture), so these have to move to another type. A method can move into the block; the fixture shows it for a private helper.

The corrected form of the question 1 input under option A, which compiles (`Limits` belongs in a file of its own, RH7002):

```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsShort => value.Length < Limits.Short;

        public string Trimmed()
        {
            return Cut(value.Trim());
        }

        private static string Cut(string text)
        {
            return text.Substring(0, Limits.Short);
        }
    }
}

internal static class Limits
{
    internal const int Short = 10;
}
```

## Output questions

All five are about one new rule. `RH####` stands for its number, which the lead gets from the coordinator. The issue's comments carry the agent footer, so their "option A" is a proposal and question 1 puts it to the maintainer. Option 1D makes questions 2 to 5 void.

**1 · RH#### (new) · Types with extension blocks should not contain other members — which members are reported**

Input:
```csharp
public static class Extensions
{
    private const int Limit = 10;

    extension(string value)
    {
        public bool IsShort => value.Length < Limit;
    }

    public static string Trimmed(this string value)
    {
        return Cut(value.Trim());
    }

    private static string Cut(string value)
    {
        return value.Substring(0, Limit);
    }

    private static class Helper
    {
    }
}
```

Before (`main`): the mix is not reported.

After, A (recommended): every member that is not an extension block, private ones included. No code fix.
```csharp
public static class Extensions
{
    private const int {|RH####:Limit|} = 10;

    extension(string value)
    {
        public bool IsShort => value.Length < Limit;
    }

    public static string {|RH####:Trimmed|}(this string value)
    {
        return Cut(value.Trim());
    }

    private static string {|RH####:Cut|}(string value)
    {
        return value.Substring(0, Limit);
    }

    private static class {|RH####:Helper|}
    {
    }
}
```

After, B: every member except private ones, which may support the blocks. No code fix. Only this is reported:
```csharp
    public static string {|RH####:Trimmed|}(this string value)
```

After, C: only classic extension methods (`this` parameter), private ones included; everything else may stand next to a block. No code fix. For this input the result is the same as B; the table shows where they differ.

After, D: no new rule; nothing is reported.

The table lists every kind of member a class with extension blocks can declare; it is complete:

| Member next to an extension block | Before (`main`) | A | B | C |
|---|---|---|---|---|
| Constant or field, private | not reported | reported | not reported | not reported |
| Constant or field, not private | not reported | reported | reported | not reported |
| Static constructor | not reported | reported | not reported | not reported |
| Property or event, private | not reported | reported | not reported | not reported |
| Property or event, not private | not reported | reported | reported | not reported |
| Classic extension method, private | not reported | reported | not reported | reported |
| Classic extension method, not private | not reported | reported | reported | reported |
| Ordinary static method, private | not reported | reported | not reported | not reported |
| Ordinary static method, not private | not reported | reported | reported | not reported |
| Nested `static` class, private | not reported | reported | not reported | not reported |
| Nested `static` class, not private | not reported | reported | reported | not reported |
| Any other nested type (question 2) | reported by its nested-type rule | see question 2 | private: that rule only; otherwise see question 2 | that rule only |
| Another extension block | not reported | not reported | not reported | not reported |

The boundary on the side of the type:

```csharp
public static class ClassicOnly
{
    private const int Limit = 10;

    public static bool IsShort(this string value)
    {
        return value.Length < Limit;
    }
}
```
is not reported under any option, because it holds no extension block.

```csharp
public static class EmptyBlock
{
    extension(string value)
    {
    }

    private const int {|RH####:Limit|} = 10;
}
```
is reported under A: an empty block counts as an extension block.

Why A: it is the exclusivity the issue asks for, and it needs no exception. Its cost: a constant, a field, or a nested type cannot stand inside a block, so a private one used by a block has to move to another type and become at least `internal`.

**2 · RH#### (new) · A nested type that another rule already reports**

Arises under 1A, and under 1B for a nested type that is not private.

Input:
```csharp
public static class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }

    internal enum Mode
    {
        None
    }
}
```

Before (`main`): `Mode` is reported by RH2107 · Nested enums should not be used.

After, A (recommended): `Mode` is reported twice, by RH2107 and by the new rule.

After, B: `Mode` is reported by RH2107 only; the new rule leaves out every nested type that a nested-type rule reports. A nested `static` class, which none of them reports, is still reported by the new rule.

The list of nested types this covers is complete: class that is not `static` (RH2101), struct (RH2104), interface (RH2105), record (RH2106), enum (RH2107), delegate (RH2108), union (RH2110).

Why A: a project that turns RH2107 off to allow nested enums still learns that this class is not exclusive; moving the type clears both diagnostics.

**3 · RH#### (new) · Where the diagnostic stands**

Input:
```csharp
public static class Extensions
{
    private static int _first, _second;

    extension(string value)
    {
        public int Total => value.Length + _first + _second;
    }

    public static string Trimmed(this string value)
    {
        return value.Trim();
    }
}
```

Before (`main`): the mix is not reported.

After, A (recommended): one diagnostic per member declaration, on its name; a field declaration with several names once, on the first. A static constructor is marked at its name too.
```csharp
public static class Extensions
{
    private static int {|RH####:_first|}, _second;

    extension(string value)
    {
        public int Total => value.Length + _first + _second;
    }

    public static string {|RH####:Trimmed|}(this string value)
    {
        return value.Trim();
    }
}
```

After, B: one diagnostic for the whole class, on its name, however many members stand next to the blocks.
```csharp
public static class {|RH####:Extensions|}
{
    private static int _first, _second;

    extension(string value)
    {
        public int Total => value.Length + _first + _second;
    }

    public static string Trimmed(this string value)
    {
        return value.Trim();
    }
}
```

Why A: the mark stands on what has to move, and one member can be suppressed on its own.

**4 · RH#### (new) · Extension blocks and other members in different parts of a partial class**

Input:
```csharp
public static partial class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }
}

public static partial class Extensions
{
    public static string Trimmed(this string value)
    {
        return value.Trim();
    }
}
```

Before (`main`): the mix is not reported.

After, A (recommended): the class is judged as a whole, over all its parts and files, so `Trimmed` is reported.
```csharp
public static partial class Extensions
{
    extension(string value)
    {
        public bool IsEmptyText => value.Length == 0;
    }
}

public static partial class Extensions
{
    public static string {|RH####:Trimmed|}(this string value)
    {
        return value.Trim();
    }
}
```

After, B: each part is judged on its own, so nothing is reported here; if `Trimmed` stood in the first part, it would be reported.

Why A: the parts are one class, so splitting a file should not clear the diagnostic.

**5 · RH#### (new) · Title and message**

Input: any member reported under question 1.

Before (`main`): no such diagnostic.

After, A (recommended): `Types with extension blocks should not contain other members.`

After, B: `A type that holds extension blocks holds only extension blocks.`

In both, the rule is in the Design category, a warning, and on by default, like the other design rules.

Why A: it is worded like the neighbouring rules ("Nested classes should not be used.") and says what is wrong with the marked member.

## Internal choices

- A change doc is required: a rule is added. It follows with the full draft, on the answers.
- Question 4 is asked although SHARED-DIAG-009 points to A (a verdict must not depend on which part of a `partial` type holds a declaration it relates to). SHARED-DIAG-004 leaves verdicts on "the members that one part of a type holds" open, so the two do not clearly decide the case. The alternative is to record it as decided by SHARED-DIAG-009.
- A field or event declaration with several declarators is reported once, on its first declarator, because the verdict is about the declaration as a whole (SHARED-DIAG-006). The alternative is one diagnostic per declarator. It is shown in question 3, option A.
- No code fix: moving a member to another type changes the name its users write and can need a wider accessibility, and the destination type is the author's choice (`sdd/policy.md`, *Code-fix coverage*). Every option shows it.
- The issue's alternative of an ordering rule (blocks first or last) is not offered as an option: it answers a different request than exclusivity.

## Follow-up candidates

_None._
