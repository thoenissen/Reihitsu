Role: spec author
Commit: 1405628 (parent of the commit that carries this handover)
Verdict: spec written

Both answers of the third batch, the F2 example, and the F1 example are in the specs and the change doc. One neighbour of answer 2 is not decided (*Output questions*); it blocks no test named here. No limit is specified for F1.

## Changed requirements

- `FMT-BLANK-007` — No blank lines inside braces or at the start of a file — changed (answer 1A): the line directly below an opening brace is read on the source, before `FMT-DOC-001` moves a comment off the brace.
- `FMT-USING-006` — Trailing comments travel with their directive — changed (answer 2B, F2): one space stays where one stood on either side of the moved comment; what a comment would document is read once every such comment has moved.
- `FMT-DOC-015` — No rewrite turns a comment that documents nothing into documentation — clarified (F2).
- `FMT-DOC-014` — clarified: a new example for F1. The normative text is unchanged.
- Change doc: entry 13 (2B and F2), entry 19 (1A), answers 14 and 15, one decision section, two rejected alternatives.

## Examples for the tests

Each case needs a second run that changes nothing.

| Case | Requirement | Input and expected output |
|---|---|---|
| F1 | `FMT-DOC-014` | Example with `/** a */ /* b */ /// c` behind `a++;` (`M` and `N`) |
| F2, formatter and RH7207 fix | `FMT-USING-006` | Example with `/** a */ /* b */ /// c`; change doc entry 13 |
| F2 with `/** c */` | `FMT-USING-006` | `/** c */` in place of `/// c`, each comment on a line of its own above `using System.Text; /* b */` |
| Answer 1A | `FMT-BLANK-007` | Example with `C`, `E`, `D`, `F`; change doc entry 19 |
| Answer 1A, code fix | `FMT-BLANK-007` | RH5404 on `class C`, `{ /** a */ // b`, blank line, `int _a; }`: the output of entry 19 |
| Answer 2B, formatter and RH7207 fix | `FMT-USING-006` | Example with `/** a */ // b`; change doc entry 13 |

More F1 inputs, each `/** a */ /* b */ /// c` behind the code, `// d` on the next line, then the rest. The expected output is that of the same input with ordinary comments:

| Behind | In front of | Expected |
|---|---|---|
| `if (a > 0) a++;` | `a--;` | the three comments stay behind `a++;`, inside the inserted braces; blank line behind the `}`, then `// d` |
| `M(1,` | `2);` | the comments stay behind the comma; blank line, then `// d` in the column of `2` |
| `case 1: return 1;` | `case 2:` | the comments stay behind `return 1;`; blank line, then `// d` in the column of `case` |
| `using System.Text;` | `using System.Linq;` and a namespace | the comments travel with `System.Text`; `// d` leads `System.Linq` |

Also unstable before the repair: in front of `if`, `while`, `throw`, and `break`, behind a declaration statement, behind a block, and with `/* d */` or `/* d */ /// e` in place of `// d`.

Not like the ordinary form: a blank line written directly below `{ /** a */ /* b */ /// c`, with a comment or a directive below it, stays (SHARED-BLANK-011).

For answer 1A, the test implementer also puts the blank line back into the class and the enum of the RH5022 test, as `07-test-implementer.md` says.

## Examples checked

- `scripts/compile-fixture.sh`: all 17 added blocks compile.
- `scripts/format.sh` on this branch: every new *After* output is left unchanged. The inputs do not give them yet, except `D` and `F` of `FMT-BLANK-007`.
- F1: the same input with ordinary comments gives the expected output, delimiters written back.
- The *Before* outputs of entries 13 and 19 are those of `main` (dedcf313).
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

**Formatter · several spaces in front of a comment that moves above its using directive.** The question showed one space on either side of the comment, and the answer's reason ("not two in a row") fits two outputs when there are more. Input:

```csharp
using System.Text;    /** a */ // b
using System.Linq;

class C
{
    int _a;
}
```

A (recommended): one space, as the answer says in general and as in front of a comment that stays between two tokens (`FMT-SPACE-014`).

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

B: the spaces in front stay as written, as in front of any comment that ends its line (`FMT-SPACE-001`), and only the space behind the moved comment goes.

```csharp
using System.Linq;

/** a */
using System.Text;    // b

class C
{
    int _a;
}
```

The branch now writes five spaces. The same holds for several spaces behind the moved comment. With whitespace on one side only, nothing is in question. The shape is rare and no code is damaged. The spec states only the decided case.

## Internal choices

- A `#region` or `#endregion` below the blank line keeps one blank line above it after the move. Answer 1A did not show it; the unchanged SHARED-BLANK-005 and `FMT-BLANK-010` demand it, and the branch does so today.
- Answer 1A is applied to a namespace's brace too, and with an ordinary comment in front of the moved one: its reason (RH5022 reports the line, `main` removes it) gives the same output there.
- No rule page changes: these are corner cases.

## Follow-up candidates

_None._
