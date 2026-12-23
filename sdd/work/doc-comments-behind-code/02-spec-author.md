Role: spec author
Commit: d7b698e1d406e1469408d790726eca766eaa2635
Verdict: change doc written

Change doc: `sdd/changes/2026-12/documentation-comments-behind-code.md` (Draft). It and the spec diff follow answers 1 to 7. Four new output questions; the specs are written on their recommendations, so none blocks the run. **Question 1 comes first: it corrects an output the maintainer has already approved.**

"Oracle" below means: the real output of `main` for the same input with `/* */` or `//` in place of the comments that document nothing, with the delimiters written back. The change is not built, so no *After* output that differs from `main` is the output of a build.

## thoenissen/Reihitsu#962

### Changed requirements

- `FMT-DOC-014` (new): the code around a comment that documents nothing is laid out as around an ordinary comment.
- `FMT-DOC-003`, `FMT-BLANK-007`, `FMT-BLANK-010`, `FMT-BLANK-012`, `FMT-BLANK-018`, `FMT-BREAK-003`, `FMT-BREAK-006`, `FMT-BREAK-012`, `FMT-BREAK-033`, `FMT-BREAK-034`, `FMT-BREAK-035`, `FMT-BREAK-038`, `FMT-BREAK-044`, `FMT-BREAK-073`, `FMT-INDENT-006`, `FMT-PIPE-026`, `FMT-PIPE-037`, `FMT-SPACE-014`, `FMT-SPACE-042`, `FMT-SPACE-045`, `FMT-STRUCT-026`, `FMT-SWITCH-007`, `FMT-USING-006`.
- `RH8301-002`, `RH8304-002`, `RH8305-002`, `RH8307-002`: a new example only, their text already refers to `FMT-DOC-003`. `RH8303-001`: new text and example. `RH8302-002`: new text and example (question 2).

### Examples for the tests

- Every example of the requirements above; the change doc's entries 1 to 7, 10, and 11 hold one input with its output on `main` for each effect.
- Both sides of "documents nothing": `_a` and `_c` in the first example of `FMT-DOC-014`.
- Both sides of the using exception: the `namespace N;` example and the `class C` example of `FMT-USING-006`.
- Entry 12: RH5417 and RH3202.

### Examples checked

- All 97 `csharp` blocks that the spec diff adds or changes or the change doc holds compile (`scripts/compile-fixture.sh`: 97 compiled, 0 with errors).
- The *After* outputs of the comments that stay were taken from the oracle and are stable in it on a second run, with these exceptions, written by hand:
  - the second `///` line in the example of `FMT-DOC-003` (one comment, not two);
  - the kept accessor list in `FMT-DOC-014` and the `class C` example of `FMT-USING-006`, both of which are real output of `main`.
- C# 10 for `FMT-BREAK-044`: `main` run with `--lang-version 10` leaves the `if` bodies next to a `/** */` comment unbraced, as the unchanged C# 10 block shows.
- Diagnostics: the fixture of the change doc's entry 11 was run on `main` for all six rules; each reports what the entry says.
- Code fixes run on `main` with both comment kinds, LF output compared: RH5417, RH3208, RH3202, RH5301, RH5405, RH5302, and RH7101 give a different result for `/** */` than for `/* */`; RH3004 gives the same; the RH5205 and RH5403 fixtures reported nothing, so those two are unchecked. The other fixes that entry 12 names are named from their use of the formatter, not run.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-DOC-014` has no test yet. It stays red until the test implementer tags one.

### Output questions

**1 · Formatter · a comment behind a using directive that sorting makes the last one, in front of a type** (`FMT-USING-006`, `FMT-DOC-001`, `FMT-DOC-003`, `FMT-PIPE-004`)

The A output of the first batch's question 1, which the maintainer approved, showed this case as option B below. That output is wrong as a result of a run: the comment then stands directly in front of the class and documents it, so the class's documentation changes, and by answers 1 and 4 a second run moves the comment again.

Input:

```csharp
using System.Text; /// a
using System.Linq;

class C
{
    int _a;
}
```

Before (`main`), and After, A (recommended): the comment leads the directive that followed it.

```csharp
/// a
using System.Linq;
using System.Text;

class C
{
    int _a;
}
```

After, B: the comment travels with its directive, as in the approved example.

```csharp
using System.Linq;
using System.Text; /// a

class C
{
    int _a;
}
```

Second run of B:

```csharp
using System.Linq;
using System.Text;

/// a
class C
{
    int _a;
}
```

Why A: a remark on a directive never becomes the documentation of a type, and the output is stable. In front of a namespace, or when the directive does not end up last, the comment travels with its directive as approved.

**2 · RH8302 · the blank line behind a `///` comment that documents nothing, behind code** (`RH8302-002`, `FMT-BLANK-010`, `SHARED-DIAG-010`)

Answer 1 named RH8301, RH8303, RH8304, RH8305, and RH8307, not RH8302.

```csharp
class C
{
    void M(int a)
    {
        a++; /// x

        a--;
    }
}
```

Before (`main`): RH8302 reports the blank line, and the formatter moves the comment onto its own line and removes the blank line.

After, A (recommended): not reported, and the formatter leaves the code unchanged, as with a `//` comment.

After, B: the formatter leaves the code unchanged and RH8302 still reports the blank line.

Why A: with B a rule reports what the formatter keeps.

**3 · Formatter · a `///` comment that documents nothing behind a comment that starts the line** (`FMT-DOC-002`, `FMT-DOC-003`)

Input, and After, A (recommended): unchanged.

```csharp
class C
{
    void M(int a)
    {
        a--;

        /* c */ /// d
        a++;
    }
}
```

Before (`main`), and After, B:

```csharp
class C
{
    void M(int a)
    {
        a--;

        /* c */
        /// d
        a++;
    }
}
```

Why A: it is answer 1 applied to a comment in front instead of code; `/* c */ // d` stays on one line today.

**4 · Formatter · a property whose only accessor has such a comment behind it** (`FMT-STRUCT-012`, `FMT-STRUCT-015`, `FMT-DOC-014`)

Input:

```csharp
class C
{
    int A { get { return 1; } /** s */ }
}
```

Before (`main`), and After, A (recommended): the property is not converted.

```csharp
class C
{
    int A
    {
        get => 1; /** s */
    }
}
```

After, B: converted as with a `/* */` comment.

```csharp
class C
{
    int A => 1; /** s */
}
```

Why A: behind the converted property the comment would stand in front of the next member and document it.

### Internal choices

- "Documents a declaration" is `SHARED-COMMENT-001` for the formatter too, not a list of positions. Recommended.
- One new requirement (`FMT-DOC-014`) states the layout around a comment that stays; the requirements of each position refer to it. Recommended over repeating it nine times.
- A run of `///` lines that starts behind code stays one comment with its columns, as `FMT-DOC-003` already showed. Recommended.
- These follow answers 1 and 2 and were not asked again: the comment stays inside the braces inserted around the statement it trails, travels with a directive or a comma, and wraps no list and no `orderby`. The change doc lists each as a visible change (entries 3 to 5).
- No rule page is changed: a documentation comment behind code that documents nothing is a corner case of the six rules.
- RH8309 and RH5104 still report such a comment; no answer names them, and neither asks for a layout the formatter undoes. RH8309 reports the order of the elements, RH5104 the comment's position behind code.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1533

### Changed requirements

- `FMT-DOC-001`: both comment forms, behind any text, also a brace (answers 4 and 5). `FMT-DOC-002`: both forms behind an earlier comment (answer 6). `FMT-DOC-012`: its references.
- `FMT-BREAK-003`, `FMT-BLANK-007`, `FMT-BLANK-010`, `FMT-INDENT-006`: examples in which a `/** */` comment behind a brace documents the member below it.

### Examples for the tests

- `FMT-DOC-001`: `class C { /** doc */` with the member below, `class D { /** d */ int A; /** e */ int B; }`, and the unchanged namespace example.
- `FMT-DOC-002`: the three comment pairs, and the unchanged `/* banner */ /// license` example.
- Change doc, entries 8 and 9.

### Examples checked

- Every input and output compiles. The outputs of answers 4 and 6 are written by hand; `scripts/format.sh` on `main` leaves the outputs of `FMT-DOC-001`, `FMT-DOC-002`, `FMT-BREAK-003`, and `FMT-INDENT-006` unchanged. The output of answer 5 is real output of `main`.

### Output questions

_None beyond the four above._

### Internal choices

- Answer 5 departs from the issue's option C; the change doc records it as a rejected alternative.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2111

### Changed requirements

- `FMT-DOC-003` and `FMT-DOC-014` decide the position between two query clauses (answer 7); `FMT-BREAK-075` for `orderby`.

### Examples for the tests

- `FMT-DOC-014`, method `Q`, and `FMT-BREAK-075`, both `orderby` inputs.

### Examples checked

- Oracle output, stable on a second run; inputs and outputs compile.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- Changed outside the requirements: the introductions and non-goals of `documentation-comments.md`, the introduction of `comment-placement.md`, the `Uses` rows, and `requirement-ids.txt`. `sdd/specs/README.md` needs no change: no spec and no code owner is added.
- The change doc's *Affected requirements* lists every requirement whose text or examples changed.
- `sdd/changes/2026-11/switch-section-line-start.md` is left as accepted; the new change doc records which of its decisions answer 3 replaces.
- The change doc says under *Decisions* that the maintainer has not confirmed question 1, and that questions 2 to 4 were put to him. The lead updates those two paragraphs with the answers.
