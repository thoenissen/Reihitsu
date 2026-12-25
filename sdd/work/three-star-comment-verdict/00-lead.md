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
| 2 | Spec | RH5034: an ordinary comment between documentation and a `/***` comment is newly reported | Follows answer 1A; list it in the PR as input and output | 1A's reason: the comment separates the declaration from its documentation | Answered pattern 1A gives one output | 66a6bf00 |
| 3 | Spec | RH3201: an empty comment behind a `/***` comment is no longer reported | Follows answer 2A; list it in the PR as input and output | 2A's reason: a paragraph break between two remarks, as with `/* */` | Answered pattern 2A gives one output | 66a6bf00 |
| 4 | Spec | RH3201: an empty comment behind a `///` comment is newly reported and removed when a `/***` comment stands further down | Follows answers 1A and 2A; list it in the PR as input and output | By 1A the `///` comment documents the declaration, and 2A treats `/***` as `/* */`, which gives this report on `main` | The condition of RH3201-002, which the run leaves unchanged, gives exactly this output | 66a6bf00 |
| 5 | Spec | Whether RH5104-009 and SHARED-TOUCH-001 are retired or refer to SHARED-COMMENT-001 | Keep both, with a reference | Their tests keep their tags | Spec wording; no output changes | 66a6bf00 |
| 6 | Spec | Continue the spec author or spawn a fresh one for the answers | Fresh | Context growth of about 128 thousand tokens, cold cache | Internal | - |
| 7 | Skeptic | RH3201: the change newly reaches a fix that changes which comments document a declaration (`03-skeptic.md`, *Breaking inputs*, 1) | Withhold the fix, stated by its cause, in this run; the diagnostic stays. This includes the shape of the deferred entry `rh3201-fix-joins-detached-doc-comment.md`, which the run then deletes. Name the class in the PR | SHARED-FIX-003 forbids the result; a cheap check answers it | Withholding a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*); an unchanged requirement demands it | 41e6f9d8 |
| 8 | Skeptic | RH3201: an empty comment in front of a `///` comment that a `/***` comment detaches from the declaration is no longer reported (`03-skeptic.md`, *Breaking inputs*, 2) | Follows answer 2A; add it to the change doc, list it in the PR as input and output | 2A's reason: the detached comment documents nothing, so the empty comment is a paragraph break between two remarks | Answered pattern 2A gives one output | 41e6f9d8 |
| 9 | Skeptic | `CommentTouchUtilities.IsReadAsDocumentation` is a second owner of the verdict (architecture finding) | Remove it in this run, and update the summaries that state the old text rule | The change makes it redundant; it completes the cleanup `documentation-comment-text-rule-copies.md` | No output changes | 4b1bad27 |
| 10 | Repair 1 | Re-run the cleaner and the spec checker after the repair of `08-spec-checker.md`, 1 | Skip both; the full audit reads the repaired row | The repair changes one table row of the change doc; `09-spec-author.md` checked it against the diff, and the architecture tests pass | No code, spec, or test changed | c8ace982 |

## Follow-up candidates

_None._

## Progress

- Last finished: repair round 1 (one row of the change doc, c8ace982). Next: full audit (`10-auditor.md`), then validator (`11-validator.md`).
- Before publishing: the deferred register entries `three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` cover this issue; delete or update them. Row 7 also ends `rh3201-fix-joins-detached-doc-comment.md`.
