Role: spec author
Commit: 99c741f
Verdict: #2250: spec written; #2232: spec written

This is a revision of the draft in f98b44f. It follows the maintainer's answers recorded in `00-lead.md`: Q10 A, Q11' yes, Q12' C, and Q13 yes (2A withdrawn, RH5204 unchanged). It also carries out decisions 3 and 4 as far as they concern the specs. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only.

The change doc `sdd/changes/2026-12/embedded-statement-lines.md` is now `Status: Accepted`, as the lead instructed. It has seven visible output changes:
- Item 5 is extended with `case 1: K:` and `c++; J:`.
- The old item 7 (RH5204) is gone.
- The new item 7 is the switch bracing (Q10 A).

`Decisions` and `Alternatives considered` record Q10, Q11', Q12', Q13, and decision 4.

## thoenissen/Reihitsu#2250

### Changed requirements

- FMT-BREAK-070 — changed against the draft:
  - Decision 3: the comment sentence now says the gap is judged as the earlier phases leave it. When documentation comments are parsed, a `/** */` in the gap has already been moved by the documentation-comment phase, so the gap holds a line break. With parsing off, it stays behind the header.
  - Q10 A: a sentence that the line break counts for FMT-SWITCH-003, so FMT-SWITCH-001 braces the switch.
  - A new switch example, and a `Why:` clause for Q10.
  - `Uses` gains FMT-SWITCH-001.
- FMT-BREAK-071, FMT-INDENT-004 example, and the non-goals of `line-breaks-statements.md` — unchanged from the draft.
- FMT-SWITCH-003 — clarified. Its list of line breaks that FMT-BREAK adds now names FMT-BREAK-070's, and `Uses` gains FMT-BREAK-070. The normative rule is unchanged.

### Examples for the tests

The examples of FMT-BREAK-070 (now five, including the new switch example), FMT-BREAK-071 (two), and the FMT-INDENT-004 example. Change-doc items 1–4, 6, and 7 repeat them.

### Examples checked

- The new FMT-BREAK-070 switch example (= change doc item 7), checked with `scripts/format.sh` on a copy under `/tmp/esl4/`:
  - Today's output for the input equals the change doc's "before": the switch stays unbraced and `while (a) a = false;` stays on one line.
  - The output block formatted again is unchanged except for the final newline, so it is stable. It compiles.
- The other FMT-BREAK-070 and FMT-BREAK-071 examples are unchanged from 02-spec-author, which checked them.

### Output questions

_None._ Q10 A decides the switch case.

### Internal choices

- The Q10 consequence is stated inside FMT-BREAK-070, with an example, and as a clarification of FMT-SWITCH-003. There is no new requirement. The alternative was an exception or an example in `switch-case-braces.md` alone.

### Follow-up candidates

_None_ beyond F1, F4, and F5 in `00-lead.md`.

## thoenissen/Reihitsu#2232

### Changed requirements

- RH5204-007 — removed (Q13). It was a draft ID that was never merged: I reverted `analyzer/RH5204.md` to `origin/main` and took the ID out of `requirement-ids.txt`. RH5204 does not change.
- FMT-PIPE-041 — rewritten (Q11', decisions 3 and 4). The new title is "A statement behind a label is laid out from the first label on its line".
  - The anchor is the column of the first label on the target's line. It is found by walking outward through each labeled statement whose statement stands on its colon's line, and it is the label of the outermost one.
  - Three conditions, each stated with both sides: the target is the labeled statement's statement; the target is on the colon's line; and the label is the first one on the line (`A: B:`, `A:` ⏎ `B:`, `case 1: K:`, `c++; L:`).
  - The false sentence about RH3208 is replaced. `FormatNodeInDocumentWithContextAsync` gives the same columns when the context is the first label's labeled statement, which is how the RH3208 fix calls it.
  - A new example: `case 1: K: if` puts the braces at 20, and `c++; L: if` at 13.
- FMT-PIPE-017 — the exception sentence now names the column the label exception uses: the first label, not the line start.
- FMT-PIPE-018 — the sentence "Only for the `if` of an `else if` target…" now names both exceptions. The draft had left it stale.
- FMT-PIPE-024 — the fact row is renamed from "Line-start layout" to "Depth anchor". It is a column, or none: the line-start column for an `else if`, and the first-label column for a statement behind a label. The indentation bullet and the "No fact describes…" sentence follow.
- RH3208-003 — changed (decision 4). The block is laid out from the first label on the line "as FMT-PIPE-041 states", and the rule is no longer restated there. `Uses` gains FMT-PIPE-041. The output does not change: `apply-fix.sh RH3208` already puts the braces under `L` for `case 1: L: int F() => 1;` (column 20) and under `K` for `c++; K: int G() => 1;` (column 13).
- RH5403-003 — changed:
  - The label example's lead-in now says "under the first label on that line" and names the `case 1: K:` and `c++; L:` columns.
  - The paragraph about `a++; if` and `while (b) if` (Q12' C, the output on `main` is kept) gains one sentence: whole-document formatting moves such an `if`, so RH5204 reports the braces the fix leaves there.
  - `Uses` gains FMT-BREAK-070.
- FMT-PIPE-036 — unchanged from the draft.

Rule pages are unchanged. The RH5403 result changes only behind a label, which is a corner case. RH3208's output does not change.

### Examples for the tests

- FMT-PIPE-041: three examples. The label example, the comment example, and the new example with the `case` label and the preceding statement.
- RH5403-003: the label example.
- The test implementer should note that the existing test `FixOfAnIfBehindALabelPutsTheBracesUnderTheIf` pins the old column.
- For the new FMT-PIPE-041 example, RH5204 reports the fix's braces under `K` and `J`. The maintainer accepted this (Q11', Q13). A test that asserts "no other diagnostics" on that result must not include RH5204.

### Examples checked

All of these use fixtures under `/tmp/esl4/`, LF and CRLF.

- Change doc item 5 (RH5403):
  - `scripts/apply-fix.sh RH5403` on the input gives `fixed`, and the result equals the "before" block. Today the braces stand under the keyword at 11, 14, 23, and 16.
  - The "after" block compiles (`compile-fixture.sh`).
  - `--diagnostics-only RH5204` on the "after" block reports exactly four diagnostics: the braces under `K` (lines 26 and 28) and under `J` (lines 33 and 35). Nothing is reported under `L`, `D`, or `A`. The change doc states this.
  - Whole-document formatting of the "after" block moves `K:` and `J:` to lines of their own, and braces the switch section.
- FMT-PIPE-041, new example (`/tmp/esl4/d`):
  - The RH5403 fix today gives the same lines with the braces at 23 and 16.
  - The example's output compiles and has no RH5403 diagnostic.
- FMT-PIPE-041, first example and comment example (`/tmp/esl4/r5403`, `/tmp/esl4/pred`):
  - Today's results differ from the examples only in the brace, `else`, and `while` columns.
  - The outputs compile, and RH5204 reports nothing on them.
- RH3208-003 (`/tmp/esl4/r3208`): today's fix output already matches the new text (braces at 20 and 13).
- `scripts/test.sh --project architecture`: 330 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-BREAK-070, FMT-BREAK-071, and FMT-PIPE-041, which have no covering test yet; that is the test implementer's work. The ledger sort check passes.

### Output questions

_None._ Q11' decides the anchor for every case through its rule, "the first label of the line". That covers `c++; L: if (a) { … }` (braces under `L`, column 13) as well. The maintainer did not see that case, but the rule gives one output. RH5204 reports those braces, as it reports the fix's `c++; if` result, which the maintainer confirmed in Q13.

### Internal choices

- **The first label is found by the colon-on-the-line condition.** This is the same as the RH3208 fix's `GetLineStartingLabel` walk, which goes on while the held statement is not first on its line. The two could differ only for a label behind the closing line of a multi-line comment. Decision 4 asks for one owner, so the implementer should make one helper serve both fixes. Whether RH3208 keeps its call through the context entry point is the implementer's choice. The spec covers both entry points. If RH3208 switches to `FormatNodeInDocumentAsync`, the RH3208 examples in FMT-PIPE-017 (pipeline.md, "the second way" and its other side) would need another caller.
- **FMT-PIPE-024 fact.** It is renamed to "Depth anchor" and carries a column instead of a flag. The alternative was two flags plus the label column. The code's names (`RootElseIfLine`, `ComputeElseIfLine`, `ShiftToRootFirstTokenColumn`) and their summaries now describe only the `else if` case (FC-031). Renaming them is the implementer's job.
- **Continuation lines.** FMT-PIPE-041 keeps FMT-INDENT-034 as it stands, so continuation lines are measured from the line-start column, not the label column. No answer covers a wrapped condition behind `case 1: K:`. I left existing behavior unchanged rather than widen it.

### Follow-up candidates

- F3 (RH3208-003 text) is resolved by this revision. The lead can drop it from the register list.
- F2 and F5 are unchanged (in `00-lead.md`).

## Whole run

- Files: `sdd/changes/2026-12/embedded-statement-lines.md`, `sdd/specs/analyzer/RH3208.md`, `analyzer/RH5204.md` (reverted to `origin/main`), `analyzer/RH5403.md`, `formatter/line-breaks-statements.md`, `formatter/pipeline.md`, `formatter/switch-case-braces.md`, `requirement-ids.txt`, and this handover.
- No change to `sdd/specs/README.md`, because no code owner changed.
- The timing-log prefix was used on every script run (apply-fix, format, compile-fixture, architecture tests).
