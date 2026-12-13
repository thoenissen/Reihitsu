Role: spec author
Commit: dfbe1a14
Verdict: spec written

Spec and change doc are in commit 56583c8d. The change doc is `sdd/changes/2026-12/blank-lines-members-types.md` (`Status: Draft`); it covers both issues. The prompt carried no intended fix or verdict. The draft follows the maintainer's 1.9.0 answer recorded in `00-lead.md`, and below it each output question's recommended option. If an answer differs, only the clause and the examples that the question names change.

## Changed requirements

- FMT-BLANK-021 — Two members are separated by a blank line — added
- FMT-BLANK-022 — Two fields are not separated by a blank line — added
- FMT-BLANK-023 — The using block is followed by a blank line — added
- FMT-BLANK-024 — The head of a file-scoped namespace is followed by a blank line — added
- FMT-BLANK-025 — A switch section behind a section that ends with a closing brace is preceded by a blank line — added
- FMT-BLANK-004 — `break` is separated on both sides — changed: a section that ends with `}` now gets the blank line under FMT-BLANK-025, and only other sections get none; the Why is adjusted to match
- FMT-BLANK-006 — A directive directly before a statement, a switch section, or a member suppresses its blank line — changed: the suppression also covers FMT-BLANK-021, 023, 024, and 025; Why and an example for members added
- FMT-BLANK-016 — A required blank line goes after directives — changed: also covers the new requirements
- FMT-BLANK-018 — A comment glued to a token — changed: a new bullet for the first token of a member, of the element behind the using block or the namespace head, and of a section behind a `}` section; "the first token of a member declaration" is removed from the "any other token" bullet; one example sentence adjusted
- Non-goal "Blank lines between type members" replaced by "Blank lines between the members of an enum"; the intro sentence and `Uses` are updated (FMT-BREAK-007, FMT-BREAK-064, FMT-STRUCT-021)

Examples that this change made stale, updated in other specs (outputs only; inputs, node-level examples, phase-alone examples, and refused inputs are left alone):
- `formatter/blank-lines.md` (FMT-BLANK-020 output: the fields `G` and `H` are no longer separated)
- `formatter/horizontal-spacing.md`
- `formatter/line-breaks-declarations.md` (FMT-BREAK-007, FMT-BREAK-064)
- `formatter/line-breaks-joins.md`
- `formatter/line-breaks-lists-expressions.md`
- `formatter/line-breaks-statements.md`
- `formatter/pipeline.md` (FMT-PIPE-007 `␍` example, edited by hand)
- `formatter/structural-transforms.md` (FMT-STRUCT-020/021 field outputs lose their blank lines; two sentences now name FMT-BLANK-021; `Uses` updated)
- `formatter/switch-case-braces.md`
- `formatter/using-directives.md` (FMT-USING-007: one sentence says the example is the using phase's output, and that the formatter then adds FMT-BLANK-023; `Uses` updated)
- `analyzer/RH5110.md` (RH5110-006 output: the fix on the class formats the whole class)
- `sdd/formatter-architecture.md`, `BlankLinePhase` row

RH5404-003 is unchanged. Its fix formats around parts, and FMT-PIPE-035 (*Blank lines between parts*) keeps the blank lines between two members as written. `apply-fix.sh RH5404` today confirms that no blank line is written between parts. No rule page changes: no rule reports these gaps.

## Examples for the tests

FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-006 (the new member example). Also the decided example in the change doc (*The decided example*), and the RH5110 fix example in the change doc (*Code fixes that format a whole node*).

Existing tests that will need new expected outputs once this is built: every formatter test, and every test of a fix that formats a whole node, whose expected output has two members, a using block or a `namespace N;` head followed by code, adjacent `}`-ending switch sections, or a blank line between fields. Repository source should barely change on self-format. A Roslyn scan of `src/` and `tests/` found no member or field gap, only 10 switch-section gaps, in `RH5035…`, `RH5038…`, and `RH5046…Analyzer.cs` and `FluentChainAnalysisHelper.cs`.

## Examples checked

Each input was written to a fixture outside the repository and formatted with `scripts/format.sh` on today's code. Each expected output is today's output with only the new blank lines added or removed. The additions and removals were computed by a Roslyn script over the gaps the new requirements name and checked by hand (the script misses the removal above a glued comment, which was fixed by hand in FMT-BLANK-022). Every input and output was compiled with `scripts/compile-fixture.sh`.

- FMT-BLANK-021 (members, comments, type kinds, namespaces): format matches outside the new blank lines; compiles. The top-level-statement example is parsed only: CS8805, `Program using top-level statements must be an executable` (compile-fixture compiles as a library).
- FMT-BLANK-022 (four examples): matches; compiles; the directive example is a fixed point today and stays so.
- FMT-BLANK-023: the namespace example matches and compiles. The top-level example is parsed only, with CS8805 as above.
- FMT-BLANK-024: matches; compiles.
- FMT-BLANK-025: matches (the switch-case brace phase braces `case 4` today); compiles; the `return` example is a fixed point today.
- FMT-BLANK-006 member example: matches; compiles.
- Change doc: every input was formatted and equals its "Before" block, or stays unchanged where the doc says "Before: unchanged". Every "After" equals "Before" with only the new blank lines. All 27 blocks compile except the two top-level blocks (CS8805, parsed only). The decided example's "After" is identical to the maintainer's decided output.
- RH5110 change-doc example: `scripts/apply-fix.sh RH5110` today gives exactly the "Before" block. The RH5110-006 spec output was checked the same way: Fix All formats the whole class `C<T>`, so the new blank lines appear in it.
- Updated stale outputs in other specs: the same script over each output block; each diff was reviewed by hand.
- `scripts/test.sh --project architecture`: only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, on FMT-BLANK-021 to FMT-BLANK-025 having no tests yet. Uses, ledger, and work-folder-pointer checks pass.

## Output questions

The change doc's *Visible output changes* lists each case below with its example. The case the maintainer already decided (*The decided example*, members, the using block, the head, switch sections) is not asked again.

**1 · Formatter · blank line between namespaces, and between a type and a namespace**

Input:
```csharp
namespace A
{
    class C
    {
    }
    namespace B
    {
        class D
        {
        }
    }
}
namespace E
{
    class F
    {
    }
}
```

Before (`main`):
```csharp
namespace A
{
    class C;
    namespace B
    {
        class D;
    }
}
namespace E
{
    class F;
}
```

After, A (recommended):
```csharp
namespace A
{
    class C;

    namespace B
    {
        class D;
    }
}

namespace E
{
    class F;
}
```

After, B: unchanged from today; only types and members of a type are separated.

Why A: a namespace is a member of the list it stands in, like a type, so one rule covers every member and no kind falls outside it.

**2 · Formatter · type declaration behind top-level statements**

Input:
```csharp
using System;
Console.WriteLine(new P(1));
record P(int X);
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
using System;

Console.WriteLine(new P(1));

record P(int X);
```

After, B:
```csharp
using System;

Console.WriteLine(new P(1));
record P(int X);
```

Why A: the type starts the declarations of the file, and is separated from the statements as it would be from any other member. (The blank line behind `using System;` is decided: it is the blank line behind the using block.)

**3 · Formatter · an event declared like a field, between fields**

Input:
```csharp
using System;

class C
{
    private int _a;
    public event EventHandler E;
    private int _b;
}
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
using System;

class C
{
    private int _a;

    public event EventHandler E;

    private int _b;
}
```

After, B: unchanged; the event counts as a field.

Why A: an event is a member of another kind, which the ordering rules also keep apart from fields; `event EventHandler E;` is only its short form.

**4 · Formatter · a directive in front of a member**

Input:
```csharp
class C
{
    void M()
    {
    }
#if DEBUG
    void N()
    {
    }
#endif
    void O()
    {
    }
#pragma warning disable CS0169
    // p
    int _p;
}
```

Before (`main`): unchanged.

After, A (recommended):
```csharp
class C
{
    void M()
    {
    }
#if DEBUG
    void N()
    {
    }
#endif
    void O()
    {
    }
#pragma warning disable CS0169

    // p
    int _p;
}
```

After, B:
```csharp
class C
{
    void M()
    {
    }
#if DEBUG

    void N()
    {
    }
#endif

    void O()
    {
    }
#pragma warning disable CS0169

    // p
    int _p;
}
```

Why A: it is what the formatter already does in front of statements. A directive directly in front of code groups it with that code, and the blank line goes behind the directive only when a comment stands between them. The same answer decides the using block, the namespace head, and switch sections with a directive in the gap.

**5 · Formatter · author's blank lines between fields when a directive stands in the gap**

Input:
```csharp
class C
{
    private int _a;

#if DEBUG
    private int _b;
#endif
    private int _c;
}
```

Before (`main`): unchanged.

After, A (recommended): unchanged; the blank line in front of `#if DEBUG` stays.

After, B:
```csharp
class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    private int _c;
}
```

Why A: a blank line in front of a directive separates the conditional code the author grouped; the formatter keeps such blank lines elsewhere too.

**6 · Formatter · the field exception for fields that span lines or carry attribute lists (confirmation of the decided rule)**

Input:
```csharp
using System;

class C
{
    private int _a;

    private int[] _g = new[]
                       {
                           1,
                           2
                       };

    [NonSerialized]
    private int _h;
}
```

Before (`main`): unchanged.

After, A (recommended — the decision's words, "a blank line the author wrote between two undocumented fields is removed"):
```csharp
using System;

class C
{
    private int _a;
    private int[] _g = new[]
                       {
                           1,
                           2
                       };
    [NonSerialized]
    private int _h;
}
```

After, B: unchanged; the author's blank line stays where either field spans several lines or carries an attribute list.

Why A: it follows the decided rule without a new condition. The other side of the boundary — a documented field, or one behind an ordinary comment, keeps the blank line above its comment — is unchanged in both options. This option also removes the blank lines between field groups in the FMT-STRUCT-020/021 examples (`structural-transforms.md`), which the draft already shows.

## Internal choices

- One requirement per gap (members, fields, using block, namespace head, switch section), each with its own Why; alternative: one combined requirement.
- Where the blank line goes, and how directives suppress it, is stated by extending FMT-BLANK-006, FMT-BLANK-016, and FMT-BLANK-018 rather than restated in each new requirement.
- "Holds no blank line" counts a blank line anywhere in the gap, as the statement rules do; alternative: only directly in front of the member.
- The boundary is the syntax tree's member lists (compilation unit, namespace, type body, extension block). An enum's members are excluded, and a field is any `FieldDeclarationSyntax`. Alternative: list member kinds.
- FMT-USING-007's example stays the using phase's output, with one sentence naming FMT-BLANK-023; alternative: change the block. The spec says its examples are also the output of FMT-PIPE-030.
- RH5404-003 is not changed (FMT-PIPE-035 keeps blank lines between parts).
- The `sdd/formatter-architecture.md` `BlankLinePhase` row now names the new gaps.

## Follow-up candidates

**1 · Formatter · blank lines inside the file header other than behind the using block** (not asked by either issue; extern aliases and file attribute lists are rare)

Input:
```csharp
extern alias X;
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

Before (`main`):
```csharp
extern alias X;
using System;
[assembly: CLSCompliant(true)]
class C;
```

After this run:
```csharp
extern alias X;
using System;

[assembly: CLSCompliant(true)]
class C;
```

After, A (recommended for the follow-up): a blank line also behind the extern alias directives and behind the file attribute lists:
```csharp
extern alias X;

using System;

[assembly: CLSCompliant(true)]

class C;
```

After, B: as after this run.

Why A: each header block is a unit of its own, as the using block is. This spec states that it decides no blank line behind an extern alias directive or a file attribute list (FMT-BLANK-021), so the gap is open, not a non-goal. The input compiles only with an alias `X` defined; "Before" was checked with `scripts/format.sh`.
