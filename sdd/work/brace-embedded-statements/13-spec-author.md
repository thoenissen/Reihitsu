Role: spec author
Commit: dcfdd3e2d1cc5d3d57cece470d85d069ad8a88de
Verdict: open question

Repair round 1. Both worklist items are done; two neighbouring cases that batch 3 does not decide are under *Output questions*. The specs do not state them. Everything else can be tested and built now.

## Changed requirements

- FMT-STRUCT-003 — new title *A body that a directive or uncompiled code would separate from its braces is not braced* — changed: the refusals are four named conditions; the last two are new (batch 3, 2A and 1A) and hold for every owner, `if` and `else` included; second paragraph of `Why:`; six new examples
- FMT-STRUCT-001 — clarified (`Why:`: RH5405 to RH5407 also report a body that disabled text keeps unbraced)
- FMT-BREAK-073 — changed (*Left without braces* names the new causes, one new example); FMT-BREAK-074 — changed (*Left without braces* refers to every condition of FMT-STRUCT-003)
- `line-breaks.md`, non-goals: "Whether an unbraced body gets braces" (audit finding 2)

No requirement ID, `Uses` row, or code owner changes.

Change doc (stays `Accepted`): *What* lists the five cases in which a body stays unbraced, and the reports of RH5405 and RH5406 that remain; *Why*; new items 9 and 10; item 8 has one sentence more; *Decisions* and *Alternatives considered* follow batch 3. In item 4, the directive lines of the second example are now indented with their list item, because in column 0 they ended the code block.

Checked and left as they are: FMT-INDENT-004, FMT-BREAK-044, FMT-SWITCH-003, FMT-PIPE-013, FMT-STRUCT-002, 024, and 026, SHARED-BRACE-001 to 003, SHARED-FIX-008 and 010, RH5403 and RH5405 to RH5407, and the rule pages. None shows or lists a body the new conditions reach.

## Examples for the tests

FMT-STRUCT-003 (six new) and FMT-BREAK-073 (one new).

## Examples checked

The two new conditions are **not built**. I ran the examples through three formatters: `main` (b670827), this branch, and a scratch copy of this branch outside the repository to which I added the two conditions.

- All 54 C# blocks of FMT-STRUCT-003, FMT-BREAK-073 to 074, and items 9 and 10: the scratch copy formats each input to the output shown and leaves each output unchanged. Every *before* in items 9 and 10 is the output of `main`.
- `scripts/compile-fixture.sh` on all of them, as written and with `#define X`: all compile, except the unchanged first example of FMT-STRUCT-003, which uses an undeclared `Bar`.
- **Outputs no run of the repository's code has produced for all their bodies:** the *after* of item 9, examples 1 and 2, and of item 10, example 1; in FMT-STRUCT-003, the examples on disabled text behind a body, on a compiled branch behind it, on a `;` inside, and on a `try` with a branch between its parts; the new example of FMT-BREAK-073. For the seven statements, `main` gives these outputs. For `if` owners, only the scratch copy does.
- The other side (item 9, example 3; item 10, example 2, and their twins in FMT-STRUCT-003) is this branch's output today.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

**1 · Formatter · a body that ends in an `if`, in one branch of `#if … #else`, with the other branch behind it**

The answer 1A can be read two ways here. Uncompiled code stands right behind the body in the file, but it is the alternative to the whole loop, so no `else` in it could belong to the loop's `if`.

Input:
```csharp
// first file
#if !X
        foreach (var x in xs)
            if (x > 0)
                M(xs, a);
#else
        M(xs, a);
#endif

// second file
#if !X
        if (a)
            if (xs.Length > 1)
                M(xs, a);
#else
        M(xs, a);
#endif
```

Before (`main`):
```csharp
// first file
#if !X
        foreach (var x in xs)
            if (x > 0)
            {
                M(xs, a);
            }
#else
        M(xs, a);
#endif

// second file
#if !X
        if (a)
        {
            if (xs.Length > 1)
            {
                M(xs, a);
            }
        }
#else
        M(xs, a);
#endif
```

After, A (recommended): both bodies get braces.
```csharp
// first file
#if !X
        foreach (var x in xs)
        {
            if (x > 0)
            {
                M(xs, a);
            }
        }
#else
        M(xs, a);
#endif

// second file
#if !X
        if (a)
        {
            if (xs.Length > 1)
            {
                M(xs, a);
            }
        }
#else
        M(xs, a);
#endif
```

After, B: both bodies stay unbraced.
```csharp
// first file
#if !X
        foreach (var x in xs)
            if (x > 0)
            {
                M(xs, a);
            }
#else
        M(xs, a);
#endif

// second file
#if !X
        if (a)
            if (xs.Length > 1)
            {
                M(xs, a);
            }
#else
        M(xs, a);
#endif
```

Why A: no build holds both the body and the code behind it, so braces are safe, and the shape is ordinary code.

The boundary, as decided by 1A: where the `#if` itself stands behind the body, the body stays unbraced.

For the lead: touches FMT-STRUCT-003, last condition. A needs one more "other side" sentence and example, B a wider condition. The branch gives A today; B was not run.

**2 · Formatter · an uncompiled empty block inside a body, without a `;`**

By 2A, a group without a `;` gets braces around it. The example shown was an argument. Here the uncompiled code is a complete statement although it holds no `;`: with `X` defined, `lock (this) { }` is the whole body, and braces pull `M(a, 1);` into the loop.

Input:
```csharp
        while (a)
            lock (this)
#if X
            {
            }
#endif
            M(a, 1);

        if (a)
            lock (this)
#if X
            {
            }
#endif
            M(a, 2);
```

Before (`main`):
```csharp
        while (a)
            lock (this)
#if X
            {
            }
#endif
                M(a, 1);

        if (a)
        {
            lock (this)
#if X
            {
            }
#endif
                M(a, 2);
        }
```

After, A (recommended): both bodies stay unbraced.
```csharp
        while (a)
            lock (this)
#if X
            {
            }
#endif
                M(a, 1);

        if (a)
            lock (this)
#if X
            {
            }
#endif
                M(a, 2);
```

After, B: both bodies get braces, and the build with `X` runs `M(a, 1);` inside the loop.
```csharp
        while (a)
        {
            lock (this)
#if X
            {
            }
#endif
                M(a, 1);
        }

        if (a)
        {
            lock (this)
#if X
            {
            }
#endif
                M(a, 2);
        }
```

Why A: the braces would change what the other build does, and such code is rare enough that leaving it as written costs nothing.

The boundary: `M(a,` ⏎ `#if X` ⏎ `1` ⏎ `#else` ⏎ `0` ⏎ `#endif` ⏎ `);` keeps its braces under both options.

For the lead: B breaks FMT-PIPE-003 for the seven statements, where `main` holds, so it is a safety rail. The branch gives B today; A was not run. A cheap check for A: disabled text that holds a `}` directly in front of a statement inside the body.

## Internal choices

- A group whose compiled branch stands right behind the body counts (`#if !X` ⏎ `a = b;` ⏎ `#else` ⏎ `else …`), and so does a further group directly behind the first one. The reason of 1A gives only this output: the branch today writes code there that does not compile with `X` (run, with `while`). A check of only the trivia in front of the next token would miss both. Alternative: only disabled text directly behind the body; rejected, it leaves finding 1 open for them.
- Any `;` character counts, also one in a block, comment, or literal of the disabled text, and any `try` counts, also one with a `finally`. Both follow the wording of batch 3 and keep the check cheap. Alternative: read the text; rejected by *Special cases do not grow the source*.
- `if (a) if (b) b = false;` on one line in front of an uncompiled `else` becomes `if (a) if (b)` with the braces one level deeper. This follows the unchanged non-goal that the unbraced body of an `if` keeps its line breaks; `main` lays out an unbraced `if` body with a split group the same way (run). Shown in item 9, since the maintainer's example is written on one line.

## Follow-up candidates

- **The fixes of RH5405 to RH5407 brace a body the formatter now leaves unbraced.** Run: `scripts/apply-fix.sh RH5406` on `if (a)` ⏎ `if (b) { … }` in front of `#if X` ⏎ `else { … }` ⏎ `#endif` wraps the body, so with `X` the `else` belongs to the outer `if`. The defect exists on `main` and SHARED-BRACE-003 permits it, but this run makes it easier to meet: formatting no longer removes the report. Damages user code: yes, it changes what the other build does. No corpus hit: no file below `src/` holds an `#if`, `#elif`, or `#else` line; `thoenissen/Scruffy` was not searched. Expected: diagnostic reported, no fix offered. RH5405 and RH5407 share the fix but were not run.
