Role: spec author
Commit: 5f1c20c
Verdict: #2149: spec written; #2146: spec written

The prompt named what to carry out (maintainer answer 1A, recorded in `00-lead.md`) and the D1 cells. Both are recorded decisions, not a hoped-for verdict. It carried no intended fix or suspected cause.

## thoenissen/Reihitsu#2149

### Changed requirements

- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — changed (answer 1A) and clarified (D1):
  - **D1, clarified.** "Whether an element of a bracketed argument list spans several lines is judged on the element as this phase leaves it" now covers every list the requirement joins, "for an angle-bracket list as for a bracketed argument list". The member-access clause gains the D1 cell inline: `class C<[A(int⏎.MaxValue)] T,⏎U>` becomes `class C<[A(int.MaxValue)] T, U>`. The unchanged requirements FMT-BREAK-014, FMT-BREAK-063 (first bullet, which already names angle-bracket lists), and FMT-PIPE-004 decide this. The edit only says it where the judgment is stated.
  - **Answer 1A, changed.** The old sentence "The one line break the phase writes that does not count is the one behind the attribute list of a lambda" is replaced by two bullets for a list that holds an index:
    - (1) the line break the phase writes behind a lambda attribute list that FMT-BREAK-027 does not keep on the lambda's line;
    - (2) the line breaks FMT-BREAK-013 writes, because of that lambda, between the elements of a list FMT-BREAK-012 lays out around it inside the element, at every depth.
  - A follow-up paragraph adds:
    - The element is judged as it would be with the lambda on one line, so the index list is joined whichever other line break a join removes. These are the D2 cells: `N(⏎x)`, `x⏎.GetHashCode()`, `(int x, [A]⏎int y)`, for all three parents.
    - A line break the author wrote and the phase keeps still counts, both behind the attribute list and between the arguments of a nested list (`m[N([A] (int x) => x,⏎1),⏎2]` stays wrapped).
    - A construct that lays out its own lines (FMT-BREAK-022) is decided by its own requirement, and the line breaks it writes count.
    - Argument, parameter, and attribute argument lists keep counting the line break (`P([A] (int x) => x, 1)` → one argument per line). No lambda can stand in an angle-bracket list.
  - The FMT-PIPE-004 sentence now starts its own paragraph ("Because every element is judged as this phase leaves it, …").
  - `Why:` gains the maintainer's decision and its reason.
  - Two examples added (see *Examples checked*).
- FMT-BREAK-013 — A multi-line element splits its list — clarified. One sentence: the line break the phase writes behind a lambda's attribute list makes the element span lines (`P([A] (int x) => x, 1)` gets one argument per line), and a list that holds an index does not count it (FMT-BREAK-014). This is unchanged behavior for argument lists.
- FMT-BREAK-062 — A parameter's attribute lists joined onto its line do not wrap its list — clarified. The second bullet about a lambda's own list without a `param:`/`typevar:` target gains one sentence pointing to FMT-BREAK-014 for index lists.

FMT-BREAK-063 needs no change. Its first bullet already names the angle-bracket lists FMT-BREAK-014 joins and says the join counts "wherever the join stands inside an element". Its closing paragraph already leaves line breaks this phase writes to FMT-BREAK-013 and FMT-BREAK-014.

`rg` over `sdd/specs` for a lambda attribute list inside an index (`[[A]`, `?[[`, `{ [[`) finds only FMT-BREAK-014's existing third example, `this[[A] (int x) => x,⏎1]`. Its output, `this[[A]⏎(int x) => x, 1]`, agrees with answer 1A and is unchanged. The other hits (`int this[[A] …` in FMT-BREAK-058 and `structural-transforms.md`) are attribute lists of indexer parameters, not lambdas.

No code owner, `Uses` row, or requirement ID was added or removed.

### Examples for the tests

FMT-BREAK-014:
- the new example "a lambda whose attribute list the phase puts on its own line…" (index, conditional element access, implicit element access, nested call, the author-wrapped nested call, and the argument-list contrast);
- the new example "the chain join inside an attribute argument of a type parameter…" (the D1 cells: class and method type parameter lists, and the comment side);
- the inline cases in the new paragraph: `m[[A] (int x, [A]⏎int y) => x,⏎1]` needs an indexer taking `Func<int, int, int>`.

FMT-BREAK-063's examples from 01 still stand.

### Examples checked

Each example's input and output were written as their own file under `/tmp/sa3/x/` (`in`, `out`, `d1in`, `d1out`).

- **FMT-BREAK-014 new example 1 (answer 1A): not yet built.**
  - Commands: `scripts/compile-fixture.sh` on the input and on the output (both compile), then `scripts/format.sh` twice on a copy of the input.
  - Today's first pass equals the example's output in every unchanged part: the author-wrapped nested call `m[N([A]⏎(int x) => x,⏎1),⏎2]`, the argument list `P([A]⏎(int x) => x,⏎1)`, and the declarations.
  - It differs exactly in the five index lists that 1A joins. Today they read `,⏎1]`, `,⏎1]`, `,⏎1]`, `1),⏎2]`, and `,⏎1] = 2` (the last at a deeper column). The example gives `, 1]`, `, 1]`, `, 1]`, `1), 2]`, and `, 1] = 2`.
  - Today's second pass leaves the first pass unchanged.
  - Formatting the example's output with today's formatter leaves it unchanged, so the projected output is a fixed point.
- **FMT-BREAK-014 new example 2 (D1): not yet built.**
  - Commands: `compile-fixture.sh` on the input and on the output (both compile), then `format.sh` twice.
  - Today's first pass leaves `class C<[A(int.MaxValue)] T,⏎U>` and `void M<[A(int.MaxValue)] V,⏎W>()` wrapped. The second pass joins them.
  - The example's output is the second pass, verbatim. Formatting it again leaves it unchanged.
  - The comment side `class D<[A(int // c⏎.MaxValue)] T,⏎U>;` matches today on both passes.
- **Inline cases in FMT-BREAK-014:**
  - `class C<[A(int⏎.MaxValue)] T,⏎U>` is checked through example 2 (not built).
  - `m[N(⏎[A] (int x) => x, 1),⏎2]`, `m[[A] (int x) => N(⏎x),⏎1]`, and `m[[A] (int x) => x⏎.GetHashCode(),⏎1]` are checked through example 1 (not built).
  - `m[[A] (int x, [A]⏎int y) => x,⏎1]` (not built) has today's output from `02-skeptic.md` H1 row 5 (`…, [A] int y) => x,⏎1]`). It was not re-run.
  - `m[N([A] (int x) => x,⏎1),⏎2]` matches today, from example 1.
  - `m[[A]⏎(int x) => x,⏎1]`, written by the author, stays wrapped today (`/tmp/sa3/k`), which matches "a line break the author wrote … counts".
  - `P([A] (int x) => x, 1)` matches today.
- **FMT-BREAK-013 and FMT-BREAK-062 inline additions:** `P([A] (int x) => x, 1)` matches today. The index side is the FMT-BREAK-014 example.

## Output questions

**1 · Formatter — a collection expression inside a wrapped index that holds a lambda with an attribute list** (non-blocking; the run continues)

The lead may find this decided rather than in question: the unchanged sentence of FMT-BREAK-014 ("A line break the phase writes inside the element counts as well") and FMT-BREAK-022 give exactly one output. Answer 1A names only "the splits it causes in a nested call". I list it because the answer's wording could also be read to cover every construct the lambda splits.

Input (compiles; `C` declares `int this[Func<int, int>[] f, int i]`, `class A : Attribute;`):

```csharp
_ = m[(Func<int, int>[])[null, [A] (int x) => x],
    1];
```

Real output today: not idempotent. First pass:

```csharp
_ = m[(Func<int, int>[])[null, [A]
    (int x) => x], 1];
```

Second pass:

```csharp
_ = m[(Func<int, int>[])[
                            null,
                            [A]
                                (int x) => x
                        ], 1];
```

Why it looks wrong: the first pass leaves the collection expression on two lines without one element per line (FMT-BREAK-022), and the second pass changes it (FMT-PIPE-004).

Requirements: FMT-BREAK-014, FMT-BREAK-022, FMT-PIPE-004.

Readings:
- (a) **Counts.** The collection expression's own line breaks are written by FMT-BREAK-022 and count for the index. This is what the spec as written states. The output is the one today's formatter gives when the author already spread the collection (verified, `/tmp/sa3/q`):

  ```csharp
  _ = m[(Func<int, int>[])[
                              null,
                              [A]
                                  (int x) => x
                          ],
        1];
  ```

- (b) **Does not count.** Everything the lambda's line break causes is exempt, and the index is joined. The output is today's second pass above (`], 1];`).

Recommendation: (a). It keeps answer 1A at what it names, a nested list FMT-BREAK-012 lays out. It agrees with FMT-BREAK-062 ("Where a construct between the list and the lambda lays out its own lines, that construct's requirement decides them") and with today's output for the author-spread collection. The input class is very rare.

## Internal choices

- The exemption is stated by its cause, the lambda's attribute-list line break and the FMT-BREAK-013 splits it causes in FMT-BREAK-012 lists around it. It is not stated as a list of D2 cells: "the element is judged as it would be with the lambda on one line". The alternative was to enumerate the removed-break kinds (D2 rows). Rejected, because a list misses members.
- Nested index lists inside the element are covered without a sentence of their own: a nested index is itself joined under the same rule (`m[m[[A] (int x) => x, 1],⏎2]` → `m[m[[A]⏎(int x) => x, 1], 2]` today, `/tmp/sa3/a`), so no line break between its elements remains.
- The D1 clarification sits in FMT-BREAK-014, not FMT-BREAK-063. FMT-BREAK-063 already covered angle-bracket lists, and FMT-BREAK-014 is where the "judged as this phase leaves it" sentence was restricted to bracketed argument lists.
- No change doc, as before (`00-lead.md` decision 2). Answer 1A is recorded in FMT-BREAK-014's `Why:` and in `00-lead.md`.

## Follow-up candidates

**FMT-BREAK-022 is not idempotent for a collection expression whose element is a lambda with an attribute list, outside any index.** This is the same defect as output question 1, without the index. It exists on `main`, since the branch has no code change yet.

The lead decides whether it is an adjacent fix of this run (it is an idempotency defect, escalation 2) or a follow-up issue. Verified, `/tmp/sa3/b`, compiles. Input:

```csharp
Func<int, int>[] g = [null, [A] (int x) => x];
P([null, [A] (int x) => x], 1);
```

First pass:

```csharp
Func<int, int>[] g = [null, [A]
    (int x) => x];

P([null, [A]
    (int x) => x],
  1);
```

The second pass changes it to one element per line:

```csharp
Func<int, int>[] g = [
                         null,
                         [A]
                             (int x) => x
                     ];
```

The `P(…)` call changes the same way. FMT-BREAK-022 ("A line break this phase writes inside an element counts as one the author wrote") and FMT-PIPE-004 decide the output: the second-pass shape on the first pass. The output is not in question.

Note also that a collection expression whose *first* element is an attributed lambda (`[[A] (int x) => x]`) does not parse as one: the compiler reads `[[` as an attribute. So only a later element, or a first element written as `[ [A] …`, reaches this. In my probe the `[ [A] …` form failed to compile inside an index too.

## thoenissen/Reihitsu#2146

### Changed requirements

None in this pass. Answer 1A concerns a line break the phase *writes*, which #2149 covers. FMT-BREAK-063, the requirement #2146 asks for, stays as written in 01.

### Examples for the tests

As in `01-spec-author.md`.

### Examples checked

None new.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

### Checks

- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered`: "FMT-BREAK-063: no test covers it". It is unchanged from 01 and expected until the test implementer tags a test.
- `scripts/lane-check.sh bug-fix --head worktree`: `LANE CHECK: confirmed — claimed bug-fix, diff needs only docs`.
