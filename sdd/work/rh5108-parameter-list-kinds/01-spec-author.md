Role: spec author
Commit: 2a09873 (production code equals `main` at dedcf313)
Verdict: change doc written

One change doc covers both issues: `sdd/changes/2026-12/rh5108-parameter-list-kinds.md` (`Draft`). The spec, the rule page, and the change doc are written on option A of every output question below. No answer exists yet, so options B and C would change them.

No shape question was handed over. The two issues together name every list kind but the interface, and output question 5 asks about that one.

## thoenissen/Reihitsu#1158

### Changed requirements

- RH5108-001 — A first parameter below the opening parenthesis is reported — changed: every parameter list in parentheses, instead of a list of owners.
- RH5108-003 — The fix lays out the parameter list — clarified: an example for the new lists; the normative text is unchanged.
- RH5108 non-goals: the parameter of a simple lambda, and the code behind the closing parenthesis.
- `documentation/rules/RH5108.md`: *Description* and *Why is this a problem?*.
- The diagnostic message, the title, and the code-fix title are unchanged.

### Examples for the tests

- RH5108-001: the four new examples (reported lists; first parameter on the opening line and simple lambda, not reported; comment or directive in the gap, not reported; interface).
- RH5108-003: the new example "the lists of a primary constructor, an extension block, an anonymous method, and a parenthesized lambda".

### Examples checked

Every new example was extracted from the two documents, with the markup removed, into fixtures outside the repository. All runs used LF and CRLF.

- `scripts/compile-fixture.sh`: every new example compiles, except the interface's (RH5108-001, change doc entry 4), which is parsed only: `error CS9122: Unexpected parameter list.` It is meant not to compile. The one other error is the existing RH5108-005 example, which holds a syntax error on purpose.
- `scripts/apply-fix.sh --diagnostics-only RH5108`: none of the new lists is reported today; the other examples of the spec are reported as before.
- Outputs of the fix (RH5108-003, change doc entries 1 to 4): the RH5108 fix cannot run on these lists yet. The closing parenthesis was put on a line of its own, and `scripts/apply-fix.sh RH5106` was run, whose fix lays out the same list the same way (RH5106-003). Its result equals each "after" block exactly.
- `scripts/format.sh`: writes the same parameter lists. It also changes code outside the list (a block body, an empty body), which the fix keeps.
- `scripts/test.sh --project architecture`: 367 passed.

Not established by a run: that the RH5108 fix itself gives these results. It calls the same layout helper with the same parts as the RH5106 fix.

### Output questions

The first question of the shared change doc is under thoenissen/Reihitsu#1843. The kinds this issue adds are 2 to 4; 5 and 6 belong to both issues.

**2 · RH5108 · Parameter list must follow declaration — parenthesized lambdas and anonymous methods**

Input:
```csharp
Func<int, int> f = (
    int x) => x;
Func<int, int, int> g = delegate (
    int a, int b) { return a + b; };
```

Before (`main`): neither list is reported.

After, A (recommended): both are reported.
```csharp
Func<int, int> f = (
    {|RH5108:int|} x) => x;
Func<int, int, int> g = delegate (
    {|RH5108:int|} a, int b) { return a + b; };
```
The fix gives
```csharp
Func<int, int> f = (int x) => x;
Func<int, int, int> g = delegate (int a, int b) { return a + b; };
```

After, B: only the anonymous method is reported and fixed as in A; the lambda is not reported, as RH5105 does not report a lambda's opening parenthesis.

After, C: neither is reported (unchanged).

Under every option, these stay unreported:
```csharp
Func<int, int> h =
    x => x;
Func<int, int> k = ( // c
    int x) => x;
```

Why A: no other rule reports these lists, and the first parameter has an opening parenthesis to stand behind in both.

**3 · RH5108 · Parameter list must follow declaration — code behind a lambda's list**

This is for information, not a question: RH5108-003, unchanged, limits the fix to the list, and the RH5106 fix does the same today. A lambda expression that continues on a further line keeps that line's column:
```csharp
Func<int, int, int> h = (
    int a,
    int b) => a
              + b;
```
becomes
```csharp
Func<int, int, int> h = (int a,
                         int b) => a
              + b;
```

**4 · RH5108 · Parameter list must follow declaration — extension blocks**

Input:
```csharp
static class E
{
    extension(
        int value)
    {
        public int Twice() => value * 2;
    }
}
```

Before (`main`): not reported.

After, A (recommended): reported on `int`; the fix gives
```csharp
static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;
    }
}
```

After, B: not reported (unchanged).

Why A: RH5105, RH5106, RH5107, and RH5109 already check this list.

**5 · RH5108 · Parameter list must follow declaration — interfaces**

Input, which parses but does not compile (CS9122):
```csharp
interface I(
    int a)
{
}
```

Before (`main`): not reported.

After, A (recommended): reported on `int`; the fix gives
```csharp
interface I(int a)
{
}
```

After, B: not reported (unchanged).

Why A: RH5105, RH5106, RH5107, and RH5109 report such a list today (run on an interface), so RH5108 would be the only one of the five to leave it out.

**6 · Rule page `documentation/rules/RH5108.md`**

Before, *Description*: "The parameter list must begin on the same line as the declaration, immediately following the opening parenthesis. This applies to methods, constructors, local functions, operators, conversion operators, delegate declarations, record (and record struct) primary constructors, and the case-type lists of unions."

Before, *Why is this a problem?*: "Starting the parameter list on the next line separates the declaration from its parameters and makes the signature harder to read at a glance."

After, A (recommended), *Description*: "The first parameter of a parameter list must be on the same line as the opening parenthesis. This applies to methods, constructors, local functions, operators, conversion operators, delegate declarations, the primary constructors of classes, structs, records, and record structs, the case-type lists of unions, extension blocks, anonymous methods, and parenthesized lambdas."

After, A, *Why is this a problem?*: "Starting the parameter list on the next line separates the parameters from the declaration or lambda they belong to and makes the signature harder to read at a glance."

After, B: only the list of kinds in the *Description* grows; both first sentences stay as they are.

Why A: a lambda is no declaration, so today's sentences do not fit it. The page does not name interfaces, whose list does not compile.

### Internal choices

- RH5108-001 is stated by its cause, a parameter list in parentheses. The alternative is to extend the list of owners. The `ParameterListSyntax` owners in Roslyn 5.13 that can hold a parameter are all named; a finalizer with a parameter is a syntax error (`apply-fix.sh`: `parse-error`).
- No separate requirement per list kind: it is one decision with one reason.
- The message "Parameter list must follow declaration" stays, although a lambda is no declaration. No issue asks for a new text.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1843

### Changed requirements

The same as for thoenissen/Reihitsu#1158: RH5108-001 covers the class and struct primary constructors.

### Examples for the tests

- RH5108-001 and RH5108-003: `class P` and `struct S` in the examples named above.

### Examples checked

`class P` and `struct S` were part of the runs above: they compile, are not reported today, and the "after" blocks equal the RH5106 fix's result.

### Output questions

**1 · RH5108 · Parameter list must follow declaration — class and struct primary constructors**

Input:
```csharp
class P(
    int a)
{
    public int A => a;
}

struct S(
    int a, int b,
    int c)
{
    public int A => a + b + c;
}
```

Before (`main`): RH5108 reports neither list. (RH5109 reports the list of `S`, because `int a` and `int b` share a line.)

After, A (recommended): both are reported on their first `int`; the fix gives
```csharp
class P(int a)
{
    public int A => a;
}

struct S(int a,
         int b,
         int c)
{
    public int A => a + b + c;
}
```

After, B: not reported (unchanged).

Under both options, a list whose first parameter a comment keeps off the opening line stays unreported:
```csharp
class Q( // c
    int a)
{
    public int A => a;
}
```

Why A: it is the same construct as a record's parameter list, which RH5108 reports today.

### Internal choices

- One change doc for both issues, because this issue's lists are one of the kinds of thoenissen/Reihitsu#1158.

### Follow-up candidates

_None._

## Whole run

- The spec has no new requirement ID, so `sdd/specs/requirement-ids.txt` and `sdd/specs/README.md` are unchanged.
- A search of `src/` found no list of the new kinds wrapped behind its opening parenthesis.
- The issue comment that `00-lead.md` calls a proposal was not used as an answer.
