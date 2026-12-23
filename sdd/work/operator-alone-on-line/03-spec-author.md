Role: spec author
Commit: ee3abd4
Verdict: change doc written

This amends the draft of handover 01 with the maintainer's answers (A for all four) and decisions 2 and 3. No statement of the draft contradicts an answer.

Files: `sdd/changes/2026-12/operator-alone-on-line.md`, `sdd/specs/analyzer/RH5302.md`, `sdd/specs/analyzer/RH5308.md`, `sdd/specs/formatter/line-breaks-lists-expressions.md`. The rule pages stay as drafted (answer 4).

## Changed requirements

This amendment:

- RH5302-004 — The fix lays out the whole chain — clarified: in a `for` header and in a tuple, the chain is written on one line (answer 1); example added; FMT-BREAK-099 and FMT-BREAK-100 added to `Uses`. RH5308-007's examples already show this for conditionals
- RH5302-006 — An operator without its right operand on its line is reported — example `/* note */ && b`, not reported, added (answer 3)
- RH5308-008 — An operator without its branch on its line is reported — example `/* note */ ? 1`, not reported, added (answer 3)
- FMT-BREAK-017 — Binary operators start the continuation line — `Why:` points at RH5302-001, RH5302-002, and RH5302-006 instead of listing what they report; the three added to `Uses` (decision 2)
- Change doc — `Status: Accepted`; the four answers under `Decisions`, the base case with P11 and the maintainer's answer as its source; withheld fixes stated by their cause; the one-line result in a `for` header and a tuple shown (decision 3)

Unchanged since the draft: RH5302-003, RH5308-003 (clarified), RH5308-004 (example added), FMT-BREAK-018 (`Why:` only).

## Examples for the tests

From the specs; the markup in the blocks is the expected diagnostic:

- RH5302-006, first block: `x`, `y`, `z` reported; `v` (`/* note */ && b`) and `w` (operand over several lines) not reported
- RH5302-006, second block: `x` (`&& // note`) reported without a fix; `y` (`&& /* note */ b`) not reported
- RH5302-004, second pair (a chain of two lone operators) and third pair (`for` header with `&&`, tuple with `||`)
- RH5302-003: one diagnostic for a lone operator that is also outside its column
- RH5302-005: withheld fix, for the shapes below as well
- RH5308-008, first block: `x`, `y`, `z`, `w` reported; `u` (`/* note */ ? 1`) and `v` (parenthesized branch over several lines) not reported
- RH5308-008, second block: `x` (`? // note`) reported without a fix; `y` (`? /* note */ 1`) not reported
- RH5308-004, second pair (lone `?` and lone `:` in one conditional; only the `?` is reported, RH5308-003)
- FMT-BREAK-017, first pair, `y` (a lone `+` with a blank line behind it)

The inputs of the issue are `x` of the first RH5302-006 block and `x` of the first RH5308-008 block.

Further cases without a spec example:

A directive, disabled text, and a comment on a line of its own behind a lone operator — reported, no fix (RH5302-006 with RH5302-005, RH5308-008 with RH5308-005):

```csharp
class C
{
    bool M(bool a, bool b, bool c)
    {
        var x = a
                {|RH5302:|||}
#if X
                b;
#else
                c;
#endif
        return x;
    }
}
```

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                {|RH5302:&&|}
#pragma warning disable CS0168
                b;
        return x;
    }
}
```

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                {|RH5302:&&|}
                // note
                b;
        return x;
    }
}
```

```csharp
class C
{
    int M(bool a)
    {
        var x = a
                    {|RH5308:?|}
#if X
                    1
#else
                    3
#endif
                    : 2;
        return x;
    }
}
```

A lone `:` in front of a nested conditional (RH5308-008, RH5308-004), before and after:

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a
                    ? 1
                    {|RH5308::|}
                    b
                        ? 2
                        : 3;
        return x;
    }
}
```

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a
                    ? 1
                    : b
                        ? 2
                        : 3;
        return x;
    }
}
```

A lone `:` in front of a conditional in parentheses, before and after:

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a
                    ? 1
                    {|RH5308::|}
                    (b
                         ? 2
                         : 3);
        return x;
    }
}
```

```csharp
class C
{
    int M(bool a, bool b)
    {
        var x = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        return x;
    }
}
```

A lone operator of a conditional in a `for` header and in a tuple (RH5308-004), before and after; both are reported:

```csharp
class C
{
    void M(bool a, int b)
    {
        for (var i = a
                         {|RH5308:?|}
                         1
                         : 2; i < b; i++)
        {
        }

        var x = (a
                     ? 1
                     {|RH5308::|}
                     2, 1);
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        for (var i = a ? 1 : 2; i < b; i++)
        {
        }

        var x = (a ? 1 : 2, 1);
    }
}
```

A parenthesized branch with a lone `?` in a tuple — reported, no fix (RH5308-007):

```csharp
class C
{
    void M(bool a, bool b)
    {
        var x = (a
                     ? 1
                     : (b
                            {|RH5308:?|}
                            2
                            : 3), 1);
    }
}
```

## Examples checked

The analyzers do not report a lone operator in its column yet, so each fix result below was checked with the operator one column further right, which today's analyzers report. The reported positions of the added inputs therefore follow from the requirement and were not observed.

- RH5302-004 third pair and the change doc's RH5302 `for`/tuple entry: `apply-fix.sh RH5302` — result matches, LF and CRLF; compiles.
- The change doc's RH5308 `for`/tuple entry: `apply-fix.sh RH5308` — result matches, LF and CRLF; compiles.
- The unshifted inputs of both entries: `apply-fix.sh --diagnostics-only` reports nothing, the "before" the change doc states.
- `/* note */ && b` and `/* note */ ? b`: `apply-fix.sh --diagnostics-only` reports nothing; compiles.
- Further cases above: `apply-fix.sh` — `no-fix-offered` for the directive, disabled text, comment line, and tuple branch cases, results as shown for the two nested ones, LF and CRLF; all compile.
- RH5302-004, RH5302-006, RH5308-008, every block: `compile-fixture.sh` — all compile. Handover 01 checked their unchanged parts on a prototype.
- FMT-BREAK-017, first pair: example not touched here. Parsed only, as handover 01 found: CS0103 for `a`, `b`, `c`, `d`.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered` for RH5302-006 and RH5308-008, which the test implementer's tagged tests resolve.

## Output questions

_None._

## Internal choices

- RH5302-004 states the one-line result itself. Alternative: leave it to "as the formatter formats it in place", which the sentence behind it, "every operator of the chain starts its continuation line", contradicted for a `for` header.

## Follow-up candidates

_None._

## Architecture findings

_None._
