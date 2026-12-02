Role: spec author
Commit: 1eac640
Verdict: #1785: change doc written; #1636: change doc written

One change doc covers both issues, which share their cause: `sdd/changes/2026-12/extension-block-layout.md` (`Status: Draft`). It lists seven visible output changes; changes 1 to 6 are the ones the lead asks, change 7 is the rule-page text. No requirement ID is new, so the ledger is unchanged.

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issues' bodies and comments carry a cause (`DeclarationBraceLineBreakRewriter` and `GenericConstraintLineBreakRewriter` do not list `ExtensionBlockDeclarationSyntax`) and a prescribed solution (one owner for the kind set). I did not use either; the spec states only the outputs.

Earlier decisions found (facts for the lead, not used as maintainer answers): thoenissen/Reihitsu#1373 (LB-Q1) and thoenissen/Reihitsu#1221 (Q1) record, in comments that carry the agent footer, that the maintainer accepted in #912 round 7a and round 9 (item 27) that an extension block's braces are placed like a type's and that "the block is formatted" for RH5404. The follow-ups thoenissen/Reihitsu#1276 (closed) and thoenissen/Reihitsu#1446 (open, `agent-filed`) carried that decision. `sdd/policy.md` (*Issue intake*) treats a comment with the agent footer as agent text, so I wrote the change doc as if nothing were decided. The lead decides whether this record already settles changes 1, 5, and 6. Change 2, the `where` line, is not covered by it: `sdd/changes/2026-11/constraint-clause-wrap.md` (*Scope: extension blocks*) left it open on purpose.

## thoenissen/Reihitsu#1785

### Changed requirements

- FMT-BREAK-002 — Braces start their own line — changed: the extension block is added to the list, with two examples (braces glued to the header and to the last member; an empty block on two lines).
- FMT-BREAK-007 — One member per line — clarified: the body of an extension block is named. This is today's output, which the probes below confirm.
- RH5404-003 — The fix lays out the declaration — changed: the fix is offered for an extension block, and an empty block keeps its braces on two lines. The paragraph and `Why:` that withheld the fix are removed, and the extension example now shows a before and after. `SHARED-FIX-001` is no longer referenced, so it is dropped from RH5404's `Uses`.
- RH5404, non-goal — the extension-block half of the thoenissen/Reihitsu#1446 non-goal is removed. The other half stays: a type body whose braces are on different lines while members share a line.
- `documentation/rules/RH5404.md` — *Description* and *How to fix it* name extension blocks among the declarations whose members go on their own lines. The sentence that extension blocks "have to be expanded by hand" is removed. *How to fix it* also gains the union, which its list had left out.

### Examples for the tests

- FMT-BREAK-002: the extension-block example and the empty-block example.
- FMT-BREAK-007: the same extension-block example (`extension(int value) {` with two members) carries it.
- RH5404-003: the example "extension blocks, one with members and one empty".
- Change doc, change 6: the RH5404 fix on the enclosing `static class X { extension(…) { … } }`. It is a consequence of FMT-BREAK-002 and needs no requirement of its own; a test of RH5404-003 for a type that contains an extension block covers it.

### Examples checked

Fixture directory: `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/ex/{in,out}`.

- FMT-BREAK-002, FMT-BREAK-007 (`in/b002.cs`, `out/b002.cs`, `in/b002e.cs`, `out/b002e.cs`)
  - `scripts/compile-fixture.sh`: all compile.
  - `scripts/format.sh` twice on a copy: each output is a fixed point of today's formatter. The only difference is the final line break, which FMT-CLEAN removes and the spec examples do not show; the second run changed 0 of 13 files.
  - Today's output for the inputs matches the change doc's "before": the braces stay glued, the members are split.
- FMT-BREAK-023 (`in/b023.cs`, `out/b023.cs`)
  - Compiles.
  - The output is a fixed point today, so the `where` column (FMT-INDENT-017) and the member layout match.
  - Today the input keeps `)where T : class {` and the second block's clauses on the header line.
- RH5110-001 (`in/r5110_1.cs`)
  - Compiles.
  - `scripts/apply-fix.sh RH5110`: no-diagnostic on LF and CRLF, which is the "before" (not built yet) and not a parse error.
  - `format.sh` moves the third block's clause from column 4 to column 8, the column the requirement accepts.
- RH5110-003 (`in/r5110_3.cs`, `out/r5110_3.cs`)
  - Compiles. `apply-fix.sh RH5110`: no-diagnostic today.
  - The output is a fixed point of today's formatter.
- RH5404-003 (`in/r5404_3.cs`, `out/r5404_3.cs`)
  - Compiles.
  - `apply-fix.sh RH5404`: no-fix-offered on LF and CRLF today, which is the "before".
  - The output is a fixed point of today's formatter.
- Change 6 (`in/r5404_c.cs`, `out/r5404_c.cs`)
  - Compiles.
  - `apply-fix.sh RH5404` today: fixed in 1 iteration, with the result shown in the change doc's "before" (braces glued). The "after" is a fixed point of today's formatter.
- `scripts/test.sh --project architecture`: 282 passed.

### Output questions

Changes 1, 5, and 6 of the change doc are this issue's visible output changes. Each shows its input, before, after, and recommendation in the doc. One of them has two competing readings for the same input:

**Empty extension block (change doc, change 3; FMT-BREAK-002, FMT-STRUCT-017, RH5404-003)**

Input:
```csharp
static class E
{
    extension(long value) { }
}
```

Real output today:
```csharp
static class E
{
    extension(long value) { }
}
```

Why it is in question: the issue asks for "class-like layout", and a class's empty body becomes a semicolon (FMT-STRUCT-017). `extension(long value);` parses and compiles with Roslyn 5.12, checked with `scripts/compile-fixture.sh`. FMT-STRUCT-017 does not name the extension block, and FMT-BREAK-002 gives an empty body two lines.

A (recommended; the specs are written on it):
```csharp
static class E
{
    extension(long value)
    {
    }
}
```

B:
```csharp
static class E
{
    extension(long value);
}
```

Recommendation A. No rule reports the braced form of an empty extension block, as RH5412 to RH5416 and RH5418 do for types, so B would be a formatter-only rewrite into a form no rule asks for. Under B, FMT-STRUCT-017 gains the extension block (with a version gate), and the empty examples of FMT-BREAK-002 and RH5404-003 change.

### Internal choices

- The extension block is named explicitly in each requirement that follows, and not declared "a type" for every rule that names types (the union's approach). Alternative: one sentence declaring it a type, which would pull in FMT-STRUCT-017 and the empty-type rules without an answer for each.
- The issue's "Done when" item "the kind set has one owner" is not a spec matter: no output depends on it. #1785's own agent comment reports that a single derived set is not achievable. Recommendation: drop that goal (nothing visible). The kind lists in `indentation.md`'s base-list paragraph, RH3202-001, and `RegionDirectiveUtilities`, which the issue names, are not touched: extension blocks have no base list, and those lists decide other rules.
- I left the RH5404 rule page's sentence that "a type with a one-line empty body is turned into a semicolon declaration" unchanged. An extension block is not called a type there, and the page does not list withheld or special cases.

### Follow-up candidates

- thoenissen/Reihitsu#1446 (open, `agent-filed`) asks for two things. Its formatter half (extension-block braces) is met by this run. Its RH5404 half (a body whose braces are on different lines while members share a line) is not. Not a new candidate: the lead may link it with `Refs` and leave it open.

## thoenissen/Reihitsu#1636

### Changed requirements

- FMT-BREAK-023 — Each generic constraint starts its own line — changed: the extension block is added to the owners, with an example. FMT-INDENT-017, FMT-INDENT-032, and FMT-BREAK-037 already apply to every `where` clause, extension blocks included, and are unchanged.
- RH5110-001 — A constraint clause off its own line or column is reported — changed: the extension block is added to the declarations, with an example on both sides of the column condition (header line, column of `extension`, and four spaces right of it).
- RH5110-003 — The fix puts each constraint clause on its own line — changed: an example whose owner is an extension block is added; the normative text, which is generic, is unchanged.
- `documentation/rules/RH5110.md` — unchanged. It names no declaration kinds, and the normal case does not change.

### Examples for the tests

- FMT-BREAK-023: the extension-block example.
- RH5110-001: the extension-block example.
- RH5110-003: the extension-block example.

### Examples checked

See #1785 above: `b023`, `r5110_1`, and `r5110_3` compile; the outputs are fixed points of today's formatter; and RH5110 reports nothing on them today, which is the "before".

### Output questions

Changes 2 and 4 of the change doc are this issue's visible output changes, each with its input, before, after, and recommendation. There is no further question.

### Internal choices

- RH5110-001 keeps "the first token of the declaration" without a special case for the `extension` keyword. An extension block takes no attributes or modifiers: CS7014 and CS0106, checked with `compile-fixture.sh`.
- I did not change the `extension<T>(…) where T : …` examples in `sdd/specs/shared/element-documentation.md` (SHARED-DOC-013). They are single-block RH8033 inputs, not formatter output, and RH5110 is not part of those tests.

### Follow-up candidates

_None._

## Whole run

- Files: `sdd/changes/2026-12/extension-block-layout.md` (new), `sdd/specs/formatter/line-breaks.md`, `sdd/specs/analyzer/RH5110.md`, `sdd/specs/analyzer/RH5404.md`, `documentation/rules/RH5404.md`.
- No requirement IDs are added or retired, no code owners change, and `sdd/specs/README.md` is unchanged.
- Code fixes that format an affected node:
  - RH5110: the extension block itself (change 4).
  - RH5404: the extension block (change 5), and a type that holds one (change 6).
  - RH7101 does not report in an extension block (RH7101), and the empty-type fixes cannot hold one. No other fix that formats through the formatter formats a node that contains an extension block in an input people write.
