Role: spec author
Commit: 16fface (the code that was run; "main" is the merge base dedcf313)
Verdict: open question

The limit of decision 10 is **not** specified: its output is not stable and is not the output of `main`. `FMT-DOC-014` and the change doc are unchanged. The only spec edit is the code owner below. Two safety-rail defects need a repair (F1, F2).

The prompt and decision 10 gave an intended result (accept the limit, state it). I treated both as claims to check; the prompt itself asked for a report if the output did not hold.

## Changed requirements

None. Code owner added: `KeptDocumentationComments`, in the header of `formatter/documentation-comments.md` and its row in `sdd/specs/README.md`.

## Findings

### F1 — blocking: the refused class is not stable, and is not laid out as on `main`

Cause of the refusal, as the code decides it (`TrySettleLeadingTrivia`, `IsBlankLineRequiredForDirective`): the gap holds a `///` comment that stays behind other text, a `/* */` comment stands in front of it in the leading trivia of the same token with no line break of its own between them, and a comment, a directive, or disabled text follows it there. No directive is needed: a `// d` line is enough.

Where the next statement needs a blank line above it, the first run moves the comments off the code without that blank line, and the second run inserts it. Input:

```csharp
class C
{
    int M(int a)
    {
        a++; /** a */ /* b */ /// c
        // d
        return a;
    }
}
```

First run:

```csharp
class C
{
    int M(int a)
    {
        a++;
        /** a */ /* b */ /// c
        // d
        return a;
    }
}
```

Second run:

```csharp
class C
{
    int M(int a)
    {
        a++;

        /** a */ /* b */ /// c
        // d
        return a;
    }
}
```

`main`, stable on a second run:

```csharp
class C
{
    int M(int a)
    {
        a++;

        /** a */ /* b */
        /// c
        // d
        return a;
    }
}
```

With ordinary comments of the same length, delimiters written back (what `FMT-DOC-014` asks for):

```csharp
class C
{
    int M(int a)
    {
        a++; /** a */ /* b */ /// c

        // d
        return a;
    }
}
```

- Also unstable in front of `if`, `while`, `throw`, and `break`, behind a declaration statement, and behind a block, and with `/* d */` or `/* d */ /// e` in place of `// d`: 20 of the 23 unstable fixtures; the other three are F2.
- Stable, but neither `main` nor `FMT-DOC-014`: `a++; … // d` in front of `a--;` (no blank line in front of `// d`), and the same inside an argument list, an initializer, and a lambda.
- Behind a using directive, `using System.Text; /** a */ /* b */ /// c`, then `// d`, then `using System.Linq;`: the comments end up at `System.Linq`, against `FMT-USING-006`. `main` attaches them there too.
- No comment is lost and every output compiles.
- Touches `FMT-PIPE-004` (stability), `FMT-DOC-014`, `FMT-BLANK-011`. All fixtures of this class were stable on `main`, so this is a regression of the run.
- Recommendation: repair, then state whatever limit is left. The check exists for a directive, but it also refuses gaps in which only comments follow; whether it can be narrower is the implementer's to find out. A limit can be specified only once its output is stable.

### F2 — blocking: sorting using directives turns a comment into the documentation of the type

Not part of the known limit. Input:

```csharp
using System.Text; /** a */ /* b */ /// c
using System.Linq;

class C
{
    int _a;
}
```

First run:

```csharp
using System.Linq;

/// c
using System.Text; /** a */ /* b */

class C
{
    int _a;
}
```

Second run:

```csharp
using System.Linq;

/// c
using System.Text;

/** a */ /* b */

class C
{
    int _a;
}
```

- Cause: `/* b */` detaches `/** a */` only as long as a later documentation comment follows (SHARED-COMMENT-001). Moving `/// c` above the directive removes that later comment, so `/** a */` documents `C`. The phase decides which comments document the type before the move, not on its result.
- The same with `/** c */` in place of `/// c`, and inside a namespace. The RH7207 fix writes the first output. `main` is stable here.
- Violates `FMT-DOC-015`, which reads SHARED-COMMENT-001 "on the code as the rewrite would leave it", and `FMT-PIPE-004`. The code is wrong, not the spec.
- `FMT-USING-006` does not show the case. Its detail "Several documentation comments that would document the type each get a line of their own" gives one output if "would document" is read on the result, as `FMT-DOC-015` asks: `/** a */` and `/// c` each on a line above `using System.Text; /* b */`. I did not add an example, because no code produces it yet; the repair should bring it.

### F3 — not blocking: two spaces stay where the comment was taken out

`using System.Text; /** a */ // b` in front of `using System.Linq;` and a class becomes `/** a */` above `using System.Text;  // b`, with the space from either side of the removed comment. Stable. No requirement decides it. See *Output questions*.

### Comparison with the change doc

No difference. The hand-written *After* outputs match the real output: entries 13 and 15, the `FMT-USING-006` examples with `text`, `/* c */`, and `// About Text`, and `FMT-DOC-004`.

- `scripts/format.sh`: entries 1 to 10 and 13 to 18 match. For entry 18, the `///` file ends without a line break, like the `//` file.
- `scripts/apply-fix.sh`: entry 12 (RH5417, RH3202) matches under LF and CRLF; the RH7207 fix gives the outputs of entries 5, 13, and 17 for the using blocks.
- `--diagnostics-only`: entry 11 reports nothing any more, and on `main` what the entry says; entry 16 matches for all three blocks, before and after.

### Code owners

- `KeptDocumentationComments` implements `FMT-DOC-014`, so it belongs to `FMT-DOC`.
- `DocumentationCommentUtilities` stays with `FMT-DOC`. It now also decides SHARED-COMMENT-001, but a type has one owning spec, and it also implements the separator, exterior, and "left as written" rules of `FMT-DOC`. `FMT-DOC` names SHARED-COMMENT-001 under `Uses`.

## Examples for the tests

The inputs of F1 and F2, each with a second run. For F1 the `FMT-DOC-014` output is the last block above, unless the repair keeps a limit.

## Examples checked

- 431 generated fixtures, one shape per file, all compiling, and a copy of each with ordinary comments: `scripts/format.sh --force` twice on this branch and twice on `main`. Unstable here: 23, all with documentation comments. Unstable on `main`: 0. The formatter refuses some of the shapes as unsupported (in both forms). No comment lost; every documentation-comment output compiles.
- Every `csharp` block of the formatter and shared requirements the change doc lists: 316 files, stable on a second run. Each block gives itself or the block behind it, except blocks that show no whole-document result (`FMT-PIPE-029`, `-030`, `-037`, not compared one by one; three diagnostic examples) and blocks whose pair stands further down.
- `scripts/test.sh --project architecture`, with the owner edit: 367 passed, 0 failed.

## Output questions

One, for the next batch: the spaces of F3. Input:

```csharp
using System.Text; /** a */ // b
using System.Linq;

class C
{
    int _a;
}
```

A (real output):

```csharp
using System.Linq;

/** a */
using System.Text;  // b

class C
{
    int _a;
}
```

B (recommended):

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

It looks wrong because the author wrote one space on either side of the comment, not two in a row. `FMT-SPACE-001` keeps the whitespace in front of a comment that ends its line as written, but does not say what is "written" once a comment between two runs is gone. Touches `FMT-USING-006`.

## Internal choices

- The code-owner placement above; alternative: move `DocumentationCommentUtilities` to `shared/comment-placement.md`.
- Decision 10 needs a new decision: its reasons ("laid out as on `main`", a rare class) do not cover output that is not stable.

## Follow-up candidates

_None._
