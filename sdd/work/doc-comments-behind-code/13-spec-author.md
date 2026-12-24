Role: spec author
Commit: fdbf45d (parent of the commit that carries this handover)
Verdict: spec written

The fifth answer and decision 14 are stated. The code does not give the output of the fifth answer yet; it gives everything stated for decision 14. The prompt carried no intended fix.

**Decision 14 is stated more narrowly than it is worded.** "The whitespace around the comment stays as written" does not hold behind the comment: the code applies the spacing rule of the token pair there, as on `main`. `F(1    /** d */ , 2)` becomes `F(1    /** d */, 2)`, and `F(/** d */ 2, 1)` becomes `F(/** d */2, 1)`. Only the whitespace in front of the comments, and behind them where no rule decides the pair, stays. I specified what the code does, because the decision keeps the code and the output equals that of `main`.

## Changed requirements

- `FMT-USING-006` — Trailing comments travel with their directive — changed (fifth answer): *The spaces* is one rule for one space and several, by its cause: whitespace in front of a moving comment and none directly in front of the ordinary comment. New example.
- `FMT-BREAK-044` — No line break is written into a non-verbatim interpolation before C# 11 — clarified (decision 14): the spaces next to a documentation comment there. New example under C# 10 and C# 11.
- `FMT-SPACE-014`, `FMT-SPACE-045`, `FMT-DOC-014` — clarified: each points to `FMT-BREAK-044`.
- Change doc: entry 13 (new case), entry 14 (interpolation), answer 18, one paragraph under `Decisions`, two rejected alternatives. The header already lists all five requirements.

## Examples for the tests

### `FMT-USING-006`: formatter and RH7207 fix

Input: `using System.Text;` with the text below behind it, then `using System.Linq;`, a blank line, and a class. Output: `using System.Linq;`, a blank line, the documentation comments on lines of their own, then `using System.Text;` with the text of the third column.

| Behind the directive | Above it | Left behind it | Today |
|---|---|---|---|
| `    /** a */// b` (spec example) | `/** a */` | ` // b` | four spaces |
| ` /** a */// b` | `/** a */` | ` // b` | same |
| `/** a */// b` | `/** a */` | `// b` | same |
| `/** a */ /** b */// c` | `/** a */`, `/** b */` | ` // c` | same |
| `    /** a */   /** b */// c` | `/** a */`, `/** b */` | ` // c` | three spaces |
| `    /* x */   /** a */// c` | `/** a */` | `    /* x */ // c` | three spaces in front of `// c` |
| `    /* x *//** a */// c` | `/** a */` | `    /* x */// c` | same |
| `    /** a *//* b *//// c` | `/** a */`, `/// c` | ` /* b */` | four spaces |

The cases of `12-spec-author.md` with a space directly in front of the ordinary comment are unchanged. The rows with several moving comments, or with `/* x */`, follow from the answer's reason (whitespace in front of the moved comment, of any width, gives one space; no space at all gives none).

### `FMT-BREAK-044`: formatter, C# 10; the C# 11 output is in the spec

| In the interpolation | C# 10 |
|---|---|
| `F(1,    /** d */ 2)` (spec example) | unchanged |
| `F(1    /** d */ , 2)` (spec example) | `F(1    /** d */, 2)` |
| `F(/** d */ 2, 1)` (spec example) | `F(/** d */2, 1)` |
| `F(1, /** d */2)` | `F(1, /** d */ 2)` |
| `F(   /* p */   /** q */   a, 1)` | `F(   /* p */   /** q */ a, 1)` |
| `F(1, 2)  /** d */  ` in front of the hole's `}` | unchanged |
| `a++;   /** q */   return 1;` in a lambda | unchanged |
| `L:   /** d */return 1;` in a lambda | `L: /** d */ return 1;` (`FMT-SPACE-042`) |

## Examples checked

- `scripts/compile-fixture.sh --lang-version 10` on every new block of the specs and the change doc: 8 of 8 compile.
- `scripts/format.sh` with `--lang-version 10` and `11`: `FMT-BREAK-044` gives both shown outputs, and each is unchanged in a second run under its own version. The outputs of `FMT-USING-006` and entry 13 are unchanged by a run; from their input, the code still writes four spaces.
- The rows of both tables: run once and once more, the second run changes nothing. Every interpolation row gives the same output on `main` (dedcf313). The *Before* of entry 13 is the output of `main`.
- The RH7207 fix was not run on the new cases.
- `scripts/test.sh --project architecture`: 367 passed.

## Output questions

_None._

## Internal choices

- `FMT-BREAK-044` states the spacing as the code gives it, not as decision 14 words it. The alternative, leaving the whitespace behind the comment as written too, would change the code and the output against `main`.
- No rule page changes: these are corner cases.

## Follow-up candidates

_None._
