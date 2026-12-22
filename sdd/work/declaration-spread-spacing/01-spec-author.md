Role: spec author
Commit: 0d3b3284 (statements about today's output)
Verdict: change doc written

The three shape questions of the first version of this handover are answered (1A, 2A, 3A) and recorded in `00-lead.md`, *Maintainer answers* 3 to 5. Change docs, both `Status: Draft`:

- `sdd/changes/2026-12/opening-bracket-spacing.md` (thoenissen/Reihitsu#2357)
- `sdd/changes/2026-12/spread-slice-spacing.md` (thoenissen/Reihitsu#2358)

How the "after" outputs were established: a throwaway clone outside the repository, with the spacing the two requirements state, formatted every example. Nothing of it is in this branch, and it is no proposal for the implementation. The "before" outputs come from the scripts on this branch.

## thoenissen/Reihitsu#2357

### Changed requirements

- FMT-SPACE-043 — No space in front of the opening bracket of a type, a declaration, or an attribute — added
- FMT-SPACE-002 — Whitespace no rule covers is only collapsed — changed (names FMT-SPACE-043 in the rule order)
- FMT-SPACE-021, FMT-SPACE-024, FMT-SPACE-027 — clarified (point to FMT-SPACE-043; FMT-SPACE-024 states the `stackalloc []` boundary)
- FMT-BREAK-039 — clarified (the space of an attribute argument list's gap on one line is FMT-SPACE's)
- FMT-INDENT-031 — An anonymous method's block aligns like a block lambda — two example outputs updated from `delegate (int a)` to `delegate(int a)`

### Examples for the tests

FMT-SPACE-043, all four examples; FMT-SPACE-024's `stackalloc [] { 1 }`.

Operators not shown in an example, checked as well: `operator true (C c)`, `operator > (C a, C b)`, `operator ++ (C c)`, `operator checked int (C c)`, `class G<T> (T t)` all become tight.

### Examples checked

- FMT-SPACE-043, main example: `scripts/compile-fixture.sh` compiles input and output; in the clone, the input gives the output and the output is stable. `scripts/format.sh` on this branch keeps every gap.
- FMT-SPACE-043, fixed-size buffer and calling convention: same formatter result; parsed only, the one error is CS9401 (`unsafe` needs `/unsafe`).
- FMT-SPACE-043, other side: compiles, unchanged on this branch and in the clone.
- FMT-SPACE-043, comment in front of an attribute's argument list: compiles, input gives output.
- Indentation examples: the inputs give the updated outputs in the clone, and the outputs are stable.
- Change doc, RH3202: `scripts/apply-fix.sh RH3202` gives the "before" on this branch and the "after" in the clone; the input compiles.
- `(delegate* unmanaged /* c */ [Cdecl]<void>)p` gives the output the change doc states; parsed only (CS9401).

### Output questions

_None._

### Internal choices

- `interface I (int a)` parses but does not compile (CS9122) and is in no answered list. Its parameter list is a type declaration's, so it becomes tight with the others; FMT-SPACE-043 does not name it. Alternative: an exception for it.
- `record struct R (int A)` counts as a record's primary constructor (answer 1A).
- `[Obsolete /* c */ ("x")]` becomes `[Obsolete /* c */("x")]`: the unchanged FMT-SPACE-013 gives exactly this output once a rule decides the pair, so it is not asked. The change doc lists it.
- Two change docs, since the issues share no cause. Alternative: one doc for both.
- No rule page changes: no rule reports the gap.

### Follow-up candidates

- Formatter, the space in front of the `(` of a positional pattern, `o is R (1)`: kept as written, while `o is R⏎(1)` is joined to `o is R(1)`. Options: `o is R(1)` (recommended) or unchanged. FMT-SPACE-002. No damage to user code, `no corpus hit`. Already routed to the register in `00-lead.md`.

## thoenissen/Reihitsu#2358

### Changed requirements

- FMT-SPACE-044 — One space behind the `..` of a spread element or a slice pattern — added
- FMT-SPACE-002 — changed (names FMT-SPACE-044 in the rule order)
- FMT-SPACE-040 — No space on either side of a range operator — changed (a spread's or a slice's gap is FMT-SPACE-044's; no output of a range changes)
- FMT-BREAK-072 — A spread element's or a slice pattern's `..` joins what follows — changed (final output holds `.. xs`; two example outputs updated; the join is unchanged)
- FMT-UNSUP-017 — one example output updated (`/* c1 */ .. xs`)

### Examples for the tests

FMT-SPACE-044, both examples; FMT-BREAK-072, the first two examples; FMT-UNSUP-017, the example with `/* c1 */ ..xs`.

### Examples checked

- FMT-SPACE-044, both examples: input and output compile; the input gives the output in the clone, the output is stable. On this branch every gap is kept, `..   arr` is collapsed.
- FMT-SPACE-040, all examples: unchanged result in the clone.
- FMT-BREAK-072 and FMT-UNSUP-017 examples: the inputs give the updated outputs in the clone, and the outputs are stable.
- Change doc, joined line break: `scripts/format.sh` on this branch gives the "before", the clone the "after"; the input compiles.
- Change doc, RH5305 and RH3202: `scripts/apply-fix.sh` gives the "before" on this branch and the "after" in the clone; both inputs compile.

### Output questions

_None._

### Internal choices

- A requirement of its own, not an extension of FMT-SPACE-040, because the two decisions have different reasons.
- `[.. ..5]` needs no exception: one space is the output it already has.
- No rule page changes: no rule reports the gap.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: only `EveryRequirementOfAnEnforcedSpecIsCovered` fails, for FMT-SPACE-043 and FMT-SPACE-044, until their tests exist.
- Stale examples were searched by formatting every C# example block of all specs on this branch and in the clone and comparing. Only blocks shown as formatter output were updated; inputs and code a fix keeps as written stay.
- Existing tests whose expected values pin the old output, found by running both projects in the clone:
  - `Reihitsu.Formatter.Test` (17): `AnonymousMethodAlreadyAlignedUnderItsAnchorIsLeftUnchanged`, `AnonymousMethodWithWrappedParameterListAlignsUnderDelegate`, `BraceInsideASlicesParenthesizedPatternStartsItsOwnLine`, `ConstructorInitializersAreTightAndIndexerDeclarationsKeepTheirGap`, `OtherParameterListsKeepOneParameterPerLineNextToAJoinedIndexer`, `ParenthesesAndBracketsOfOtherConstructsKeepTheirGap`, `ParenthesisOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator`, `SpecExampleArgumentModifiersParameterListAndValuesAlignUnderTheAnchor`, `SpecExampleCommentsOutsideTheDotDotAndGotoGapsAreSupported`, `SpecExampleFieldInitializerBranchArmElementCompoundAssignmentChainAndNestedAlignUnderDelegate`, `SpecExampleSlicesWrappedPropertyAndParenthesizedPatternJoinTheRangeOperator`, `SpecExampleSpreadAndSliceJoinWhatFollows`, `SpreadAndSliceJoinWhateverFollows`, `SpreadAndSliceOnOneLineAreKept`, `SpreadAndSlicePatternKeepTheirGap`, and the data rows "Collection element next to spreads" and "Spread written tight in front of a left operand"
  - `Reihitsu.Analyzer.Test` (3 methods): `RH5305…VerifyFixJoinsTheOperatorOfASpreadElementAndItsExpression` (LF and CRLF), `VerifyAnonymousMethodArgumentsAlignedUnderDelegateAreNotReportedAndStayAsWritten`, `VerifyAnonymousMethodBlocksAlignedUnderTheirAnchorAreNotReportedAndStayAsWritten`
