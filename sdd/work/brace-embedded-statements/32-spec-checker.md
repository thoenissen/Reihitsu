Role: spec checker
Commit: 61a1a8f
Verdict: consistent

Scope: repair round 2 only (decision 19, the test change of 61a1a8f, handover 29). No build and no test run, because a validator is running in this tree.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Expected output against the specs

- The empty body of `while (b)` gets braces and its `;` stays inside (FMT-STRUCT-001, *Whatever statement the body is*; its `while (a) ;` example). FMT-STRUCT-003 refuses nothing here: there is no directive. The braces and the first token behind `{` take their own lines (FMT-BREAK-002).
- The second `;` follows the `while` statement in the same list. That statement now ends in `}`, so SHARED-BLANK-003, applied by FMT-BLANK-005 (a pair written on one line included), asks for a blank line, and FMT-BREAK-006 then gives the `;` its own line.
- `i++;` behind that empty statement starts its own line without a blank line (FMT-BREAK-006).
- The label and `for` parts are unchanged.

## FMT-BREAK-006 for an empty loop body that gets braces

It holds as stated. The `;` inside the braces is the first statement of a block, not "an empty statement behind another statement". The `;` behind the braces is one, is left as written "unless a requirement of FMT-BLANK asks for a blank line between the two", and FMT-BLANK-005, which the sentence names, does. Its two input `;` are no longer "empty statements in a row" of one list. Neither its text nor its examples state anything about an unbraced loop body.

## Checked
1. ok: the repair changes no intended behavior.
2. ok: the expected output follows from the requirements above; no spec change needed.
3. ok: no ID added or removed by the repair.
4. ok: no spec header touched by the repair.
5. ok: no user documentation touched by the repair.
6. ok: the repair raises no output question; decision 19 rests on batch 1, 2A.
7. ok, not re-run: the repair touches no file under `sdd/specs/`; handover 29 reports the architecture project green (368) and `27-validator.md` 368/368.
8. ok: the test carries `[Requirement("FMT-BREAK-006")]` and now `[Requirement("FMT-STRUCT-001")]`, as the table of handover 29 names; its documentation comment matches the expected output.
9. ok: `sdd/work/` holds this run's directory (only that directory was listed).
