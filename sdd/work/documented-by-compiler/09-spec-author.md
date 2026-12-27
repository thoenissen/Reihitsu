Role: spec author
Commit: f579e4834693581b6314d2faee40efc95842ff08
Verdict: spec written

One correction, for decision 19. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH8030-001 — A summary without text is reported — changed: the silence next to a malformed hand-written part does not cover a union that SHARED-DOC-019 leaves unjudged; its empty summary is reported, as on `main`. New example `Shape`; SHARED-DOC-019 is added to `Uses`.
- SHARED-DOC-019, SHARED-DOC-024, and SHARED-DOC-025 — unchanged. The last two only point to RH8030-001 for this case and do not repeat its statement.

Change doc: the paragraph on decision 17 (*Malformed XML documents nothing*) names the same limit. No row under `Visible output changes` changes, because the output equals `main`.

## Examples for the tests

- RH8030-001: the new example `Shape`. It is the input of the failing `VerifyEmptySummaryOfUnionWithParameterElementNextToMalformedPartIsNotReported`, with the opposite expectation. That test goes in its present form; I recommend turning it into the example's test (RH8030 on the summary), since the example is now normative.

## Examples checked

- `Shape`: not run by me, because another agent builds in this tree. 08-test-implementer.md observed RH8030 on this summary at (1,5), on the branch and before the implementation; its input writes the second part as `{ }` on one line. That RH8035 is silent follows from SHARED-DOC-019 and was not run.
- `scripts/test.sh --project architecture`: not run, for the same reason. It is due, because `Uses` changed.

## Output questions

_None._

## Internal choices

- The exception names the cause, a union SHARED-DOC-019 leaves unjudged, not only the parameter element. It therefore also holds when the compiler's expansion of the union's documentation fails, which matches `IsUnjudgedUnion` in the code (read, not run). Alternative: name the parameter element only.
- RH8030-001 says that RH8030 itself judges such a union, because SHARED-DOC-019 in `Uses` could otherwise be read as silencing it.

## Follow-up candidates

_None._
