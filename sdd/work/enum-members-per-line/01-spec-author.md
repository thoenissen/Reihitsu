Role: spec author
Commit: 9338985
Verdict: change doc written

The prompt carried no intended fix or suspected cause. The issue comment that records "answer A" carries the agent footer, so it is treated as a proposal (as `00-lead.md` states); the change doc writes option A and leaves `Status: Draft` until the maintainer confirms.

## Changed requirements

- FMT-BREAK-065 — Every enum member starts its own line — added (`sdd/specs/formatter/line-breaks-declarations.md`; the non-goal "Enum member lists keep the line breaks the author wrote" is replaced by a non-goal for blank lines between enum members, FMT-BLANK)
- FMT-BREAK-038 — A comma that starts a line in an initializer, a collection expression, a pattern, a switch expression, a base list, or an enum ends the element's line — changed: covers the commas of an enum's members, the trailing one only where FMT-STRUCT-019 keeps it; new enum example; `Uses` of `line-breaks-lists-expressions.md` gains FMT-STRUCT-019
- RH5404-003 — The fix lays out the declaration — changed: an enum's members each get a line of their own (FMT-BREAK-065); three examples updated (`enum E { One, Two }`, `enum F { A, B }`, the nested `enum E { A, B }; // note`); `Uses` gains FMT-BREAK-065
- FMT-PIPE-017 — Node-level targets take their columns from the indentation phase — clarified wording only: an enum member behind the enum member in front of it now belongs to the targets in front of which the context's layout breaks the line, no longer to those one space behind a sibling. Its outcome is the same (the target keeps its line and column).

Also changed: the change doc `sdd/changes/2026-12/enum-members-per-line.md`, the ledger (`FMT-BREAK-065`), the intro of `line-breaks.md` and `line-breaks-declarations.md`, the `LineBreakPhase` row of `sdd/formatter-architecture.md` (decisions column only), and *How to fix it* on `documentation/rules/RH5404.md`. The page changes because what the fix produces for an enum changes in the normal case; what is reported does not.

## Examples for the tests

FMT-BREAK-065 (four examples), FMT-BREAK-038 (the new enum example), RH5404-003 (the updated enum results). The RH5110 result for a type that holds an enum is in the change doc. No RH5110 requirement text changes, because its spec does not describe nested members.

## Examples checked

Fixtures in `/tmp/ex/in` (inputs) and `/tmp/ex/out` (expected outputs), e1–e7:

- FMT-BREAK-065 ex. 1 (e1, e6), ex. 2 (e2), ex. 3 (e5), ex. 4 (e4); FMT-BREAK-038 enum ex. (e3); the `A /* c */, B` sentence (e7): `scripts/compile-fixture.sh /tmp/ex` showed that all inputs and outputs compile. `scripts/format.sh` run twice on a copy of the expected outputs changed nothing beyond the final newline, so they are stable under every unchanged requirement. Today's formatter on the inputs gives the "Before" blocks of the change doc. In e2 it leaves `[Obsolete]` behind `A = 1,`, against FMT-BREAK-027 ("each attribute list of a … member MUST start its own line"). FMT-BREAK-065 makes that line start, so the run fixes it without a requirement of its own.
- RH5404-003: `scripts/apply-fix.sh RH5404` on `enum E { One, Two }`, `enum F⏎{⏎    A, B }`, and `class C { enum E { A, B }; // note }` gives today's `One, Two` / `A, B` / `A, B` layouts, with everything else equal to the updated examples. Only the member line breaks differ, which this change adds.
- RH5110 (change doc): `scripts/apply-fix.sh RH5110` on `class C<T> where T : class⏎{⏎    enum E { A, B }⏎}` gives the "Before" shown. The fix formats the whole type, so the nested enum changes with FMT-BREAK-065.
- RH5111: `scripts/apply-fix.sh RH5111` on `enum E⏎{⏎    A = 1, B =⏎        2⏎}` gives `A = 1, B = 2`. The target keeps its line and column (FMT-PIPE-017), so the result does not change. The test implementer may pin it.

## Output questions

_None beyond the change doc._ Each entry under *Visible output changes* of `sdd/changes/2026-12/enum-members-per-line.md` is the maintainer's to decide: the basic layout (option A of thoenissen/Reihitsu#2178), the comma-first input, the member behind a multi-line comment, the inactive branch, the RH5404 and RH5110 fix results, and the RH5404 page sentence. The comma-first and multi-line-comment cases are boundaries that the layout needs one way or the other. The change doc writes the reading that FMT-BREAK-038 and FMT-BREAK-060 already give the other lists; its *Alternatives considered* gives the other reading of each.

## Internal choices

- FMT-BREAK-065 goes in `line-breaks-declarations.md` (the members area), not in `line-breaks-lists-expressions.md`. The alternative was the lists area next to FMT-BREAK-060.
- Comma-first handling extends FMT-BREAK-038 rather than being restated in FMT-BREAK-065. The alternative was a second statement in FMT-BREAK-065.
- No code owner is added. The implementer decides which existing or new type implements FMT-BREAK-065, and keeps `sdd/specs/README.md` in sync if a new type is added.
- The rule page of RH5404 is updated. The alternative was to leave it, but its sentence "the members of an enum may stay together on one line" would then contradict what the fix produces.

## Follow-up candidates

**1 · Formatter — a type member behind a multi-line comment on the previous member's line**

Input:
```csharp
class C
{
    int _a; /* x
    y */ int _b;
}
```

Before (`main`): unchanged. FMT-BREAK-007 ("every member … MUST start its own line") is kept as written, because the code counts the line break inside the comment text. That differs from SHARED-BLANK-008, from FMT-BREAK-060 for switch arms (which breaks there today), and from FMT-BREAK-065 in this run.

After, A (recommended):
```csharp
class C
{
    int _a; /* x
    y */
    int _b;
}
```

After, B: unchanged (the spec states that a line break inside a comment's text counts for type members).

Why A: a member behind `*/` does not start its line by the shared definition, and the switch arms and enum members already follow it.

**2 · New-rule candidate (P11)**: no analyzer rule reports enum members that share a line between braces on lines of their own; RH5404's spec rules it out as a non-goal, and after this change the formatter rewrites it. This would be a specialized rule, not a widening of RH5404.
