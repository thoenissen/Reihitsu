# Run: doc-element-end-tag

- Issue: thoenissen/Reihitsu#961 (`agent-filed`: goals are proposals).
- Branch: `claude/festive-rubin-r2wi7g` (designated by the session).
- Lane: behavior-change. Triage reclassified the issue as an extension; FMT-DOC-010 today keeps case 1 and FMT-DOC-009 leaves inline elements undecided, so requirements change and a change doc is due.
- Roles: all eight, plus the issue manager when there are candidates marked `issue`. None skipped.

## Intake check

`scripts/format.sh` on `main` (c0c1e29) with the issue's inputs: neither goal holds yet.

- Case 1 (summary whose second content line carries `</summary>`): left unchanged. A `<param>` and a `<returns>` of the same shape are left unchanged as well.
- Case 2 (`<b>` wrapping inside `<remarks>`): `<b>` is rebuilt, its start tag at the end of a prose line and its end tag on a line of its own. `<c>` behaves the same.

## Maintainer clarifications

The comments on thoenissen/Reihitsu#961 and thoenissen/Reihitsu#915 carry the agent footer, so they are proposals and not maintainer answers.

## Maintainer answers

The maintainer took the recommended option of all three output questions in 01-spec-author.md:

- **1A** - An end tag behind the last of several content lines gets a line of its own, in every laid-out element, nested ones included, whatever its length.
- **2A** - The same shape with one content line, in an element other than `<summary>`: the end tag moves down to its own line; the element is not joined.
- **3A** - Inline elements stay as written, wherever they stand. Complete list: `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, `u`. Every other element is laid out, `seealso` and unknown ones included. RH8307 no longer reports a wrapped inline element that stands outside every other element; an unknown element there is still reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | The five internal choices of 01-spec-author.md (judge by name, case-insensitively; when the end side applies; nested block elements; RH8307 not widened) | Accepted | They follow existing requirements and P11 | The outputs they touch are shown in the open questions or stay as today | – |
| 2 | Spec author | Internal choices of 02-spec-author.md (prefixed names, text beside a moved end tag, one block form, two requirements) | Accepted | 3A's list is complete; the formatter does not reflow prose | Prefixed names keep today's output; the rest follows FMT-DOC-009, FMT-DOC-011 and the change doc's shown outputs | b50a0a2 |

## Follow-up candidates

- `register` - RH8307 is silent on an end tag behind the last content line (02-spec-author.md). No corpus hit, no damage.
- `register` - Content beside the end of a start tag that spans lines is left as written (02-spec-author.md). Corpus not searched, no damage.

## Open output questions (next batch, after the skeptic)

- 02-spec-author.md, question 1: indentation of the lines a nested, indented element gains (A, B, C).

## State

Change doc and spec diff written (b50a0a2, c1bdc19). Next: skeptic, then the batch, then the spec author with the answers and `Status: Accepted`, then the test implementer.
