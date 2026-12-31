Role: spec author
Commit: 934c043
Verdict: shape question

No spec, change doc, or rule page is written yet. The issue leaves the existence of the rule to the maintainer, and questions 2 to 4 decide which requirements the spec has and what the rule is called.

## Changed requirements

_None yet._ Planned on the recommended answers: a new spec with the draft ID RH5309 (the next free number of `RH53##` on `main`), category Layout, warning, enabled by default, Fix All, and a change doc.

## Examples for the tests

_None yet._

## Examples checked

The inputs below, wrapped in compilable classes, were run through `scripts/compile-fixture.sh` (every input and every output compiles) and `scripts/format.sh`, twice (the second run changes nothing). Each code block under "fix" below is the formatter's output for its input. The rule and its fix do not exist, so the diagnostics and the fix result itself are not checked.

Further facts from the same run:

- A trailing combinator in a `case` label, in a switch-expression arm, and in a property subpattern is moved to the start of the next line too: under the first pattern, not under an `is`.
- In a `for` header and in a tuple, the formatter writes the chain on one line instead (`x is 1 or 2`; FMT-BREAK-099, FMT-BREAK-100).
- `x is 1 or // one`, with `2` on the next line, is refused as unsupported (FMT-UNSUP-017).
- RH5302 and RH5308 report none of the fixtures.
- Neither `src/` nor `thoenissen/Scruffy` has a combinator at the end of a code line (searched with `grep`).

## Output questions

**1 · New rule (draft ID RH5309) · Pattern combinators should be formatted correctly — does the rule exist?**

Input:
```csharp
var k = x is 1 or
    2 or
    3;
```

Before (`main`): not reported.

After, A (recommended): a new warning, enabled by default, on each marked `or`:
```csharp
var k = x is 1 {|RH5309:or|}
    2 {|RH5309:or|}
    3;
```
One application of the code fix writes:
```csharp
var k = x is 1
          or 2
          or 3;
```
The rule covers `and` and `or` everywhere a pattern stands: behind `is`, in a `case` label, in a switch-expression arm, and inside another pattern. This list is complete. A chain on one line (`x is 1 or 2 or 3`) is not reported.

After, B: no rule; only the formatter lays the chain out.

Why A: RH5302 already reports the same layout for `&&` and `||`, and a combinator at the end of a line is just as easy to miss.

Questions 2 to 4 apply only with 1A. The three shapes are the complete list of what the rule could report beyond question 1.

**2 · RH5309 — a combinator alone on its line**

Input:
```csharp
var k = x is 1
          or
          2;
```

Before (`main`): not reported.

After, A (recommended): `or` is reported, and the code fix writes:
```csharp
var k = x is 1
          or 2;
```

After, B: not reported.

With both options, this neighbouring shape is not reported, because the formatter itself writes it:
```csharp
var a = o is P
          and
          {
              A: 1,
              B: 2
          };
```

Why A: the combinator still ends its line, and RH5302 reports `&&` and `||` there.

**3 · RH5309 — a combinator that starts its line in another column**

Input:
```csharp
var k = x is 1
    or 2
    or 3;
```

Before (`main`): not reported.

After, A (recommended): both `or` are reported, and the code fix writes:
```csharp
var k = x is 1
          or 2
          or 3;
```

After, B: not reported; the rule then only says that a combinator must not end its line, and its title says that instead.

Why A: RH5302 reports `&&` and `||` outside their column, so both rules treat the same layout alike; the cost is a warning on every chain that is indented by one level only.

**4 · RH5309 — a combinator in the middle of a line, in a chain that is wrapped elsewhere**

Input:
```csharp
var a = x is 1 or 2
          or 3;
```

Before (`main`): not reported.

After, A (recommended): the first `or` is reported, and the code fix writes:
```csharp
var a = x is 1
          or 2
          or 3;
```

After, B: not reported. The code fix still writes this layout when another combinator of the chain is reported.

Why A: you decided that a chain wrapped at one combinator is wrapped at all of them. RH5302 has no such report, because the formatter lets `a && b` share a line in a wrapped condition.

## Internal choices

- The verdict stops before the full draft: with 1B nothing is written, and 3B and 4B remove requirements and change the title. Alternative: draft on the recommendations now and rewrite after the answers.
- An `and` or `or` alone above the `{` or `(` of a pattern that FMT-BREAK-022 starts on its own line is not reported for ending its line: FMT-BREAK-017 keeps the shape, and SHARED-DIAG-010 forbids a layout rule to report it. The issue's wording, taken literally, would report it.
- A combinator followed by a comment, a directive, or disabled text at the end of its line is reported, and the fix is withheld: the formatter refuses the shape (FMT-UNSUP-017, SHARED-FIX-010), which SHARED-DIAG-010 does not count as a kept shape. RH5302-005 decides the same for `&&` and `||`.
- The fix lays out the whole chain through the formatter, so in a `for` header and in a tuple it writes the chain on one line, as RH5302-004 does.
- The draft title is "Pattern combinators should be formatted correctly", after RH5302 and RH5308. With 3B and 4B: "Pattern combinators must not end a line".

## Follow-up candidates

_None._
