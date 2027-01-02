Role: spec author
Commit: 4661037
Verdict: change doc written

The draft of 1a5af3a is amended to the answers of batch 2 and to rows 1 and 2 of *Decisions taken*. The change doc is `Accepted`. RH5128, RH5129, and RH5130 stay as they are; no file of the draft called them provisional. The prompt carried no intended fix and no suspected cause.

One output question is open. It is about one rare input, a directive that does not start in column 0. The spec states the recorded answer for it, but neither of the formatter's existing modes writes that result together with the aligned comment line. Hold the tests of that one input until the question is answered; every other cell can be tested now.

Files: `sdd/changes/2027-01/constraint-lines.md`, `sdd/specs/analyzer/RH5128.md`, `RH5129.md`, `RH5130.md`. The rule pages, the package README, the index, and the ledger needed no change: no requirement was added, and the answers changed nothing that the pages say.

## Changed requirements

All of them are new on this branch; "changed" is against 1a5af3a.

- RH5128-004, RH5130-004 — the fix lays out the constraint clause — changed: comments and directives are treated as RH5129-005 states, and the fix is withheld exactly where RH5129-005 withholds it
- RH5128-005, RH5129-006, RH5130-005 — file with a syntax error — changed: only the `Why` (answer 3)
- RH5129-002 — comments and directives in the judged list — changed: states the cause (what stands in front of the first constraint does not count) instead of a list, and adds `where // c⏎ T : class, new()` (answer 2, decision 2)
- RH5129-004 — changed: a pointer to RH5129-005
- RH5129-005 — comment or directive and the fix — changed: a comment line above a constraint is aligned with the constraint, and a directive and disabled text keep their columns (answer 5); the two withheld cases are marked as examples of the shared requirements (decision 2); the basis for a conditional directive is SHARED-DIAG-008 and SHARED-FIX-009, and the one for the blank line is RH5110-003 (decision 1)
- RH5130-002 — comment or directive in front of the comma — changed: adds the conditional directive in front of `allows ref struct`, and the rewrite that clears it (answer 1)

Change doc: one *Decisions* section per answer of batch 2, those to questions 1, 2, 3, and 5 with a C# example and the one to question 4 pointing at the *Texts* table; the rejected options under *Alternatives considered*; the new cases under *Visible output changes*; and the basis of a constraint without room (SHARED-FIX-013, FMT-PIPE-035).

## Examples for the tests

As in `01-spec-author.md`, and in addition the new example of RH5129-005 (comment lines in other columns) and the new clauses of RH5129-002 and RH5130-002. The examples of RH5130-002 define `X` with `#define`.

## Examples checked

The prototype in `/tmp/proto` (outside the repository, no proposal for the implementation) was switched to let the formatter lay out the lines above the constraints (`keepsLinesAboveParts: false`). All 43 examples of the three specs and the change doc were extracted again and run on it.

- `scripts/compile-fixture.sh`: 51 of 56 files compile. The five others are the syntax-error examples (RH5128-005, RH5129-006, RH5130-005, and two in the change doc), which do not parse by intent (`int _broken = ;`, CS1525).
- `scripts/apply-fix.sh --diagnostics-only`, per rule: the reported spans equal the marks in every example.
- `scripts/apply-fix.sh`, per rule: every fix result equals the second block (compared under LF), and every "no code fix is offered" example offers none. Under CRLF, every fixture ends as fixed, without a fix, or without a diagnostic. The change doc's examples were checked with the three fixes one after the other.
- `scripts/format.sh`, twice, on every example block without marks: the second run changes nothing. In the results of the fixes, the first run changes only the spacing and the blank line inside a constraint and a `where` that RH5110 reports. The rewrite with `allows ref struct` in each branch stays unchanged.
- Beyond the examples, for RH5129-005: `/* c⏎ d */`, `///` lines, two comments with a directive between them, a comment in front of the colon, and a comment in an `#else` branch give the layout the spec states.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as before, all about the missing implementation and its tests: `EveryCodeOwnerNamesAnExistingType`, `AnalyzerSpecHeaderMatchesItsRule`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

### 6 · RH5128, RH5129, and RH5130 · Column of an indented directive above a constraint

Input:
```csharp
void M<T>()
    where T : class, IDisposable,
        // c
        #pragma warning disable CS0168
        new()
```

Before (`main`): not reported, no fix. The RH5110 fix, when the `where` is misplaced too, and whole-document formatting write the output of option A.

After, A (recommended) — the directive goes to column 0:
```csharp
void M<T>()
    where T : class,
              IDisposable,

              // c
#pragma warning disable CS0168
              new()
```

After, B — the directive keeps its column, as the answer to question 5 says:
```csharp
void M<T>()
    where T : class,
              IDisposable,

              // c
        #pragma warning disable CS0168
              new()
```

The neighbours are the same under both options: a directive in column 0 stays there, one in front of the colon goes to column 0, and one inside a constraint keeps its column.

Why A: it is what the formatter and the RH5110 fix write for the same clause, so the next formatting run has nothing left to change.

For the lead:

- Why it is asked although answer 5 says "a directive keeps its column": question 5 told the maintainer that this holds under both options, and that is true only for a directive in column 0. In the mode that gives answer 5's comment line, the prototype moves an indented `#pragma`, `#if`, and `#endif` to column 0 (FMT-INDENT-009); in the other mode, the directive keeps its column, but the comment line is not aligned.
- B therefore needs a new mode of the formatter's layout-only entry point, for a rare input. Withholding the fix for an indented directive above a constraint would avoid both, but it departs from answer 6, which offers the fix next to a directive.
- Requirements: RH5129-005, FMT-INDENT-009, FMT-PIPE-037, SHARED-FIX-013. The spec and the change doc state B, the recorded answer. With A, one bullet of RH5129-005 and one sentence of the change doc's decision change, and no example does.

## Internal choices

- The spec names RH5601's tab as one further condition that withholds the fix (SHARED-FIX-015) and lists no others. Alternative: name them all, which would read as a complete list again.
- In RH5129-005, a directive in front of the colon is left to the formatter (column 0, FMT-INDENT-009), because the answer is about the lines above a constraint. The draft's "a directive keeps its column", without a place, was wrong there: both modes of the prototype write column 0.

## Follow-up candidates

Nothing new; both candidates of `01-spec-author.md` stand.
