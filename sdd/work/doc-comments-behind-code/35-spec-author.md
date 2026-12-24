Role: spec author
Commit: c1347e70fe3dc0632e94fa66056f28e0dff2a010
Verdict: spec written

One output question (finding 8, third row). The prompt carried the lead's decisions 27 and 28, no intended code fix. "Old build" below is a build of the run's tree before repair round 1, whose output for finding 6 decision 27 restores.

## Whole run

The three issues share the changed statements, so there is one section.

### Changed requirements

- `FMT-USING-010` — changed: *Two `///` comments directly below each other* replaces *Two `///` comments that would become one*. Both lead the same directive: one comment. The first stands behind another token: one blank line. That token is `{`: no blank line, two comments
- `FMT-PIPE-021` — changed: its one exception, two `///` comments that lose the blank line between them, or get none behind `{`, stay two
- `FMT-DOC-003` — clarified: which lines belong to a `///` run is read on the source; finding 6 is its new example
- `FMT-USING-007` — reference only

FMT-BLANK-007, FMT-DOC-014, RH5022, FMT-USING-002, RH7201-004 to RH7207-004, and the pages under `documentation/` are unchanged: none repeats when the line is written; the fixes' requirements point at FMT-USING-010.

Change doc: entry 19 (the namespace brace, the header), its decision, and FMT-PIPE-021 under the affected requirements. `sdd/formatter-architecture.md`: the using row and the paragraph on `KeptDocumentationComments`.

### Examples for the tests

`FMT-USING-010` (the two new pairs), `FMT-DOC-003` (the new pair, also for `FMT-PIPE-021`), and the outputs below. `FMT-PIPE-021`'s exception means that a test comparing trees must expect two comments for the inputs of findings 6 and 7 and for the third row of finding 8.

### Expected outputs

**Finding 6.** The output is that of the same input with `//`, with `///` in its place: `/// x` stays behind the brace, the blank lines go, and `/// y` starts its line in the column of the block's content. A second run changes nothing. In every position the output is the same for `/// y` written in column 2 or 14, and with one or two blank lines. With `/** x */ /// x` behind the brace, only that text differs.

| Position | Column of `{` | Column of `/// y` |
|---|---|---|
| method body, also empty; accessor list | 4 | 8 |
| `if`, `try`, `catch`, `unchecked`, `switch`; accessor body | 8 | 12 |
| block in a switch section | 16 | 20 |
| lambda, `F(() =>` in column 8 | 10 | 14 |
| `var x = new int[]`, `new P`, `new`, or `a switch`, in column 8 | 16 | 20 |
| property pattern, `if (z is` in column 8 | 14 | 18 |
| namespace in front of a using or an extern alias directive; empty type | 0 | 4 |

RH5205 fix on `Func<int, int> a = x =>` in column 8 with `{ /// one`, a blank line, `/// lead`, `var y = x;`, a blank line, `return y;`, `};`:

```csharp
        Func<int, int> a = x =>
                           { /// one
                               /// lead
                               var y = x;

                               return y;
                           };
```

**Finding 7.** The new example of `FMT-USING-010` behind a namespace brace, for the formatter and for the RH7207 fix. With `/// v` written in another column, both still write it in column 4 (FMT-USING-011 for the fix). RH5022 reports nothing in the result.

**Finding 8.**

| Input | Formatter, first run | RH7207 fix |
|---|---|---|
| `/// h`, `using Alpha; /** t */ // u`, `/// v`, `using System;`, in front of a class | `/// h`, `/// v`, `using System;`, blank line, `/** t */`, `using Alpha; // u` | the same |
| `/// <summary>h`, `using Alpha; /** t */`, `/// v</summary>`, `using System;`, in front of a namespace | `/// <summary>`, `/// h`, `/// v`, `/// </summary>`, `using System;`, blank line, `using Alpha; /** t */` | the first two lines stay as written |
| `/// h`, `using Alpha;`, `/// v`, `using System;` | `/// h`, `/// v`, `using System;`, blank line, `using Alpha;` | the same |
| The same with `/// <summary>h` and `/// v</summary>` | the element on four lines, as above | the first two lines stay as written |
| `enum E`, `{ /// x`, blank line, `/// y`, `A`; likewise a type or a namespace in front of a declaration | `{`, then `/// x`, `/// y`, `A`, each on its own line in column 4 | – |

In the first four rows the tree holds one comment, in the last one two.

### Examples checked

- `FMT-DOC-003`, new pair: compiles; the old build writes the output, and a second run keeps it. The head does not (finding 6).
- `FMT-USING-010`, namespace pair: compiles; the formatter (head and old build) and the RH7207 fix (old build, LF and CRLF) write the output. The head's fix still writes the blank line.
- `FMT-USING-010`, header pair: compiles; not built yet: head and old build write the output in the second run. The RH7207 fix leaves the text of the lines as written.
- Change doc entry 19, *Before*: formatter and RH7207 fix of builds of `main`.
- Table of finding 6: 19 positions, 3 gaps each, formatted twice with the old build and compared with the head's output for `//`. The lambda, `new P`, and extern alias inputs parse only (CS0103, CS0246, CS0430: undeclared names).
- Table of finding 8: the inputs with `Alpha` parse only (CS0246); use `Microsoft.Win32` where a test compiles.
- `scripts/test.sh --project architecture`: 368 passed.

### Output questions

**1. An XML element that spans two `///` comments behind the brace of an enum, a type, or a namespace** (finding 8, third row)

```csharp
enum E
{ /// <summary>x

    /// y</summary>
    A
}
```

Output today, on `main` and on the head, and the one decision 27 gives; a second run changes it to option B:

```csharp
enum E
{
    /// <summary>x
    /// y</summary>
    A
}
```

- **Why it looks wrong:** FMT-PIPE-004 demands that a second run changes nothing. The two comments stay two in the first run, so neither holds a whole element.
- **Requirements:** FMT-PIPE-004, FMT-PIPE-021, FMT-DOC-001, FMT-BLANK-007.
- **Option A:** the output above, as on `main`; the second run still changes it.
- **Option B:** the first run writes what the second one writes:

```csharp
enum E
{
    /// <summary>
    /// x
    /// y
    /// </summary>
    A
}
```

- **Recommendation:** A in this run. `main` does the same where both comments stand on lines of their own, which no issue of the run names, so B for the brace alone would be a special case; the whole class goes to the register (below). No spec states A as intended, and the tests should not pin it. The plain form in the table above is not in question.

### Internal choices

- Behind `{`, the two comments of finding 7 stay two instead of being joined by the reorder. Joined, `/// v` would keep a column it was written in, while a `//` comment there is placed with the block; this is also what the head and `main`'s fix write.
- What decides in FMT-USING-010 is where the first comment stands (in front of the same directive, or behind another token). The alternative was a list of the two joined shapes; they are named as explanation.
- FMT-PIPE-021 states its exception by its cause, a blank line that is gone, so it also covers the end of a file and comments on lines of their own, as on `main`.

### Follow-up candidates

- `register`, by extending `doc-comments-separated-by-blank-line-at-end-of-file`: with an XML element that spans both comments (`/// <summary>x`, blank line, `/// y</summary>`), the text changes in the second run (FMT-PIPE-004), not only the tree. Seen at the end of a file and in front of an enum member with both comments on lines of their own. Also on `main`.
- The candidate of `27-implementer.md` on a header and the comment of the new first directive is closed by FMT-USING-010 once it is built.
