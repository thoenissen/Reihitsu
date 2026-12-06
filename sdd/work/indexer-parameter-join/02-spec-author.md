Role: spec author
Commit: 8756aec
Verdict: #1889: change doc written; #2123: change doc written

The full draft is written on the maintainer's answers 1A and 2A, recorded in `00-lead.md` under `Maintainer answers`. One change doc covers both issues, because they share one cause: `sdd/changes/2026-12/indexer-parameter-list-join.md`, `Status: Draft`. Its `Decisions` section records the two answers. The new requirement is FMT-BREAK-058. No rule page changes (see *Internal choices*). The prompt carried no intended fix or verdict to ignore; it named the answers, which are the maintainer's.

## thoenissen/Reihitsu#1889

### Changed requirements

- FMT-BREAK-058 — An indexer's parameter list is joined onto one line — added (`sdd/specs/formatter/line-breaks.md`, after FMT-BREAK-014; ledger updated)
- FMT-BREAK-011 — Parameter lists hug their declaration — changed: a sentence now hands the join to FMT-BREAK-058. The indexer example now shows the join, plus a comment-held list that keeps its commas at line ends.
- FMT-BREAK-012 — A list is on one line or one element per line — changed: an indexer's list is covered only where FMT-BREAK-058 does not join it. The indexer example now uses a list that a comment holds.
- FMT-BREAK-013 — A multi-line element splits its list — changed: one sentence ties a parameter that spans lines to FMT-BREAK-058.
- FMT-PIPE-014 — One treatment per syntax family — changed: the indexer join is now a choice of its own inside the parameter-list family. An indexer list that stays on several lines is still laid out as a method's.
- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — changed: the RH5419 exception narrows to lists that a comment, a directive, disabled text, or a parameter that spans lines keeps on several lines. The `Why` is updated, and `Uses` replaces FMT-BREAK-012 with FMT-BREAK-058 and adds RH5419-004.
- RH5419-003 — The fix puts the indexer on one line — clarified: only the `Why` changes; it now says the fix joins the list as the formatter does. The RH5419 non-goal on formatter joining now points at FMT-BREAK-058. `Uses` replaces FMT-BREAK-012 with FMT-BREAK-058.
- `sdd/specs/formatter/line-breaks.md` `Uses` gains RH5419-004. `sdd/specs/formatter/pipeline.md` `Uses` gains FMT-BREAK-058.

### Examples for the tests

- FMT-BREAK-058 (both examples), FMT-BREAK-011 (indexer example), FMT-BREAK-012 (indexer example).
- RH5419-001 and RH5419-004 are unchanged. The two existing tests that assert the formatter keeps a reported list need new expected output:
  - `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests.VerifyFormatterKeepsAReportedParameterListOnSeveralLines`
  - any other test in `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5419…FormatterTests.cs` that does the same
- Existing formatter tests that hold wrapped indexer lists, whose expected output may go stale. Each needs checking against FMT-BREAK-058:
  - `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexerParameterListLayoutTests.cs`
  - `WrappedIndexerAccessorListLayoutTests.cs`
  - `ListWrapByElementsTests.cs`
  - `AutoAccessorListLayoutTests.cs`
  - `WrappedDeclarationAccessorListLayoutTests.cs`
  - `tests/Reihitsu.Formatter.Test/Regression/Indentation/ParameterContinuationLineAlignmentTests.cs`
  - `tests/Reihitsu.Formatter.Test/Regression/Structural/GetOnlyMemberExpressionBodyTests.cs`
- The code-fix results listed in the change doc under *Code fixes* (RH5417, RH5110) are seeds for fix tests.
- `scripts/test.sh --project architecture` fails only on `FMT-BREAK-058: no test covers it`, as expected before the tests exist.

### Examples checked

Fixtures live outside the repository under `/tmp/ipj2/`. "Fixed point" means `scripts/format.sh` changed nothing except adding the missing final newline.

- **FMT-BREAK-058, example 1**: `scripts/compile-fixture.sh` compiles input and output. On a copy of the input, `scripts/format.sh` differs from the example output only in the six joined indexer lists. Everything else, the two methods included, matches today's output. The output is a fixed point of today's formatter.
- **FMT-BREAK-058, example 2**: both files compile. `format.sh` on the input matches the example output for the first four indexers (raw string, line comment, block comment, directive). It differs only in the two joins the requirement adds (`uint⏎a` after the FMT-BREAK-015 join, and `this /* c */ [`). The output is a fixed point. A second `format.sh` run changed 0 of 4 files.
- **FMT-BREAK-011 indexer example**: both files compile. `format.sh` on the input differs from the output only in the joined `this[int a, int b]`. The comment-held list matches today's output, and the output is a fixed point.
- **FMT-BREAK-012 indexer example**: both files compile, and `format.sh` on the input gives exactly the output.
- **FMT-BREAK-024 example** (indexers changed to comment-held lists): both files compile, and `format.sh` on the input gives exactly the output.
- **Change doc, RH5417 and RH5110 fix results**:
  - *Before*: `scripts/apply-fix.sh RH5417` and `apply-fix.sh RH5110` on the inputs printed the *Before* diffs, fixed under LF and CRLF.
  - *After*: the files compile, and both fixes report nothing on them. Whole-document `format.sh` leaves the RH5110 result unchanged. It converts RH5417's `get` block to `get => a;`, which the node-level fix does not do today either (FMT-PIPE-011).
- **Code-fix sweep**: an indexer list written with a leading comma, which today's formatter moves, was run through `apply-fix.sh`.
  - RH5417 and RH5110 reformat the list today, so they change.
  - RH3210, RH5515, RH5516, RH5530, RH5505, and RH5521 keep the list as written, so they do not change.
  - RH5408, RH5113, and RH5404 reported nothing on the shapes tried.
  - RH5419's result is already joined.
  - No other code fix formats a node that holds an indexer: a `grep` of every formatter call in `Reihitsu.Analyzer.CodeFixes` found none.

### Output questions

_None._ Both shape questions are answered (1A, 2A).

### Internal choices

- **Whole-list guard, not per-gap.** A comment, a directive, or disabled text anywhere between the `[` and the `]` keeps the whole list from being joined. This is the boundary RH5419-004 and FMT-BREAK-014 already use, and it matches the lead's summary of answer 1A ("a list holding a comment, directive, or disabled text stays as written"). A list the guard refuses keeps the layout `main` gives it today: one parameter per line under FMT-BREAK-011 and FMT-BREAK-012. Its output does not change, so nothing visible is in question. Alternative: a guard per gap (FMT-BREAK-001 alone), which would join `short a /* a */,⏎short b`. That output is in no maintainer answer, and RH5419's fix would disagree with it.
- **"Multi-line" is defined by FMT-BREAK-012's count.** Two parameters start on different lines. A line break only behind `[` or only in front of `]` stays FMT-BREAK-012's and FMT-BREAK-011's, as today. Alternative: restating that count in FMT-BREAK-058.
- **No rule page changes.** `documentation/rules/RH5419.md` does not mention the formatter, and what RH5419 reports and how to fix it do not change. RH5105 to RH5109 do not check an indexer's bracketed list.
- **`sdd/formatter-architecture.md` is left as is.** The `LineBreakPhase` row already owns "lists"; this join is one more list decision of the same phase, and it adds no new type. Alternative: naming the indexer join in the row.
- **One change doc for both issues.** They share one cause.
- **SHARED-DIAG-010 keeps a narrowed RH5419 exception** instead of dropping it, as recommended in `01-spec-author.md`. Diagnostics do not change.

## thoenissen/Reihitsu#2123

### Changed requirements

Same as under #1889: one change doc, one requirement. #2123's own case, an interface indexer with an accessor list and an interface method, is the first block of FMT-BREAK-058's example 1. FMT-BREAK-024 changed only in its examples and its explanatory bullet. The joined declaration ends on one line, and its accessor list joins that line, which today's formatter already does: `int this[int a, int b] { get; }` is a fixed point.

### Examples for the tests

FMT-BREAK-058 example 1 (the interface block) and FMT-BREAK-024 (updated example).

### Examples checked

See #1889.

### Output questions

_None._

### Internal choices

_None_ beyond those under #1889.

## Follow-up candidates

- **thoenissen/Reihitsu#1650** (RH5106/RH5107 checking an indexer's bracketed list) is not a new candidate, but this change makes part of it stale. Its *Before* says formatting gives `int this[int a,⏎int b] => a;`; after this change the formatter gives `int this[int a, int b] => a;`, and the issue's premise ("the formatter treats the two alike") no longer holds. The issue manager may comment on it when the run publishes.
- **thoenissen/Reihitsu#2059** (FMT-BREAK-024's second sentence for a declaration the phase joins) gains more cases, since more indexer declarations are now joined onto one line. The question itself does not change, and this run does not decide it.
