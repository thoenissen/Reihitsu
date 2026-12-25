Role: spec author
Commit: f7d831f
Verdict: change doc written

Finding 1 of `16-spec-checker.md` is resolved. Only *Earlier decisions this replaces* in `sdd/changes/2026-12/comments-withhold-fixes.md` changed; no requirement, rule page, or behavior. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ In the change doc:

- The section now opens with the cause that decides every case: an earlier document offers a fix where the fix changes a line that holds a comment RH5104 reports. It applies whether or not a document is named, so a document the list misses is still covered.
- `three-star-comments-are-ordinary.md` and `section-block-brace-behind-comment.md` (entry 2) are named, as the finding asks.
- `constraint-clause-wrap.md` is named: its answer Q9 kept the RH5110 fix where a comment blocks a join, which this run withholds.
- A table names 37 further documents, each with the fix and the code.

## Examples for the tests

_None._

## Examples checked

- **The sweep.** The 975 `csharp` blocks of the other change docs with a comment on a line of code were run through `apply-fix.sh` at 738d9ca (`main`). The rules were those the block's section, the text around it, or the document's head names, without the five excepted fixes. Every block that `main` fixes was run again at f7d831f. A document is listed when `main` offers the fix, the branch does not, and the document shows or states that fix. Both ran in clones outside the repository, compared under LF.
- **Statements without a block of their own**, each run on a small fixture at both commits: `return /* c */ !a;` (RH3001), a comment behind the `)` (RH5106, RH5107), `[Obsolete /* c */] int U` (RH5401), and `/* c */ [A, B]` (RH5514) lose the fix. `}; // c` behind a type with members (RH5110) keeps it, so it is not listed.
- **Not listed on purpose:** the comments `// RH5305` and alike in `argument-list-below-name.md` and `attached-part-below-element.md` are labels of the example, and `label-colon-spacing.md`, `union-declaration-layout.md`, and `switch-arms-argument-lists.md` show formatter output there, not a fix.
- **Limits:** prose without a code block was found by a text search and read, not run case by case. In a table row that names several rules, not every rule was run on the quoted code; for the rules that share one fix (RH5412 to RH5416, RH5418), mostly RH5412 was.
- **`scripts/test.sh --project architecture`**, in a clone with the changed document: 368 of 368 pass.

## Output questions

_None._ Answers 1A, 2A, and 4A and decision 16 decide every case.

## Internal choices

- **A table instead of one paragraph per document**, since one cause decides all of them. Alternative: only the cause and the documents the finding names, which is shorter but leaves the reader to find the others.
- **The replaced documents stay as written**, as `sdd/README.md` (*Change docs*) asks.

## Follow-up candidates

_None._
