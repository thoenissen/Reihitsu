Role: spec author
Commit: b3183c72
Verdict: change doc written

Two output questions are open (below). The draft holds the recommended option of each, so the run can go on to the skeptic; both need the maintainer's answer before the test implementer starts.

Change doc: `sdd/changes/2026-12/embedded-statement-own-line.md` (Draft).

**Numbers needed:** two rule IDs, RH5120 and RH5121 (placeholders), with RH5120-001 to -007 and RH5121-001 to -006. No new FMT-* number, no new SHARED-* number. If the coordinator hands out other rule IDs, they occur in both specs, both rule pages, the change doc, the ledger, `sdd/specs/README.md`, the package README, and the specs named under *Changed requirements*.

## Changed requirements

- RH5120-001 — An embedded statement on the line of its owner's header is reported — added
- RH5120-002 — An empty statement is not reported — added
- RH5120-003 — The diagnostic is on the whole embedded statement — added
- RH5120-004 — The fix moves the statement one level deeper than its owner — added
- RH5120-005 — The fix is withheld where the statement cannot keep its lines — added (output question 1)
- RH5120-006 — The fix is withheld behind a label with a comment in front of it — added
- RH5120-007 — A statement inside a non-verbatim interpolation is not reported before C# 11 — added
- RH5121-001 — An `else` on the line of the closing brace in front of it is reported — added
- RH5121-002 — The diagnostic is on the `else` keyword — added
- RH5121-003 — The fix moves only the `else` — added (output question 2)
- RH5121-004 — The `else` takes the column of its `if` statement — added
- RH5121-005 — A comment in front of the `else` withholds the fix — added
- RH5121-006 — An `else` inside a non-verbatim interpolation is not reported before C# 11 — added
- RH5403-001 — A block on one line is reported (was: A block with statements on one line is reported) — changed
- RH5403-003 — The fix lays out the statement — examples added, normative text unchanged
- FMT-BREAK-073, FMT-BREAK-074 — clarified: a body that is a part in the layout-only mode is moved too (existing behavior), and RH5120 reports the embedded statement
- FMT-STRUCT-001, SHARED-BRACE-001 — clarified: no rule reports the *missing braces* of these bodies
- Non-goals only: RH5103, RH5402, RH5403, `shared/statement-braces.md`

Also written: rule pages RH5120 and RH5121 (new) and RH5403 (an empty block is reported), two rows in the package README, the rows in `sdd/specs/README.md`, and the ledger. No existing diagnostic or code-fix text changes; the resource entries of the two rules are the implementer's. Titles: *Embedded statements must start on their own line*, *An else must start on its own line*.

## Examples for the tests

RH5120-001 to -007, RH5121-001 to -006, RH5403-001, RH5403-003 (the example of empty blocks, and the sentence about `if (x) { } else if (y) { … }` on one line). The change doc's item 7 is the case of the three rules together, in every order. Existing tests that assert that RH5403 does not report an empty block on one line change with RH5403-001.

## Examples checked

Nothing of this is built, so I ran the examples against a throwaway prototype of the three changes in a clone outside the repository (`/tmp`, not committed). It shows that the examples are reachable and agree with the unchanged formatter; it is no implementation to copy.

- Every C# block of RH5120, RH5121, and RH5403 — `scripts/compile-fixture.sh`: compiles, except the first block of RH5120-001, whose `fixed` needs `/unsafe`: parsed only, `CS9401` on the `unsafe` modifier.
- RH5120-001 to -007, RH5121-001 to -006, every RH5403 block — `apply-fix.sh --diagnostics-only`: the reported spans' starts are those marked. The interpolation blocks marked as unreported were run with `--lang-version 10`.
- RH5120-004, RH5120-005, RH5121-003, RH5121-004, every before/after pair of RH5403 — `apply-fix.sh`: the result is the second block, exactly; LF. CRLF gave the same for RH5120 and RH5403; the RH5121 prototype wrote LF always, so its CRLF result is not checked.
- RH5120-005, RH5120-006, RH5121-005 (comment in the gap), RH5403's comment-only block — `apply-fix.sh`: no fix offered. **Not checked:** the label-with-comment case of RH5121-005 (method `O`); the prototype has no guard for it.
- Rule pages RH5120 and RH5121 — `apply-fix.sh` on *Violation* gives *Correction*.
- Change doc item 7 — each of the six orders of the three rules, run to the end: the same expected layout.
- Change doc, *before* of items 3 and 6, and the outputs of the questions — `scripts/apply-fix.sh` and `scripts/format.sh` on `main`'s code, or the prototype where marked below.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, all because the rules and their tests do not exist yet: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

**1 · RH5120 (new) · Embedded statements must start on their own line — a statement whose later lines start under the header**

Input:
```csharp
using (var s = new MemoryStream()) using (var t = new MemoryStream())
{
    c--;
}
while (a) N(c,
    c);
while (a) if (c > 0)
          {
              c--;
          }
```

Before (`main`): nothing is reported about the line of the inner `using`, of `N`, or of the `if`. RH5204 reports the lines of the first block, and RH5203 the wrapped argument.

After, A (recommended) — all three are reported. The first two get no fix, because their later lines cannot move together with the statement; the third moves as one piece:
```csharp
using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream())
{
    c--;
}|}
while (a) {|RH5120:N(c,
    c);|}
while (a)
    if (c > 0)
    {
        c--;
    }
```

After, B — every one gets a fix; the first two are laid out like formatted code, but without new braces around them:
```csharp
using (var s = new MemoryStream())
    using (var t = new MemoryStream())
    {
        c--;
    }
while (a)
    N(c,
      c);
while (a)
    if (c > 0)
    {
        c--;
    }
```

After, C — every one gets a fix; the first two get braces, as when formatting the document:
```csharp
using (var s = new MemoryStream())
{
    using (var t = new MemoryStream())
    {
        c--;
    }
}
while (a)
{
    N(c,
      c);
}
while (a)
    if (c > 0)
    {
        c--;
    }
```

Why A: the fix never reformats the statement or adds braces, and starting the new line by hand is one key press.

For the lead: C is what the formatter's existing fallback writes (FMT-PIPE-035, *A part that cannot keep its lines*; run on the prototype). It conflicts with answer 2A, "adds no braces", and with some orders of the three fixes on the issue's input, which would then end in braces. B is derived by hand; it needs a change in the formatter, so that the fallback does not brace the part. A is a refusal of a rare class that `sdd/policy.md` allows without a question; I ask because two `using` headers on one line above a common block is a shape people do write, and no fix for it is a visible gap. No corpus hit. It touches RH5120-004, RH5120-005, and item 3 of the change doc; B and C retire RH5120-005 as a refusal.

**2 · RH5121 (new) · An else must start on its own line — a condition that spans lines behind the `else`**

Input:
```csharp
if (a)
{
    c++;
} else if (b
           && c > 0)
{
    c--;
}
```

Before (`main`): not reported. Formatting the document writes the result shown under B.

After, A (recommended) — only the `else` line moves; the later lines stay as written:
```csharp
if (a)
{
    c++;
}
else if (b
           && c > 0)
{
    c--;
}
```

After, B — the later lines of the condition move with the `else`, two columns to the left:
```csharp
if (a)
{
    c++;
}
else if (b
         && c > 0)
{
    c--;
}
```

Why A: it is the answer given for this fix, "moves only the `else`", read literally, and it leaves every other line of the code untouched.

For the lead: answer 5A gives A by its wording, but its example had no wrapped condition. B needs code that shifts the lines between the `else` and the next brace. It touches RH5121-003 and item 6 of the change doc.

## Internal choices

- The RH5120 fix is specified through SHARED-FIX-013: the owner is the construct; its header, the embedded statement, and the `while (…);` of a `do` are the parts. The unchanged formatter then gives the line break, the column, the shift of the later lines, and no braces. Alternative: a text edit of the fix's own, which would need its own rule for the lines it shifts.
- An owner that does not start its line (`c++; while (a) c--;`): the body stands one level deeper than the owner's own column, by FMT-PIPE-017 and the wording of answer 2A. Alternative: one level deeper than the line's start, which the RH5120 fix of an outer owner could not move as one piece.
- The RH5121 fix edits only the gap (SHARED-GAP-001), not through the formatter. As parts of the layout-only mode, the later lines of the `else` clause would move with the `else`, and those under its brace would end left of the line.
- The column of the `else` (RH5121-004): under a brace that starts its line, otherwise under the start of the chain on the `if`'s line. Alternative: the line's start, as FMT-PIPE-036 does; on the issue's input the `else` would stand under the `while`, and RH5120's fix would no longer be offered.
- RH5120-006 and the second condition of RH5121-005 reuse the class RH5403-003 states for a label with a comment in front. They matter only inside an interpolated string that spans lines; everywhere else SHARED-FIX-017 withholds already.
- For `if (a) while (b) c--;`, the RH5120 fix applied before the RH5405 fix leaves a body that RH5406 reports without a fix (SHARED-BRACE-003). The RH5403 fix leaves the same state today for `if (a) while (b) { c--; }`. Not specified.
- The rule pages do not mention a withheld fix.

For the implementer:

- `Reihitsu.sln` lists each rule page; the two new ones are missing there.
- The entry point drops a part that cannot keep its lines without telling the caller. RH5120-005 needs that verdict from the formatter (FMT-PIPE-031 states the principle), not a second statement of the condition in the fix.

## Architecture findings

- A third list of the statements that own an embedded statement. `squad/deferred/embedded-statement-owner-list-copies.md` records two private copies, in `SyntaxIndentationUtilities` (Core) and in `LineBreakContainedBlockRewriter` (formatter). RH5120 needs the seven-statement list as well, in the analyzer and in the fix. One owner in `Reihitsu.Core` that all of them read avoids a third and a fourth copy; the Core copy also lists `if` and `else`, so the owner has to serve both sets.

## Follow-up candidates

_None_ beyond the one in `00-lead.md`.
