Role: spec author
Commit: 561850025a779092f4aa9d28c575a7f1493956f9
Verdict: spec written

One output question is open (below). It blocks no example of the spec: FMT-BLANK-026 leaves its shapes unspecified.

## Changed requirements

- FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards — changed: the directive run is gone; restoring and switching directives are placed; the using-block and namespace-head rules allow more than one blank line.
- FMT-BLANK-006, FMT-BLANK-016, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 — clarified: only the half sentence that points to FMT-BLANK-026.
- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — clarified: the output of one example gains the blank line in front of its `#pragma`.

Change doc: `sdd/changes/2026-12/pragma-blank-line-placement.md`, `Status: Draft`. No requirement ID is new, so the ledger is unchanged. No rule page changes: what a rule reports and how to fix it stay the same.

## Examples for the tests

- FMT-BLANK-026, all 18 examples. Unchanged from before: the two conditional-group examples at the start, the switch-section example with `#if`, and the one directly behind the namespace head.
- FMT-STRUCT-031, the example with `// c`, `// d`, `#pragma`, and `/* g */`.
- The change doc's cases without a spec example: *Behind an `#endif`* (second and third input), *Behind a semicolon the formatter removes*, and *Code fixes* (RH5205, RH5404).

## Examples checked

- FMT-BLANK-026, 18 inputs and 18 outputs: `scripts/compile-fixture.sh`, 36 of 36 compile.
- FMT-BLANK-026, outputs against today's code (`scripts/format.sh --force`): 17 of 18 outputs are left unchanged. The `#endif` example changes only by the blank line behind the `#endif`, which 5A removes.
- FMT-BLANK-026, text against examples: a throwaway line-based script of the requirement's rules, outside the repository, applied to today's output of each input gives the shown output in 17 of 18 examples and is stable on it. The 18th is the `#endif` example again: today's output already holds the blank line behind the `#endif`, which counts as authored.
- FMT-STRUCT-031: today's output plus the script gives the shown output, which compiles.
- Change doc, five further inputs and outputs: all compile, and today's code leaves the outputs as shown, apart from the RH5404 output, where whole-document formatting also closes the double space in `int  _y;`.
- Code fixes: `scripts/apply-fix.sh` on a switch in a lambda, once with `#if`/`#endif` and once with `disable`/`restore` between braced sections. RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5205, RH5206, RH5301, RH5302, RH5303 write the blank lines next to `#if` and `#endif`, so they will change. RH5103 and RH5402 keep the gap. RH3004, RH5401, RH5419, and RH7101 offered no fix on these inputs. RH5201 reported nothing on the input tried; that it follows RH5112 is read from the shared helper, not run. RH5404 writes the blank line in front of `#if` behind a nested type whose semicolon it removes, and leaves the gap with a `#pragma` as written today.
- Other specs: a search of every C# block under `sdd/specs/` and `documentation/` for these directives in one of the four gaps found only the FMT-STRUCT-031 example to be stale.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

**7 · Formatter · a comment above two directives, or above an `#if` with a `#pragma warning restore`**

The answers on a `restore` followed by a `disable` (1B: a blank line between them) and on a comment above a directive (6A: only the blank line above the comment) give different outputs here. One answer holds for both inputs.

Input 1:
```csharp
class C
{
    void M()
    {
    }
    // about N
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
}
```

Before (`main`), also After, A (recommended) — only the blank line above the comment:
```csharp
class C
{
    void M()
    {
    }

    // about N
#pragma warning restore CA1822
#pragma warning disable CA1801
    void N()
    {
    }
}
```

After, B — also between the `restore` and the `disable`:
```csharp
class C
{
    void M()
    {
    }

    // about N
#pragma warning restore CA1822

#pragma warning disable CA1801
    void N()
    {
    }
}
```

Input 2:
```csharp
class C
{
    void M()
    {
    }
    // about N
#if !NEVER
#pragma warning restore CA1822
    void N()
    {
    }
#endif
}
```

Before (`main`), also After, A (recommended):
```csharp
class C
{
    void M()
    {
    }

    // about N
#if !NEVER
#pragma warning restore CA1822
    void N()
    {
    }
#endif
}
```

After, B — also behind the `restore`:
```csharp
class C
{
    void M()
    {
    }

    // about N
#if !NEVER
#pragma warning restore CA1822

    void N()
    {
    }
#endif
}
```

The answer holds for a documentation comment too, where B puts a blank line between the comment and its member, and in all four gaps. The neighbours are decided: with the `restore` alone below the comment, only the blank line above the comment; without the comment, a blank line between `restore` and `disable`, and one behind the `restore` below the `#if`.

Why A: a comment keeps everything down to the code it describes together, as already decided for a single directive.

Not part of the message: it touches FMT-BLANK-026, paragraph *Below a comment*. Its last sentence limits what the paragraph specifies, so these two shapes are left open. On A, that sentence goes and "of one kind, or switching directives with restoring ones below them" becomes any directives and `#if`s; on B, the sentence goes and the namespace-head rule needs a look, because it already gives A's output below a comment.

## Internal choices

Unnamed cases decided by an answer's reason. `disable` and `restore` stand for any switching and restoring directive; "run" marks today's output that was run, not read:

- `}`, `disable A`, `restore B`, member → blank line in front of the `disable` and behind the `restore`, none between. Follows 1B.
- Two `disable` or two `restore` in a row → stay together; blank line in front of the first or behind the last. Follows 1B.
- `}`, `#if !NEVER`, `restore`, member → blank line in front of the `#if` and behind the `restore`, none between; with `disable` in its place, only in front of the `#if` (as today). The same behind the using block and the head. Follows 1B.
- `}`, `disable`, `#region R`, member, and `#endregion`, `restore`, member → the region keeps its own blank lines; also one in front of the `disable` and one behind the `restore`. Follows 1B.
- `}`, `disable`, `/* n */ void N()` or `/** d */ void N()` → blank line in front of the `disable` only (today: gap as written for both, run). Follows 1B; the comment is on the member's own line.
- `#pragma checksum`, `#pragma warning enable`, and any other form → switching. Follows 2A, whose list is complete.
- `using System;` or `namespace N;`, `disable`, `// c`, next element → blank line on both sides of the `disable`. Today each of these gaps gets only one blank line, so FMT-BLANK-026's "last point" and "first point" rules changed. Follows 4A with 1B's "all four gaps".
- `#endif`, `disable`, `// c`, member → blank line behind the `#endif` (as today) and in front of the comment (today only this one is written, run). Follows 5A and 4A.
- `// c`, `#endif`, `restore`, member → none in front of the `restore`, one behind it; the comment belongs to the closed group. Follows 5A.
- `// a`, `restore` or `disable`, `// b`, member → one blank line above each comment, as today (run). Follows 4A and 6A.
- `// c`, two directives of one kind, or `disable` then `restore`, member → only above the comment, as today. Follows 6A.
- `// c`, `#region R`, `restore`, member → none behind the `restore`, as today (run). Follows 6A.
- `/* c */` on its own line above a `restore` → as `// c`, as today (run). Follows 6A.
- `using System;`, `restore`, whole disabled `#if` group, next element → only behind the `#endif`, as today. Follows 1B's "like `#if`/`#endif`": the group stays with the using block, as recorded in the earlier change doc, and two groups there get none between them either.
- `namespace N;`, whole disabled `#if` group, `restore` or `disable` (with or without a comment behind it), next element → only directly behind the head, as today (run). Follows 1B and 5A, "as the `#endif` does": the `#endif` gets none there either.
- `namespace N;`, `// a`, then directives and comments → only directly behind the head, as today. Follows 6A.

Other choices:

- One requirement carries the change, FMT-BLANK-026, with a changed text and the same ID. Alternative: retire it and add a new one.
- The code-fix list of the earlier change doc missed RH3209, RH3210, RH5111, RH5112, RH5206, RH5301, RH5302, and RH5303. That doc is history and stays; the new one lists them.
- `#error` is specified with `#warning`, although the CLI skips a file with an active `#error` as one with syntax errors, so no example shows it.

## Follow-up candidates

_None._
