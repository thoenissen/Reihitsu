Role: spec author
Commit: a210d47
Verdict: #1927: spec written; #1905: spec written; #1875: spec written; #1876: spec written

The draft follows the maintainer's answers 1A, 2B, 3A, 4A, 5B, 6A, 7A, 8A, 9A (`00-lead.md`, *Maintainer answers*, item 2). My prompt carried no intended fix or suspected cause. Writing the draft surfaced two new output questions (10 and 11, under thoenissen/Reihitsu#1927). Neither blocks the spec, which is written on my recommendation for both. Both have to be answered before the test implementer writes tests for the cases they cover.

Files:

- Change doc: `sdd/changes/2026-12/unowned-gap-joins.md`, one doc for all four issues, `Status: Draft`.
- Specs: `sdd/specs/formatter/line-breaks.md`, `unsupported-syntax.md`, `indentation.md`, `structural-transforms.md`, `horizontal-spacing.md`, `documentation-comments.md`, and `sdd/specs/shared/expression-body-conversion.md`.
- Ledger: `sdd/specs/requirement-ids.txt` gains FMT-BREAK-048 to FMT-BREAK-054.
- Documentation: `sdd/formatter-architecture.md`, where the PrecheckPhase and LineBreakPhase rows list the new gaps.
- No rule page changes. The only analyzer-visible change is a withheld fix for a refused shape, which `documentation/rules/general-notes.md` already covers.

## thoenissen/Reihitsu#1927

### Changed requirements

- FMT-BREAK-041 — continuation joins — changed: adds the gap in front of a `foreach` statement's `in`, and removes it, `return⏎;`, and `throw⏎;` from its list of kept gaps (1A). Adds a foreach/stackalloc example and a Why sentence.
- FMT-BREAK-048 — A query clause's keywords join the tokens next to them — added (2B).
- FMT-BREAK-049 — A relational pattern's value joins its operator — added (3A).
- FMT-BREAK-050 — A prefix operator's operand joins the operator — added (4A).
- FMT-BREAK-051 — A statement's `;` joins the line of the code in front of it — added (5B).
- FMT-UNSUP-017 — changed: new rows for a `foreach`'s `in`, a query clause's keyword, a relational pattern, a prefix operator, a statement's `;`, and an expression body's `;` (question 10). Each row has its own reason. Also changes the "These gaps only" list, the FMT-UNSUP-004 overlap paragraph, the Why, two refused examples, and one other-side example (9A).
- FMT-UNSUP-012 — changed (question 10): `=> 1 /* c */;` now points to FMT-UNSUP-017 instead of being listed as not refused.
- FMT-STRUCT-006 — changed (question 10): the clause that keeps a comment in front of the created statement's `;` is replaced by the refusal. The example no longer has `/* why */`.
- FMT-STRUCT-007 — changed (question 10): a balanced group travels only when it is inside the expression. A group that closes in front of the `;` is refused. The example is replaced by `42⏎#if DEBUG⏎+ 1⏎#endif⏎+ 0;`.
- SHARED-BODY-001 — clarified (question 10): a member with a comment, directive, or disabled text in front of its `;` is reported, and its fix is withheld. The balanced-group example is replaced by a group inside the expression.
- FMT-STRUCT-024 — example only: the split-group example is replaced, because the old one closes in front of the `;` and is now refused.
- FMT-SPACE-001 — example only: `return 1 /// stray⏎;` becomes `delegate void D() /// stray⏎;`.
- FMT-DOC-003 — example only: `int A => 1 /// stray⏎;` becomes `delegate void D() /// stray⏎;`. The sentence now names FMT-BREAK-009's declarations.
- FMT-BREAK-015 — clarified: names the gaps that FMT-BREAK-049, 050, 052, 053, and 054 own inside a list element, and drops "postfix" from its operator wraps.
- FMT-BREAK-031 — clarified: lists the new joins.
- FMT-INDENT-034 — clarified: the joins of FMT-BREAK-048 to 054 leave no continuation line, and "a `;` behind a conditional group" now reads "the `;` of a member declaration …".
- FMT-INDENT-035 — example only: `on x⏎equals b` now joins, so the continuation line is shown with `where ( // c⏎x > 0)`.

### Examples for the tests

FMT-BREAK-041 (the new foreach/stackalloc example), FMT-BREAK-048 (both examples), FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-051 (both examples), and FMT-UNSUP-017 (the three new refused examples and the new other-side example). FMT-STRUCT-006, FMT-STRUCT-007, SHARED-BODY-001, and the expression-body row of FMT-UNSUP-017 depend on question 10.

These existing tests hold inputs whose outcome the draft changes. I found them with `rg`; I did not run them:

- `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedExpressionBodyArrowCommentTests.cs:358` (`int M() => 1 /* c */;`, "In front of the semicolon").
- `UnsupportedExpressionBodyArrowLeadingCommentTests.cs:447` (`int A => 1 /* c */;`).
- `tests/Reihitsu.Formatter.Test/Regression/Spacing/StrandedDocumentationTokenSpacingTests.cs:29` (`return 1 /// stray⏎;`).
- Files that may hold FMT-STRUCT-006, FMT-STRUCT-007, or FMT-DOC-003 inputs: `Regression/Structural/StructuralTransformRequirementTests.cs`, `Regression/FullPipeline/PipelineRequirementTests.cs`, `Unit/DocumentationComments/DocumentationCommentRequirementTests.cs`, and `Unit/Precheck/UnsupportedJoinedGapCommentTests.cs` (FMT-UNSUP-017's other-side list held `foreach (var y /* c */ in a)`, `return /* c */;`, and `throw /* c */;`).

### Examples checked

- FMT-BREAK-041 new example: `scripts/compile-fixture.sh` compiles. Today's `scripts/format.sh` output equals the input. The After is a fixed point of today's formatter (`/tmp/ug2/ex/{in,today3,exp,exp3}/b041.cs`).
- FMT-BREAK-048: the input compiles. Today's output differs, and that is the change doc's Before. The After is a fixed point (b048). The other-side example compiles and is unchanged by today's formatter (b048s).
- FMT-BREAK-049, FMT-BREAK-050, and FMT-BREAK-051 (both examples): inputs compile. Each After is a fixed point and matches today's output outside the joined gaps, blank lines included (b049, b050, b051, b051e).
- FMT-UNSUP-017 refused examples: `refused.cs`, `refused2.cs`, and the expression-body input compile (`/tmp/ug2/u/in`, `/tmp/ug2/t5`). Today none is refused, so no earlier shape takes the location. I counted the locations by hand: (4,19), (2,1) in both builds, and (3,18).
- FMT-UNSUP-017 other-side example: compiles. It is today's output of `/tmp/ug2/u/in/kept.cs` and a fixed point.
- FMT-INDENT-013, FMT-INDENT-034, FMT-INDENT-035, and FMT-UNSUP-016 replaced examples: compile. Each output is today's `scripts/format.sh` output (`/tmp/ug2/i`). The FMT-UNSUP-016 block is a fixed point.
- FMT-STRUCT-006, FMT-STRUCT-007, FMT-STRUCT-024, SHARED-BODY-001: the inputs compile. The outputs are today's `scripts/format.sh` output and today's `scripts/apply-fix.sh RH3203` result (`/tmp/ug2/st`, `/tmp/ug2/s24`). The RH3203 span in the SHARED-BODY-001 markup comes from SHARED-BODY-002 (from `=>` to the end of the expression). The verifier has not checked it.
- FMT-SPACE-001 and FMT-DOC-003 delegate examples: compile, and today's formatter leaves them unchanged (`/tmp/ug2/dd`).
- Change-doc code fixes:
  - RH5403 and RH5404: `scripts/apply-fix.sh` on the inputs gives the Befores (`/tmp/ug2/fx2`). On the same inputs pre-joined, it gives the Afters (`/tmp/ug2/fa`).
  - RH5102: today `Baz(1, i⏎--)` becomes `Baz(1,⏎i⏎--)`. The pre-joined input `Baz(1, i--)` is not reported.
  - RH5403 and RH5404 with a comment in a new gap, and RH3202 on `int M() => 1 /* c */;`, are offered today (`/tmp/ug2/fx2/*w`, `/tmp/ug2/fx3`).
  - All fixtures compile.

### Output questions

**10 · Formatter, code fixes · a comment, directive, or disabled text in front of an expression body's `;`**

Answer 9A refuses a comment, directive, or disabled text in front of a statement's `;`. The formatter's conversion of an expression body into a block (FMT-STRUCT-004, 005) turns the member's `;` into the created statement's `;`, with the trivia in front of it. FMT-STRUCT-006 requires that a comment there stay. FMT-STRUCT-007 lets a balanced group that closes there travel into the statement. Without a decision, a phase would produce a refused shape, which breaks FMT-UNSUP-005: the formatted file would be refused on its next run.

Input:
```csharp
class C
{
    int M() => 1 /* c */;

    int Get() => 42
#if DEBUG
        + 1
#endif
        ;
}
```

Today:
```csharp
class C
{
    int M()
    {
        return 1 /* c */;
    }

    int Get()
    {
        return 42
#if DEBUG
        + 1
#endif
            ;
    }
}
```

A (recommended, drafted): declare the gap in front of every expression body's `;` unsupported, for methods, constructors, finalizers, operators, properties, indexers, and accessors.
- The file is refused at (3,18) with `a comment or directive in front of the ; of an expression body`, and left unchanged.
- RH3202 and RH3203 still report such a member, and their fix is withheld (SHARED-FIX-010). Today RH3202 gives `return 1 /* c */;`.
- `int P => 1 /* c */;` is refused too.
- A balanced group inside the expression is still converted.

B: keep the expression body of such a member (FMT-STRUCT-007 grows a clause). Nothing more is refused, and the analyzer rules stop reporting such a member (SHARED-BODY-001 follows the same predicate):
```csharp
class C
{
    int M() => 1 /* c */;

    int Get() => 42
#if DEBUG
        + 1
#endif
        ;
}
```

Why A: the formatter already refuses the other two gaps of an expression body, in front of the arrow and behind it (FMT-UNSUP-012, 013). That choice was made over guards in the conversion (FMT-STRUCT-006's Why). A deletes FMT-STRUCT-006's and FMT-STRUCT-007's clauses for this gap. B adds a guard to the conversion and to the analyzer predicate for a rare input.

Lead notes:
- This is escalation 10: it widens the shape the maintainer declared in 9A.
- It touches FMT-UNSUP-012, FMT-UNSUP-017, FMT-STRUCT-006, FMT-STRUCT-007, FMT-STRUCT-024, SHARED-BODY-001, and SHARED-FIX-010.
- If B is chosen, the expression-body row of FMT-UNSUP-017 and the edits to FMT-UNSUP-012, FMT-STRUCT-006, and SHARED-BODY-001 are reverted. FMT-STRUCT-007 then gains the guard clause, and its example keeps the expression body.

**11 · Formatter · three gaps that answer 2B's principle covers but its list did not name**

Answer 2B reads "every gap next to a query keyword joins". Its list named the gaps behind `from`, `join`, `where`, `orderby`, `select`, `group`, and `into`, and both sides of `in`, `on`, `equals`, `by`, `ascending`, and `descending`. My question claimed that `let` was already joined. It is not: `let⏎y` is kept today. The draft (FMT-BREAK-048) applies the principle: a gap is joined when it lies inside one clause and is next to one of that clause's keywords. That covers:

Input:
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b
                    into g
                let
                    n = g.Count()
                orderby n descending
                    , -n
                select n;
    }
}
```

Today: unchanged — the input as written.

A (recommended, drafted): the join's `into`, the name behind `let`, and the comma behind `descending` join:
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b into g
                let n = g.Count()
                orderby n descending, -n
                select n;
    }
}
```

B: only the listed gaps join, so these three lines stay as today.

Why A: the same principle the maintainer chose. A line break next to a clause's keyword leaves a line that belongs to no clause. In `orderby n⏎, -n`, with no keyword next to the comma, the line break stays in both readings. A query continuation's `into` that starts its own line (`select x⏎into z`) stays in both readings too.

Lead notes: this touches FMT-BREAK-048 and its FMT-UNSUP-017 row (a comment in these three gaps is refused under A).

### Internal choices

- One change doc for the four issues (`unowned-gap-joins.md`), because they share one cause and one declaration. Alternative: one doc per issue.
- One new requirement per answer (FMT-BREAK-048 to 054). The `foreach` `in` and the `stackalloc` gaps go into FMT-BREAK-041 instead, next to their siblings, the gap behind `in` and the gaps behind `new`. Alternative: put everything into FMT-BREAK-041.
- The refusals are new rows of FMT-UNSUP-017, each with its own reason text, so the precheck and the joins read one table. No FMT-UNSUP requirement is added. Alternative: one FMT-UNSUP requirement per family.
- FMT-INDENT-013 no longer mentions an enum's underlying type. Under 6A + 9A no line can start inside a name, so that case can no longer occur. `BaseTypeListContributor` has no code for it, only a documentation-comment mention.
- FMT-BREAK-053 follows FMT-BREAK-040: the removed line break still counts for a construct that FMT-BREAK-022 decides. A collection expression written over several lines therefore keeps one element per line, as answer 7A ("as for a null-forgiving `!`") implies, and as FMT-BREAK-041's joins already behave today (`[new⏎object(), 2]`, checked in `/tmp/ug2/p2`).

### Follow-up candidates

FC1–FC4 of `01-spec-author.md` stay as they were, still outside the run. The draft does not specify them: FMT-BREAK-048 and FMT-BREAK-054 say only that those gaps are "not this requirement's". One new find:

- **A comment behind an expression body's `;` moves behind the closing brace.** `int Get() => 42; // why` is formatted to `int Get()⏎{⏎return 42;⏎} // why`. FMT-STRUCT-006 says such a comment "MUST be carried into the block rather than dropped". This may disagree with "into the block". I have not checked FMT-PIPE-013 or the tests. Observed with `scripts/format.sh` (`/tmp/ug2/st/out/s6.cs`).

## thoenissen/Reihitsu#1905

### Changed requirements

- FMT-BREAK-052 — A name split at its `.` or `::` is joined — added (6A).
- FMT-UNSUP-017 — changed: a new row, "A name's separator" (`a comment or directive next to the . or :: of a name`), and a directive refused example (9A).
- FMT-BREAK-037 — clarified: qualified-name gaps belong to FMT-BREAK-052, and the clause is judged after its joins. Example intro updated.
- FMT-UNSUP-016 — clarified: a qualified name's `.` and `::` now point to FMT-UNSUP-017. In the other-side example, `class C : System. // c1⏎IDisposable` becomes `class C : System.IDisposable // c1`.
- FMT-INDENT-013 — clarified: the enum underlying-type case and the qualified-name examples are removed. The examples now use `IEquatable< // c⏎B>`.
- FMT-INDENT-034 — clarified: the comment-kept line inside a qualified name and its example part (`where T : System. // c`) are removed. The Why now says such a comment is refused.

### Examples for the tests

FMT-BREAK-052, the name row of FMT-UNSUP-017 (`// c1` in the first new refused example, and the `using X = System.⏎#if NET` example), and FMT-INDENT-013's two replaced examples.

### Examples checked

- FMT-BREAK-052: the input compiles. Today's output is the change doc's Before. The After is a fixed point of today's formatter, so using ordering and spacing match (b052).
- FMT-INDENT-013 and FMT-INDENT-034 replaced examples: compile. The outputs are today's `scripts/format.sh` output (`/tmp/ug2/i/out/i013a.cs`, `i013b.cs`, `i034.cs`).
- FMT-UNSUP-016 other-side example: compiles and is a fixed point (`/tmp/ug2/i/out/u016.cs`).

### Output questions

_None._

### Internal choices

_None._ (The shared choices are under thoenissen/Reihitsu#1927.)

### Follow-up candidates

_None._ FC5 of `01-spec-author.md` (other gaps inside a type) stays.

## thoenissen/Reihitsu#1875

### Changed requirements

- FMT-BREAK-053 — A postfix `++` or `--` joins its operand's line — added (7A).
- FMT-BREAK-015 — clarified: postfix wraps are FMT-BREAK-053's (shared with #1927).
- FMT-UNSUP-017 — changed: a new row, "A postfix `++` or `--`" (9A).

### Examples for the tests

FMT-BREAK-053, and `// c6` of FMT-UNSUP-017's first new refused example.

### Examples checked

- FMT-BREAK-053: the input compiles. Today's output is the change doc's Before. The After is a fixed point, including the blank line in front of `int[] e` and the multi-line collection expression (b053).
- RH5102 (change doc): today's fix gives `Baz(1,⏎i⏎--);` (`/tmp/ug2/fx2/rh5102`).

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1876

### Changed requirements

- FMT-BREAK-054 — An array rank specifier joins the token in front of it — added (8A).
- FMT-BREAK-041 — changed: adds the gaps behind `stackalloc` (8A). The Why now covers `stackalloc`.
- FMT-BREAK-040 — clarified: the `[` of `new[]`, of `stackalloc []`, and of a rank specifier now point to FMT-BREAK-041 and FMT-BREAK-054. The example intro is reworded, and the example itself is unchanged.
- FMT-UNSUP-017 — changed: new rows for "A `stackalloc` and its operand" and "An array rank specifier" (9A).

### Examples for the tests

FMT-BREAK-054, the `stackalloc` lines of FMT-BREAK-041's new example, and `// c7` and `// c8` of FMT-UNSUP-017's first new refused example.

### Examples checked

- FMT-BREAK-054: the input compiles and today's formatter leaves it unchanged. The After is a fixed point (b054).
- `int⏎?` was left out of the example, because FC5 leaves it undecided.
- `stackalloc [] { 1 }` keeps its space, which is today's spacing (FMT-SPACE).

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, and it lists only FMT-BREAK-048 to FMT-BREAK-054 ("no test covers it"), which the test implementer adds.
- The Uses rows were corrected on these runs: `indentation.md`, `unsupported-syntax.md` (FMT-INDENT-013 removed), `line-breaks.md` (FMT-UNSUP-004), `structural-transforms.md`, `expression-body-conversion.md` (FMT-UNSUP-017), and `documentation-comments.md` (FMT-BREAK-009).
- Fixtures: inputs and expected outputs are in `/tmp/ug2/ex/{in,exp}`, today's outputs in `/tmp/ug2/ex/today3`, unsupported-shape fixtures in `/tmp/ug2/u`, and code-fix fixtures in `/tmp/ug2/fx2`, `/tmp/ug2/fa`, and `/tmp/ug2/fx3`.
- The change doc is generated from those files by `/tmp/ug2/cd/gen1.py`, from `head.md` and `tail.md`, so each block is the verified file.
