# Shared — Using directive ordering

| | |
|---|---|
| ID prefix | SHARED-USING |
| Status | Active |
| Code owners | `UsingDirectiveOrderingUtilities`, `UsingDirectiveOrderingSafety`, `UsingDirectiveOrderingGroup`, `UsingDirectiveCodeFixUtilities` |
| Uses | SHARED-DIAG-002, SHARED-DIAG-003, SHARED-DIAG-008, SHARED-DIAG-010, SHARED-FIX-008, FMT-PIPE-007, FMT-PIPE-030, FMT-USING-004, FMT-USING-006, FMT-USING-009, FMT-USING-011, FMT-USING-012, FMT-USING-013, FMT-BLANK-013, FMT-UNSUP-002, FMT-UNSUP-017, FMT-UNSUP-026, FMT-UNSUP-027, FMT-DOC-003, SHARED-FIX-009 |

This spec covers the using-directive policy that the analyzer and the formatter must agree on: which using blocks may be reordered at all, how directives are grouped, the order of the groups, and the order within a group. The analyzer rules RH7201 (System directives first), RH7202 (alias directives last), RH7203 (alphabetical by namespace), RH7204 (aliases alphabetical by alias name), RH7205 (static directives between regular and alias directives), RH7206 (static directives alphabetical), and RH7207 (organized into groups) report against this policy; their code fixes and the formatter's FMT-USING phase produce it.

## Non-goals

- How the formatter rebuilds the trivia of a reordered block — header comments, attached comments, trailing comments, and one directive per line. That is formatter-only and specified in FMT-USING.
- Which directive a rule reports and where — each rule's own spec.
- Placement of using directives inside or outside a namespace, and removal of unused or duplicate directives.

## Requirements

### SHARED-USING-001 — Every using block is ordered on its own

Analyzer and formatter MUST treat the using directives of the compilation unit, of each block-scoped namespace, and of each file-scoped namespace as separate blocks, and MUST NOT move a directive from one block into another. A block with fewer than two directives has no order to check.

Why: A using directive's meaning depends on the scope it is declared in; moving it between scopes can change name lookup. Every rule and the formatter therefore look at one block at a time.

Example:

```csharp
using System.Linq;
using System;

namespace N
{
    using Reihitsu.Core;
    using System.Text;

    class C
    {
        int x;
    }
}
```

```csharp
using System;
using System.Linq;

namespace N
{
    using System.Text;

    using Reihitsu.Core;

    class C
    {
        int x;
    }
}
```

### SHARED-USING-002 — Global directives come first

Within a block, analyzer and formatter MUST place every `global using` directive before every non-global directive, regardless of kind or namespace. Global and non-global directives MUST NOT share a group (SHARED-USING-004).

Why: Global usings apply to the whole compilation and are a different kind of declaration from the file's own imports; keeping them in a leading section makes them easy to find and keeps a local `System` directive from being sorted between them.

Example:

```csharp
using System;
global using Microsoft.CodeAnalysis;
global using System.Linq;

class C
{
    int x;
}
```

```csharp
global using System.Linq;

global using Microsoft.CodeAnalysis;

using System;

class C
{
    int x;
}
```

### SHARED-USING-003 — Regular, then static, then alias directives

Within the global and within the non-global section, analyzer and formatter MUST order the directive kinds as regular namespace directives first, then `using static` directives, then alias directives (`using A = …;`), as classified by `UsingDirectiveOrderingGroup`.

Why: This is the order most C# style guides and IDE "sort usings" commands use, so code organized by Reihitsu reads the way users expect. RH7202, RH7205, and RH7207 report against it.

Example:

```csharp
using static System.Math;
using A = System.Text;
using System;

class C
{
    int x;
}
```

```csharp
using System;

using static System.Math;

using A = System.Text;

class C
{
    int x;
}
```

### SHARED-USING-004 — A group is section, kind, and root namespace

Two directives MUST be in the same group exactly when they agree in all three of: global or not (SHARED-USING-002), kind (SHARED-USING-003), and root namespace. The root namespace is the first segment of the directive's name after a leading `global::` qualifier is removed, compared ordinally (case-sensitive). For an alias directive, the name is the alias target, not the alias; for a `using static` directive, it is the type name. Analyzer and formatter MUST take every name this spec compares or splits into segments — the directive's name, an alias target, a `using static` type name, and an alias name — by its value as the compiler interprets it (SHARED-DIAG-002): without the verbatim prefix `@`, with every Unicode escape sequence in an identifier decoded, and without the whitespace and comments written anywhere between the name's tokens — between its identifiers and dots, around the `::` of a `global::` qualifier, and inside a type-argument list. A leading `global::` qualifier is removed from that value before the root namespace and the sort key (SHARED-USING-007) are taken, whether it is written `global::` or with whitespace or comments around its `::`; it is part of neither. So `System.IO`, `System . IO`, `@System.IO`, `System/* x */.IO`, `\u0053ystem.IO`, `global::System.IO`, and `global :: System.IO` all have the root `System` and the sort key `System.IO`, and `Comparer< int >` has the sort key `Comparer<int>`. Formatting a document or a node refuses a directive whose name holds a comment, a directive, or disabled text next to a `.` or `::` (FMT-UNSUP-017); the analyzer rules, and the using-directive phase that the RH7201–RH7207 code fixes reach through `OrganizeUsingDirectivesInDocumentAsync`, which refuses no input (FMT-UNSUP-002), still take such a name by its value. An alias whose target is not a name — a predefined type such as `int`, a tuple, an array, a pointer, or a nullable type — has no root namespace: it MUST form a group of its own, and that group MUST come after every other group of its section.

This requirement covers a section with at most one alias whose target is not a name.

Why: Grouping by root namespace keeps everything from one library together (`Microsoft.*`, `Reihitsu.*`) and is what RH7207 checks blank lines against. The verbatim prefix, a Unicode escape, the trivia between a name's tokens, and a leading `global::` qualifier are spelling, not part of the name; the compiler imports the same namespace either way, and the analyzer rules compare the value (SHARED-DIAG-002), so the formatter and the code fixes must group and order by the value too, or a block the formatter produces would be reported. Grouping aliases by their target makes an alias sit next to the library it points into rather than in one alphabetical list of unrelated names. An alias of a type that is not a name points into no library, so it belongs to none of the groups and is placed after all of them, where it cannot be mistaken for the `System` group.

Example:

```csharp
using Zeta = Microsoft.CodeAnalysis.SyntaxNode;
using static System.Math;
using Reihitsu.Core;
using Alpha = System.Text.StringBuilder;
using Microsoft.CodeAnalysis;
using System.Linq;
using static Reihitsu.Core.CasingUtilities;
using System;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

using Microsoft.CodeAnalysis;

using Reihitsu.Core;

using static System.Math;

using static Reihitsu.Core.CasingUtilities;

using Alpha = System.Text.StringBuilder;

using Zeta = Microsoft.CodeAnalysis.SyntaxNode;

class C
{
    int x;
}
```

Example — `@System.IO` belongs to the `System` group and sorts after `System`, as `System.IO` does:

```csharp
using Microsoft.Win32;
using @System.IO;
using System;

class C
{
    int x;
}
```

```csharp
using System;
using @System.IO;

using Microsoft.Win32;

class C
{
    int x;
}
```

Example — `\u0053ystem.IO` is `System.IO` to the compiler, so it belongs to the `System` group and sorts after `System`; the formatter keeps its spelling:

```csharp
using Microsoft.Win32;
using \u0053ystem.IO;
using System;

class C
{
    int x;
}
```

```csharp
using System;
using \u0053ystem.IO;

using Microsoft.Win32;

class C
{
    int x;
}
```

Example — an alias of `int` forms its own group after the alias group of `System`:

```csharp
using System;

using B = int;

using A = System.Text;

class C
{
    int x;
}
```

```csharp
using System;

using A = System.Text;

using B = int;

class C
{
    int x;
}
```

### SHARED-USING-005 — The `System` root comes first

Within each section and kind, analyzer and formatter MUST place the group whose root namespace is exactly `System` (ordinal, after removing `global::`) before every other group. A root that differs from `System` only in case (`SYSTEM`, `system`) or that merely starts with it (`Systematic`) MUST be treated as an ordinary root.

Why: The base class library is imported by almost every file, and listing it first is the long-standing .NET convention RH7201 enforces. The comparison is exact because C# namespaces are case-sensitive: `SYSTEM.Text` is a different namespace, and treating it as `System` would merge unrelated imports into one group.

Example:

```csharp
using System.Linq;
using SYSTEM.Text;
using System;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

using SYSTEM.Text;

class C
{
    int x;
}
```

### SHARED-USING-006 — Other roots are ordered alphabetically

After the `System` group, analyzer and formatter MUST order the remaining groups of a section and kind by root namespace, compared case-insensitively (ordinal), and MUST break a tie between roots that differ only in case ordinally, so that two such roots stay separate, contiguous groups.

Why: Case-insensitive comparison gives the alphabetical order a reader expects; the ordinal tie-break makes the order deterministic and keeps `Foo` and `foo` — different namespaces — from interleaving.

Example:

```csharp
using Systematic;
using system.Text;
using foo.Bar;
using Foo.Baz;
using System;

class C
{
    int x;
}
```

```csharp
using System;

using Foo.Baz;

using foo.Bar;

using system.Text;

using Systematic;

class C
{
    int x;
}
```

### SHARED-USING-007 — Alphabetical order within a group, stable on ties

Within a group, analyzer and formatter MUST order directives by their sort key — the alias name for an alias directive, otherwise the value of the imported namespace or type name without a leading `global::` qualifier (SHARED-USING-004) — compared case-insensitively (ordinal). Directives whose keys compare equal MUST keep their source order.

A rule that reports a directive out of this order MUST compare the directive with every earlier directive of its group in the block, whatever directives of other groups or kinds lie between them, and MUST report it when its sort key comes before the key of any of them. Every other rule that checks the order of a sequence of elements MUST compare an element in the same way: with every earlier element of its group, whatever lies between them.

Why: RH7203, RH7204, and RH7206 report directives out of this order. A stable order on ties means two directives that differ only in case are never swapped back and forth, so the analyzer and the formatter both converge. Whether an element is in order is a question about its group alone: an element of another group between two elements of one group does not put them in order, and an element that sorts before an earlier element of its group is out of place even when the element right before it sorts lower.

Example — aliases are grouped by target root (SHARED-USING-004) and sorted by alias name within each group:

```csharp
using Zeta = System.Text.StringBuilder;
using Beta = Microsoft.CodeAnalysis.SyntaxNode;
using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
using Gamma = System.Console;

class C
{
    int x;
}
```

```csharp
using Gamma = System.Console;
using Zeta = System.Text.StringBuilder;

using Alpha = Microsoft.CodeAnalysis.SyntaxToken;
using Beta = Microsoft.CodeAnalysis.SyntaxNode;

class C
{
    int x;
}
```

Example — `System.collections` and `System.Collections` compare equal and keep their source order:

```csharp
using System.Xml;
using System.collections;
using System.Collections;

class C
{
    int x;
}
```

```csharp
using System.collections;
using System.Collections;
using System.Xml;

class C
{
    int x;
}
```

Example — the sort key is the name's value, so `System.@Linq` sorts as `System.Linq`, after `System.Collections`, and is in order:

```csharp
using System.Collections;
using System.@Linq;

class C
{
    int x;
}
```

Example — whitespace inside a type-argument list is not part of the key, so `Comparer< int >` sorts as `Comparer<int>`, after `Comparer<byte>`, and is in order:

```csharp
using static System.Collections.Generic.Comparer<byte>;
using static System.Collections.Generic.Comparer< int >;

class C
{
    int x;
}
```

Example — a leading `global::` is not part of the key, so `global::System.IO` sorts as `System.IO`, after `System` and `System.Collections`; the formatter keeps its spelling:

```csharp
using System;
using global::System.IO;
using System.Collections;

class C
{
    int x;
}
```

```csharp
using System;
using System.Collections;
using global::System.IO;

class C
{
    int x;
}
```

Example — `Microsoft.A` is compared with `Microsoft.B`, although a directive of the `System` group lies between them:

```csharp
using Microsoft.B;
using System;
using {|RH7203:Microsoft.A|};

class C
{
    int x;
}
```

Example — `Microsoft.B` comes after `Microsoft.A`, but before the earlier `Microsoft.C`:

```csharp
using Microsoft.C;
using {|RH7203:Microsoft.A|};
using {|RH7203:Microsoft.B|};

class C
{
    int x;
}
```

Example — RH7110 compares `D` with every earlier field, so it is reported after the `private` field `_a`, although the `public` field right before it comes earlier in the accessibility order:

```csharp
class C
{
    private int _a;
    public int {|RH7110:B|};
    internal int {|RH7110:D|};
}
```

### SHARED-USING-008 — A blank line between groups, none within a group

In an organized block, a directive that starts a new group (SHARED-USING-004) MUST be preceded by a blank line, and a directive that continues the group of its predecessor MUST NOT be, except where SHARED-USING-011 allows one above a comment that leads it. Only the line breaks before the first comment that leads the directive count; a comment attached to the directive stays directly above it. A documentation comment (`///`, `/** */`) that starts on the line of the previous directive, behind it, trails that directive like an ordinary comment there, and so does every comment behind it on that line, although the parser gives them to the directive behind them (FMT-DOC-003): they lead nothing, and the line breaks behind them count.

Why: The blank line makes the group structure visible, and RH7207 checks exactly this. Counting only the space before an attached comment lets a group-starting directive keep its comment while still being separated from the group above. A comment behind a directive documents nothing in front of the next one and is a remark on the directive it was written behind, so the blank line below it is the one between the two directives, whatever the comment's delimiters are.

Example:

```csharp
using System;

using System.Linq;
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

```csharp
using System;
using System.Linq;

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

Example — a documentation comment behind a directive trails it, so this block is organized:

```csharp
using System; /// x
using System.Linq; /** y */

using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

while neither of these is: a blank line stands between two directives of one group in the first, and none stands between two groups in the second:

```csharp
using System; /// x

using System.Linq;

class C
{
    int x;
}
```

```csharp
using System; /** x */
using Microsoft.CodeAnalysis;

class C
{
    int x;
}
```

### SHARED-USING-009 — Blocks with preprocessor directives among their directives, with text the parser skips, or with a conditional directive in front of them are not reordered

The formatter MUST NOT reorder a using block, and the code fixes of RH7201–RH7207 MUST NOT be offered for a diagnostic in it, when a preprocessor directive (`#if`, `#nullable`, `#pragma`, `#region`, …) stands in the leading trivia of any token of the block other than the first token of its first directive: in the leading trivia of a later directive, which puts it between two directives, or in the leading trivia of a token inside a directive, the first directive included, which puts it between that directive's tokens. They MUST NOT either when the block holds text the parser skips — tokens it has no use for, which the syntax tree keeps as trivia, such as a stray `)` —: when that text stands in the leading or trailing trivia of any token of the block, the leading trivia of the first token of its first directive and the trailing trivia of the `;` of its last directive included. The skipped text alone decides, not its position: whether or not the compiler reports an error about it, and whether or not a directive or a comment stands next to it. The parser usually gives such text to the token in front of it, and with it every directive and comment that stands between the two. They MUST NOT either when the leading trivia of the first token of the block's first directive holds a conditional directive — `#if`, `#elif`, `#else`, or `#endif` — whether the group it belongs to ends in front of the block, with the code it excludes there as disabled text, or encloses the block and ends behind it. Any other preprocessor directive in the leading trivia of the first token of the block's first directive stands in front of the block — a `#nullable enable` or `#pragma warning disable` header, a `#define`, or a `#region` that opens the block — and does not make the block unsafe: the formatter reorders such a block, the code fixes are offered for it, and that leading trivia stays at the top of the block (FMT-USING-012). That holds only while no text the parser skips stands next to the directive there. A preprocessor directive in the leading trivia of the token behind the block belongs to the next declaration and does not make the block unsafe either, although a conditional directive there withholds the code fixes (SHARED-FIX-009). The first directive is the first one the analyzed build compiles (SHARED-DIAG-008). Only a preprocessor directive and text the parser skips make the block unsafe: text inside a comment is the comment's text (SHARED-DIAG-003), so a line of a `/* */` or `/** */` comment that starts with `#` is not a directive and does not make the block unsafe, and neither does a malformed reference in a documentation comment.

The RH7201–RH7207 analyzers MUST report such a block as their own requirements state, judging the using directives the analyzed build compiles (SHARED-DIAG-008): a using directive in a branch the build excludes is absent, and a directive is compared with the other directives of its block whatever preprocessor directives lie between them, as SHARED-USING-007 compares it across directives of other groups. A conditional directive never keeps a block from being reported: RH7207 reports a block that a conditional directive in or in front of it makes unsafe for its order and for its blank lines alike, as SHARED-USING-008 states them for the directives the analyzed build compiles. A block that another directive or text the parser skips makes unsafe, RH7207 MUST report only when its directives differ from the canonical order, and MUST NOT report for its blank lines: the formatter does not lay out the group boundaries of such a block (FMT-USING-004), and RH7207's check of the blank lines is a layout check whose fix lays the block out as the formatter does, so it does not report the blank lines the formatter leaves or writes there (SHARED-DIAG-010).

Why: Moving a using across a `#if` changes which directives are compiled, and moving it across `#nullable` or `#pragma` changes the context it is compiled in, so neither the formatter nor a fix may reorder a block with a directive among its directives. A directive in front of the first directive stands in front of every directive of the block whatever order they take, so a reorder that keeps it at the top moves no using across it, in any build, and that block is reordered like a block without one. The leading trivia of a token holds what stands in front of it, so the token whose leading trivia holds the directive is all the check needs. Only text the parser skips puts a directive into the trailing trivia of a token, and with its using directive, the text and everything in front of it would move, behind the last using directive too: a directive would end up between two other using directives, and the text could end up where the compiler reports an error about it that a warning next to it had replaced, so that a file that compiled no longer does. In front of the block, at the start of the file, the text is no safer: it stays at the top only where a preprocessor directive stands with it (FMT-USING-012), and otherwise it can move with the first using directive, with the same result. Where such text belongs, nobody can say, and the shape is rare, so one look for the text answers for the block, in every token alike, without a statement about where a reorder would put it. The formatter refuses a file that holds such text (FMT-UNSUP-027); what is left for this requirement are the code fixes, which run the using phase alone, on an entry point that refuses no input (FMT-UNSUP-002), and RH7207's check of the blank lines. A conditional directive in front of the block is different: its group either holds code another build compiles, often a using, so that in that build the block holds a directive between its directives, or encloses the block, which another build does not compile at all. The maintainer decided that any conditional directive in front of the block keeps the fix and the formatter away, whether or not another branch holds a using, rather than judging a reorder for one build at a time; the check stays the kind of directive in front of the block. A directive keeps the fix and the formatter away, not the rule: the rules judge the block the analyzed build compiles, as every rule does (SHARED-DIAG-008), and a diagnostic without a fix is a supported end state. The author corrects such a block by hand — a conditional group is moved as a whole or split into one group per position; an order that satisfies every build always exists. The blank lines between groups are different: the formatter's using phase leaves them as written in such a block, and other requirements of the formatter write blank lines there, such as those around a `#region` (FMT-BLANK-013), so checking them would report the formatter's own output. For a conditional directive, the maintainer decided that it is never a reason not to report (SHARED-DIAG-008).

Example — in a build that does not define `DEBUG`, the block is reported, no code fix is offered, and the formatter leaves it unchanged:

```csharp
using {|RH7207:System.Linq|};
#if DEBUG
using System.Diagnostics;
#endif
using {|RH7203:System|};

class C
{
    int x;
}
```

In a build that defines `DEBUG`, RH7203 reports `System.Diagnostics` as well, which sorts before the earlier `System.Linq`.

Example — a directive in front of the first using directive does not make the block unsafe, so it is reported:

```csharp
#nullable enable
using {|RH7207:System.Linq|};
using {|RH7203:System|};

class C
{
    int x;
}
```

and the code fixes and the formatter reorder it, with the directive at the top:

```csharp
#nullable enable
using System;
using System.Linq;

class C
{
    int x;
}
```

and RH7207 checks its blank lines (SHARED-USING-008), so this block, in canonical order without a blank line in front of `Microsoft.Win32`, is reported:

```csharp
#nullable enable
using {|RH7207:System|};
using Microsoft.Win32;

class C
{
    int x;
}
```

and the code fix and the formatter add the blank line:

```csharp
#nullable enable
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Example — a conditional group in front of the block makes it unsafe: in a build that does not define `DEBUG`, `#if DEBUG`, the disabled text `using System.Diagnostics;`, and `#endif` are in the leading trivia of `System.Linq`, the block's first directive, so the block is reported, no code fix is offered, and the formatter leaves it unchanged:

```csharp
#if DEBUG
using System.Diagnostics;
#endif
using {|RH7207:System.Linq|};
using {|RH7203:System|};

class C
{
    int x;
}
```

and in a build that defines `DEBUG`, `System.Diagnostics` is the first directive and `#endif` stands in the leading trivia of the second, so the block is unsafe there as well.

Example — a conditional group that encloses the block makes it unsafe as well: `#if !LEGACY` is in the leading trivia of `System.Linq`, the block's first directive, although its `#endif` is in the leading trivia of `class C`, behind the block; in a build that does not define `LEGACY`, the block is reported, no code fix is offered, and the formatter leaves it unchanged:

```csharp
#if !LEGACY
using {|RH7207:System.Linq|};
using {|RH7203:System|};
#endif

class C
{
    int x;
}
```

Example — a directive between the tokens of a using directive makes the block unsafe as well, so it is reported, and no code fix is offered; the formatter leaves it unchanged, because it refuses the input as a whole, with the directive next to the `.` of a name (FMT-UNSUP-017):

```csharp
using {|RH7207:System.Linq|};
using System
#pragma warning disable CS0105
    .Text;
using {|RH7203:System|};

class C
{
    int x;
}
```

Example — a directive between the `using` and the name of the first directive, here in the leading trivia of `System`, which is not the directive's first token, makes the block unsafe as well, so it is reported, and no code fix is offered; the formatter leaves it unchanged, because it refuses the input as a whole, with the directive in front of the name of a using directive (FMT-UNSUP-017):

```csharp
using
#pragma warning disable CS0105
    {|RH7207:System.Linq|};
using {|RH7203:System|};

class C
{
    int x;
}
```

Example — the parser skips the `)`, between two directives, behind the last one, or in front of the first one, and the block is reported, and no code fix is offered. In the first three files, the compiler gives only a warning about the unknown `#pragma`, so they compile; in the fourth, it reports an error about the `)`:

```csharp
using {|RH7207:System.Text|};
#pragma foo
)
using {|RH7203:System|};

class C;
```

```csharp
using {|RH7207:System.Text|};
using {|RH7203:System|};
#pragma foo
)
class C;
```

```csharp
#pragma foo
)
using {|RH7207:System.Text|};
using {|RH7203:System|};

class C;
```

```csharp
using {|RH7207:System.Text|};
)
using {|RH7203:System|};

class C;
```

Example — in a project that generates a documentation file, the compiler gives only a warning about the malformed reference, so these files compile as well; the block is reported, and no code fix is offered:

```csharp
using {|RH7207:System.Text|};
/// <see cref="A B"/>
)
using {|RH7203:System|};

class C;
```

```csharp
/// <see cref="A B"/>

)
using {|RH7207:System.Text|};
using {|RH7203:System|};

class C;
```

Example — RH7207 does not report the blank lines of a block that holds such text, so these blocks, which are in canonical order, are not reported:

```csharp
using System;
#pragma foo
) using System.Text;

class C;
```

```csharp
#pragma foo
)
using System;
using Microsoft.Win32;

class C;
```

Example — the other side: the same directive without skipped text stands in front of the block, the same malformed reference does, or the block is followed by the directive, which then belongs to `class C`. The code fix reorders

```csharp
#pragma foo
using {|RH7207:System.Text|};
using {|RH7203:System|};

class C;
```

to:

```csharp
#pragma foo
using System;
using System.Text;

class C;
```

and

```csharp
/// <see cref="A B"/>

using {|RH7207:System.Text|};
using {|RH7203:System|};

class C;
```

to:

```csharp
/// <see cref="A B"/>

using System;
using System.Text;

class C;
```

and

```csharp
using {|RH7207:System.Text|};
using {|RH7203:System|};
#pragma foo
class C;
```

to:

```csharp
using System;
using System.Text;
#pragma foo
class C;
```

Example — RH7207 does not report the missing blank line in front of `Microsoft.Win32`, because the block holds a `#pragma` directive and is in canonical order:

```csharp
using System;
#pragma warning disable CS0105
using Microsoft.Win32;

class C
{
    int x;
}
```

while the same block without the directive, and the one with a conditional group in place of it, are reported (SHARED-USING-008), the second without a code fix:

```csharp
using {|RH7207:System|};
using Microsoft.Win32;

class C
{
    int x;
}
```

```csharp
using {|RH7207:System|};
#if DEBUG
using System.Diagnostics;
#endif
using Microsoft.Win32;

class C
{
    int x;
}
```

Example — a directive after the block does not count, so the code fix and the formatter reorder the block in front of a `#pragma`; in front of an `#if`, only the formatter does (SHARED-FIX-009):

```csharp
using System.Linq;
using System;
#pragma warning disable CS0169

class C
{
    int x;
}
```

to:

```csharp
using System;
using System.Linq;
#pragma warning disable CS0169

class C
{
    int x;
}
```

Example — a line that starts with `#` inside a comment is not a directive, so RH7203 reports

```csharp
/*
# Header
*/
using System.Linq;
using {|RH7203:System|};

class C
{
    int x;
}
```

and the code fix and the formatter reorder it to

```csharp
/*
# Header
*/
using System;
using System.Linq;

class C
{
    int x;
}
```

### SHARED-USING-010 — A split-off directive takes the scope's indentation

When a using directive or an extern alias directive that shared a line with the using directive, the extern alias directive, or the file-scoped namespace's head in front of it is moved onto a line of its own — by the code fix of RH5114 for a using directive or of RH5119 for an extern alias directive, or by the formatter's using-directive phase (FMT-USING) where a using directive follows another using directive in the block that phase writes — it MUST be placed at the indentation of the line on which the block's first directive starts, also where the moved directive is that first directive and the line begins with the code in front of it. For a using directive, the block is the using directives of its scope; for an extern alias directive, it is the extern alias directives of its scope. When that line begins inside a comment that started on an earlier line, the indentation of the line on which the comment starts MUST be used instead; only the code fixes meet that case, because the formatting entry points refuse an input with code behind the closing line of such a comment (FMT-UNSUP-026). In a block the formatter reorders, FMT-USING-011 states the one exception: where a line break of the formatter lets a comment start the block on a line of its own, the directive takes the whitespace of that comment.

Why: The whitespace in front of a directive that did not start its line is the gap after the previous token, not an indentation, so it cannot be kept. The first directive's line is the best evidence of how the user indents the block. In the formatter's final output the indentation phase (FMT-INDENT) re-indents every line anyway, so this rule is visible only in the code fixes of RH5114 and RH5119 and in the output of the using-directive phase on its own.

### SHARED-USING-011 — A blank line may stand above a comment that leads a directive of the same group

In an organized block, a directive that continues the group of its predecessor MAY be preceded by one or more blank lines when a comment leads it — any comment in its leading trivia, single-line or delimited, ordinary or documentation, on a line of its own or on the directive's line — except the comments on the previous directive's line, which trail that directive (SHARED-USING-008). As in SHARED-USING-008, only the line breaks in front of the first comment that leads the directive count; the blank lines between that comment and the directive, and between two of its comments, are not decided by the using rules. The same directive without a blank line above its comment is organized too. A directive without a leading comment MUST NOT be preceded by a blank line, as SHARED-USING-008 states.

Why: A comment introduces the directive below it, and the blank line above it separates the comment from the directive above; it does not split the group. The blank-line rules ask for that blank line above a comment that starts its line, and RH5020 reports an ordinary comment without it; if the using rules rejected it, such a comment would have no layout that every rule accepts, and the formatter's phases and the code fixes would undo each other. The blank line is allowed rather than required, because whether a comment needs it is the blank-line rules' decision, not the using rules'.

Example — a single-line comment and a documentation comment on lines of their own:

```csharp
using System;

// About Linq
using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;

/** About Text */
using System.Text;

class C
{
    int x;
}
```

are organized, and so is the same block without the blank line:

```csharp
using System;
// About Linq
using System.Linq;

class C
{
    int x;
}
```

and a comment on the directive's line, ordinary or documentation, also one that spans lines:

```csharp
using System;

/* c */ using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;

/** first
   second */ using System.Linq;

class C
{
    int x;
}
```

and a blank line below the comment, or between two comments:

```csharp
using System;

// About Linq

using System.Linq;

class C
{
    int x;
}
```

```csharp
using System;
// A

// B
using System.Linq;

class C
{
    int x;
}
```

while a blank line above a directive of the same group without a comment is not (SHARED-USING-008):

```csharp
using System;

using System.Linq;

class C
{
    int x;
}
```

### SHARED-USING-012 — The code fixes are withheld for a block with another line ending

The code fixes of RH7201–RH7207 MUST NOT be offered for a diagnostic in a using block whose text holds a line break other than the line ending FMT-PIPE-007 detects for the document (SHARED-FIX-008), also one inside a comment. The diagnostic is still reported, and the formatter still reorders such a block (SHARED-USING-009). The text of the block is this span:

- **From** the start of the leading trivia of the block's first directive, a header that stays at the top (FMT-USING-009) included.
- **To** the end of the trailing trivia of the block's last directive, so the line break that ends its line is included.
- **Further, where that trailing trivia does not end the line:** a documentation comment or code then follows the directive on its line, and the span runs on to the end of the leading trivia of the token behind the block, which holds such a comment.

A line break outside this span does not withhold the fix, such as one inside a comment that starts on a line below the block. It still counts for the detection, so it can decide which line ending the block has to have. In a document whose line breaks are all a lone `\r`, the detected line ending is `\n`, so the fix is withheld wherever the span holds a line break; a block without one, on a line that other code ends, keeps the fix.

Why: The fixes run only the formatter's using-directive phase (FMT-PIPE-030). It writes the line breaks it creates in the detected line ending, such as the blank line between two groups and the line break of FMT-USING-013, and keeps those of the directives and comments it moves. In a block with another line ending, the result would hold two. Such a block is rare — it stands in a file with mixed line endings or with lone `\r` line breaks — so the fix is withheld with a cheap check of the block's text, as for a fix that moves code as written (SHARED-FIX-008), and formatting the file gives it one line ending. The header counts although it does not move, because telling it from the comments that do would repeat the split of FMT-USING-009. The parser gives a documentation comment behind the last directive to the token behind the block, although it can move with the directive (FMT-USING-006), so the span reaches into that token's leading trivia there, and only there: below a line that the block ends, that trivia is the next declaration's.

Example — a foreign line ending in the code behind the block decides the document's (`␍` marks a `\r`: every line without it ends in LF). The seven `\r\n` inside the comment outnumber the six `\n`, so the detected line ending is `\r\n`, and the block's own line breaks are the other one:

```csharp
using {|RH7207:System.Linq|};
using {|RH7203:System|};

/* a␍
   b␍
   c␍
   d␍
   e␍
   f␍
   g␍
   h */
class C
{
}
```

is reported, and no code fix is offered. With one `\r\n` inside the comment, `\n` is the detected line ending, and the one `\r\n` lies outside the span, so the fix is offered:

```csharp
using System.Linq;
using System;

/* a␍
   b */
class C
{
}
```

```csharp
using System;
using System.Linq;

/* a␍
   b */
class C
{
}
```

Every line break of the block is `\n`, and the comment stays as written.

Example — the only `\r\n` stands in the header of the block, so it lies in the span:

```csharp
/* a␍
   b */
using {|RH7207:System.Linq|};
using {|RH7203:System|};

class C
{
}
```

is reported, and no code fix is offered. With every line break `\n`, the fix is offered, and the header stays at the top.

Example — the only `\r\n` ends a documentation comment behind the block's last directive, on that directive's line:

```csharp
using {|RH7207:System.Linq|};
using {|RH7203:System|}; /// s␍

namespace N;

class C
{
}
```

is reported, and no code fix is offered. On a line of its own below the block, the comment lies outside the span, and the fix is offered:

```csharp
using System.Linq;
using System;
/// s␍

namespace N;

class C
{
}
```

```csharp
using System;
using System.Linq;
/// s␍

namespace N;

class C
{
}
```
