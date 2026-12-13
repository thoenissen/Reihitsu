Role: skeptic
Commit: 971b002c
Verdict: #2177: output question; #2065: proceed (its open cases are already in the batch: Q1, and Q4 as amended by S5 below)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The spec and change doc I checked are the ones in commit 56583c8d, unchanged at 971b002c. The output questions below are additions to the spec author's Q1–Q6 for the batch before the test implementer. They are numbered S1–S6 so they do not clash with Q1–Q6. S5 replaces Q4.

Fixtures were written under `/tmp/sk/` and formatted with `scripts/format.sh` on today's code (branch = `main` + specs only). Diagnostics came from `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike, and the fixtures were compiled with `scripts/compile-fixture.sh`. Every input quoted below compiles.

## thoenissen/Reihitsu#2177

### Premise

Real, and reached by every caller. The CLI and whole-document formatting reach every gap the issue names. The fixes that format a whole node through the formatter reach member gaps and switch-section gaps inside that node (the `RH5110` fix on a type or a method, `RH3208`, `RH5205`, `RH3004`, and `RH3202`/`RH3203` through `ExpressionBodyCodeFixUtilities.ConvertBodyAsync`). The parts-based fixes (`ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`: `RH5404`, `RH5417`, `RH5403`, …) keep statement and member gaps as written (FMT-PIPE-035).

Today's output: member gaps are kept as written. Example: `e2_member_directive_after_brace.cs`, three methods with an `#if DEBUG` group between `M` and `O`, comes back unchanged. The intake check in `00-lead.md` shows the rest. The goals do not hold yet.

The maintainer's answer is real. Lead decision 1 counts the agent-footer issue comments as the maintainer's answer. I checked that against `origin/coordinator:sdd/work/coordinator/state.md`, line 14 (2026-12-11, 1.9.0 question round). It records "1A but no blank line between two fields — two consecutive fields are written together; an authored blank line between two undocumented fields is removed (follow-up answer)". The question as it was asked (`inventory/survey-1.9.0.md`, question 1) also states: **"The list of places in A is complete."** Three things follow from that sentence:
- Q1 (namespaces) and Q2 (statements → type) really are open: neither "between two types" nor "between every two members" plainly names them.
- Accessors and the gaps behind extern alias directives and file attribute lists are not in the list. Their layout stays as written, by the maintainer's answer (see *Internal choices* and *Follow-up candidates*).
- The follow-up answer says "between two **undocumented** fields". That wording leaves a documented field followed by an undocumented one open (S2).

### Mechanism and candidates

_N/A_ (behavior change). The dispatch the new requirements have to cover is the one `MemberLineStartRewriter` already uses for FMT-BREAK-007:
- the member lists of `CompilationUnitSyntax`, `NamespaceDeclarationSyntax`, `FileScopedNamespaceDeclarationSyntax`, `ClassDeclarationSyntax`, `StructDeclarationSyntax`, `InterfaceDeclarationSyntax`, `RecordDeclarationSyntax` (class and struct), `UnionDeclarationSyntax`, and `ExtensionBlockDeclarationSyntax`;
- `EnumDeclarationSyntax`, whose members are excluded.

The element kinds are the subtypes of `MemberDeclarationSyntax`: `GlobalStatementSyntax`, both namespace kinds, every `BaseTypeDeclarationSyntax`, `DelegateDeclarationSyntax`, `FieldDeclarationSyntax`, `EventFieldDeclarationSyntax`, `EventDeclarationSyntax`, `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, `MethodDeclarationSyntax`, `ConstructorDeclarationSyntax`, `DestructorDeclarationSyntax`, `OperatorDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`, and `ExtensionBlockDeclarationSyntax`. `IncompleteMemberSyntax` is a syntax error, which the formatter leaves alone. FMT-BLANK-021 names the same set.

### Breaking inputs

**Classes that reach the change:**
- FC-002 and FC-003: the qualifiers "directly preceded", "on its own line", "glued", and "undocumented", each tested on both sides.
- FC-004, FC-005, FC-019, FC-020, and FC-021: trivia in every gap the phase now edits.
- FC-010 and FC-017: two passes, under LF and CRLF.
- FC-012: the new insertion meeting FMT-BLANK-007, FMT-BLANK-011, FMT-BLANK-013, FMT-BLANK-014, and FMT-BLANK-022 inside the phase, and meeting the using phase's block ending (FMT-USING-007) across phases.
- FC-013: **a failing member was found, see S1.**
- FC-016 and FC-027: every member-list parent, nested types.
- FC-026: picking the last using directive and the last statement of a section.
- FC-028: `FormatNode` against `FormatNodeInDocumentAsync` on a type.
- FC-030: whole-node fixes pick up the new gaps (S6).
- FC-031: the `BlankLinePhase` summary.
- FC-032: analyzer and code-fix tests whose expected output passes through the formatter.

**Matrices that apply:** *Trivia in a gap*, *Parents of the handled node*, and *Picking the last element*. These do not apply:
- *Both sides of a removed token*: no token is removed, only blank lines.
- *Documentation-comment ownership*: no declaration, first token, or modifier moves. FMT-BLANK-018 already treats a `/** */` comment glued at the start of a line as a comment on its own line.
- *Tokens that touch*, *Converted type*, *Anchor token*, and *Ordering fix*: no such change.

**Defect class found: an ordinary delimited comment glued to a declaration's first token at the start of a line, with no blank line above it** (RH5020 against FMT-BLANK-018 and FMT-BLANK-022).

RH5020-001 reports a `/* */` comment that starts its line. FMT-BLANK-018 classifies the same comment as glued to the token, and lets the construct's own rule decide the blank line above it. The axis is the construct that owns the token. Every member was traced:

| Construct of the glued token | Today (`main`) | Under the draft | RH5020 on the formatter's output |
|---|---|---|---|
| member behind a member (non-field) | author's kept, none inserted | inserted (FMT-BLANK-021) | clean after the change |
| field behind a field | author's kept, none inserted | **author's removed** (FMT-BLANK-022, FMT-BLANK-018 third bullet) | **reported, and the formatter undoes RH5020's fix**: fails |
| element behind the using block or the namespace head, switch section behind a `}` section | kept | inserted | clean |
| statement | statement rules; none inserted (`stmt.cs` below) | unchanged | reported: pre-existing, out of scope (*Follow-up candidates*) |

Evidence:
- `scripts/apply-fix.sh --diagnostics-only RH5020 /tmp/sk/rh5020` on `private int _e;⏎    /* f */ private int _f;` reports `glued.cs(4,5)-(4,12): RH5020: Comments should be preceded by a blank line.`, and the same for `/* p */ void P()` behind a method.
- On `a++;⏎        /* x */ a++;` inside a method, `scripts/format.sh` leaves the text unchanged and RH5020 reports `stmt.cs(6,9)-(6,16)`.
- The draft's own outputs, FMT-BLANK-022's first example (`// e` / `private int _e;` / `/* f */ private int _f;`) and the change doc's *Fields* "After", are reported by RH5020.

The field row is the one failing member within the run. Its output is in question, so it is S1.

**Candidate inputs for the test implementer.** "None found" means no existing test pins the case. The architecture test confirms FMT-BLANK-021 to FMT-BLANK-025 have no tests yet.

1. Parents. One gap each in:
   - a compilation unit: type behind type; enum as a member; delegate; a global statement followed by a type, and one followed by a namespace (`a2_toplevel_ns.cs`, today unchanged);
   - a block namespace, a file-scoped namespace, a class, a struct, an interface, a record, a record struct, a union, and an extension block;
   - a type nested in a type inside a namespace.

   Enum members stay unseparated. None found.
2. Member pairs behind a method:
   - every element kind above, on one line and on several lines;
   - field–field; constant–field and static–instance field (S3); field–event field and event field–event field (Q3, S4);
   - a fixed-size buffer; a split field `int _a, _b;` next to a field;
   - field–property and property–field.

   None found, except that the split itself is pinned by the field-split tests (FMT-STRUCT-020/021), whose expected outputs change.
3. Trivia in a member gap and in a field gap, per *Trivia in a gap*:
   - none;
   - `//` and `/* */` trailing the first member;
   - `//`, `/* */`, `///`, and `/** */` on their own line;
   - `/** */` glued (FMT-BLANK-011 applies); `/* */` glued (S1);
   - a disabled `#if X … #endif`; an active `#if !X` directly in front (S5); `#pragma` directly in front; `#pragma` followed by a comment; `#region`/`#endregion`;
   - a multi-line `/* */` that ends on the second member's line. In `m1_multiline_comment.cs`, `} /* a⏎    b */ void N()` and `int _x; /* c⏎    d */ int _y;` both stay as written today; no blank line may land inside the comment.

   Existing pins: `GluedCommentBlankLineTests`, `MultiLineGluedCommentBlankLineTests`, `RegionDirectiveLineAboveTests`, and `BlankLineBeforeIfDirectiveAfterStatementTests.RegionDirectiveBetweenMembersHoldsNoDoubledBlankLine` cover the statement and region variants. None found for member and field gaps.
4. Using block tail:
   - one, two, and three directives, and the same directive written twice;
   - in a compilation unit, a block namespace, and a file-scoped namespace;
   - followed by a member, a top-level statement, a file attribute list, a namespace's `}` (no blank line, FMT-BLANK-007), and the end of the file;
   - a block that ends in a disabled conditional using (`u1.cs`, S5);
   - a multi-line comment that ends on the next element's line (`m3_using_ns.cs`: `/* c⏎d */ class C;` stays shared today).

   Also check that a second pass of the using phase, and the RH7201–RH7207 fixes (the using phase alone, FMT-PIPE-030), keep the blank line behind the block. None found.
5. Namespace head followed by an extern alias, a using directive, or a member; with a comment or a directive in the gap; and `m3`. None found.
6. Switch sections, by the last statement of the section in front:
   - ending in `}`: a block, `if`, `if`/`else`, `try`/`finally`, a loop, `using`, `lock`, a local function, a nested `switch`, `checked`/`unsafe`/`fixed`;
   - a block followed by `break` (FMT-BLANK-004);
   - `return`, `throw`, `goto case`, or `continue` (no blank line);
   - one, two, and three statements where only the middle one ends with `}`;
   - several labels; a trailing comment behind the `}`; a comment glued to `case`; a directive in the gap (S5);
   - a multi-line comment (`m2_switch_multiline.cs`, where the line-break phase already breaks in front of `case 2:`);
   - a section the switch-case brace phase braces;
   - an existing blank line, not doubled.

   Existing pins: `RequiredBlankLineBehindDirectiveTests` (the FMT-BLANK-004 directive variants), `BlankLinePhaseTests.HandlesSwitchSectionBlankLines`, and `SwitchSectionBehindMultiLineCommentTests` (line break only). None found for FMT-BLANK-025.
7. Entry points:
   - `FormatNode` and `FormatNodeInDocumentAsync` on a type give the same interior (FC-028);
   - on a member target, no blank line is written in front of or behind the target (FMT-PIPE-010); `ReihitsuFormatterNodeBlankLineTests` pins the neighbouring trivia cases;
   - the `RH7101` fix (`FormatNodeInDocumentWithContextAsync`, with the type as context): split fields get no blank line between them, and the gaps around the target are kept. Its existing tests pin today's output; check that it holds.
8. Code fixes:
   - `RH5110` on a type (S6 fixture) and on a method with braced sections: RH5110-006 is updated;
   - `RH3208`, `RH5205`, `RH3004`, `RH3202`, and `RH3203` with a lambda holding such a switch;
   - `RH5404`, `RH5417`, and `RH5403` unchanged: RH5404-003 and RH5417-003 pin them.
9. Analyzer-clean output of the formatter: RH5020 (S1), RH8303 (a documented second field), RH5031/RH5032 (a region between fields), and RH5023.
10. Size: one type with about 2,000 one-line members and no blank lines. The time must grow linearly, because the formatter runs on the code-fix path through whole-node fixes. None found.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `BlankLinePhase` (formatter) | Must change |
| `LineBreakPhase` (FMT-BREAK-007, FMT-BREAK-064) | Must stay; the phase adds only blank lines between lines already broken (`m1` and `m3` are the exception: left as written) |
| `UsingDirectiveOrderingPhase` | Must stay; it keeps the block's ending (FMT-USING-007), which item 4 checks |
| `SwitchCaseBracePhase`, `StructuralTransformPhase` | Must stay |
| Node-level entry points | Must stay (FMT-PIPE-010) |
| Whole-node code fixes (`RH5110`, `RH3208`, `RH5205`, `RH3004`, `RH3202`, `RH3203`) | Code must stay; their output changes through the formatter (S6) |
| Parts-based fixes (`RH5404`, `RH5417`, `RH5403`, …), `RH7101` | Must stay, output unchanged |
| Analyzers (RH5020, RH8303, RH5030, RH5011) | Must stay; RH5020's interplay is S1 |
| `Reihitsu.Core` | Not involved |
| Rule pages | Not involved; no rule reports these gaps |
| CLI, Playground | Code not involved; output changes through the formatter |
| Specs | Changed (56583c8d); see *Internal choices* |
| Tests | Many expected outputs change (FC-032) |

### Refuse option

Refusing means the formatter keeps every member, using-tail, namespace-head, and switch-section gap as written, as today. That costs nothing in production code. It is not a rare class: the measurement counts 5,608 member gaps and 1,716 using tails, and the maintainer decided the layout. Not recommended.

**Declaring a shape unsupported:** no shape is a candidate. The two rare shapes this run meets:
- the comment glued to a field (S1) is a single gap, decided by a cheap check on its kind;
- the multi-line comment ending on a member's line (`m1`, `m3`) is left as written with no special case. The phase writes no line break (FMT-PIPE-025), so it simply inserts nothing there.

Declaring either would delete nothing, and a shape that deletes nothing is not declared (`sdd/policy.md`).

**Simpler options:**
- Placement around comments and directives reuses FMT-BLANK-006, FMT-BLANK-016, and FMT-BLANK-018, which already decide it for statements. The spec references them rather than restating them, and that is the right shape.
- I found no `Reihitsu.Core` helper that decides "two members of one list" or "last statement of a section". The phase's own `BlankLineBreakSpacingRewriter.EndsInBreak` decides the FMT-BLANK-004 counterpart of FMT-BLANK-025.

### Output questions

**S1 · Formatter · a field behind a comment glued in front of it**

Input:
```csharp
class C
{
    private int _a;

    /* b */ private int _b;
    /* c */ private int _c;
}
```

Before (`main`): unchanged. The code analysis rule "Comments should be preceded by a blank line" reports `/* c */`.

After, A (recommended):
```csharp
class C
{
    private int _a;

    /* b */ private int _b;

    /* c */ private int _c;
}
```

After, B (the draft):
```csharp
class C
{
    private int _a;
    /* b */ private int _b;
    /* c */ private int _c;
}
```
The rule then reports both comments, and the blank lines its fix inserts are removed again by the next formatting.

After, C: unchanged from today. The author's blank line stays and none is inserted; the rule keeps reporting `/* c */`.

Why A: the comment starts its line, so it reads like a comment on its own line, which keeps its blank line above it (as `// e` in the draft does). It is also what the draft already does for a glued comment in front of every other member.

**S2 · Formatter · an undocumented field behind a documented or commented field, with the author's blank line between them**

Input:
```csharp
class C
{
    /// <summary>
    /// A
    /// </summary>
    private int _a;

    private int _b;
    // c
    private int _c;

    private int _d;
}
```

Before (`main`):
```csharp
class C
{
    /// <summary>
    /// A
    /// </summary>
    private int _a;

    private int _b;

    // c
    private int _c;

    private int _d;
}
```

After, A (the draft: only a comment in front of the second field keeps the blank line):
```csharp
class C
{
    /// <summary>
    /// A
    /// </summary>
    private int _a;
    private int _b;

    // c
    private int _c;
    private int _d;
}
```

After, B (recommended): the same as Before. The author's blank line stays behind a field that has a comment in front of it; none is inserted where the author wrote none.

Why B: the answer removes the blank line only "between two undocumented fields", and without it `_b` reads as part of the documented block above it.

**S3 · Formatter · constants and static fields next to instance fields (other side of Q6)**

Input:
```csharp
class C
{
    private const int Max = 10;

    private static readonly int _s = 1;

    private int _a;
}
```

Before (`main`): unchanged.

After, A (recommended, the draft): all three are fields, written together:
```csharp
class C
{
    private const int Max = 10;
    private static readonly int _s = 1;
    private int _a;
}
```

After, B: a constant is not a field. A blank line separates the constants from the fields, while constants among themselves are written together:
```csharp
class C
{
    private const int Max = 10;

    private static readonly int _s = 1;
    private int _a;
}
```

Why A: a constant is declared like a field, so one rule covers every field declaration. B needs a second exception, although the ordering rules do keep constants as their own group ("Constants must appear before fields").

**S4 · Formatter · two events declared like fields (other side of Q3)**

Input:
```csharp
using System;

class C
{
    public event EventHandler A;
    public event EventHandler B;
}
```

Before (`main`): unchanged.

After, A (recommended, the draft, and what Q3-A implies):
```csharp
using System;

class C
{
    public event EventHandler A;

    public event EventHandler B;
}
```

After, B: unchanged; field-like events are written together like fields.

Why A: if an event is a member of its own kind (Q3-A), two events are two members, and every two members are separated. If the maintainer picks Q3-B, this case follows B.

**S5 · Formatter · a directive in front of a member, of the code behind the using block, or of a switch section (replaces Q4)**

Q4's *Why* says option A "is what the formatter already does in front of statements". That holds only for the statement-kind rules (`if`, `return`, `break`, …). Behind a statement that ends with `}`, the formatter puts the blank line **behind** the directive. With `if (a > 0) { a++; }`, then `#if DEBUG` / `a++;` / `#endif`, then `a++;`, `scripts/format.sh` today gives:
```csharp
        if (a > 0)
        {
            a++;
        }
#if DEBUG
        a++;
#endif

        a++;
```
A member behind a method's `}` is closer to that case. The formatter parses without preprocessor symbols, so code under `#if X` is normally disabled text, and the gap usually ends in `#endif`. Two inputs show both sides.

Input 1 (a conditional using closes the block, and a conditional member):
```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif
namespace N;
class C
{
    void M()
    {
    }
#if NET
    void N()
    {
    }
#endif
    void O()
    {
    }
}
```

Input 2 (an active branch opened directly in front of a member):
```csharp
class C
{
    void M()
    {
    }
#if !NET
    void N()
    {
    }
#endif
    void O()
    {
    }
}
```

Before (`main`): both unchanged.

After, A (the draft, Q4-A): no blank line behind any directive directly in front. Input 1 becomes:
```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif
namespace N;

class C
{
    void M()
    {
    }
#if NET
    void N()
    {
    }
#endif
    void O()
    {
    }
}
```
Input 2 stays unchanged.

After, B (Q4-B, as behind a statement that ends with `}`): the blank line goes behind the last directive. Input 1 becomes:
```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif

namespace N;

class C
{
    void M()
    {
    }
#if NET
    void N()
    {
    }
#endif

    void O()
    {
    }
}
```
Input 2 becomes:
```csharp
class C
{
    void M()
    {
    }
#if !NET

    void N()
    {
    }
#endif

    void O()
    {
    }
}
```

After, C (recommended): a blank line behind a directive that closes a conditional group (`#endif`), none behind one that opens a group in front of the member. Input 1 is as in B. Input 2 becomes:
```csharp
class C
{
    void M()
    {
    }
#if !NET
    void N()
    {
    }
#endif

    void O()
    {
    }
}
```

In every option, `#pragma` followed by a comment gets the blank line behind `#pragma`, as Q4 shows, and the same answer decides switch sections.

Why C: `#endif` ends the group of the code above it, so the code below is not part of it and is separated as usual (here the decided blank line behind the using block). An opening directive groups the member behind it with its condition. A keeps `namespace N;` against `#endif`, and B pushes a blank line between `#if !NET` and the member it guards.

**S6 · Code fix · RH5110 Generic type constraints should be on their own line with proper indentation, on a type with members**

Input:
```csharp
class Repository<T> where T : class
{
    private int _count;

    private int _limit;
    public int Count => _count;
    public void Add(T item)
    {
    }
}
```

Before (`main`, `scripts/apply-fix.sh RH5110`): only the constraint moves. The members stay as written.
```csharp
class Repository<T>
    where T : class
{
    private int _count;

    private int _limit;
    public int Count => _count;
    public void Add(T item)
    {
    }
}
```

After, A (recommended, the draft; the fix formats the whole type as the formatter does):
```csharp
class Repository<T>
    where T : class
{
    private int _count;
    private int _limit;

    public int Count => _count;

    public void Add(T item)
    {
    }
}
```

After, B: as Before. The fix leaves the gaps between members as written. This needs a change to the fix outside the run's issues.

Why A: the fix already lays the whole type out as the formatter does, so its result stays what the formatter writes. The change doc lists this under *Visible output changes*, and no answer names code fixes, so it is asked unless the lead records it as following the answered pattern.

### Internal choices

- **A spec claim that is not true for one rare class.** FMT-BLANK-021 says "Every member starts its own line before this phase runs (FMT-BREAK-007)". FMT-BLANK-023 and FMT-BLANK-024 say the same about FMT-BREAK-064. A member or header element behind a multi-line `/* */` comment that ends on its line keeps sharing that line (`m1`, `m3`; FMT-BREAK-019 and SHARED-COMMENT-012). Recommend stating that no blank line is inserted there and the gap stays as written. This is a rare class, and nothing visible is in question.
- **Accessors.** The draft's non-goals name only enum members. `a1.cs` shows two accessors with block bodies, `get { … }` directly followed by `set { … }`, kept without a blank line today. The maintainer's list was complete, so recommend naming "the accessors of an accessor list" as a non-goal too.
- **FMT-BLANK-021, the type behind top-level statements.** It says "a type declaration behind the last top-level statement gets the blank line". A namespace can follow top-level statements as well (`a2_toplevel_ns.cs` compiles). Recommend "a type or namespace declaration".
- **FMT-BLANK-025's Why.** It argues from SHARED-BLANK-003, which says a directive does not exempt the pair. Its body follows FMT-BLANK-004's suppression instead. Recommend aligning the wording once S5 is answered.
- **FMT-BLANK-021's list of owners.** It restates the member-list owners that FMT-BREAK-007 and `MemberLineStartRewriter` already name. Recommend referencing FMT-BREAK-007's lists rather than stating them a second time.

### Issue goals

- **"Proposed" and "unless the maintainer decides otherwise".** The issue proposes a blank line only when one member spans several lines, and leaves single-line members as written. Both are superseded by the maintainer's answer (every two members, fields together). Dropped by the answer, so nothing is newly in question.
- **"Done when".** The spec in `blank-lines.md` plus tests. Keep it.

### Architecture findings

_None._ The RH5020 disagreement is FC-013. `squad/findings.md` keeps it an ordinary finding (S1, plus a follow-up for statements).

### Follow-up candidates

**F1 · Formatter / RH5020 Comments should be preceded by a blank line · a comment glued in front of a statement** (pre-existing on `main`, outside both issues)

Input:
```csharp
class C
{
    void M(int a)
    {
        a++;
        /* x */ a++;
    }
}
```

Before (`main`): the formatter leaves the code unchanged, and the rule reports `/* x */` (`stmt.cs(6,9)-(6,16)`).

After, A (recommended): the formatter inserts a blank line above a comment glued at the start of a line, as for a comment on its own line, and the rule stays.

After, B: the rule stops reporting a comment glued to the code behind it on the same line, and the formatter stays.

Why A: the comment starts its line and reads as a comment of its own. Whichever S1 answer the maintainer gives can decide this the same way.

**Note on the spec author's follow-up** (extern alias directives and file attribute lists). The survey said option A's list is complete, so the current answer for those gaps is "as written". The follow-up would ask to change a decided output, not fill an open gap. The lead decides whether it is still worth filing.

## thoenissen/Reihitsu#2065

### Premise

Real, as #2177. The intake check shows `class C` and `class D;` without a blank line, and a block-scoped namespace with `class A{}` and `class B{}` the same way. Reached through the CLI and whole-document formatting, and inside a node formatted by the `RH5110` fix on an enclosing type.

### Mechanism and candidates

_N/A._ The same dispatch as #2177. A type declaration is a member of a compilation unit, a namespace, or a type.

### Breaking inputs

Covered by #2177 items 1–3 and 7–8: types top-level, in block and file-scoped namespaces, and nested; every type kind, enum, and delegate; types behind top-level statements (Q2); comments, attribute lists, and directives between types (S5). The structural-transforms examples whose output gains the blank line (`class D` behind `} /* d */`, and `/* g */ class F`) pin the comment-behind-brace cells once their tests are updated. None found for the new gap itself.

### Surfaces

As #2177.

### Refuse option

As #2177. Not rare: the 1,833 file-level occurrences include types.

### Output questions

None beyond the batch. Q1 (namespaces) and S5 (a type behind `#endif`) decide this issue's open cases.

### Internal choices

As #2177.

### Issue goals

- "Delegate is out of scope unless the spec says otherwise": drop it. The answer's "between two types" and "between every two members" cover delegates, and the spec includes them, so nothing new is in question.
- "Open for the spec: nested types, types in different parts of a file, comments/directives/attributes": settled by FMT-BLANK-021 and by S5.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- Scratch fixtures under `/tmp/sk/` (deleted after this handover). Commands used: `scripts/format.sh`, `scripts/apply-fix.sh --diagnostics-only RH5020`, `scripts/apply-fix.sh RH5110`, and `scripts/compile-fixture.sh`. Every quoted input compiles.
- The run stays in the behavior-change lane. No new rule is needed.
