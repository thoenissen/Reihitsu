# Lead: thoenissen/Reihitsu#1661

- Issue: thoenissen/Reihitsu#1661, `agent-filed`, no comments. Its goals are proposals.
- Slug: `three-star-comment-verdict`. Branch: `claude/hopeful-fermat-1wts3b`. PR: thoenissen/Reihitsu#2488 (draft).
- Lane: behavior-change. The issue proposes docs, but it asks for a decision between two readings and for a test, and `DocumentingCommentUtilities.IsDocumentationComment` in `src/Reihitsu.Core` decides by the same text definition as SHARED-COMMENT-001, so a reading can change production code and visible output.
- Intake check: a text goal, read on `main` at c0c1e29. It does not hold yet: SHARED-COMMENT-001, second paragraph, counts every `/* */` comment that starts with `/**` and is not `/**/`.
- Roles: all roles of the lane; none skipped.

## Facts for every role

- RH5104-009 and SHARED-TOUCH-001 already state that a comment that starts with `/***` is a `/* */` comment in every documentation mode. The maintainer's answer for RH5104 is recorded in `sdd/changes/2026-12/rh5104-comment-kinds.md`, *Decisions*, which says that the clause of SHARED-COMMENT-001 serves other rules and did not change there.
- Other specs quote or refer to the text definition: at least `sdd/specs/analyzer/RH7501.md` and `sdd/specs/shared/empty-type-declarations.md`.

## Maintainer answers

Batch 1 (questions in `01-spec-author.md`, *Output questions*): the maintainer chose the recommended option for all four.

- 1A, RH5034: a `/***` comment between documentation and its declaration is reported; an ordinary comment behind a `/***` comment is not.
- 2A, RH3201: an empty comment in front of a `/***` comment is not reported, as in front of a `/* */` comment.
- 3A, RH7501: a `/***` comment at the `break` does not withhold the fix; it is treated like a `/* */` comment.
- 4A, RH5412 to RH5416 and RH5418: a `/***` comment next to the semicolon does not withhold the fix; it is treated like a `/* */` comment.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The issue proposes the docs lane | Claim behavior-change | The definition is also implemented in production code, and the issue asks to decide between readings | A lane is internal | this one |

## Follow-up candidates

_None._

## Progress

- Last finished: batch 1 answered. Next: spec author, full draft (`02-spec-author.md`), then skeptic.
- Before publishing: the deferred register entries `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` cover this issue; delete or update them.
