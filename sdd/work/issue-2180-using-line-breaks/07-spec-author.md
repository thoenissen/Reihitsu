Role: spec author
Commit: bbfe0c3
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside. This is a documentation round for decision 7 of `00-lead.md`: no requirement changes.

## Changed requirements
_None._ Two summary texts are brought in line with FMT-BREAK-064, and the behavior they describe is unchanged:

- `sdd/formatter-architecture.md`, the `LineBreakPhase` row.
  - The *decides* column now names the line start of every extern alias directive, using directive, and file attribute list that shares a line with the `;` of an extern alias directive, a using directive, or a file-scoped namespace's head, or with the `]` of a file attribute list. It cites FMT-BREAK-064 and says that the gap between two using directives stays with the using phase.
  - The owners column now names `MemberLineStartRewriter.EnsureHeaderDirectivesStartOnSeparateLines` and `EnsureFileAttributeListsStartOnSeparateLines` next to `EnsureMembersStartOnSeparateLines`. Both are existing private methods in `MemberLineStartRewriter`.
- `sdd/specs/formatter/line-breaks.md`, the scope paragraph. Its list of what the phase decides now names "the line starts of extern alias directives, using directives, and file attribute lists".

Other statements I checked and left unchanged:
- The `UsingDirectiveOrderingPhase` row's "one directive per line". It is still true: that phase still decides the gap between two usings (FMT-USING-003).
- The scope paragraph of `using-directives.md` and the FMT-USING-003 boundary paragraph. My earlier round (`02-spec-author.md`) already updated them.
- The positions list in FMT-UNSUP-023. It is about region directives, not line starts.
- The phase-order summary in `formatter-architecture.md`. It names phases only.

## Examples for the tests
_None._ No new examples.

## Examples checked
_None._ No example was added or changed. `scripts/test.sh --project architecture` passed: 282 passed, 0 failed, because the row now cites FMT-BREAK-064.

## Output questions
_None._

## Internal choices
- The scope paragraph of `line-breaks.md` is a second stale summary. It is outside the literal ask, which named only the architecture doc, but the prompt asked me to check the specs. I updated it. The alternative was to leave the paragraph incomplete.

## Follow-up candidates
_None._
