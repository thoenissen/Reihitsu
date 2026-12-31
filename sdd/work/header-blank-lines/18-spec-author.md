Role: spec author
Commit: dbf328ec
Verdict: spec written

Repair round 1: findings 1 to 3 of `17-spec-checker.md`, as decisions 14 to 16 settle them. No new ID. **One premise of decision 15, "as implemented", does not hold for every input, so the implementer has work left** (next section).

## Code that does not meet decision 15 yet

The formatter leaves out the blank line above a comment below skipped text for some inputs only. No check on the skipped text decides it: the result changes with what else the gap holds. The mechanism was not traced. Run on `dbf328ec`:

| Input | Output today | Required now |
|---|---|---|
| `using System;` / `#pragma foo` / `)` / `// c` / `class C;` | unchanged | unchanged |
| `using System;` / `#pragma foo` / `) // note` / `// c` / `class C;` | blank line above `// c` | unchanged |
| `using System;` / (blank) / `#pragma foo` / `)` / `// c` / `class C;` | blank line above `// c` | unchanged |

The second row was also run behind a file attribute list, behind a namespace head, and between two members, and the third behind a file attribute list; in front of a switch section, a second `)` line has the same effect. All get the blank line. The base `27e63c0` writes it in all of them too. FMT-BLANK-011's insertion is in `BlankLineTriviaBoundaryRewriter.EnsureBlankLineBeforeFirstComment`; `GapSeparationPoints.HoldsSkippedText` is the existing check. A comment above the skipped text gets no blank line today in any gap tried.

The alternative for the lead is to overrule decision 15 for such comments and let FMT-BLANK-011 hold there. That needs code as well, for the first row, so the decision was followed.

## Changed requirements

- FMT-BLANK-026 — changed: the refusal in a gap with skipped text covers the blank line of FMT-BLANK-011 too; the blank lines of FMT-BLANK-013 are named as not withheld.
- FMT-BLANK-011 — changed: refers to FMT-BLANK-026 for these gaps.
- SHARED-HEADER-006 — clarified: for an error about something missing, the element it is missing from decides, not its position (decision 14). The *Why* names the blank lines that are withheld (decision 16).

Change doc: *What*, the introduction of the visible output changes, 12, 15, and two entries of *Decisions* say the same. Change 15 shows a comment and a region directive. The rule pages stay.

## Examples for the tests

- FMT-BLANK-026: the four unchanged gaps with a comment, and the region directive. The third and the fourth comment example fail until the code follows.
- SHARED-HEADER-006: the `where` / `async` / `: x` example, reported.

## Examples checked

`scripts/compile-fixture.sh`, and `scripts/format.sh` twice, on the base and on `dbf328ec`:

- FMT-BLANK-026, `)` / `// c` behind the using block, and `// c` above the skipped text between two members: compile; match.
- FMT-BLANK-026, `) // note` / `// c` behind a file attribute list, and a blank line above the directive: compile; not built (table above).
- FMT-BLANK-026, the region directive below skipped text: compiles; matches on both commits; a second pass changes nothing.
- Change doc 15, the comment: compiles; "before" matches the base; "after" is not built.
- SHARED-HEADER-006, the missing type name: does not compile by design (CS1031 at (1,14), and CS1003, CS1002, CS1022, CS0246, CS1001 behind it). `apply-fix.sh` refuses it as `parse-error`, so the analyzer was run on it from a disposable program: RH5051 on the using directive, as shown.
- `scripts/test.sh --project architecture`: passes (375).

## Output questions

_None._ Notes for the lead:

- With decision 15 the formatter takes away more of `main`'s blank lines: the PR's example for decision 13 should include a comment.
- RH5020 reports a comment without a blank line above it in such a gap (run), so formatted code can carry that warning there. The *Why* of FMT-BLANK-026 says so.

## Internal choices

- The refusal for comments stands in FMT-BLANK-026, and FMT-BLANK-011 only refers to it. The alternative, stating it in FMT-BLANK-011, would give one refusal two owners.
- It covers only the gaps FMT-BLANK-026 is about, as decision 15 says; the statement gaps are a follow-up candidate.

## Follow-up candidates

Both concern text the parser skips without a compiler error; `main` has the same code. No user code is damaged; no corpus hit. Mark: `register`.

- FMT-BLANK-011 in front of a statement: `a++;` / `#pragma foo` / `)` / `// c` / `a++;` gets no blank line above `// c`, and with a second `)` line it gets one. Readings: always, or never as in the gaps of FMT-BLANK-026. Recommendation: never.
- FMT-BLANK-013 for a region directive above the skipped text: `using System;` / `#region R` / `#pragma foo` / `)` / (blank) / `class C;` stays unchanged, and RH5031 reports the `#region`. Readings: write the blank lines, as below the skipped text, or leave them. Recommendation: leave it as written.
