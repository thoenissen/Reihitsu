Role: spec author
Commit: eb465410bab7284416a2f15dfdfec69a4829eb92
Verdict: spec written

Written on the maintainer's answers 1A and 2A in `00-lead.md`, which override the issue text. Only the `else if` case changes; the issue's member-body target, its line break in front of a target, and its retirement of an `else if` input fact are not requested (no such fact exists) and are recorded as rejected alternatives in the change doc. My prompt carried no intended fix or suspected cause to set aside.

Change doc: `sdd/changes/2026-12/else-if-target-under-else.md` (`Status: Draft`), five visible output changes, all RH5403 code-fix results; whole-document formatting and the rule page are unchanged.

## Changed requirements

- FMT-PIPE-036 — The `if` of an `else if` target is laid out from its `else` — added (`sdd/specs/formatter/pipeline.md`, placed between FMT-PIPE-017 and FMT-PIPE-018; ledger line added).
- FMT-PIPE-017 — Node-level targets take their columns from the indentation phase — changed: one sentence names the FMT-PIPE-036 exception to "a line placed by the depth keeps its place relative to the first token".
- FMT-PIPE-023 — Node-level entry points format a detached root — changed: the `else if (y) // note` example's braces move from column 13 to column 8, and the sentence under it points to FMT-PIPE-036.
- FMT-PIPE-024 — Node-level input facts are plain values — changed: new table row *Else column* (`FormatNodeInDocumentAsync` only), the indentation-phase bullet reads it, and the "No fact describes the code in front of the root…" paragraph and the Why admit it.
- RH5403-003 — The fix lays out the statement — clarified: an `else if` example added (and a prose line for the other side); normative sentence unchanged. `Uses` gains FMT-PIPE-036.

## Examples for the tests

- FMT-PIPE-036: all seven examples (five changed results, two other-side examples that keep today's output). They are RH5403 fix results; a formatter-level test can call `FormatNodeInDocumentAsync` on the `if` of the `else if` (layout-only mode with the statements as parts, as RH5403 passes it).
- FMT-PIPE-023: the changed `else if (y) // note` example.
- RH5403-003: the new `else if` example.
- Tests that pin today's column 13 and will have to change: `ReihitsuFormatterDetachedRootTests.ElseIfTargetKeepsTheLineCommentBehindItsCondition` and `ElseIfTargetKeepsTheBlockCommentBehindItsCondition` (`tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterDetachedRootTests.cs`, expected strings at lines 99 and 115). `ElseIfTargetWithContextKeepsTheLineCommentBehindItsCondition` (context entry point) already expects column 8 and is outside FMT-PIPE-036.
- `scripts/test.sh --project architecture` fails only `EveryRequirementOfAnEnforcedSpecIsCovered`: `FMT-PIPE-036: no test covers it`. All other 281 architecture tests pass (Uses, ledger, structure).

## Examples checked

Fixtures outside the repository: inputs `/tmp/sa1521b/in`, new outputs `/tmp/sa1521b/out`, today's results `/tmp/sa1521b/before` (patched from the fix's LF diffs), whole-document results `/tmp/sa1521b/doc`, FMT-PIPE-023 example `/tmp/sa1521b/p23`.

- All inputs: `scripts/compile-fixture.sh /tmp/sa1521b/in` — 7 compiled. All outputs: `scripts/compile-fixture.sh /tmp/sa1521b/out` — 7 compiled.
- Today's results: `scripts/apply-fix.sh RH5403 /tmp/sa1521b/in` — 14 fixed (LF and CRLF), no invalid result. Every *before* block of the change doc matches it byte for byte (extracted and diffed).
- FMT-PIPE-036 changed examples (`a_elseif`, `b_chain`, `c_sameline`, `f_comment`, `d_anchor`): not built; the outputs compile, and their unchanged parts (the `if` line, the condition, `2))` in column 19 under `1`) match today's fix output. Brace columns: 8 in `a_elseif`, `b_chain`, `f_comment`, `d_anchor`, which is what `scripts/format.sh` on `/tmp/sa1521b/doc` gives for those four; 19 in `c_sameline` (the `else`'s column; document formatting breaks the line there, so it has no comparable column). The change doc's *input* and *after* blocks were extracted and diffed against these fixture files: all match.
- FMT-PIPE-036 other-side examples (`g_stmt`, `e_ownline`): match today's fix output exactly (`diff` against `/tmp/sa1521b/before`).
- FMT-PIPE-023 example: today, through the scratch harness `/tmp/sa1521/harness` (`FormatNodeInDocumentAsync` on the second `IfStatement`) — braces in column 13; the new output (column 8) compiles (`scripts/compile-fixture.sh /tmp/sa1521b/p23`, 2 compiled).
- RH5403-003 new example: the same input and output as `a_elseif`. The prose cases `while (b) if (a)` (column 18) and `L: if (a)` (column 11) are from `/tmp/sa1521/q`, verified by the first spec author with `apply-fix.sh`.

## Output questions

**1 · Code fix of RH5403 · Statement must not be on a single line — an `if` on its own line below its `else`**

Not blocking: the spec is written on A. It is the other side of the `else if` boundary, which the confirmation question did not show.

Input:
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else // c
            if (y) { M(y, x); }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else // c
            if (y)
            {
                M(y, x);
            }
    }
}
```

After, A (recommended): unchanged, as *Before*: the braces stand under the `if`.

After, B: the braces and the body under the `else`, while the `if` keeps its line:
```csharp
        else // c
            if (y)
        {
            M(y, x);
        }
```

Why A: the `if` starts its own line, so the fix lays it out like any other statement on its own line and puts the braces under it. (Formatting the whole document moves this `if` under the `else` in column 8, and with the `if` already there both options give the same output; they differ only when the author indented the `if`.)

Requirement IDs: FMT-PIPE-036 (second condition), FMT-PIPE-017.

## Internal choices

- **A new requirement, not a change of FMT-PIPE-017's sentence.** The `else if` rule has its own reason (FMT-INDENT-004 and the maintainer's decision), so it is FMT-PIPE-036, and FMT-PIPE-017 names it as its one exception. Alternative: fold it into FMT-PIPE-017.
- **The boundary is stated by the syntax tree:** the target is an `IfStatementSyntax` whose parent is an `ElseClauseSyntax`, and the `else` keyword stands on the `if` keyword's line. `else /* a⏎ b */ if` (the `if` behind the last line of a multi-line comment) fails the second condition and stays under FMT-PIPE-017's existing multi-line-comment rule (offset zero); I did not write an example for it.
- **A new fact, *Else column*, in FMT-PIPE-024.** The phases see a detached root (FMT-PIPE-023) and cannot read the `else`; FMT-PIPE-024 says the facts are complete, so the fact is listed. The fact's name and type are the implementer's. Alternative rejected: reusing the first-token column with the `else`'s column, which would move a line aligned to an anchor on the condition's line (`d_anchor` pins that).
- **Only `FormatNodeInDocumentAsync`.** No caller passes the context entry point an `else if` target or context (callers checked: RH5111 and RH3208 only). FMT-PIPE-036 says so in a coverage sentence.
- **Answered-pattern cases the lead should record next to answer 1A** (each follows "braces under the `else`" with exactly one output): the trailing `else` of the chain under the first `else` (`b_chain`); an `else` behind other code, braces in its column 19 (`c_sameline`); a `/* c */` between `else` and `if`, braces under the `else` (`f_comment`); an anchored line of the condition keeps its alignment (`d_anchor`).
- **FMT-BREAK-002 left alone.** Its sentence that a node-level entry point places the braces of a member-body target contradicts FMT-PIPE-018 for a body whose `{` shares the declaration's line, but no caller passes such a target (`01-spec-author.md`, Internal choices). Under *Supported inputs* that case needs no spec decision, so I did not narrow the sentence. Alternative: add "apart from the line break in front of the target's first token, which FMT-PIPE-018 keeps".
- **Rule page `documentation/rules/RH5403.md` unchanged:** the normal case (a statement starting its line) is unchanged, and the `else if` column is a corner of the fix's layout.
- **Code fixes affected:** RH5403 only. It is the one fix that passes a statement to `FormatNodeInDocumentAsync`; the other callers pass members, expressions, lists, or lambdas (list in `01-spec-author.md`).

## Follow-up candidates

_None_ beyond the one already in `00-lead.md` (answer 2A: whole-document formatting of `while (b) if (a) { … }` and `L: if (a) { … }`).
