Role: spec author
Commit: uncommitted merge of ffdb18c (origin/main) into the branch; statements checked on a copy of the working tree with that merge
Verdict: spec written

No output question. Every conflict under `sdd/` is resolved, and no output of the run's tests changes because of main. The task text carried no intended fix.

## thoenissen/Reihitsu#962

### Changed requirements

- `FMT-USING-010` — changed: a second exception, *Two `///` comments that would become one*. Where the reorder puts a directive on the line below a token whose last trailing comment is `///`, and the directive's first leading comment is `///`, exactly one blank line goes between them. The token in front is the directive in front or, for the first position, the token in front of the block (an extern alias directive).
- `FMT-USING-007` — changed: the same blank line behind the block's ending, in front of a namespace or an attribute list
- `FMT-USING-002`, `RH7201-004` to `RH7207-004` — clarified: they said that the only blank line inside a group is one "kept" above a comment, which the exception contradicts. They now point at FMT-USING-010.
- `FMT-DOC-015` — clarified: a comment in front of a removed semicolon documents the next declaration *where* FMT-STRUCT-031 removes the semicolon, since main now keeps it when a code fix formats the declaration itself

RH7207-001 to RH7207-003, SHARED-USING-008, SHARED-USING-011, FMT-USING-008, and FMT-PIPE-030 were checked and do not contradict the exception: SHARED-USING-011 allows a blank line above a comment that leads a directive of the same group.

Change doc: entry 19, a decision *Two `///` comments stay two comments when sorting brings them together*, the list of affected requirements, and the reference in entry 12. `sdd/formatter-architecture.md`: the using row names the decision and `SeparateDocumentationComments`. Rule pages are unchanged: this is a corner case.

### Examples for the tests

- `FMT-USING-010` (three pairs), `FMT-USING-007` (one pair), change doc entry 19

### Examples checked

On the merged copy, for the six new pairs:

- `scripts/format.sh`: every input gives its output, and every output stays as it is.
- `scripts/apply-fix.sh` RH7203 and RH7207: every input is fixed in one step, in LF and CRLF; the RH7207 results read are the examples' outputs. RH7201 reports none of these inputs.
- `scripts/compile-fixture.sh`: all compile, except the two with `extern alias A;` (CS0430, no reference carries the alias).
- *Before* of entry 19: `format.sh` and `apply-fix.sh RH7207` in an export of main.

### Output questions

_None._

### Internal choices

- The exception is stated by its cause (the compiler reads `///` lines directly below each other as one comment) in FMT-USING-010; FMT-USING-007 refers to it. The alternative, a requirement of its own, would split the blank line above a leading comment over two requirements.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1533

No requirement changed in this round, and main's changes touch none of its outputs.

## thoenissen/Reihitsu#2111

No requirement changed in this round, and main's changes touch none of its outputs.

## Whole run

### Resolutions

| File | Resolution |
|---|---|
| `sdd/formatter-architecture.md` | The documentation-comment and using rows are the run's, the line-break row is main's; neither side changed the other's row |
| `analyzer/RH8303.md`, `formatter/indentation.md`, `line-breaks-lists-expressions.md`, `pipeline.md`, `structural-transforms.md` | Only the `Uses` rows conflicted. They are the union of both sides without the IDs the merged text no longer names (`FMT-BLANK-012` and `FMT-PIPE-001` in the lists spec, `RH5111-007` in the pipeline spec) |

### Merged without a conflict

Main's side was read as `git diff 59db1c6 origin/main -- sdd documentation`, by its changed requirements; the change docs were searched for documentation comments only. What meets the run:

- **Constructs own only what stands between their delimiters** (SHARED-COMMENT-006, FMT-BREAK-015, FMT-BREAK-046, FMT-INDENT-030). A `/** c */` or `/// c` that documents nothing has to act like the ordinary comment there (FMT-DOC-014). Checked with 720 generated pairs, a documentation comment and its ordinary twin in each gap of switch expressions, patterns, initializers, anonymous objects, queries, chains, and lambdas, inside and outside a list. Where the comment stands behind code, the outputs are equal apart from the extra character of `/**`. Where it starts its own line, blank lines differ; main without the run writes the blank line above `/** c */` too (one input run). A second pass changes nothing.
- **A semicolon that a code fix keeps** (FMT-STRUCT-031, *Inside the formatted node*): the clarification of FMT-DOC-015 above.
- **Tabs** (SHARED-FIX-015, SHARED-FIX-016): no text or example of the run holds a tab. RH8303's fix copies the whitespace as main states; what RH8303 reports is the run's.

No maintainer answer of the run is contradicted.

The spec examples with a documentation comment in the files either side changed were formatted on the merged copy. Every formatter example that changes gives the output shown next to it, apart from the examples of node-level entry points and of refused or other inputs that show no output block, which whole-document formatting does not check.

### Outputs of the run's tests that change because of main

_None._ With the six conflicted test files resolved as below, in the copy:

- `scripts/test.sh --project formatter`: 14149 passed
- `scripts/test.sh --project analyzer`: 20274 passed
- `scripts/test.sh --project architecture`, with the final specs: 367 passed; `EveryTrackedShellScriptIsExecutable` failed only because the copy's Git index is empty

These ran on a copy, so they do not replace the runs on the merged tree. The cost, self-hosting, core, CLI, and tooling tests were not run.

### For the test implementer

Six conflicts are left under `tests/Reihitsu.Analyzer.Test/`:

- `Base/AnalysisCostVerifier.cs`: main's side in both places (the helper method goes).
- `Documentation/RH8304…`, `RH8305…`, `RH8307…AnalyzerTests.cs`, `Formatting/RH5404…`, `RH8303…AnalyzerTests.cs`: each side adds test methods at the same place; keep both. Between the two sides, the closing `}` of the last method, an empty line, and the opening `/// <summary>` are missing, because Git took those lines as shared.

Tests still to write (`27-implementer.md`, *Disputed tests or scope*):

1. The blank line between two `///` comments: the pairs of FMT-USING-010 and FMT-USING-007 for the formatter and for a fix, LF and CRLF, the other side (`/// text` directly below `/// linq` in the source) included. Further inputs checked by hand: an attribute list behind the block, and a `///` comment behind the directive with none in front of the next, which gets no blank line.
2. The space and the line break behind a removed comma.
3. `using B;`, a space, `using C; /** c */` above `using A;` in front of a type (*Finding 5*).
