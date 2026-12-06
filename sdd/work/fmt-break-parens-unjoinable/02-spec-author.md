Role: spec author
Commit: 1cab3f5
Verdict: change doc written

My prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. It restated the maintainer's answers (1C, 2A), which match `00-lead.md`.

Change doc: `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` (`Status: Draft`). Spec diff: `sdd/specs/formatter/line-breaks.md`, `sdd/specs/formatter/indentation.md`, `sdd/specs/formatter/pipeline.md`. No new requirement IDs, so `requirement-ids.txt` is unchanged. No code owner changed. No rule page changed: RH5308 reports what it reported before, and no rule reports a parenthesized pattern.

## Item 15 in this run

No spec change and no output change. Answer 1C moves the remaining shape to a change of its own, and that change is already the lead's follow-up candidate. The change doc's *What* states three things: item 15's first half (`public⏎int B { get; }`) already ships on `main`, the remaining shape keeps today's output until the follow-up declares it unsupported, and the answer is recorded under *Decisions* as history. FMT-BREAK-024 still leaves that shape undecided, as it does on `main`. Nothing in this run's spec diff touches accessor lists.

## Changed requirements

- FMT-BREAK-018 — Conditional expressions are on one line or one branch per line — **changed**. A branch holds a nested conditional when, once the parenthesized expressions wrapping it are removed, it is itself a conditional expression. The paragraph also lists what is not nested: operand or argument, condition, lambda or anonymous-method body. It adds a `Why` sentence and a new example.
- FMT-BREAK-022 — Wrapped collection expressions and patterns get one element per line — **changed**. The opening parenthesis of a wrapped parenthesized pattern now shares the brace's `case` exception. The "first token like any other" sentence now covers the parenthesis too. The `Why` sentence records round 9 item 18 (b). The second bullet names a parenthesized nested conditional with `[a ? (b ? 1 : 2) : 3, 4]`. There is a new example covering both sides of the condition.
- FMT-BREAK-017 — Binary operators start the continuation line — **changed** (text only, follows FMT-BREAK-022). The exception now names the parenthesis under the `case` condition, with `case 1 or⏎(2 or⏎3):` giving `or (`.
- FMT-BREAK-041 — continuation joins — **changed** (text only, follows FMT-BREAK-022). `case not⏎(` becomes `case not (`, while `o is not⏎(` keeps the parenthesis below `not`.
- FMT-PIPE-024 — Node-level input facts are plain values — **changed** (one bullet). The case-label pattern fact now also keeps the opening parenthesis of a parenthesized pattern.
- FMT-INDENT-020 — Conditional operators are indented one level per nesting — **clarified**. A conditional in parentheses is not part of the outer stair. Its `?` and `:` stand one level deeper than its own condition's first token. This is today's behavior (`ConditionalExpressionContributor` processes such a conditional as outermost). The requirement gains a new example.
- FMT-INDENT-026 — Property patterns and parenthesized patterns align to their introducer — **example only**. The last example's three `case` labels (`> 5 and (`, `3 or (`, `not (`) and its caption are updated. The normative text is unchanged.
- `Uses`: `line-breaks.md` gained FMT-INDENT-020, and `indentation.md` gained FMT-BREAK-018.

## Examples for the tests

- FMT-BREAK-018: the new example (`x`, `y`, `v` spread; `s`, `t`, `u`, `f` stay).
- FMT-BREAK-022: the new `case` parenthesis example. Also the second bullet's `[a ? (b ? 1 : 2) : 3, 4]`; its output is in the change doc (*A collection expression that holds such a conditional*).
- FMT-BREAK-017: `case 1 or⏎(2 or⏎3):`.
- FMT-BREAK-041: `case not⏎(` against `o is not⏎(`.
- FMT-INDENT-020: the new example.
- FMT-INDENT-026: the updated last example.
- RH5308-004 and RH3202 fix results: in the change doc. Those spec texts are unchanged; they defer to the formatter.

## Examples checked

All fixtures are under `/tmp/sa1442b/`.

How the target outputs were produced: a throwaway copy of the tree at 1cab3f5 (`/tmp/sa1442b/copy`, not the repository) with a local change that builds the two decisions, run through `scripts/format.sh` and `scripts/apply-fix.sh` from that copy. The "before" outputs came from the repository's own scripts.

- FMT-BREAK-018 new example (`ex18`):
  - The output was produced by the copy, and a second pass changed nothing.
  - `x`, `y`, and `v` differ from `main`. `s`, `t`, `u`, and `f` match `main`.
  - Input and output compile (`scripts/compile-fixture.sh /tmp/sa1442b/cc`).
- FMT-BREAK-022 new example (`ex22`):
  - The output was produced by the copy, and a second pass changed nothing.
  - The `case⏎(8`, `when … is⏎(`, and subpattern parts match `main`.
  - Input and output compile. `case not (…)` was moved last so that no case is unreachable (CS8120).
- FMT-INDENT-020 new example (`ex20`): `main`'s output, which the copy reproduces unchanged. Compiles. A second pass on `main` changed nothing.
- FMT-INDENT-026 updated example (`i26`):
  - `main` reproduces the old spec output exactly, apart from the final newline.
  - The copy changes exactly the three `case` labels, as written into the spec, and a second pass changed nothing.
  - Input and output compile.
- Change doc:
  - Formatter blocks (`cd`, `cdm`, `cdn`): measured on `main` and the copy. Compile.
  - Collection expression *after* (`ea`): derived. Formatting it on `main` leaves it unchanged apart from the final newline, and it compiles. On the copy, which changed only the nested-conditional test, `[a ? (b ? 1 : 2) : 3, 4]` reached this layout only in the second pass; the first pass left `[a⏎? …⏎: 3, 4]`. FMT-BREAK-022 and FMT-PIPE-004 require it in one pass, so it needs an idempotency test.
  - RH5308 (`r5`): `scripts/apply-fix.sh RH5308` on `main` and on the copy, as shown; compiles. `r6` holds `x` on one line and `v` written as `main` spreads it, and RH5308 reports neither on `main` or on the copy.
  - RH3202 (`r7`): `scripts/apply-fix.sh RH3202` on `main` and on the copy, as shown.
  - RH7501 and RH5014 (`r3`): neither fix formats a `case` label.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

### 1 · Formatter · columns inside the parenthesis behind `case not` or a combinator (thoenissen/Reihitsu#1442 item 18; FMT-INDENT-026, FMT-BREAK-022)

FMT-INDENT-026, which this run leaves unchanged, demands option A, so strictly nothing here is in question. Item 18 makes the shape reachable for the first time, and its content stands 8 columns right of the closing parenthesis, unlike the brace beside it. The change doc lists this output anyway, so the question can ride on the item-18 output question of the next batch.

Input:
```csharp
class P
{
    public int A { get; set; }
}

class C
{
    void M(object o, int i)
    {
        switch (i)
        {
            case 5 or (6 or
                       7):
                break;

            case not (3 or
                      4):
                break;
        }

        switch (o)
        {
            case not { A: 1,
                       A: 2 }:
                break;
        }
    }
}
```

Before (`main`):
```csharp
            case 5
                 or
                 (
                     6
                     or 7
                 ):
                break;

            case not
                 (
                     3
                     or 4
                 ):
                break;
```
The brace in the second switch: `case not {` with `A: 1` and `A: 2` at column 21 and `}:` at column 17, the same in every option.

After, A (recommended) — the content stands four columns right of the opening parenthesis:
```csharp
            case 5
                 or (
                        6
                        or 7
                 ):
                break;

            case not (
                         3
                         or 4
                 ):
                break;
```

After, B — the content stands one level right of the label's pattern, as a property pattern's members do:
```csharp
            case 5
                 or (
                     6
                     or 7
                 ):
                break;

            case not (
                     3
                     or 4
                 ):
                break;
```

Why A: the pattern stays one level inside its own parentheses, wherever they stand, which is the rule the maintainer already chose for parenthesized patterns.

Both sides of the boundary: `case (1 or⏎2):`, with no wrapper, gives `case (` with the content at column 21 and `)` at column 17 in both options. A parenthesis on a line of its own (`o is⏎(`, `case⏎(`) is unchanged in both.

Complete list: the options differ only for a parenthesized pattern behind a combinator or `not` whose `(` stays on that line, which now happens only in a `case` label.

## Internal choices

- **FMT-INDENT-020 clarified** rather than left alone. Without it, "nested in a branch" would be read as including the parenthesized branches FMT-BREAK-018 now spreads, which would put the nested `?` one level right of the outer one (column 24 instead of 27 in the example). The clarification states today's columns, which the maintainer's chosen option A showed. Alternative: leave FMT-INDENT-020 as is, which leaves two readings.
- **RH5308 spec left unchanged.** RH5308-004 defers to FMT-BREAK-018, so its fix result follows by reference. RH5308-002's own "nested" already behaves as FMT-INDENT-020 now states: it does not report `? (b⏎? 1` at today's columns. Alternative: add an RH5308 example with a parenthesized branch.
- **FMT-BREAK-017, FMT-BREAK-041, and FMT-PIPE-024 edited in place**, because each restated FMT-BREAK-022's exception for the brace only. Each edit keeps "FMT-BREAK-022 alone decides" and adds the parenthesis. Alternative: leave them stale, which contradicts FMT-BREAK-022.
- **One change doc** for items 17 and 18. They share the phase and the issue. Item 15 appears only as scope and history.
- **Nested-conditional boundary stated in syntax terms**: the branch with its `ParenthesizedExpressionSyntax` wrappers removed is a `ConditionalExpressionSyntax`. Each excluded position gets an example.

## Follow-up candidates

_None_ beyond the item-15 candidate the lead already records in `00-lead.md`.
