Role: spec author
Commit: 97782b3
Verdict: change doc written

The draft of 1a5af3a is amended to the answers of batch 2 and to rows 1 and 2 of *Decisions taken*. The change doc is `Accepted`. RH5128, RH5129, and RH5130 stay as they are; no file of the draft called them provisional. The prompt carried no intended fix and no suspected cause.

A second pass carried out the answer to question 6. No output question is open, and every test can be written.

Files: `sdd/changes/2027-01/constraint-lines.md`, `sdd/specs/analyzer/RH5128.md`, `RH5129.md`, `RH5130.md`. The rule pages, the package README, the index, and the ledger needed no change: no requirement was added, and the answers changed nothing that the pages say.

## Changed requirements

All of them are new on this branch; "changed" is against 1a5af3a.

- RH5128-004, RH5130-004 — the fix lays out the constraint clause — changed: comments and directives are treated as RH5129-005 states, and the fix is withheld exactly where RH5129-005 withholds it
- RH5128-005, RH5129-006, RH5130-005 — file with a syntax error — changed: only the `Why` (answer 3)
- RH5129-002 — comments and directives in the judged list — changed: states the cause (what stands in front of the first constraint does not count) instead of a list, and adds `where // c⏎ T : class, new()` (answer 2, decision 2)
- RH5129-004 — changed: a pointer to RH5129-005
- RH5129-005 — comment or directive and the fix — changed: a comment line above a constraint is aligned with the constraint, a directive goes to column 0, and disabled text keeps its column (answers 5 and 6); the two withheld cases are marked as examples of the shared requirements (decision 2); the basis for a conditional directive is SHARED-DIAG-008 and SHARED-FIX-009, and the one for the blank line is RH5110-003 (decision 1)
- RH5130-002 — comment or directive in front of the comma — changed: adds the conditional directive in front of `allows ref struct`, and the rewrite that clears it (answer 1)

Change doc: one *Decisions* section per answer of batch 2, and one for question 6, those to questions 1, 2, 3, 5, and 6 with a C# example and the one to question 4 pointing at the *Texts* table; the rejected options under *Alternatives considered*; the new cases under *Visible output changes*; and the basis of a constraint without room (SHARED-FIX-013, FMT-PIPE-035).

## Examples for the tests

As in `01-spec-author.md`, and in addition the new example of RH5129-005 (comment lines and directives in other columns) and the new clauses of RH5129-002 and RH5130-002. The examples of RH5130-002 define `X` with `#define`.

## Examples checked

The prototype in `/tmp/proto` (outside the repository, no proposal for the implementation) was switched to let the formatter lay out the lines above the constraints (`keepsLinesAboveParts: false`). All 44 examples of the three specs and the change doc were extracted again and run on it.

- `scripts/compile-fixture.sh`: 53 of 58 files compile. The five others are the syntax-error examples (RH5128-005, RH5129-006, RH5130-005, and two in the change doc), which do not parse by intent (`int _broken = ;`, CS1525).
- `scripts/apply-fix.sh --diagnostics-only`, per rule: the reported spans equal the marks in every example.
- `scripts/apply-fix.sh`, per rule: every fix result equals the second block (compared under LF), and every "no code fix is offered" example offers none. Under CRLF, every fixture ends as fixed, without a fix, or without a diagnostic. The change doc's examples were checked with the three fixes one after the other.
- `scripts/format.sh`, twice, on every example block without marks: the second run changes nothing. In the results of the fixes, the first run changes only the spacing and the blank line inside a constraint and a `where` that RH5110 reports. The rewrite with `allows ref struct` in each branch stays unchanged.
- Beyond the examples, for RH5129-005: `/* c⏎ d */`, `///` lines, two comments with a directive between them, a comment in front of the colon, and a comment in an `#else` branch give the layout the spec states.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as before, all about the missing implementation and its tests: `EveryCodeOwnerNamesAnExistingType`, `AnalyzerSpecHeaderMatchesItsRule`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._ Question 6 (the column of an indented directive above a constraint) was asked and is answered 6A: it goes to column 0. The input and output are in the change doc's *Decisions*.

## Internal choices

- The spec names RH5601's tab as one further condition that withholds the fix (SHARED-FIX-015) and lists no others. Alternative: name them all, which would read as a complete list again.
- RH5129-005 states the column of a directive above a constraint. One in front of the colon goes to column 0 as well, by FMT-INDENT-009; one inside a constraint keeps its column (FMT-PIPE-035).

## Follow-up candidates

Nothing new; both candidates of `01-spec-author.md` stand.
