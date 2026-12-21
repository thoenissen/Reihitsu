Role: spec author
Commit: 07a0585
Verdict: #2103: change doc written; #2104: change doc written; #2108: change doc written

One change doc covers the three issues (decision 1 of `00-lead.md`): `sdd/changes/2026-12/token-alone-joins.md`, `Status: Draft` (the coordinator's correction: the lead accepts it after the skeptic). It is written on the first batch's answers (1–8 all A). It lists three new visible changes as open questions 9–11 below, and three cases as answered patterns (see *Whole run*). No intended fix, suspected cause, or hoped-for verdict came with the prompt beyond the maintainer's answers.

Every *Before* is today's output of `scripts/format.sh` or `scripts/apply-fix.sh` on `07a0585` (no code changed), on fixtures under `/tmp/sa2/`. Every formatter *After* is today's output on the input written with the gap already joined, formatted again, and stable, so it holds every other phase's decision as it stands.

## thoenissen/Reihitsu#2103

### Changed requirements

- FMT-BREAK-070 — The keywords of a `yield`, a `goto`, or a directive's head join — added (`formatter/line-breaks-joins.md`)
- FMT-UNSUP-017 — Comments and directives in a gap the line-break phase joins are unsupported — changed: rows *A statement's head keywords* and *A directive's head keywords*, the intro sentence, the Why, and a refused example
- FMT-BREAK-041 — changed: FMT-BREAK-070 added to the gaps other requirements join
- FMT-INDENT-034 — changed: FMT-BREAK-070 added to the list of joined gaps
- `sdd/formatter-architecture.md` — the precheck's eleventh shape and the line-break phase's joins name the new gaps; `formatter/line-breaks.md` (FMT-BREAK-031's list of joins) names FMT-BREAK-070

### Examples for the tests

FMT-BREAK-070 (three examples: statements, directive heads, `else⏎if` on the other side); FMT-UNSUP-017 (*a comment between the keywords of a `yield` or a `goto` statement, or of a directive's head, is refused*: two blocks with locations; the other-side example's `goto L; // c4`).

### Examples checked

- FMT-BREAK-070, statements: input and output written as fixtures; the output, formatted twice, is unchanged (`scripts/format.sh`); both compile (`scripts/compile-fixture.sh`). The input's `goto` sections get braces today, as the change doc shows.
- FMT-BREAK-070, directive heads: output stable under `scripts/format.sh`; input and output parse, and compile but for `CS0430` (the extern alias `Foo` names no reference) — parsed only.
- FMT-BREAK-070, `else⏎if`: the output is today's output of the input, stable; both compile.
- FMT-UNSUP-017, the two refused blocks: compile (the directive block only with `CS0430`, parsed only); today both are formatted, not refused; the locations (10,22) and (1,8) counted by hand.

### Output questions

**9 · Formatter · the operand behind a directive's or a `goto`'s head keyword, split over two lines** (neighbours of questions 1 and 2, not shown in the first batch)

The answered pairs of question 2 join two keywords, or `using` and an alias's name. The gap behind the head — in front of the name a directive works on, or the label or value of a `goto` — is left as written today, so `using` or `goto` still stands alone on its line there. The list is complete for these directives and for `goto`.

| Input | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `extern alias⏎    Foo;` | `extern alias⏎Foo;` (`Foo` at column 0) | `extern alias Foo;` | as before |
| `using⏎    System.Text;` | unchanged | `using System.Text;` | unchanged |
| `using static⏎    System.Math;` | unchanged | `using static System.Math;` | unchanged |
| `using unsafe⏎    P = int*;` | unchanged | `using unsafe P = int*;` | unchanged |
| `goto case⏎    2;` in a switch section | unchanged, the section gets braces | `goto case 2;`, no braces | as before |
| `goto⏎    L;` in a switch section | unchanged, the section gets braces | `goto L;`, no braces | as before |

Whole file: the change doc, *Open: the operand behind a directive's or a `goto`'s head (question 9)*, holds the input and today's output.

Under A, a comment or directive in these gaps (`using /* c */ System.Text;`, `goto /* c */ L;`) is refused, as question 3 decided for the keyword gaps; every code fix whose formatted node holds one is then no longer offered. Declared in this work.

Why A: `using`, `goto`, or `alias` alone at the end of a line is the token-alone shape the run removes, and the answer to question 2 already joins `using⏎X = …`, the same gap behind `using` in front of a name.
Special cases it deletes: none that exist today; it spares the join a comment guard.

**10 · CLI · the reasons of the newly refused gaps that questions 3, 6, and 8 did not show**

Input: `reihitsu-format` on a file that holds one of the shapes below. Every row is refused under the answers; only the reason's text is in question. The rows are complete.

| Shape | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `extern /* c */ alias Foo;`, `global // c⏎using System;`, `using /* c */ static System.Math;`, `using /* c */ X = System.Text;` | formatted | `unsupported syntax: a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias` | the reason question 3 showed, widened to name every pair: `unsupported syntax: a comment or directive between the keywords of yield return, yield break, goto case, goto default, extern alias, global using, using static, or using unsafe, or in front of the name of a using alias` (one reason for statements and directives) |
| `[.. /* c */ xs]`, `[1, .. // c⏎var rest]` | formatted | `unsupported syntax: a comment or directive behind the .. of a spread element or a slice pattern` | `unsupported syntax: a comment or directive next to the .. of a range` (the reason question 6 showed) |
| `static extern void X() /* c */;` (a local function without a body) | formatted | `unsupported syntax: a comment in front of the ; of a statement` (the reason a local function with an expression body gives today) | `unsupported syntax: a comment in front of the ; of a declaration or a directive` (the reason question 8 showed) |

Why A: each reason names the construct the user sees in the file, and the yield/goto reason the maintainer saw stays exactly as shown. The spec is written on A (FMT-UNSUP-017's table); an answer of B changes only the reason cells.

### Internal choices

- The `using⏎unsafe` pair, and a using alias's name behind `unsafe`, are written into FMT-BREAK-070 as the answered pattern of question 2: its reason ("each pair is one keyword of its statement or directive") gives exactly the join for `using unsafe`, a keyword pair the first batch's list missed. If the lead does not accept the pattern, it joins question 9.
- `else⏎if` stays outside FMT-BREAK-070, stated as the other side (decision 2).

### Follow-up candidates

- A `case` or `default` label split from its value or its `:` (`case⏎1:`, `default⏎:`) stays as written today (probe under `/tmp/sa2/p3`). It is outside the run's issues (a switch label, not a statement's or a directive's head). It does not damage user code; no corpus hit known (none searched); a rare shape — deferred register.

## thoenissen/Reihitsu#2104

### Changed requirements

- FMT-BREAK-071 — A range's `..` joins its operands — added
- FMT-BREAK-072 — A spread element's or a slice pattern's `..` joins what follows — added
- FMT-BREAK-015 — changed: FMT-BREAK-071 is the one owner of the gaps next to a range's `..` inside a list element; `xs[i++⏎..j]` is now joined (was "keeps its line break")
- FMT-BREAK-031 (`formatter/line-breaks.md`) — clarified: its touching-dots example names FMT-BREAK-071 instead of FMT-BREAK-015 as the join
- FMT-UNSUP-017 — changed: rows *A range's `..`* and *A spread's or a slice's `..`*, refused example, other-side example
- FMT-UNSUP-011 — clarified: the `..` of a range points to FMT-UNSUP-017
- FMT-BREAK-041, FMT-INDENT-034 — changed: FMT-BREAK-071 and FMT-BREAK-072 added to their lists of joined gaps

### Examples for the tests

FMT-BREAK-071, FMT-BREAK-072, FMT-UNSUP-017 (*a comment next to a range's `..`, and behind the `..` of a spread element or a slice pattern, is refused*; the other-side example with `[1, /* c1 */ ..xs]` and `(a /* c2 */ + b)..c`).

### Examples checked

- FMT-BREAK-071: output stable under `scripts/format.sh`; input and output compile. Today the input stays as written, except `..j]` of `f`, which moves under `i++`.
- FMT-BREAK-072: output stable under `scripts/format.sh`; input and output compile. Today's output of the input is the *Before* of question 5.
- FMT-UNSUP-017 refused block: compiles; today formatted (`1 /* c1 */..2` loses its space, the list pattern spreads); location (5,19) counted by hand. Other-side block: compiles; its output block is today's `scripts/format.sh` output.
- RH5305 on `int[] g = [1, ..⏎xs];` (`scripts/apply-fix.sh RH5305`): fixed today with `..` alone and `xs` at column 12; the change doc shows it. RH5307, RH5102, and RH5306 report none of the probed range or slice inputs (`no-diagnostic`), so the change doc names no result of theirs.

### Output questions

The reason of a refused comment behind a spread's or a slice's `..` is row 2 of question 10 (see #2103).

### Internal choices

- A range whose left operand ends in a postfix `++`, `--`, or `!` (`xs[i++⏎..j]`, `i!⏎..j`) is joined as the answered pattern of question 4 ("in every wrapped position"; reason: the range is one operand). FMT-BREAK-015 said it kept its line break; the change doc lists it as a visible change. If the lead does not accept the pattern, it is an output question.
- Two requirements instead of one: the range's `..` (FMT-BREAK-071) and the spread's or slice's `..` (FMT-BREAK-072) have different reasons (one operand against one element).
- Question 6 covered "the gaps joined under question 4, and under question 5 if chosen"; question 5 was answered A, so the spread's and the slice's `..` gap is refused under answer 6A.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2108

### Changed requirements

- FMT-BREAK-009 — A declaration's or a directive's `;` joins the line of the code in front of it — changed (title, statement, conditions, Why, examples): every row a–g of question 7, with the fields, event fields, delegates, and property initializers it named before
- FMT-BREAK-051 — changed: a local function without a body (row h) is a statement; new example
- FMT-UNSUP-017 — changed: row *A declaration's or a directive's `;`* (a comment only), the statement row names a local function without a body, *These gaps only* drops the exemption of a comment in front of a property's, an indexer's, or an accessor's expression-body `;` and adds the other side (a directive in front of a declaration's `;`, a comment behind it, a comment in front of the `;` behind a type's `}`), the Why, and the examples (the old other-side example with those comments is now a refused example)
- FMT-UNSUP-012 — changed: its text points to FMT-UNSUP-017 for every expression body's `;`; `int D => 1 /* c3 */;` removed from its other-side example
- FMT-UNSUP-013 — changed: `int D => 1 /* c3 */;` removed from its other-side example
- FMT-DOC-003 — changed: `int A => 1 /// stray⏎;` is now refused as a whole, not formatted around
- FMT-SPACE-001 — changed: its `///`-behind-code example (`delegate void D()    /// stray⏎;`, now refused) replaced by `return o    /// stray⏎.ToString();`
- FMT-INDENT-034 — changed: FMT-BREAK-009 joined to the gap list, the declaration's and directive's `;` behind a directive stays supported, "the `;` of a member declaration behind a documentation comment written behind code" dropped (now refused)
- RH5401-003, RH5419-003 — clarified with a new example: a `;` on its own line is joined by the fix
- RH5401-004, RH5419-004 — changed: a comment in front of the member's `;` withholds the fix; one reported case added to each example
- RH5110-003 — clarified with a new example: a `;` below the last clause joins it
- SHARED-GETONLY-003 — changed: a delimited comment in front of an expression-bodied getter's `;` now withholds the fix (the formatter refuses it), so its example with a fix result is now a no-fix example

### Examples for the tests

FMT-BREAK-009 (two examples), FMT-BREAK-051 (the local function example), FMT-UNSUP-017 (*a comment in front of the `;` of a declaration or a directive is refused* and its other-side example), FMT-DOC-003, FMT-SPACE-001, RH5401-003, RH5401-004, RH5419-003, RH5419-004, RH5110-003, SHARED-GETONLY-003.

### Examples checked

- FMT-BREAK-009, main example: output stable under `scripts/format.sh`; the joined input formats to it; both compile but for `CS0430` (extern alias) — parsed only.
- FMT-BREAK-009, other side: today's output of the input is the example's output; both compile.
- FMT-BREAK-051, local function: output stable; compiles.
- FMT-UNSUP-017, refused `;` block: compiles; today formatted unchanged; location (1,14). Other-side block: its output block is today's `scripts/format.sh` output; compiles.
- FMT-SPACE-001 new example: today's output, formatted twice, unchanged; FMT-DOC-003's example is unchanged text.
- RH5401 and RH5419, new `;` examples: `scripts/apply-fix.sh` today: `no-fix-offered`, as the change doc states; the outputs compile. With the `;` already on the arrow's line, today's fix gives `int P => 1;` and `int this[int i] => i;`, which the outputs show.
- RH5401-004 and RH5419-004 blocks with the new `Tail` and `decimal` cases: compile; today RH5401 fixes `Tail` to `int Tail => 1 /* note */;` (the change doc lists it); both stay `no-fix-offered` for every other case.
- RH5110-003 new example: compiles; today's fix gives `where T : class⏎        ;` with the `;` kept below.
- SHARED-GETONLY-003: RH3209 on `{ get => _value /* c */; }` today gives `public int A => _value /* c */;` (`scripts/apply-fix.sh RH3209`); the change doc lists the withheld fix.

### Output questions

**11 · Formatter · a comment in front of the `;` of a property's initializer or of an accessor without a body** (neighbours of question 8: both `;` are joined today, so neither was a row of question 7)

Input:
```csharp
class C
{
    int P { get /* c */; set; }

    int Q { get; } = 5 /* c */;
}
```

Before (`main`):
```csharp
class C
{
    int P
    {
        get /* c */;
        set;
    }

    int Q { get; } = 5 /* c */;
}
```

After, A (recommended): the input unchanged, and the file is refused:
```text
error: <path>(3,17): unsupported syntax: a comment in front of the ; of a declaration or a directive. The file was left unchanged.
```
Every code fix that formats the property holding the comment is no longer offered on that code. Declared in this work.

After, B: as before; both stay supported.

Why A: the answer to question 8 refused the comment in front of every `;` it showed, the delegate's `;` included, which was joined before as these two are; one rule for every declaration's `;` needs no list of exceptions.
Special cases it deletes: none that exist today.

The spec is written without these two: FMT-UNSUP-017's new row names the declarations question 8 decided and leaves the property initializer's and the bodyless accessor's `;` out. A answers by adding them to that row; B by naming them on the other side.

### Internal choices

- The `;` of an accessor without a body in an accessor list over several lines (`[Obsolete]⏎get⏎;`) is not joined today (probe `/tmp/sa2/p4/c.cs`); the first batch's question 7 said such a `;` was already joined, which holds only for a list on one line (FMT-BREAK-024). FMT-BREAK-009 joins it as the answered pattern of question 7 (its reason: a `;` alone on a line reads as an empty statement wherever it ends a declaration). The change doc lists it. If the lead does not accept the pattern, it is an output question.
- The `;` behind a type's, an enum's, or a namespace's closing brace stays outside FMT-BREAK-009: FMT-STRUCT-031 removes it, and a comment in front of it stays supported (RH5110's and RH5404's examples hold one).
- The reason for a comment in front of a local function's `;` follows the statement row (question 10, row 3).
- Question 8's option text said RH5113's fix on a delegate would no longer be offered. It is not affected: RH5113's fix removes the gap without formatting (RH5113-003, RH5113-005), and a `;` whose gap holds a comment is not reported (SHARED-JOIN-001). The change doc states this.
- No rule page changes. RH5113's page and RH5113-001's Why say an expression-bodied property's `;` may wrap onto its own line; that is what the rule reports, and the formatter now does more (P11), so neither changes.

### Follow-up candidates

- Today the formatter does not refuse a comment in front of the `;` of an extern local function (`static extern void X() /* c */;` is formatted, probe `/tmp/sa2/p2/lf.cs`), although FMT-UNSUP-017's statement row ("the `;` that ends a statement") reaches it. The run closes it (FMT-BREAK-051 now joins that `;`, and the row names it), so it is not a separate candidate; noted for the test implementer.

## Whole run

- Requirement IDs FMT-BREAK-070, FMT-BREAK-071, FMT-BREAK-072 inserted in `sdd/specs/requirement-ids.txt`; `Uses` rows updated in `line-breaks-joins.md`, `indentation.md`, `unsupported-syntax.md`, `documentation-comments.md`, `RH5110.md`, `RH5401.md`, `RH5419.md`.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BREAK-070, FMT-BREAK-071, and FMT-BREAK-072 only (no test tags them yet; the test implementer's). `EveryGuardNameInOwnershipMapResolves` passed after the backticks around yield and goto were dropped from the precheck row.
- Answered patterns the lead should confirm and record (`squad/maintainer.md`, *What reaches the maintainer*): `using⏎unsafe` (2A), `xs[i++⏎..j]` and `i!⏎..j` (4A), a bodyless accessor's `;` in a multi-line list (7A). Each is in the change doc's visible changes, marked as such.
- Files: `sdd/changes/2026-12/token-alone-joins.md`, `sdd/specs/formatter/line-breaks-joins.md`, `sdd/specs/formatter/line-breaks-lists-expressions.md`, `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/unsupported-syntax.md`, `sdd/specs/formatter/indentation.md`, `sdd/specs/formatter/documentation-comments.md`, `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/shared/get-only-expression-bodies.md`, `sdd/specs/analyzer/RH5110.md`, `sdd/specs/analyzer/RH5401.md`, `sdd/specs/analyzer/RH5419.md`, `sdd/specs/requirement-ids.txt`, `sdd/formatter-architecture.md`.
