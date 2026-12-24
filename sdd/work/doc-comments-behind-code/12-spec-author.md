Role: spec author
Commit: 5bae086 (parent of the commit that carries this handover; code of 923e534)
Verdict: spec written

Both answers of the fourth batch are in the specs and the change doc, and the code gives both. The read of the whole spec diff found one contradiction in the text (repaired), one difference in the code (*Findings about the code*), and one neighbour of answer 1 that no answer decides (*Output questions*). Neither blocks a test named here. The prompt carried no intended fix.

Answer 1 belongs to thoenissen/Reihitsu#962 and answer 2 to thoenissen/Reihitsu#1533. For thoenissen/Reihitsu#2111 nothing changed.

## Changed requirements

- `FMT-USING-006` — Trailing comments travel with their directive — changed (answer 1): *The spaces* now names which whitespace goes and which stays. Two new examples; the linking sentences between the examples are complete sentences now.
- `SHARED-BLANK-011` — A blank line that keeps a directive valid is not removed — clarified (answer 2): the formatter reads the two comments on the lines the output keeps, the fixes in the source. New example.
- `FMT-BLANK-007` — No blank lines inside braces or at the start of a file — clarified (answer 2): one sentence that refers to `SHARED-BLANK-011`. `FMT-BLANK-010` needs no change; it already refers there.
- `FMT-DOC-014` — clarified: the blank line that `SHARED-BLANK-011` keeps below a `///` comment behind a brace is named as a difference from an ordinary comment. `10-test-implementer.md` pins it (`BlankLineBehindABraceStaysInFrontOfACommentOrADirective`).
- `RH8303-001` — clarified: its coverage sentence called `///` comments behind code that document nothing "not covered", while the paragraph above it forbids reporting them.
- Change doc: entry 13 (several spaces), answers 16 and 17, one paragraph under *A moved comment does not keep the blank line below the brace*, two rejected alternatives, `SHARED-BLANK-011` in the header.

## Examples for the tests

Each case needs a second run that changes nothing. "3 comments" is `/** a */ /* b */ /// c`.

### Answer 1, `FMT-USING-006`: formatter and RH7207 fix

Input: `using System.Text;` with the text below behind it, then `using System.Linq;`, a blank line, and a class. Output: `using System.Linq;`, a blank line, the documentation comments on lines of their own, then `using System.Text;` with the text of the last column.

| Behind the directive | Above it | Left behind it |
|---|---|---|
| `    /** a */ // b` (spec example) | `/** a */` | ` // b` |
| ` /** a */    // b` (spec example) | `/** a */` | `    // b` |
| `/** a */    // b` | `/** a */` | `    // b` |
| `    /** a */ /* b */` | `/** a */` | ` /* b */` |
| `    /* x */   /** a */  // c` | `/** a */` | `    /* x */  // c` |
| `    /** a */   /** b */  // c` | `/** a */`, `/** b */` | `  // c` |
| `    /** a */   /* b */  /// c` | `/** a */`, `/// c` | `   /* b */` |

The first two were also run through the RH7207 fix, under LF and CRLF, with the same output.

### Answer 2, `SHARED-BLANK-011`, `FMT-BLANK-007`, `FMT-BLANK-010`: formatter

Input: `class C` or `enum E`, `{ ` and the 3 comments, a blank line, the followers below, then the member. Output: `{ /** a */ /* b */`, then `/// c` on a line of its own, the followers, and the member, without the blank line.

| Behind the blank line | Expected |
|---|---|
| `// d` (spec example, class) | no blank line |
| `#pragma warning disable CS0618` (spec example, enum) | no blank line; the output compiles |
| `#if NEVER`, one line, `#endif` | no blank line; the output compiles |
| `// d`, a blank line | the blank line behind `// d` stays |
| `#region R` | one blank line above the directive (`FMT-BLANK-010`) |

The other side, where the blank line stays because `/// c` stays behind the brace: the same input in a method's block, in front of a statement; a type without members (`// d`, then `}`); and `// d` followed by `/// e` in front of the member.

The same without a brace, unchanged from `main`: `/* b */ /// c` on a line of its own above a member, a blank line, then `// d` or `#if` gives `/* b */`, `/// c`, and the follower, each on its own line without a blank line (`FMT-DOC-002`).

RH5022 reports the blank line of both spec examples and offers no fix. The RH5404 fix (closing brace behind the member) gives the formatter's layout: checked with `// d` in a class and an enum and with `#pragma` in a class, LF and CRLF.

## Examples checked

- `scripts/format.sh`, twice, on every C# block with a documentation comment in the analyzer, formatter, and shared specs and the change doc (687 files): the second run changes no file. Every directly adjacent before/after pair of the formatter specs gives its shown output, apart from those of `FMT-PIPE-018`, `-029`, `-032`, and `-037`, which show node-level entry points that this command does not reach. Every *After* output of the change doc is left unchanged.
- `scripts/compile-fixture.sh`: the 45 blocks of `FMT-USING-006`, `FMT-BLANK-007`, `SHARED-BLANK-011`, and entry 13 compile, and so do the outputs above that hold a directive.
- `scripts/apply-fix.sh` for RH5022, RH5404, and RH7207: as stated above.
- `main` (dedcf313), run on the inputs of both answers: answer 2's outputs in a type and an enum are identical; entry 13's new *Before* is its output.
- `scripts/test.sh --project architecture`: 367 passed.
- No statement mentions the limit that decision 11 withdrew. The header of the change doc lists exactly the requirements the diff changes.

## Findings about the code

**F3 — in a non-verbatim interpolated string before C# 11, the spaces around a `/** */` comment that documents nothing are laid out as on `main`.** This contradicts `FMT-SPACE-014`, `FMT-SPACE-045`, and `FMT-DOC-014` (batch 2, answer 6: one space). Run: `scripts/format.sh --lang-version 10`. Input:

```csharp
class C
{
    int F(int a, int b)
    {
        var x = $"a {F(1,    /** d */ 2)} b";
        var y = $"a {F(1    /** d */, 2)} b";
        var w = $"a {F(    /** d */2, 1)} b";
        var z = $"a {F(1,    /* c */ 2)} b";

        return F(1,    /** d */ 2);
    }
}
```

`x`, `y`, and `w` are left unchanged; `z` and the `return` get one space. By the requirements, `x` gives `F(1, /** d */ 2)`, `y` gives `F(1 /** d */, 2)`, and `w` gives `F( /** d */ 2, 1)`. The output is stable and damages nothing. No corpus was searched. Either the code follows the requirements, or `FMT-BREAK-044` states that the gap is left as written there; I specified neither.

## Output questions

**Formatter and the fixes of RH7201 to RH7207 · several spaces in front of the comment that moves, and none behind it.** Answer 1 shows a space on both sides. Touches `FMT-USING-006`. Input:

```csharp
using System.Text;    /** a */// b
using System.Linq;

class C
{
    int _a;
}
```

A (recommended): one space, as with one space there (`; /** a */// b`, which a test pins) and as answer 15 states in general.

```csharp
using System.Linq;

/** a */
using System.Text; // b

class C
{
    int _a;
}
```

B: the four spaces stay in front of `// b`. This is the output of the code today.

```csharp
using System.Linq;

/** a */
using System.Text;    // b

class C
{
    int _a;
}
```

C: the spaces go with the comment, as answer 16 reads word for word, and nothing separates `// b` from the directive.

```csharp
using System.Linq;

/** a */
using System.Text;// b

class C
{
    int _a;
}
```

The shape is rare and no code is damaged. The spec leaves the case out.

## Internal choices

- Answer 2 is stated once, in `SHARED-BLANK-011`, by its cause: a line break in front of the `///` comment. It then also covers `/* b */ /// c` on a line of its own, where the output is that of `main`. The alternative, a sentence in both `FMT-BLANK-007` and `FMT-BLANK-010`, would state the rule twice.
- No rule page changes: these are corner cases.

## Follow-up candidates

_None._
