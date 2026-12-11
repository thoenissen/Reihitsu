Role: spec author
Commit: db0f43c
Verdict: #2149: spec written; #2146: spec written (unchanged)

Repair round 2. This round covers auditor finding 1 and its architecture remark (`11-auditor.md`), done on maintainer answer 3A (`00-lead.md`). The prompt named the change to make and the answer it carries out. Both are recorded in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2149

### Changed requirements

- **FMT-BREAK-014** (Indexer arguments and angle-bracket lists are joined), changed per answer 3A. The rule from answer 1A is now stated once, by its cause: in a list that holds an index, the element is judged as the phase would leave it if every attribute list of a lambda inside the element (an `AttributeListSyntax` whose parent is a `LambdaExpressionSyntax`) that is written on the lambda's line stayed on that line.
  - What the rule leaves out, given only as explanation:
    - the line break behind the attribute list;
    - the FMT-BREAK-013 splits of FMT-BREAK-012 lists;
    - a conditional laid out one branch per line (FMT-BREAK-018);
    - array-initializer braces (FMT-BREAK-046);
    - a collection expression's one element per line (FMT-BREAK-022).
  - Removed, because they gave the other reading:
    - the two-bullet list of exempt line breaks;
    - "Every other line break inside the element counts as stated above";
    - "A construct around the lambda that lays out its own lines … the line breaks it writes count".
  - New: a two-bullet boundary, "a line break with another cause counts":
    - an author-written line break: `m[c ? [A]⏎(int y) => y : null,⏎1]` and `m[N([A] (int x) => x,⏎1),⏎2]` stay wrapped;
    - a line break the phase writes whether or not the lambda's attribute list stays on its line: `m[c ? d ? [A] (int y) => y : null : null,⏎1]` stays wrapped.
  - The `Why:` now gives the answer's reason.
  - One new example, with one paragraph each side of the boundary (input and output below).
- **FMT-BREAK-062** (A parameter's attribute lists joined onto its line do not wrap its list), clarified. The pointer sentence now reads "nor any line break it causes in the constructs around the lambda (FMT-BREAK-014)". It used to read "nor the splits of a nested list it causes".
- **Change doc** `sdd/changes/2026-12/index-list-lambda-attribute-line-break.md`, still `Accepted`:
  - `What`: the index bullet is now stated by the cause. The "construct … count" bullet is replaced by the nested-conditional boundary.
  - `Why`: gains answer 3A.
  - `Visible output changes`: new section "the same for a conditional or an array initializer around the lambda (answer 3A)", with input, `main` output and branch output. The code-fix section gains an RH3202 cell on a conditional around the lambda.
  - `Decisions`: new "answer 3A". The collection-expression decision is rewritten (see *Output questions*).
  - `Alternatives considered`: gains the second batch's other option.

FMT-BREAK-062's sentence "Where a construct between the list and the lambda lays out its own lines, that construct's requirement decides them, such as FMT-BREAK-022" is left as it is. It concerns line breaks a join removes inside a lambda's parameter list (FMT-BREAK-062's own subject), not the 1A rule.

### Examples for the tests

These are the FMT-BREAK-014 examples the test implementer should derive tests from:

- **New example** ("the line breaks a lambda's attribute list causes in a conditional expression and in an array initializer …"). Its five index lists:
  - joined: `m[c ? [A] (int y) => N(⏎y) : null,⏎1]` gives `: null, 1]`;
  - joined: `m[new Func<int, int>[] { null, [A] (int y) => N(⏎y) },⏎1]` gives `}, 1]`;
  - joined: the same inside an implicit element access gives `}, 1] = 2`;
  - wrapped: the author-written `c ? [A]⏎(int y) => y : null`;
  - wrapped: the nested conditional `c ? d ? [A] (int y) => y : null : null`.

  Each is worth its own test: the first three are the changed outputs, and the last two are the boundary.
- **Inline, already joined on `main`:** `m[c ? [A] (int y) => y : null,⏎1]` and `m[new Func<int, int>[] { null, [A] (int y) => y },⏎1]` are named in the change doc as unchanged. They are also worth pinning, because the run's judgment now owns them (auditor table, rows 4 and 5).
- **Not to be tested in this run:** the collection-expression cell `m[(Func<int, int>[])[null, [A] (int x) => x],⏎1]`. Its first pass is not idempotent (decision 12, follow-up).
- **Unchanged:** finding 2's depth-2 cells (`m[P(N(⏎[A] …, 1), 2),⏎3]` and its author-wrapped boundary). They are decided by the "at every depth" wording.

### Examples checked

Fixtures are under `/tmp/sa12/`. `main` ran from a worktree at 962b685 (`/tmp/mainwt`). The branch production source is unchanged since b2f9952 (`git diff b2f9952 fc92caf -- src` is empty).

- **FMT-BREAK-014 new example** (`/tmp/sa12/ex/in/e.cs`):
  - `scripts/compile-fixture.sh` on the input and on the branch output: compiles.
  - `scripts/format.sh` twice on the branch: idempotent. The output equals the spec example and the change doc's "After" verbatim.
  - `main`, once with `/tmp/mainwt/scripts/format.sh`: it differs only in the first three index lists (`: null,⏎1]`, `},⏎1]`, `},⏎1] = 2`). That is the change doc's "Before".
- **Sweep** (`/tmp/sa12/in/q.cs`, compiles). It holds the example cells plus the following:
  - the one-line conditional: joined on both sides;
  - the author-wrapped array initializer: wrapped on both sides;
  - the collection-expression cell: `], 1]` in the first pass on both `main` and the branch; the second pass splits the collection and keeps `], 1]`, on both sides.
- **RH3202 on the conditional cell** (`/tmp/sa12/fx/rh3202`):
  - compiles;
  - `scripts/apply-fix.sh RH3202`: fixed under LF and CRLF on the branch, with `: null, 1];`;
  - `main`'s `apply-fix.sh` gives `: null,⏎1];`.
  - Both are as listed in the change doc.
- **Inline cells in FMT-BREAK-014's text:**
  - `m[c ? [A] (int y) => N(⏎y) : null,⏎1]`, `m[new Func<int, int>[] { … N(⏎y) },⏎1]`, `m[c ? [A]⏎(int y) => y : null,⏎1]` and `m[c ? d ? [A] (int y) => y : null : null,⏎1]` are checked through the example above.
  - The other inline cells are unchanged from 03 and were checked there.
- **Checks on the edits:**
  - `scripts/test.sh --project architecture`: Passed 282, Failed 0.
  - `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

### Output questions

**1 · Collection expression around the lambda inside an index.** This is not blocking. I recommend the lead record it as decided by the answered pattern of 3A.

Decision 9 chose reading (a): the collection expression's FMT-BREAK-022 line breaks count, and the index stays wrapped. Stated by its cause as answer 3A gives it ("in an index, a lambda's attribute list is judged as if it stayed on the lambda's line"), the rule does not count them. The collection spans lines only because of the lambda, exactly like the conditional and the array initializer of 3A. So the index is joined. I wrote the spec and the change doc on that reading. Keeping (a) would put a named exception back into the rule, which is the "rule stated twice" the auditor's architecture remark refuses.

The input compiles. `C` declares `int this[object f, int i]`:

```csharp
_ = m[(Func<int, int>[])[null, [A] (int y) => y],
    1];
```

Output on `main` and on the branch, first pass:

```csharp
        _ = m[(Func<int, int>[])[null, [A]
            (int y) => y], 1];
```

Second pass, on both:

```csharp
        _ = m[(Func<int, int>[])[
                                    null,
                                    [A]
                                        (int y) => y
                                ], 1];
```

- **Reading 3A (by the cause, written):** the final output is the second pass above, with the index joined. That is what both builds already produce for the index.
- **Decision 9's reading (a):** the same collection layout, with `],⏎1];`. No build produces it.

No output of this run changes either way. The answer only decides the expected output of the collection-expression follow-up. If the lead accepts the pattern, the follow-up candidate in `00-lead.md` (which says "stays wrapped by decision 9") and the expected index output in the removed tests carried in `06-test-implementer.md` must say `], 1]`. Check that file's expected output before filing.

### Internal choices

- **The cause, written in syntax terms.** It is an `AttributeListSyntax` whose parent is a `LambdaExpressionSyntax`, written on the lambda's line. "Written on the lambda's line" keeps the author-written line break on the counting side. The list of constructs is explanation only. The alternative was to name the constructs as the rule, which is refused by findings.md and the auditor's remark.
- **Collection expression placed on the cause's side.** See output question 1. The alternative was to keep decision 9 as a named exception.
- **A note under the new example that its columns are the indentation phase's.** The `(int y)` line sits at the index element's column, which is auditor Hint 2. It is unchanged from `main` and not this requirement's subject. FMT-INDENT-013 states the element's first-token column for such a line, so I found no requirement it breaks.

### Follow-up candidates

_None_ new. The collection-expression follow-up's expected index output depends on output question 1.

## thoenissen/Reihitsu#2146

### Changed requirements

None.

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
