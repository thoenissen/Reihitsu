# Milestone 1.9.0 survey — formatter completeness for trivia-free code

Step 2 of the pilot "decide per area first": one complete case list for milestone 17 (1.9.0), one question round on the open output decisions, then small implementation runs. Read-only: nothing was committed, pushed, or written to the tracker.

Measured on origin/main `962b68507` (2026-12-11) with `scripts/trivia-free.sh` (no arguments: this repository's `src/` and a shallow clone of `thoenissen/Scruffy` at `42aefdfcf994`). Issues: the 24 open issues of milestone 17, bodies and comments. Specs: `sdd/specs/formatter/` (blank lines, line breaks, horizontal spacing, indentation, using directives), `sdd/specs/shared/` (fluent-chain layout, configured limits, trailing commas), RH0001, and the RH5xxx/RH6xxx rule pages.

## Measurement

| | `src/` | Scruffy | Total |
|---|---:|---:|---:|
| Files | 981 | 893 | 1,874 |
| Skipped as generated | 0 | 1 | 1 |
| Excluded for directives | 2 | 7 | 9 |
| Measured | 979 | 885 | 1,864 |
| Refused, formatter errors, minifier failures, invalid output | 0 | 0 | 0 |
| **Passed (B == A)** | **5 (0.5 %)** | **5 (0.6 %)** | **10 (0.5 %)** |

`TRIVIA-FREE: 10 / 1864 passed (0.5 %)` — unchanged from the first measurement (69c6a114c, 10 / 1,851). The changes since then did not close any measured class. The 10 files that pass hold only using directives. The tool reports 43 differing gap classes in `src/` and 60 over both corpora. No class is a `break-extra` or a `blank-extra`, so the formatter never wraps more, or inserts more blank lines, than the author did.

What-if pass rates (the first measurement's harness re-run on `962b68507`; a file passes when all of its differences fall in the classes fixed so far):

| Assume fixed (cumulative) | `src/` | Scruffy | Total |
|---|---:|---:|---:|
| Blank lines behind usings, behind the namespace line, between types (cases 2, 3) | 10.7 % | 20.7 % | 15.5 % |
| + blank line between members when one is multi-line (case 1, 5,738 gaps) | 23.7 % | 41.5 % | 32.1 % |
| + blank line between single-line members too (case 1 with answer 1A, 1,587 gaps) | | | 42.4 % |
| + spacing, enum, using/attribute, stacked using (cases 14–22) | | | 46.2 % |
| + every authored or consequential class accepted (wraps, authored blank lines, columns) | 100 % | 100 % | 100 % |

Line volume: A has 127,323 lines and B 102,216; lines over 150 characters: 2,030 in A, 4,867 in B; longest B line 3,406 characters (Scruffy), 1,385 (`src/`).

### Gap classes, grouped into cases

Counts are occurrences / files over both corpora. The tool's class name is "kind in smallest node holding both tokens". Each example shows the trivia-free input, then today's output on it (B), then the output on the commented-out original (A).

**Blank lines outside statements (never inserted).**

| Tool class | Occurrences / files |
|---|---:|
| `blank-missing in ClassDeclaration` (+ Struct 28/4, Record 29/5, RecordStruct 13/3, Interface 25/6) | 7,230 / 1,454 (+95 / 18) |
| `blank-missing in FileScopedNamespaceDeclaration` | 1,846 / 1,846 |
| `blank-missing in CompilationUnit` | 1,728 / 1,723 |
| `blank-missing in SwitchStatement` (+ SwitchSection 3/1) | 101 / 32 |

```csharp
// M
using System;namespace N;class C{private bool _isRecursive;private int _increments;void M(){}}class D{}
// B
using System;
namespace N;
class C
{
    private bool _isRecursive;
    private int _increments;
    void M()
    {
    }
}
class D;
// A: one blank line behind the using, behind the namespace line, between all three members, and between the types
```

Both corpora separate every pair of single-line members (fields, auto-properties) with a blank line: a line scan over the authored files found 402 such pairs in `src/` and 839 in Scruffy separated by a blank line, and none written directly one below the other. (Every one of them is documented, and RH8303 requires a blank line in front of a documentation comment that follows a member, so the corpora show no undocumented run.)

**No wrapping by width.** On trivia-free input the formatter keeps every construct on one line.

| Tool class | Occurrences / files |
|---|---:|
| `break-missing in SimpleMemberAccessExpression` (+ ConditionalAccess 17/17) | 4,067 / 399 |
| `break-missing in ArgumentList` (+ TupleExpression 17/9) | 2,180 / 355 |
| `break-missing in LogicalAndExpression` / `LogicalOrExpression` | 1,673 / 471 and 931 / 308 |
| `break-missing in ConditionalExpression` | 872 / 219 |
| `break-missing in ParameterList` (+ BaseList 2/2) | 623 / 89 |
| `break-missing in CollectionExpression` (+ ArrayInitializer 33/1, ImplicitArrayCreation 2/1) | 404 / 26 |
| `break-missing in OrPattern` (+ AndPattern 2/2, IsPattern 1/1) | 349 / 41 |
| `break-missing in` Coalesce 39/21, BitwiseOr 28/4, Equals 18/6, Add 5/4, NotEquals 2/2, Divide 2/1 | 94 |
| `break-missing in PropertyPatternClause` (+ RecursivePattern 9/6, Subpattern 1/1) | 24 / 6 |
| consequential `indent in …` (AnonymousObjectCreation 1,056, Block 316, ObjectInitializer 302, ArgumentList 98, SwitchExpression 75, ObjectCreation 67, SimpleLambda 62, If 33, Conditional 6, Else 6, ForEach 4, Lock 2, Using 1) | 2,028 |

```csharp
// M
return name.Length==1&&name!="_";
// B
return name.Length == 1 && name != "_";
// A
return name.Length == 1
       && name != "_";
```

The `indent` classes are consequences: an initializer, anonymous object, or lambda block aligns to its keyword or lambda (FMT-INDENT-022, -024, -028), which on an unwrapped line stands far to the right. They need no work of their own. Of the 11,301 wrap gaps, 7,766 have a B line over 150 characters; the other 3,535 are wraps the author made on a line that fits at 150 (question 4).

**Enum members on one line.** `break-missing in EnumDeclaration`: 393 / 61.

```csharp
// M
internal enum EditKind{Equal,Delete,Insert}
// B
internal enum EditKind
{
    Equal, Delete, Insert
}
// A: one member per line (every enum in both corpora is written so)
```

**Spacing pairs no rule covers** (the input's empty separator is kept).

| Tool class | Pair | Occurrences / files |
|---|---|---:|
| `space in PropertyPatternClause` | `is string{Length:1}` → `is string {Length: 1 }` | 258 / 122 |
| `space in MethodDeclaration` (+ PropertyDeclaration 2/1) | `static(int A,int B)M()` → `static(int A, int B) M()` | 28 / 22 |
| `space in SwitchExpression` | `N(x)switch{…}` → `N(x)switch` | 19 / 16 |
| `space in ArrayInitializerExpression` | `new byte[]{1,2}` → `new byte[] {1, 2 }` | 15 / 9 |
| `space in CatchFilterClause` | `catch(E)when(b)` → `catch (E) when(b)` | 10 / 7 |
| `space in RangeExpression` | `text[from .. to]` → `text[from .. to]` (A: `text[from..to]`) | 10 / 5 |

**Line-level defects.**

| Tool class | Shape | Occurrences / files |
|---|---|---:|
| `break-missing in CompilationUnit` | `using System;[assembly:CLSCompliant(true)]` stays on one line | 6 / 6 |
| `break-missing in UsingStatement` + `indent in UsingStatement` | `using(…)using(…){}` stays on one line, no space behind `)`, block one level too deep | 1 / 1 (+1) |

**Authored blank lines** (a blank line the author wrote where no rule asks for one, kept by A and impossible to derive for B).

| Tool class | Occurrences / files |
|---|---:|
| `blank-missing in Block` (statement grouping) | 1,898 / 578 |
| `blank-missing in SwitchExpression` (between arms) | 74 / 5 |
| `blank-missing in CollectionExpression` / `AnonymousObjectCreationExpression` | 8 / 4 |

## Case list

"Spec decides?" means a spec or a recorded maintainer decision already fixes the output, so the case is implementation only. "Q" is the question below that decides it.

| # | Gap | Count (occ. / files) | Issue | Spec decides? | Q |
|---|---|---:|---|---|---|
| 1 | Blank line between two members of a type (5,738 with a multi-line member, 1,587 between single-line members) | 7,325 / ≈1,470 | #2177 | No — blank lines between members are a non-goal of `blank-lines.md` | 1 |
| 2 | Blank line behind a file-scoped namespace declaration, and between two type declarations | 1,846 / 1,846 | #2177, #2065 | No | 1 |
| 3 | Blank line behind the using block (before a namespace, type, attribute list, or top-level statement) | 1,728 / 1,723 | #2177 | No — `using-directives.md` leaves it to FMT-BLANK, which has no requirement | 1 |
| 4 | Blank line between two switch sections when the first ends with `}` | 104 / 33 | **no issue** | No | 1 |
| 5 | Width: member-access chains | 4,084 / 416 | #2176 | No — line-breaks non-goal; SHARED-CHAIN-002 "only the author wraps a chain" | 2, 3, 4 |
| 6 | Width: argument lists, tuples | 2,197 / 364 | #2176 | No (layout once wrapped is decided: one per line, aligned) | 2, 3, 4 |
| 7 | Width: `&&` / `\|\|` | 2,604 / 779 | #2176 | No | 2, 3, 4 |
| 8 | Width: conditional `? :` | 872 / 219 | #2176 | No | 2, 3, 4 |
| 9 | Width: parameter lists, base lists | 625 / 91 | #2176 | No | 2, 3, 4 |
| 10 | Width: pattern combinators `or` / `and` | 352 / 44 | #2176 | No | 2, 3, 4 |
| 11 | Width: other binary operators (`??`, `\|`, `==`, `!=`, `+`, `/`) | 94 / 38 | #2176 | No | 2, 3, 4 |
| 12 | Width: collection expressions, array initializers, property patterns | 473 / 41 | #2176 | No | 2, 3, 4 |
| 13 | Columns that follow from 5–12 (initializers, anonymous objects, lambda blocks) | 2,028 | — | Yes — FMT-INDENT-022/024/028; no work of its own | — |
| 14 | Enum members one per line | 393 / 61 | #2178 | No — enum member lists are a line-breaks non-goal | 5 |
| 15 | Space inside one-line property-pattern braces | 258 / 122 | #2179 | No | 6 |
| 16 | Space inside one-line initializer braces (`new byte[] { 1, 2 }`, `new[] { 1, 2 }`) | 15 / 9 | #1440, #2179 | **Yes** — a decided behavior change (`horizontal-spacing.md` non-goal names #1440) | — |
| 17 | Space between a modifier and a tuple type (`static (int, int) M()`, `public (int, int) G;`) | 30 / 23 | #2179, #1440 (comment item 1) | No | 6 |
| 18 | Space between `)` / `]` and `switch` | 19 / 16 | #2179 | No | 6 |
| 19 | Space behind `when` (`when (b)`, `when !b`, `when -i`) | 10 / 7 | #2153 | No — a listed non-goal | 6 |
| 20 | Range `..`: no space on either side (`s[..1]`, `text[from..to]`) | 10 / 5 | #2179 | No | 6 |
| 21 | Using directive and assembly attribute list on one line | 6 / 6 | #2180 | **Yes** — one directive per line, attribute list on its own line (RH5501) | — |
| 22 | Stacked `using` statements: line break, space, indentation | 2 / 1 | #2180 | **Yes** — every statement starts its own line, block indentation | — |
| 23 | Authored blank lines between statements, switch-expression arms, collection elements | 1,980 / ≈585 | no issue | Kept by FMT-BLANK-014; no rule can derive them | 4 |
| 24 | Authored wraps on a line that fits the limit | 3,535 (at 150) | #2176 | No — #2176 lists it as open | 4 |
| 25 | `arr [0]`, `M (a)`, `typeof (C)`, `global :: X` (not reachable from trivia-free input) | — | #1440 | **Yes** — decided behavior change | — |
| 26 | `ref` / `ref readonly` in front of a declaration's tuple type, and a wrapped `ref` | — | #1550 | No | 6, 7 |
| 27 | Empty statement behind a label: `case 1:;` | — | #1559 | No | 6 |
| 28 | A token or wrap left alone on its line: `global⏎using`, `=>` of a kept async body, `yield⏎return`, `..` alone, `orderby` after a comma, `int⏎?`, a member's `;`, `[B⏎]` | — | #2097 #2098 #2103 #2104 #2105 #2106 #2108 #2172 | No — each issue is an output question with a recommendation | 7 |
| 29 | A `return`/`throw`-only switch section with a multi-line label braces the switch | — | #1659 | No | 8 |
| 30 | A deconstruction declaration counts as a local declaration for blank lines | — | #1095 | **Yes** — decided (round 4, reading B) | — |
| 31 | Switch-brace maintenance: inserted braces write no layout of their own, unreachable brace removal, FMT-STRUCT-003 Why text | — | #1518 #950 #1538 | **Yes** — internal / docs | — |
| 32 | `case(1)` gets one space behind `case` | — | #1928 | **Done** — FMT-SPACE-033 shipped in #2152; the issue is still open | — |

Cases 1–24 are measured; 25–32 are the milestone's other issues, which trivia-free input does not reach (their inputs carry a space or a line break that the minifier never writes). Cases without an issue: **4** (switch-section blank line, can be folded into #2177), **23** (authored blank lines — needs none if question 4 is answered A), and the width sub-issues that #2176 says it may split into (see the runs). #1928 is a close candidate.

Two notes from the evidence:

- The trivia-free goal and the existing specs collide in two places: `line-breaks.md` ("Starting a wrap because a line is long" and "enum member lists" are non-goals) and SHARED-CHAIN-002 ("Only the author wraps a chain"). Answers to questions 2–5 change those requirements, so each run needs a change doc.
- The CLI spec lists reading `reihitsu.json` as a non-goal, and RH0001 knows only the sections `copyright`, `design`, and `naming`. Any line-length setting changes both.

## Questions

Ready to post as one message. Numbered `1`–`8`, options `1A`, `1B`, …

---

The milestone 1.9.0 survey is done: on today's `main`, 10 of 1,864 files pass the trivia-free measurement (0.5 %). The gaps fall into blank lines between members and at file level, no wrapping by line width, enum members on one line, and a handful of spacing pairs. The questions below are every open output decision of the milestone. Two cases are already decided and need no answer: the using directive or stacked `using` that stays on one line (#2180), and the space inside one-line initializer braces (#1440). Answer like `1A, 2A, 3A, …`.

**1 · Formatter · blank lines at file level, between members, and between braced switch sections** (#2177, #2065)

Input:
```csharp
using System;namespace N;class C{private int _a;private int _b;public int P{get;}public C(){_a=1;}void M(int x){switch(x){case 1:{M(2);break;}default:{M(3);break;}}}}class D{}
```

Before (`main`):
```csharp
using System;
namespace N;
class C
{
    private int _a;
    private int _b;
    public int P { get; }
    public C()
    {
        _a = 1;
    }
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }
            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
class D;
```

After, A (recommended) — one blank line behind the using block, behind a file-scoped namespace line, between two types, between **every** two members, and between two switch sections when the first ends with `}`:
```csharp
using System;

namespace N;

class C
{
    private int _a;

    private int _b;

    public int P { get; }

    public C()
    {
        _a = 1;
    }

    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }

            default:
                {
                    M(3);

                    break;
                }
        }
    }
}

class D;
```

After, B — as A, but between two members only when at least one of them spans several lines. Consecutive single-line members (fields, auto-properties, abstract or interface members) keep whatever the author wrote:
```csharp
class C
{
    private int _a;
    private int _b;
    public int P { get; }

    public C()
    {
        _a = 1;
    }
    …
```

After, C — as B, and a blank line the author wrote between two single-line members is removed (runs of single-line members are always written together).

The boundaries are the same in every option. A blank line is only inserted, never removed (except in C). There is still no blank line behind an opening `{` or before a closing `}`, and enum members get none. The list of places in A is complete.

Why A: both corpora separate every pair of single-line members (1,241 pairs, none written together), so A reproduces all authored code, and the output no longer depends on how the author wrote the gap.

**2 · Formatter · the line-length setting: where it lives and its default** (#2176)

Input: any line that is longer than the limit, for example this 129-character line:
```csharp
return repository.Exists(ownerId) && repository.HasItems(ownerId) && string.IsNullOrWhiteSpace(name) == false && items.Count > 0;
```

Before (`main`): unchanged. No line is ever wrapped because it is long.

After, A (recommended) — `reihitsu.json` gets a section `formatting` with the setting `maximumLineLength`, default **150**. The CLI reads the nearest `reihitsu.json` above each file and takes `--max-line-length <n>` to override it, and the code fixes read the same file the analyzers already read:
```json
{ "formatting": { "maximumLineLength": 150 } }
```
The input above fits at 150 and stays one line. At 120 it wraps (question 3).

After, B — as A, default **120**.

After, C — `.editorconfig` `max_line_length` (the key editors draw their guide from), default 150. The code fixes read it from the analyzer configuration, and the CLI parses `.editorconfig`.

After, D — as A, but with no default: the formatter wraps only when the setting is present.

Why A: of the authored lines, 98.9 % (`src/`) and 98.7 % (Scruffy) fit 150 against 94.6 % and 96.8 % at 120. Continuation lines in this style align deep to the right, so 120 forces many more wraps. `reihitsu.json` is already the project's validated configuration file. No analyzer reports an over-long line in any option. Say so if you want one.

**3 · Formatter · which construct breaks first when a line is too long** (#2176)

Input (example at a limit of 80, to keep it short):
```csharp
if (IsAvailable(configuration.Name, configuration.Owner, token) && HasPermission(user, configuration.Owner, PermissionKind.Write))
var names = repository.GetQuery().Where(obj => obj.IsActive).Select(obj => obj.Name).ToList();
```

Before (`main`): unchanged.

After, A (recommended) — outermost first. The construct highest in the expression is broken first, into its existing multi-line form: each chain link, argument, parameter, operand, or element on its own line, never only some of them. Each resulting line is then checked again, working inward. Operators lead their continuation line, as today:
```csharp
if (IsAvailable(configuration.Name, configuration.Owner, token)
    && HasPermission(user, configuration.Owner, PermissionKind.Write))
var names = repository.GetQuery()
                      .Where(obj => obj.IsActive)
                      .Select(obj => obj.Name)
                      .ToList();
```

After, B — a fixed order by kind, whatever the nesting: chain links first, then argument and parameter lists, then binary operators and `? :`, then patterns and collections:
```csharp
if (IsAvailable(configuration.Name,
                configuration.Owner,
                token) && HasPermission(user,
                                        configuration.Owner,
                                        PermissionKind.Write))
var names = repository.GetQuery()
                      .Where(obj => obj.IsActive)
                      .Select(obj => obj.Name)
                      .ToList();
```

The break points are member-access chains, argument lists, parameter lists, binary and logical operators (`??` included), `? :`, the pattern combinators `or` and `and`, collection expressions and initializers (one element per line), property patterns, tuples, and base lists. This list is complete. A line without a break point, such as one long string literal, stays long.

Why A: it breaks where the reader's structure is, and it gives the layout the authored code in both corpora already shows (`&&` chains, then arguments). B splits inner argument lists while the outer `&&` stays on one line.

**4 · Formatter · a wrap or blank line the author wrote where the line fits** (#2176)

Input (authored; the line fits the limit):
```csharp
return body != null
       || expressionBody != null;
```

Before (`main`): unchanged.

After, A (recommended) — kept. Only a line over the limit is wrapped. An authored wrap that fits stays, and so does a wrap the formatter itself inserted earlier:
```csharp
return body != null
       || expressionBody != null;
```

After, B — joined. The output no longer depends on the author's line breaks. Every wrap that fits is undone:
```csharp
return body != null || expressionBody != null;
```

In both options, a blank line the author wrote between statements, switch-expression arms, or collection elements is kept. No rule can tell which statements belong together (1,980 occurrences in the corpora).

Why A: B rewrites about 3,535 deliberate wraps in the two corpora on the first run, and the analyzers accept both layouts. Pick B if the output must be independent of the input's layout. With A, the measurement counts a kept authored wrap within the limit and a kept authored blank line as accepted rather than as a failure.

**5 · Formatter · enum members** (#2178)

Input:
```csharp
enum E{A,B,C}enum F{None=0,Read=1,Write=2}
```

Before (`main`):
```csharp
enum E
{
    A, B, C
}
enum F
{
    None = 0, Read = 1, Write = 2
}
```

After, A (recommended) — every member on its own line, always:
```csharp
enum E
{
    A,
    B,
    C
}

enum F
{
    None = 0,
    Read = 1,
    Write = 2
}
```

After, B — one per line only when the member list does not fit the line limit. Otherwise the members share one line, as Before.

After, C — as today: the author's line breaks are kept.

Why A: every enum in both corpora is written one member per line (393 gaps in 61 files), and A needs no width decision. (The blank line between the two enums is question 1.)

**6 · Formatter · spacing for token pairs no rule covers** (#2179, #2153, #1440, #1550, #1559)

Input → Before (`main`) → After as proposed:

| Row | Input | Before | Proposed |
|---|---|---|---|
| a | `o is string{Length:1}` | `o is string {Length: 1 }` | `o is string { Length: 1 }` |
| b | `static(int A,int B)M()`, `public(int,int)G;` | `static(int A, int B) M()`, `public(int, int) G;` | `static (int A, int B) M()`, `public (int, int) G;` |
| c | `ref(int,int)r=ref t;`, `ref readonly(int,int)M()` | unchanged | `ref (int, int) r = ref t;`, `ref readonly (int, int) M()` |
| d | `N(i)switch{…}` | `N(i)switch` | `N(i) switch` |
| e | `catch(E)when(b)`, `case 2 when!b:`, `case 3 when-i>0:` | `when(b)`, `when!b`, `when-i > 0` | `when (b)`, `when !b`, `when -i > 0` |
| f | `s[ .. 1]`, `text[from .. to]` | `s[.. 1]`, `text[from .. to]` | `s[..1]`, `text[from..to]` |
| g | `case 1:;break;` | `case 1:;break;` | `case 1: ;break;` |

The boundary for row f: a spread element in a collection expression keeps its space, `[.. items]`, and only the range operator is tight. The boundary for row g: the empty statement and the statement behind it stay on one line as written, and only the gap behind the label's colon changes. The list is complete for this milestone.

- **6A (recommended)** — every row as proposed.
- **6B** — as proposed, except the rows you name, which keep Before.
- **6C** — no row changes. Each pair keeps the author's gap, collapsed to one space at most.

Why A: each proposal spaces the pair like its nearest decided neighbour: `{ get; }` braces, `is (`, `case (`, `if (`, a parameter's `ref (int, int)`, and the tight `[..1]` index.

**7 · Formatter · a token left alone on its own line by an authored wrap** (#2097, #2098, #2103, #2104, #2105, #2106, #2108, #2172)

None of these occur in trivia-free input. They are wraps an author made, and today the formatter keeps them as written.

| Row | Input | Before (`main`) | After, A (recommended) |
|---|---|---|---|
| a | `global⏎    using System;` / `using static⏎    System.Math;` | kept, continuation indent | `global using System;` / `using static System.Math;` |
| b | `async T RunAsync()⏎    => await T.Delay(1);` (alias task type) | kept | `async T RunAsync() => await T.Delay(1);` |
| c | `yield⏎    return 1;` | kept | `yield return 1;` |
| d | `var r = 1⏎    ..⏎    2;` | kept | `var r = 1..2;` |
| e | `orderby y,⏎-y` | kept, continuation column | `orderby y, -y` |
| f | `int⏎    ? n`, `int⏎    * p`, `List⏎    <int> l` | kept | `int? n`, `int* p`, `List<int> l` |
| g | `using System⏎    ;`, `void M()⏎    ;`, `record R(int X)⏎    ;` | kept | `;` joined onto the declaration's line |
| h | `[B⏎]` | `[B⏎ ]` (the `]` shifts one column) | `[B]` |
| i | `ref⏎(int, int) r2 = ref t;` | `ref` alone on its line | `ref (int, int) r2 = ref t;` |

- **7A (recommended)** — every row joined as shown.
- **7B** — joined, except the rows you name, which stay as written.
- **7C** — every row stays as written (today).

Why A: each is one construct whose break carries no meaning, and the formatter already joins the same gap in neighbouring constructs. With 4B these would be joined anyway.

**8 · Formatter · a `return`- or `throw`-only switch section with a multi-line label** (#1659)

Input:
```csharp
switch (o)
{
    case Point
    {
        X: 1
    }:
        return;
    case string s:
        B();
        break;
}
```

Before (`main`), and B (recommended):
```csharp
switch (o)
{
    case Point
    {
        X: 1
    }:
    {
        return;
    }
    case string s:
    {
        B();
        break;
    }
}
```

After, A — the section stays bare and does not brace the switch, as a `break`-only section does:
```csharp
switch (o)
{
    case Point
    {
        X: 1
    }:
        return;
    case string s:
        B();
        break;
}
```

Why B: the output is already specified and stable, and a `return` or `throw` carries control flow that the reader may want scoped.

---

## Runs after the answers

At most three issues per run, one mechanism per run, in this order. Runs that edit the same phase and spec are serialized. Runs on different phases can overlap.

| Run | Issues | Mechanism (phase / spec) | Needs | Lane |
|---|---|---|---|---|
| R1 | #2180 | Line breaks: using directive and file attribute, stacked `using` (`LineBreakPhase`, `line-breaks.md`, `indentation.md`) | nothing — can start now | bug-fix |
| R2 | #2177, #2065 (+ case 4: fold the switch-section blank line into #2177 by a comment) | Blank lines between members, at file level, between braced sections (`BlankLinePhase`, `blank-lines.md`) | Q1 | behavior-change |
| R3 | #1440 (remainder), #2179, #2153 | Spacing (`HorizontalSpacingPhase`/`SpacingPolicy`, `horizontal-spacing.md`) | Q6 (#1440 rows decided) | behavior-change |
| R4 | #1550, #1559 | Spacing for `ref` tuple types and the label colon; the wrapped-`ref` join of #1550 runs with R7 | Q6 | behavior-change |
| R5 | #2178 | Enum members one per line (`LineBreakPhase`) | Q5 | behavior-change |
| R6 | new issue (from #2176) | The setting: `reihitsu.json` `formatting` section in RH0001, CLI reading of `reihitsu.json` and `--max-line-length`, plumbing into the formatter and the code fixes. No wrapping yet | Q2 | behavior-change |
| R7a | new issue (from #2176) | Width wrap engine plus chains, argument lists, parameter lists, in the order of Q3 | Q2–Q4, R6 | behavior-change |
| R7b | new issue (from #2176) | Width wrapping of binary/logical operators, `? :`, `or`/`and` patterns | R7a | behavior-change |
| R7c | new issue (from #2176) | Width wrapping of collections, initializers, property patterns, tuples, base lists (and #2178 B if chosen) | R7a | behavior-change |
| R8 | #2103, #2104, #2108 | Joins of a token left alone (triage's run) | Q7 | behavior-change |
| R9 | #2097, #2105, #2106 | Joins inside one construct (triage's run) | Q7 | behavior-change |
| R10 | #2098, #2172 (+ the wrapped-`ref` join of #1550) | Joins of a head/arrow and an attribute list's `]` | Q7 | behavior-change |
| R11 | #1518, #950 | Switch-case brace rewriter: brace placement through the line-break phase, unreachable removal path | nothing | bug-fix |
| R12 | #1659, #1538 | Switch section bracing rule; FMT-STRUCT-003 Why text | Q8 | behavior-change |
| R13 | #1095 | Deconstruction as local declaration (analyzer RH5029/RH5021 + `BlankLinePhase`) | nothing (decided) | behavior-change |
| — | #1928 | Verify FMT-SPACE-033 (#2152) covers `case(1)or(2)` → `case (1) or (2)` and close | nothing | — |
| — | new tooling issue, if 4A | `trivia-free.sh` reports kept authored wraps within the limit and kept authored blank lines as accepted, separate from failures | Q4 | tooling |

File conflicts and order:

- `LineBreakPhase` / `line-breaks.md`: R1 → R5 → R8 → R9 → R10 → R7a–c. The joins come before the wrap engine, so it starts from their settled gaps. R7 also rewrites SHARED-CHAIN-002 and touches `indentation.md`.
- `BlankLinePhase` / `blank-lines.md`: R2 → R13. After R2 (answer 1A), the what-if pass rate is 42.4 %; after R1–R5, 46.2 %. The rest is width wrapping and authored layout (question 4).
- `HorizontalSpacingPhase` / `horizontal-spacing.md`: R3 → R4.
- `SwitchCaseBraceRewriter` / `switch-case-braces.md`: R11 → R12. R2's switch-section blank line touches the same output, so it goes before R11 or in its own commit.
- RH0001, `configured-limits.md`, `cli/reihitsu-format.md`: R6 only.

Impact order: R2 (≈9,000 gaps, nearly every file), then R7a–c (≈11,300 wrap gaps plus 2,028 consequential columns), then R3/R4, R5, and R1. R1 runs first because it needs no answer.
