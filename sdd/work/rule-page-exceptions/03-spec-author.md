Role: spec author
Commit: ecfa9fa
Verdict: text written

The seven sentences of the table under *Maintainer answers* in `00-lead.md` are written word for word. This settles points 1 to 6 and the RH6017 remark under *Approved texts that do not fit* in `02-spec-author.md`. No contradiction in the normal case; two imprecise edges are listed below.

## Changed requirements

_None._ No spec is edited.

## Changed pages

RH1002, RH2004, RH5030, RH5038, RH6017, RH7308, and `general-notes.md`, one sentence each.

## Each sentence against its requirement

Read against the page and the spec text; no fixture was run.

| Page | Requirement | Result |
|---|---|---|
| RH2004 | RH2004-002, RH2004-004 | agrees |
| RH5038 | SHARED-COMMENT-006 | agrees; a comment in an argument list nested in the lambda's block belongs to that list and is still reported, which the page's first sentence says |
| `general-notes.md` | RH5023-002, RH5601-002, RH5602-002, RH8301 | agrees; edge 1 |
| RH5030 | SHARED-BLANK-004 | agrees for a `break` that ends its section; edge 2 |
| RH1002 | RH1002-001, RH1002-003 | agrees; the `Queryable` methods are now excluded |
| RH7308 | RH7308-001 | agrees |
| RH6017 | RH6017-001 | agrees |

Edges, written as approved:

1. **general-notes.md**: RH5202 reports a multi-line raw string whose closing quotes stand behind a tab (RH5202-009). That indentation is stripped from the string's value, and the RH5202 page states the behavior.
2. **RH5030**: a `break` directly in a section with another statement behind it is not exempt (SHARED-BLANK-004). The statement behind such a `break` is unreachable unless it is labeled, so this is not the normal case.

## Checks

- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`. No C# file changed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting.RuleDocumentation"`: 5 passed, 0 failed.
- The sentences were replaced as bytes, each found exactly once, so byte order marks and line endings are untouched; the diff is one line per file.

## Examples for the tests

_None._

## Examples checked

_None._ No example changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None new._
