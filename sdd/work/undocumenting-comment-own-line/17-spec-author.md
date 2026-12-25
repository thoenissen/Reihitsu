Role: spec author
Commit: 4d335d82d90e31fd4ffcb890e3eab658477b0d27
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the findings of `16-spec-checker.md`.

## Changed requirements
_None._ No requirement text changed.

- Finding 1: the change doc's `Affected requirements` now lists RH5020-003 among the changed ones.
- Finding 2: RH3102, RH5306, and RH7004 list SHARED-COMMENT-013 under `Uses`. `Uses` holds exactly the IDs the spec's text references (`sdd/README.md`, enforced by `SpecStructureTests`), so each spec's introduction gained one sentence that names the requirement.

Both tables checked again over the whole diff:

- `Affected requirements`: a script compared every requirement section of every changed spec with the merge base of `origin/main`. The listed and the changed requirements are now the same set. SHARED-COMMENT-012, which the spec checker noted as differing in an example, is unchanged apart from the empty line in front of the new SHARED-COMMENT-013.
- `Uses`: every caller of `CommentLineUtilities` in `src/Reihitsu.Analyzer` and `src/Reihitsu.Analyzer.CodeFixes` belongs to a spec that lists SHARED-COMMENT-013. The formatter states the same in FMT-DOC-003 and FMT-DOC-014. No other entry is missing.

## Examples for the tests
_None._

## Examples checked
_None changed._ `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions
_None._

## Internal choices
- The reference stands in the introductions, not in RH3102-004, RH5306-001, and RH7004-007, because the task excludes changes to requirement text. The alternative is an ID in parentheses in each requirement.

## Follow-up candidates
_None._
