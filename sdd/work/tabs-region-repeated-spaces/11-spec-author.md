Role: spec author
Commit: 61b8354
Verdict: spec written

Merge of `origin/main` (7233025, 46e2083) into the branch; no C# file conflicted. The prompt carried no intended fix or suspected cause.

## Changed requirements

_None._ No requirement text was changed beyond what each side wrote. Conflicts, both in the `Uses` row only:

- `sdd/specs/formatter/documentation-comments.md`: both additions kept, FMT-TAB-001 (this run) and SHARED-DOC-023 (`main`).
- `sdd/specs/shared/code-fixes.md`: RH8402-006 (`main`) kept; FMT-INDENT-008 stays removed, as this run removed its last reference and `main` added none.

Read for contradictions: the two change docs of `main` and the changes of both sides to the two specs above, and the changes of `main` to RH0001, RH8205, RH8305, RH8307, RH8402, and `shared/element-documentation.md`. None found: `main` decides which elements and headers are recognized, this run the tab in front of a `///`, and no example of `main` in these specs holds such a tab.

## Examples for the tests

_None._

## Examples checked

- One fixture that joins both changes, run on the merged code: a tab in front of a later `///` line inside `<Summary>`, inside `<remarks>` with a nested `<B>`, and behind a statement.
  - `scripts/format.sh`, twice: each tab is replaced, `<Summary>` is collapsed, `<B>` is laid out, the comment behind the statement keeps its text; stable.
  - `scripts/apply-fix.sh --diagnostics-only`: RH5601 reports the three tabs, RH8305 nothing, RH8307 `<Summary>` and `<remarks>`.
- The existing examples were not rerun.
- `scripts/test.sh --project architecture`: 368 passed, on the merged tree before the merge commit.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
