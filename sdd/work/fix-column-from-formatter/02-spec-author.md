Role: spec author
Commit: 2763db2
Verdict: spec written

I wrote the draft on the maintainer's answers recorded in `00-lead.md`: Q1 = B and Q2 = A. The prompt carried no intended fix. How a fix obtains the column is not specified. That is still the skeptic's premise check and the implementer's choice. The spec states the output only.

Files (commit 0d00d24):
- change doc `sdd/changes/2026-12/moved-statement-column.md` (`Status: Draft`)
- `sdd/specs/shared/statement-blank-lines.md`
- `sdd/specs/shared/blank-line-after-brace-fixes.md`
- `sdd/specs/analyzer/RH5103.md`
- `sdd/specs/analyzer/RH3208.md`
- `sdd/specs/requirement-ids.txt`

No rule page changed (see *Internal choices*).

## Changed requirements

- SHARED-STMT-007 — A moved statement takes the column one level below the line its list opens on — **added**. This is the one statement of answer B. The line a list opens on is the line of the block's `{`, or the line on which the switch section's first label starts. That holds when other code stands in front of the `{` or the label on its line, and when the label continues on further lines. The line's column is the column of its first non-whitespace character, whether code, a comment, or the rest of a comment. The column does not depend on the preceding statement's line, on the siblings' columns, or on whether the block is inside an initializer, so the fix is never withheld for lack of a column. A coverage sentence leaves a tab in front of that line unspecified.
- SHARED-STMT-004 — The fix inserts one blank line above the statement and its comments — **changed**. The column paragraphs, the refusal inside an initializer or anonymous object, the initializer part of `Why:`, and the five initializer examples are deleted. A moved statement now takes the column SHARED-STMT-007 states. The blank-line placement and its examples are unchanged.
- SHARED-AFTERBRACE-002 — A statement behind a comment that holds every line break moves below it — **changed**. The column is now SHARED-STMT-007's. The initializer refusal paragraph and its `Why:` part are deleted. The two "no code fix is offered" examples are replaced by one offered example: the wrapped argument inside an initializer.
- RH5103-003 — The fix moves the statement onto its own line — **changed**. The indentation is SHARED-STMT-007's, whatever the preceding statement is and wherever it starts. The old block and switch case list and its coverage exclusions are gone. The example gains `if (x > 1)\n    M(); M(); M();` and a method `O` with off-column statements. Its `case 7` output changes from column 16 to column 20.
- RH5103-005 — No fix in a block whose opening brace is on the line — **clarified**. The normative text is unchanged, as Q2 = A requires. Only `Why:` is reworded, because the old reason ("the line shows no column to copy") no longer holds under SHARED-STMT-007.
- RH3208-002 — **changed**. The clause "and is not offered in the initializer cases that requirement withholds it for" is deleted.
- `Uses` rows:
  - SHARED-STMT gains FMT-INDENT-001, FMT-INDENT-002, FMT-INDENT-028, and SHARED-FIX-006.
  - SHARED-AFTERBRACE gains SHARED-STMT-007.
  - RH5103 drops FMT-INDENT-003 and gains SHARED-STMT-007.
- The intro of the SHARED-STMT spec names the new requirement and its users.

## Examples for the tests

- **SHARED-STMT-007**, three examples:
  - RH5002 inside an initializer: behind a comment tail, and next to a sibling 2 columns off. Both `if`s go to column 16.
  - RH5002 in a method body:
    - lambda block laid out under the lambda: column 28;
    - `if (a > 0) {`: column 12;
    - `case 1: break; case 2: …`: column 16;
    - `switch (a) { case 3: …`: column 12.
  - RH5029 inside an initializer, two sections whose labels continue on a second line: both declarations go to column 24. These were withheld until now.
- **SHARED-AFTERBRACE-002**: the new initializer example (wrapped argument, RH3208). `M();` goes to column 16, and the converted block is laid out from the column of `int` (32).
- **RH5103-003**: the rewritten example. The embedded-`if` line, `case 7` and `O` changed. Every other line is as before.
- The tests that pin the deleted refusal need updating: SHARED-STMT-004's withheld examples (comment tail, label continuation with no own-section statement) and SHARED-AFTERBRACE-002's (label continuation, wrapped argument). The skeptic also asked for the RH5103 tests that pin today's column for:
  - the embedded statement;
  - an off-column predecessor;
  - a switch on one line;
  - labels off the depth.

`scripts/test.sh --project architecture`: 294 pass and 1 fails. The one failure is the expected `SHARED-STMT-007: no test covers it`, which the test implementer closes. The Uses, ledger and structure checks pass.

## Examples checked

Fixtures are under `/tmp/sa02/ex/in` (inputs, without markup) and `/tmp/sa02/ex/out` (outputs as in the spec).

- `scripts/compile-fixture.sh` on both directories: 5 of 5 compile in each.
- `scripts/apply-fix.sh --diagnostics-only`:
  - RH5002 on S7a: 2 diagnostics, on the two `if`s.
  - RH5029 on S7c: 2 diagnostics, on `var y` and `var z`.
  - RH3208 on A2: 1 diagnostic.
  - These match the markup.
- Today's code-fix output, from `scripts/apply-fix.sh`, LF and CRLF alike:
  - SHARED-STMT-007 initializer example (RH5002): no fix offered.
  - SHARED-STMT-007 method-body example (RH5002): columns 12, 12, 16, 16. Under the spec they become 28, 12, 16, 12. The blank lines and the untouched lines match today's output.
  - SHARED-STMT-007 RH5029 example: no fix offered.
  - SHARED-AFTERBRACE-002 initializer example (RH3208): no fix offered. The converted block's layout comes from the same shape in a method body, where the fix is offered today: `{` sits at the column of `int` and `return` 4 deeper. I carried that layout over to column 32. The moved statement is derived and has not been run.
  - RH5103-003 (`--max-iterations 40`): today's output is identical to the spec's output except for the three changed lines: embedded 12 → 8, `case 7` 16 → 20, `O` 10 → 8.
- Change-doc items 4, 7, 8 and 9 were measured today with RH5002 and RH5103:
  - misindented `{`: 8;
  - `case 7`: 16;
  - switch on one line: 16 for both rules;
  - label in column 14: 16.
  - The "after" columns are derived from SHARED-STMT-007.
- The B outputs are not built yet. Their unchanged parts match today's output.

## Output questions

### Q3 — The column of a switch section whose first label does not start its line

This case follows the Q1 answer to the letter. I raise it because the output looks off.

The 01 handover's reading B named this consequence ("a switch section's first label that stands behind other code on its line … uses that line"), so the answer gives exactly one output and the spec is written on it. This is not a blocker; the verdict stays `spec written`. Requirements: SHARED-STMT-007, RH5103-003. The lead decides whether the answered pattern settles it or whether it is asked.

Input 1 (RH5103):
```csharp
        switch (x)
        {
            case 6:
                break; case 7: M(); break;
        }
```
- Before (today): `break;` goes to column 16, under section 6's `break;`.
- After A (as answered, written in the spec): column 20, one level below the line on which `case 7` starts, which a statement of section 6 starts.
- After B: column 16, two levels below the line of the `switch` statement's `{`.

```csharp
// A
            case 6:
                break; case 7: M();
                    break;
// B
            case 6:
                break; case 7: M();
                break;
```

Input 2 (RH5002; RH5103 behaves the same way):
```csharp
        switch (a) { case 3: a++; if (a > 3) { } break; }
```
- Before (today): `if` goes to column 16. That is the formatter's statement column for the section.
- After A: column 12. That is the column the formatter gives the labels.
- After B: column 16.

The boundary: wherever the first label starts its line at one level below the switch's `{` line, A and B give the same column. That covers `case 1: break; case 2: …` (both 16) and a label that continues on a second line (both 24 in the RH5029 example). They differ only when the first label stands behind other code, or when labels stand off the depth: labels in column 14 give 18 under A and 16 under B.

Recommendation: A, the answer as given. These are shapes RH5103 already reports (two sections on one line, a switch written on one line). A keeps one principle for blocks and sections, with no case list. B would need a second definition of the opening line just for switch sections.

## Internal choices

- **Where the rule lives:** SHARED-STMT-007 is in `shared/statement-blank-lines.md`, referenced by SHARED-AFTERBRACE-002 and RH5103-003. The alternative is a new one-requirement shared spec, which would need a new prefix and an index row.
- **Tabs:** a tab in front of the list's opening line is left unspecified by a coverage sentence. Today the initializer path copies the whitespace and the depth path writes spaces. The alternative is to count a tab as one column, as FMT-PIPE-017 does.
- **RH5103-005 `Why:` reworded**, normative text unchanged. The alternative was leaving a `Why:` that contradicts SHARED-STMT-007.
- **Deleted examples:**
  - The SHARED-STMT-004 initializer examples whose output does not change are dropped rather than moved: label continuation with `break;` below, and `/* note */ Method(1);` with `case 1: break; case 2:`. SHARED-STMT-007's examples cover the principle.
  - Existing tests tagged SHARED-STMT-004 for them stay valid.
- **Rule page `documentation/rules/RH5103.md` left alone.** It says: "After applying the fix inside a `switch` that is written on a single line, or whose `case` label spans several lines, check the indentation of the moved statement." Under SHARED-STMT-007 the label case now gives the formatter's column whenever the label stands at the depth, so that half is no longer needed. The single-line switch still gives a column the formatter would move (Q3), so that half still applies. This is a corner-case hint, not the normal case. If the lead prefers, the label half can be dropped after Q3.
- **Issue goal:** the "Done when" item reads "no longer compute an indentation column themselves". The spec does not decide that mechanism. If the column is read from the line rather than obtained from a formatter call, the output goal is met but the mechanism goal is not; that is the lead's call on an `agent-filed` goal.

## Follow-up candidates

### RH5011 · break-Statement should be followed by a blank line — column of a statement moved off a label-led `break` line

Not among the run's issues. RH5011-005 indents the moved statement like the `break` line, so a `break` behind a label puts the next statement in the label's column. Measured with `scripts/apply-fix.sh RH5011`; the fixture compiles.

Input:
```csharp
        switch (a)
        {
            case 1: a++; break; a--;
            default:
                break;
        }
```
Before (today):
```csharp
            case 1: a++; break;

            a--;
            default:
```
- After A: unchanged; RH5011-005 stays as written.
- After B (recommended): the column SHARED-STMT-007 states, here 16.

```csharp
            case 1: a++; break;

                a--;
            default:
```
Why B: the moved statement belongs to the section's list, as in every other fix that moves a statement.
