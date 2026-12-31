Role: spec author
Commit: b4784a1
Verdict: spec written

Written on the maintainer's answers 1 to 6: `sdd/specs/analyzer/RH5309.md`, `sdd/changes/2026-12/rh5309-pattern-combinators.md` (`Draft`), `documentation/rules/RH5309.md`, the rows in `sdd/specs/README.md` and `src/Reihitsu.Analyzer.Package/README.MD`, the ledger, RH5302's non-goal, and one sentence of FMT-BREAK-017's `Why:`. Questions 1 to 3 below are three cases the answers do not settle; the spec, the change doc, and the rule page decide none of them. Question 4 asks for the texts, which the change doc lists as drafted.

## Changed requirements

- RH5309-001 — A combinator at the end of a line is reported — added
- RH5309-002 — A combinator that starts a line outside its column is reported — added
- RH5309-003 — A combinator without its right pattern on its line is reported — added
- RH5309-004 — A combinator in the middle of a line is reported in a chain wrapped at another combinator — added
- RH5309-005 — The diagnostic is on the combinator — added
- RH5309-006 — The fix lays out the whole chain — added
- RH5309-007 — The fix is withheld for a comment or directive behind a combinator — added
- FMT-BREAK-017 — Binary operators start the continuation line — clarified (`Why:` only, it names RH5309)

## Places that carry the draft number RH5309

`main` (fetched) has RH5301 to RH5308, so RH5309 is the next free number. To renumber, change:

- `sdd/specs/analyzer/RH5309.md` — the file name, the title, `ID prefix`, `Code owners`, the seven requirement IDs and every reference to them, and the `{|RH5309:…|}` marks
- `sdd/specs/requirement-ids.txt` — seven lines, at their sorted position
- `sdd/specs/README.md` — one row
- `sdd/specs/analyzer/RH5302.md` — the first non-goal
- `sdd/specs/formatter/line-breaks-lists-expressions.md` — the `Why:` of FMT-BREAK-017
- `sdd/changes/2026-12/rh5309-pattern-combinators.md` — the file name, the header, and the text throughout
- `documentation/rules/RH5309.md` — the file name, the title, and the `ID` row
- `src/Reihitsu.Analyzer.Package/README.MD` — one row, twice in it

The implementer adds it to: both type names, `AnalyzerResources` and `CodeFixResources`, `.editorconfig`, `Reihitsu.sln` (the rule page), and the tests.

## Examples for the tests

RH5309-001 to RH5309-004, RH5309-006, RH5309-007. RH5309-005 points at the examples of the first four.

## Examples checked

The rule and its fix do not exist, so no diagnostic and no fix result is checked, only what the compiler and the formatter say. Every C# block of the spec (18), of the change doc (16), and the rule page's violation inside a class was written to its own file.

- All blocks: `scripts/compile-fixture.sh` — every file compiles.
- RH5309-001 to RH5309-004: `scripts/format.sh` — the formatter moves or joins every marked combinator and leaves every combinator that is said not to be reported in its place; around `d` in RH5309-002 it also spreads the parentheses. A second run over the spec's blocks changes nothing.
- RH5309-006, first three pairs, and RH5309-007's last pair: the formatter's output for the input is the example's output, byte for byte.
- RH5309-006, last pair (parenthesized pattern): differs from whole-document formatting on purpose, which spreads the parentheses over several lines; the fix formats the chain only (SHARED-FIX-006). Derived, not run.
- RH5309-007, first block: the formatter refuses it (`a comment or directive between and, or, or not and its pattern`).
- Change doc: each before/after pair matches the formatter in the same way, with the same exception.
- Rule page: the correction is the formatter's output for the violation.
- `--diagnostics-only` with RH5302, RH5306, and RH5308 over the spec's blocks: no diagnostics, so no example is reported twice.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed. The three need the rule or its tests: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

**1 · RH5309 · Pattern combinators should be formatted correctly — a combinator in the middle of a line, next to a pattern that spans several lines**

No combinator of the chain has a line break next to it; only a pattern beside it spans several lines. Answer 4 covers a chain "wrapped at another combinator" and does not name this.

Input:
```csharp
var a = o is P
          {
              A: 1,
              B: 2
          } or null;

switch (o)
{
    case P and {
             A: 1,
             B: 2
         }:
        break;
}
```

Before (`main`): not reported.

After, A (recommended): the `or` and the `and` are reported, and the code fix writes:
```csharp
var a = o is P
          {
              A: 1,
              B: 2
          }
          or null;

switch (o)
{
    case P
         and {
             A: 1,
             B: 2
         }:
        break;
}
```

After, B: not reported. The code fix still writes this layout when another combinator of the chain is reported.

With both options, `o is P { A: 1, B: 2 } or null` on one line is not reported. The patterns that count are the complete list: a property, list, positional, or parenthesized pattern that spans several lines.

Why A: the formatter gives this combinator a line of its own, so the rule asks for the same layout in every wrapped chain.

For the lead: touches RH5309-004 (FMT-BREAK-017). With A, RH5309-004 gains the second cause of a wrapped chain, and its title and the change doc widen; with B, it gains a sentence that this is not reported.

**2 · RH5309 · Pattern combinators should be formatted correctly — a chain in a `for` header or a tuple whose combinators already start their lines in the right column**

Input:
```csharp
for (var i = 0; x is 1
                  or 2; i++)
{
}

var t = (x is 1
           or 2, 1);
```

Before (`main`): not reported.

After, A: both `or` are reported, and the code fix writes:
```csharp
for (var i = 0; x is 1 or 2; i++)
{
}

var t = (x is 1 or 2, 1);
```

After, B (recommended): not reported.

With both options, a chain there with a misplaced combinator (`x is 1 or` and `2` on the next line) is reported, and the fix writes it on one line, as you decided.

Why B: RH5302 does not report `a` and `&& b` below it in a tuple either, and every combinator stands where the rule asks for it.

For the lead: answer 6 ("a wrapped chain in a `for` header or a tuple is reported") reads literally as A, but answer 3 measures a combinator by its column, and that gives B. RH5302's silence was run on a tuple with `scripts/apply-fix.sh RH5302`. RH5309-002 limits its "MUST NOT be reported" to code outside a `for` header and a tuple until this is answered. With A, the analysis also has to tell the wraps that stay there, such as one behind a `//` comment (FMT-BREAK-099, FMT-BREAK-100), or it reports what no fix can correct (SHARED-DIAG-010).

**3 · RH5309 · Pattern combinators should be formatted correctly — the code inside the patterns the fix lays out**

Input:
```csharp
var a = x is >  1 or
    2;
var b = o is P { A: 1,
                 B: 2 } or
    null;
```

Before (`main`): not reported, no fix.

After, A (recommended): the code fix keeps the code inside each pattern:
```csharp
var a = x is >  1
          or 2;
var b = o is P { A: 1,
                 B: 2 }
          or null;
```

After, B: the code fix formats the patterns as well:
```csharp
var a = x is > 1
          or 2;
var b = o is P
          {
              A: 1,
              B: 2
          }
          or null;
```

Why A: the diagnostic is about the combinator, and the fixes of RH5101, RH5303 to RH5308, and RH5117 already keep the code of the parts they lay out; only the older RH5302 formats its operands as well.

For the lead: touches RH5309-006 (SHARED-FIX-006, SHARED-FIX-013, FMT-PIPE-035). B's output was run through the formatter; A's is derived. With A, RH5309-006 names each pattern that is not itself a binary pattern of the chain as a part. A chain inside a parenthesized pattern is then code of a part: it stays until its own fix runs, and one Fix All corrects both (SHARED-FIX-002). Cost of A: `FormatNodeInDocumentWithContextAsync` takes no parts, and the overload of `FormatNodeInDocumentAsync` that takes parts takes no context. The fix therefore has to pass the whole `is` expression as the target with the tested expression through the first pattern as one part, which is not tried, or the formatter's entry point has to be extended.

**4 · RH5309 · Pattern combinators should be formatted correctly — the new texts**

| Text | Before (`main`) | After, A (recommended) |
|---|---|---|
| Title and message | none | `Pattern combinators should be formatted correctly.` |
| Code-fix title | none | `Fix the alignment of the pattern combinator` |

Rule page, *Description*:
```text
This rule ensures that a chain of patterns that spans multiple lines places every pattern combinator (`and`, `or`) at the beginning of its own line, followed by its pattern and aligned with the `is` keyword or, where there is none, with the first pattern. A chain on a single line is not reported.
```

Rule page, *How to fix it*:
```text
Start a new line in front of every combinator of the chain, and put the pattern it introduces behind it on that line. The code fix reformats the whole chain automatically.
```

After, B: other texts, which you name.

Why A: the wording follows RH5302 and RH5308.

## Internal choices

- The parenthesis of a multi-line parenthesized pattern follows answer 2, which names only the `{`: the formatter leaves the combinator alone above both (FMT-BREAK-022), so its reason gives one output. Alternative: report it, which no fix could correct.
- Where the formatter joins the brace (a `case` label, a `for` header, a tuple), a combinator alone above it is reported: answer 2 exempts only the combinator the formatter leaves alone. RH5309-003 states the cause, not the shapes. In a tuple or `for` header whose pattern cannot stand on one line, such as one with a `//` comment inside, the formatter keeps the brace on its line (run), so nothing is reported there.
- A combinator alone behind a comment that starts its line (`/* note */ or`) is reported and fixed: it follows answer 2, and SHARED-COMMENT-011 exempts only the position. RH5302-006 decides the same.
- A directive or disabled text behind the combinator follows answer 5: the formatter refuses it as it refuses the comment (run with `#if`).
- A comment between a combinator and its pattern on one line, `or /* note */ 2`, is not a cause for a report, since the combinator does not end its line; it withholds the fix of its chain.
- The fix formats the chain and nothing around it (SHARED-FIX-006), so it neither joins a pattern written below its `is` nor spreads the parentheses around a chain. The alternative, formatting the whole `is` expression, changes the tested expression. The combinators' column is that of the `is`, which lies outside the chain, and the node-level facts (FMT-PIPE-024) hold no such column, so formatting the chain as a root of its own would put them under the first pattern. The implementer has to supply it, for example by passing the `is` expression as the context of the chain; see the cost note under question 3.
- FMT-BREAK-017's normative text is unchanged, and no formatter output changes, so no other code fix changes.
- The change doc lies under `2026-12`; when the merge falls into January, it moves to `2027-01`.
- The package README row is written here; `.editorconfig`, `Reihitsu.sln`, and the resources are the implementer's.

## Follow-up candidates

_None._
