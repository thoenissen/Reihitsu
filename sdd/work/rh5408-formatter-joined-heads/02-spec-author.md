Role: spec author
Commit: 948447e
Verdict: change doc written

Change doc: `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md` (Draft), one for both issues and the tuple-type join. One output question is open (thoenissen/Reihitsu#2120, question 1); it does not block the other tests. The specs leave its case out.

The draft is written on the maintainer's answers in `00-lead.md`. The formatter outputs of changed behavior were produced in a throwaway copy of the repository outside this tree, which is deleted; nothing of it is in this branch. Diagnostics of changed behavior are not built, so they are derived, not measured.

## thoenissen/Reihitsu#2120

### Changed requirements

- SHARED-JOIN-003 — A property's or an indexer's head is wrapped where the formatter joins it — added (`shared/line-join-rules.md`)
- FMT-BREAK-100 — A tuple is on one line or one element per line — changed: covers tuple types
- FMT-BREAK-097 — A tuple type is not broken because of its length — changed: an authored line break is no longer kept
- RH5401-001, RH5401-003, RH5401-004 — changed: the head
- RH5419-001, RH5419-003, RH5419-004 — changed: the head, the gap between `this` and the `[`, tuple types; the non-goal for that gap is removed
- RH5408-001, RH5408-005 — changed: the head
- FMT-BREAK-058, FMT-BREAK-037, FMT-BLANK-019 — clarified: they named the tuple type as kept, or as not joined
- FMT-BREAK-011, FMT-BREAK-024, FMT-BREAK-026 — rationale only: what the three rules report
- `sdd/formatter-architecture.md`, line-break phase row — names the tuple type
- Rule pages RH5401, RH5419, RH5408

### Examples for the tests

SHARED-JOIN-003, FMT-BREAK-100 (*tuple types in the positions a type can take*, the comment example, and `box` in *constructs around a wrapped tuple*), FMT-BREAK-097, FMT-BREAK-058, RH5401-001, RH5401-003, RH5401-004, RH5408-001, RH5408-005, RH5419-001, RH5419-003, RH5419-004.

SHARED-JOIN-003 has no covering test yet, so `EveryRequirementOfAnEnforcedSpecIsCovered` fails until the test implementer tags one.

### Examples checked

Every changed or added example block was extracted from the specs. `scripts/compile-fixture.sh`: all compile, except those with `unsafe class`, for which the script reports only CS9401 (it compiles without `/unsafe`); the same files compile without errors in a project with `AllowUnsafeBlocks`.

- FMT-BREAK-100, FMT-BREAK-097 (maximum line length 80), FMT-BREAK-058: input to output matches in the throwaway copy, stable on a second run; every output is also left unchanged by today's `scripts/format.sh`, FMT-BREAK-097's under the default length.
- RH5401-003, RH5419-003, RH5419-004 (fix pairs), RH5408-005: the input formatted as a whole document gives the example's output, apart from `N` in RH5408-005, a method that only whole-document formatting gives a block body.
- RH5401-001, RH5408-001, RH5419-001, SHARED-JOIN-003: `scripts/apply-fix.sh --diagnostics-only` reports none of the new heads today; the unchanged members are reported as marked.
- The comment and directive cases of SHARED-JOIN-003, RH5401-004, and RH5408-003: `scripts/format.sh` refuses each of them alone, checked one file per case, also with a multi-line block comment, a directive, and a comment inside a type argument list.
- Line breaks the formatter keeps in a head, found by formatting 18 shapes: between the calling conventions of a function-pointer type, inside an array rank specifier, and in a type argument list around one of these. The examples use the first, which FMT-INDENT-012 lays out; the second is the follow-up candidate recorded in `00-lead.md` and is not in the specs.

### Output questions

**1 · Formatter · a tuple type with three or more elements that a comment keeps on several lines**

Input:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B, int C)>();
        var b = new List<(int A,
                          int B, // c
                          int C)>();
    }
}
```

Before (`main`): unchanged.

After, A (recommended):

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B,
                          int C)>();
        var b = new List<(int A,
                          int B, // c
                          int C)>();
    }
}
```

After, B:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B, int C)>();
        var b = new List<(int A, int B, // c
                          int C)>();
    }
}
```

The neighbours, the same under both options:

| Input (`⏎` is a line break) | After, A and B |
|---|---|
| `new List<(int A, // c⏎int B)>()` | unchanged, as answered |
| `new List<(int A, /* c */ int B,⏎int C)>()` | `new List<(int A, /* c */ int B, int C)>()` |

Why A: a tuple value with a comment gets one element per line today (`(1, // c⏎2, 3)` becomes three lines), and the confirmed rule treats tuple types as tuple values.

Requirement IDs (for the lead): FMT-BREAK-100, bullet *A tuple expression, or names behind a `var`, that cannot stand on one line*, which A widens to tuple types; B leaves the draft as it is. For the lead: the confirmed rule's "as it already does with tuple values" may already decide A, but its "keeps its wrap, because the comment needs it" can also be read as B, so it is raised here instead of being drafted.

**Cases drafted as covered by an answer** — for the lead to confirm and record, each listed in the change doc:

| Case | Drafted as | Answer it follows |
|---|---|---|
| A comment or directive at a line break inside the type or behind a modifier (`(int X, // c⏎int Y) A { get; set; }`, `public⏎#if DEBUG⏎#endif⏎int D { get; set; }`) | reported, no fix offered | 3A, with 1A's reach "from the first modifier (or the type) to the name" |
| A block comment that spans the line break itself (`int /* a⏎b */ P { get; set; }`) | reported, no fix offered | 3A |
| A line break in front of the initializer's value or of the `;` behind it, next to a wrapped value (`=⏎N(1,⏎2)`) | RH5408, joined by the fix | 5A: only line breaks inside the value do not count |
| `M((int A,⏎int B) p, int q)` | the parameter list ends on one line | the confirmed tuple rule and FMT-BREAK-063, unchanged |

### Internal choices

- The head is stated once in `shared/line-join-rules.md` as SHARED-JOIN-003. Alternative: once per rule spec; rejected, because three rules rely on it.
- The tuple type extends FMT-BREAK-100. Alternative: a new requirement; rejected, because reason and layout are those of the tuple expression.
- Whether a gap with a comment counts is judged as if it held only whitespace. Alternative: name the refusals; rejected as a list.
- FMT-BREAK-097 stays, reduced to the length. Alternative: retire it into FMT-BREAK-100; rejected, because FMT-BREAK-077 names it among the neighbours that are no break points.
- RH5401-004 now says that a line break the formatter keeps in the head withholds the fix. The code does this today.
- The change doc shows the case of answer 4A with a function-pointer type, because the tuple type of the question is joined now.

### Follow-up candidates

_None._ Already recorded in `00-lead.md`: `int[⏎]`.

## thoenissen/Reihitsu#2124

### Changed requirements

- RH5408-001, RH5408-002, RH5408-003, RH5408-005 — changed: a line break that does not count hides no other one, and a comment in the head does not silence the rule
- SHARED-JOIN-003 — as above, bullet on comments and directives

### Examples for the tests

RH5408-001 (third example), RH5408-002, RH5408-003, RH5408-005 (*a line break the formatter keeps*), SHARED-JOIN-003 (second example).

### Examples checked

As for thoenissen/Reihitsu#2120.

### Output questions

_None._ The cases of the table above apply here as well.

### Internal choices

- RH5408-003 stays silent for a comment between the name and the accessor list and inside the initializer, also next to a wrapped head. No answer changes it, and the requirement demands it.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 366 passed, 1 failed — the missing coverage of SHARED-JOIN-003 named above.
- Code fixes that format a wrapped tuple type: the 119 rules of RH20xx, RH21xx, RH3xxx, RH51xx to RH59xx, and RH71xx that have a code fix were run with `scripts/apply-fix.sh` on one fixture, on this tree and on the throwaway copy. Changed: RH3004, RH5107, RH5108, RH5109, RH5303, RH5308, RH5417, and RH5401 and RH5419, which now offer a fix. RH2004 stops at the script's ten iterations before and after alike, since the fixture has more than ten members without a modifier. No new `not-converged`, `invalid-result`, or `line-ending-drift`.
- Corpus: formatting `src/` and `tests/` in the throwaway copy changed no file of `src/` and one of `tests/`, `RH4115LocalVariableCasingAnalyzerTests.cs`. There, four method return types of three to four elements, wrapped today at about 70 columns, become lines of 236 to 282 columns, first parameter included, and the parameters aligned behind them start as far right. That is what the confirmed rule asks for ("however long the line becomes"); it is stated here because it is the one hit in real code. `thoenissen/Scruffy` is not available here and was not searched.
