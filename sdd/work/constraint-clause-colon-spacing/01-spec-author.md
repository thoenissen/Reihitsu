Role: spec author
Commit: a5043102013b3ae8520d4bdeb2b8077216aa943f
Verdict: change doc written

The change doc is `sdd/changes/2027-01/constraint-clause-colon-spacing.md`, the new spec `sdd/specs/analyzer/RH6028.md`, and the page `documentation/rules/RH6028.md`. RH6028 is the next free number on `main`; the coordinator's number may replace it.

No shape question was raised: P11 and the RH6021 non-goal already decide that the constraint colon gets a rule of its own, and the non-goals of RH6021 and RH6024 exclude the other colons.

## Changed requirements

- RH6028-001 — A constraint-clause colon without exactly one space on a side is reported — added
- RH6028-002 — One space on a side, a line break, or a comment is not reported — added
- RH6028-003 — One diagnostic per colon — added
- RH6028-004 — The fix puts one space on each reported side — added
- RH6028-005 — A comment or directive on a side the fix does not change keeps the fix — added

Wording only, in non-goals: RH6021, RH5602, RH6025, SHARED comment-spacing. Also updated: `sdd/specs/README.md`, `requirement-ids.txt`, and the row in the package `README.MD`.

Left to the implementer: the resource entries, `Reihitsu.sln`, `.editorconfig`, and the rule list in `RuleSeverityTests`.

## Examples for the tests

RH6028-001, RH6028-002, RH6028-004, RH6028-005; RH6028-003 points at RH6028-001. The form feed and the no-break space of RH6028-001 are stated in prose only.

## Examples checked

The rule does not exist yet. The fixtures ran against a throwaway clone outside the repository in which the RH6021 analyzer also visits the constraint clause, so "prototype" below is `scripts/apply-fix.sh RH6021 <dir>` there. Every input, and the outputs of RH6028-004 and RH6028-005, also ran through `scripts/compile-fixture.sh`: all compile, with the default language version.

- RH6028-001, both declaration blocks — prototype: every marked colon is corrected, LF and CRLF, no other line changes. `scripts/format.sh` twice: one space on both sides of every colon, the second run changes nothing, no diagnostic left. I did not check the exact spans one by one; the tests do.
- RH6028-001, tab — prototype: reported, no fix offered.
- RH6028-001, form feed and no-break space — not run; taken over from RH6021-001.
- RH6028-002 — prototype: no constraint clause changes; only `class I<T>:B` does, which is RH6021's own colon.
- RH6028-004 — prototype: the diff is the example's output. `scripts/format.sh` also gives ` : ` for each, and additionally moves and joins the clauses.
- RH6028-004, tab — prototype: no fix with the tab; with spaces in its place, the fix gives the example's output.
- RH6028-005 — prototype: the diff is the example's output.
- Change doc, `where T:class // note` — prototype: no fix offered. Its fixture also held `where T:/* c */ class`, likewise without a fix.
- Rule page — prototype: violation gives the correction.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, each only because the rule and its tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`. After that run I changed only one non-goal's wording, one link text in the change doc, and the byte-order mark of the page.

## Output questions

**1 · RH6028 (new rule) · Generic type constraint colons must be spaced correctly — which gaps are reported**

Input:
```csharp
class C<TKey, TValue>
    where TKey:notnull
    where TValue  :  class
{
}

class D<T>
    where T
        :class
{
}
```

Before (`main`): not reported, no fix offered.

After, A (recommended): all three colons are reported, and the fix writes
```csharp
class C<TKey, TValue>
    where TKey : notnull
    where TValue : class
{
}

class D<T>
    where T
        : class
{
}
```

After, B: only a missing space is reported, the colons of `TKey` and of `class D`; `where TValue  :  class` stays as written.

After, C: no new rule; nothing is reported.

Why A: it is what RH6021 does for the colon of a base list, and exactly what the formatter writes for the gap.

**2 · RH6028 (new rule) · Generic type constraint colons must be spaced correctly — a comment or directive on one side**

Input:
```csharp
class C<T>
    where T
        /* c */
        :class
{
}

class D<T>
    where T
#pragma warning disable CS0618
        :class
{
}

class E<T>
    where T :/* c */ class
{
}
```

Before (`main`): not reported, no fix offered.

After, A (recommended): the colons of `C` and `D` are reported, because the gap behind them has no space and holds no comment; `E` is not reported. The fix writes
```csharp
class C<T>
    where T
        /* c */
        : class
{
}

class D<T>
    where T
#pragma warning disable CS0618
        : class
{
}

class E<T>
    where T :/* c */ class
{
}
```

After, B: none of the three is reported; a comment or directive on either side silences the colon.

Why A: the other spacing rules judge each side of their token on its own, and the fix touches neither the comment nor the directive.

**3 · RH6028 (new rule) · the texts and the page**

| Text | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| Title and message | none | Generic type constraint colons must be spaced correctly | Constraint clause colons must be spaced correctly |
| Code-fix title | none | Fix generic type constraint colon spacing | Fix constraint clause colon spacing |
| Page, Description | none | The colon `:` of a generic constraint clause (`where T : class`) must carry one space in front of it and one space behind it where the neighbouring code is on the same line. | the same |
| Page, Why is this a problem? | none | A colon written tight against the tokens on either side fuses the type parameter with its constraint, and a wider gap pulls the two apart. Either way, the constraint is harder to pick out of the clause. | the same |
| Page, How to fix it | none | Put a single space before and after the colon. The code fix applies this change automatically. | the same |

The rows are complete, apart from the example on the page:
```csharp
internal class TestClass<T>
    where T:class
{
    void Method<TItem>()
        where TItem: new()
    {
    }
}
```
```csharp
internal class TestClass<T>
    where T : class
{
    void Method<TItem>()
        where TItem : new()
    {
    }
}
```

Why A: it uses the words of RH5110, "Generic type constraints should be on their own line with proper indentation".

## Internal choices

- The fix writes the gaps itself instead of delegating to the formatter, as the issue proposes. Alternative: format the clause, which would also move it to its own line and join a wrap inside it.
- The issue withholds report and fix when a comment or directive stands in the gap; the draft decides each side on its own (output question 2).
- RH6021's rule page stays as it is: what RH6021 reports does not change.
- How RH6021 and RH6028 share the gap decision is the implementer's; the specs use the same shared requirements.

## Follow-up candidates

_None._
