Role: spec author
Commit: c4cb17e
Verdict: change doc written

Change doc: `sdd/changes/2027-01/attribute-argument-lines.md` (`Status: Draft`). It records answers 1A and 2A under `Decisions`. The specs are written on the recommended option of each question below; the decisions for those questions are not recorded in the change doc until they are answered.

## Changed requirements

RH5126 and RH5127 are the next free IDs on `main`; the coordinator has not confirmed them yet.

- RH5126-001 — A first argument below the opening parenthesis is reported — added
- RH5126-002 — A comment or a directive behind the opening parenthesis prevents the report — added
- RH5126-003 — The diagnostic is on the first argument — added
- RH5126-004 — The fix lays out the argument list — added
- RH5126-005 — A comment or a directive between the arguments withholds the fix — added (question 2)
- RH5126-006 — A file with a syntax error is not analyzed — added (question 1)
- RH5127-001 — Arguments sharing a line in a multi-line list are reported — added
- RH5127-002 — Comments and directives do not keep a list from being judged — added (its second paragraph: question 3)
- RH5127-003 — The diagnostic is on the argument list — added
- RH5127-004 — The fix lays out the argument list — added (question 4, as RH5126-004)
- RH5127-005 — A comment or a directive between the arguments withholds the fix — added (question 2)
- RH5127-006 — A file with a syntax error is not analyzed — added (question 1)
- FMT-BREAK-012, FMT-BREAK-061 — clarified: only the `Why` names the new rules; no output change

Also changed: the non-goals of RH5101, RH5102, RH5118, RH5124, and RH5125; the P11 example in `sdd/README.md`; the spec index and the ledger; the rule pages RH5126 and RH5127; two rows in `src/Reihitsu.Analyzer.Package/README.MD`.

Not touched, because they belong to the implementation: the resource entries, `.editorconfig`, and `Reihitsu.sln`, which each hold an entry per existing rule.

## Examples for the tests

RH5126-001, -002, -004, -005, -006; RH5127-001, -002, -004, -005, -006. RH5126-003 and RH5127-003 refer to the example of -001.

## Examples checked

The rules do not exist, so the examples were run against a throwaway prototype of both rules in a separate worktree, now deleted. It used the existing layout call and guard of the RH5125 fix. Nothing of it is in the branch. Each example was written to its own file without the markers.

- RH5126-001 to -005 and RH5127-001 to -005: `scripts/compile-fixture.sh` compiles every input and output. `scripts/apply-fix.sh --diagnostics-only` reports exactly the marked start positions and nothing in the "is not reported" blocks. `scripts/apply-fix.sh` gives exactly each output, one iteration per reported list, and `no-fix-offered` for each "no code fix is offered" block.
- RH5126-006 and RH5127-006: parsed only, CS1525 `Invalid expression term ';'`, as intended. The fixture runner answers `parse-error`, so the missing report was not observed there.
- The change doc's examples: same runs. Its two blocks that mix both rules were run once per rule; each run changed exactly the lists that rule reports, as the combined output shows.
- The rule pages' examples: compile, and the prototype's fix gives the *Correction*.
- A list whose first argument a comment or a directive holds off the line of the opening parenthesis: `scripts/format.sh` keeps the argument there, and puts two arguments behind it on a line each.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed. The failures are `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, and `EveryRequirementOfAnEnforcedSpecIsCovered`, and they name only RH5126 and RH5127, whose types and tests do not exist yet.

## Output questions

`A` is an attribute with a `params object[]` constructor and a property `P` in every example.

**1 · RH5126 · The first attribute argument should be on the same line as the opening parenthesis, and RH5127 · Attribute arguments should either all be on one line or each on its own line — a file with a syntax error**

Input:
```csharp
class C
{
    int _broken = ;

    [A(
        1, 2,
        3)]
    void M()
    {
    }
}
```

Before (`main`): not reported; neither rule exists. For a call in such a file, RH5101 and RH5102 report; RH5118 and RH5125 do not.

After, A (recommended): neither rule reports anything until the error in the file is corrected.

After, B: both are reported, and no fix is offered:
```csharp
class C
{
    int _broken = ;

    [A{|RH5127:(
        {|RH5126:1|}, 2,
        3)|}]
    void M()
    {
    }
}
```

In a file without a syntax error, both are reported under A and B.

Why A: the three rules that already cover an attribute's argument list (RH5118, RH5124, RH5125) stay silent there, because an error can make the parser end a list at the wrong place.

**2 · RH5126 and RH5127 (titles as above) — a comment or a directive inside an argument**

Input:
```csharp
class C
{
    [A(
        {|RH5126:new[]
        {
            1, // one
            2
        }|})]
    void First()
    {
    }

    [A{|RH5127:(new[]
       {
           1, // one
           2
       }, 3)|}]
    void Second()
    {
    }

    [A{|RH5127:(1, 2, // two
       3)|}]
    void Between()
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended) — all three are reported, and the fix is offered for the first two; for `Between`, whose comment stands between two arguments, no fix is offered:
```csharp
class C
{
    [A(new[]
       {
           1, // one
           2
       })]
    void First()
    {
    }

    [A(new[]
       {
           1, // one
           2
       },
       3)]
    void Second()
    {
    }
}
```

After, B: all three are reported, and no fix is offered for any of them, as RH5101 and RH5102 do for a call.

Why A: the comment moves with its argument and stays next to the same code, and the RH5118 and RH5125 fixes already do this for the same attribute lists.

**3 · RH5126 and RH5127 (titles as above) — a comment or a directive behind the opening parenthesis**

Input:
```csharp
class C
{
    [A( // c
        1)]
    void One()
    {
    }

    [A( // c
        1, 2)]
    void Two()
    {
    }

    [A( // c
        1, 2,
        3)]
    void Three()
    {
    }
}
```

Before (`main`): not reported by a layout rule; RH5038 reports the comment.

After, A (recommended) — only `Three` is reported, by RH5127, without a fix; `One` and `Two` are not reported:
```csharp
class C
{
    [A{|RH5127:( // c
        1, 2,
        3)|}]
    void Three()
    {
    }
}
```

After, B — RH5127 also reports `Two`, without a fix, because `reihitsu-format` puts `1` and `2` on a line each there; `One` is not reported:
```csharp
class C
{
    [A{|RH5127:( // c
        1, 2)|}]
    void Two()
    {
    }

    [A{|RH5127:( // c
        1, 2,
        3)|}]
    void Three()
    {
    }
}
```

The same holds for every kind of comment and for a directive such as `#pragma`. RH5126 reports none of the three under A or B, because `reihitsu-format` keeps the first argument below the comment.

Why A: the arguments of `Two` all stand on one line, as the rule's title asks, and RH5102 decides the same list of a call that way.

**4 · RH5126 and RH5127 (titles as above) — the code inside an argument**

Input:
```csharp
class C
{
    [A(
        {|RH5126:1+2|})]
    void First()
    {
    }

    [A{|RH5127:(1+2, 3,
       4)|}]
    void Second()
    {
    }

    [A{|RH5127:(1, new[]
    {
        1+2,
        3
    })|}]
    void NoRoom()
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended) — the code of an argument stays as written; only an argument that would land left of its line when moved as one piece is formatted, as in `NoRoom`:
```csharp
class C
{
    [A(1+2)]
    void First()
    {
    }

    [A(1+2,
       3,
       4)]
    void Second()
    {
    }

    [A(1,
       new[]
       {
           1 + 2,
           3
       })]
    void NoRoom()
    {
    }
}
```

After, B — every argument is formatted:
```csharp
class C
{
    [A(1 + 2)]
    void First()
    {
    }

    [A(1 + 2,
       3,
       4)]
    void Second()
    {
    }

    [A(1,
       new[]
       {
           1 + 2,
           3
       })]
    void NoRoom()
    {
    }
}
```

Why A: the fixes for a call's arguments (RH5101, RH5102) and for an attribute's parentheses and commas (RH5118, RH5124, RH5125) do the same, and the diagnostic is not about that code.

**5 · RH5126 and RH5127 (titles as above) — the texts**

Before (`main`): none.

| Text | After, A (recommended) | After, B |
|---|---|---|
| RH5126 message | `The first attribute argument should be on the same line as the opening parenthesis` | as A |
| RH5126 code fix | `Move the first argument to the same line` | `Move the first attribute argument to the same line` |
| RH5127 message | `Attribute arguments should either all be on one line or each on its own line` | as A |
| RH5127 code fix | `Place each argument on its own line` | `Place each attribute argument on its own line` |

The table is complete. The titles are those shown with the question about one rule or two; each message repeats its title.

Why A: these are the code-fix titles of RH5101 and RH5102, and the diagnostic next to them already names the attribute.

## Internal choices

- RH5127 counts only line breaks outside the text of a comment, as SHARED-COMMENT-012 demands: `[A(1, 2, /* c⏎d */ 3)]` is on one line and not reported, and in `[A(1,⏎/* c⏎d */ 2)]` the arguments share no line. Alternative: compare the line numbers of the arguments, as the RH5102 analyzer does, which would report the first list. No formatted code is affected; the formatter refuses both files.
- `[A(int⏎.MaxValue, 1)]` is reported by RH5127 and fixed onto one line. Answer 2A gives exactly that output, and the change doc records it next to the answer.
- RH5126 does not report a first argument behind a comment or a directive; SHARED-DIAG-010 decides it, because the formatter keeps that layout.
- A file with a syntax error is a requirement of its own in each spec, so question 1 can change it without touching RH5126-001 or RH5127-001.
- No `shared/` spec for the two rules: they share the guard of the fix, but report different things; both state the guard by the boundary of RH5118-004 and RH5125-005.
- The rule pages name neither the withheld fixes nor the cases of questions 1 and 3.

## Follow-up candidates

None beyond the two of `01-spec-author.md`, which are unchanged.
