Role: implementer
Commit: 01bddd2e7cb4901f8f73981c0978fe3629879683
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/asking-the-maintainer.md` | *Output questions*: a sentence after items 2–4 routes a surface that is not code (CLI option, exit code, message; Playground control or display state) to a new subsection `### Surfaces that are not code` at the end of the file. The subsection keeps heading, labels `A`/`B`/`(recommended)`, *Why*, and the three checks; it gives *Input* (command line in a `shell` block, or page state and action in a sentence), *Before*/*After* (verbatim text quoted exactly, exit code as one line, control state in words), and a table form for several inputs or controls (one row each, one column for *Before* and per option, rows show both sides of a boundary and say whether complete). Two examples: a CLI exit code question, a Playground button-state table. | #2264 "Done when" (statement) |
| `squad/roles/spec-author.md` | Step 1 (`Visible output changes`), the *Within the run's issues* bullet, and the `Output questions` handover template now refer to the shape of *Output questions* (C# for code, *Surfaces that are not code* otherwise) instead of "in C#"/"as C#". | #2264 "Done when" (role files refer) |
| `squad/roles/skeptic.md` | `Output questions` handover template: same reference instead of "as C#". | same |
| `sdd/templates/change.md` | `Visible output changes` placeholder: `csharp` blocks for code, the *Surfaces that are not code* shape for any other surface. | #2264 "Done when" (template refers) |
| `sdd/README.md` | *Open questions*, first bullet: "as C#" replaced by the same reference with a link to the new anchor. Not named in the issue, but it repeats the C#-only requirement; text path, admitted by every lane. | consistency with the above |

## Policy owners
`grep -rn -i "in C#\|as C#\|csharp" squad sdd/*.md sdd/templates .claude CLAUDE.md AGENTS.md`: the C#-only requirement for output questions was stated in `sdd/asking-the-maintainer.md` (owner) and repeated in `squad/roles/spec-author.md` (3x), `squad/roles/skeptic.md` (1x), `sdd/README.md` (1x), `sdd/templates/change.md`. All repeats now point at the owner. Left as is: `csharp` blocks in `sdd/templates/spec.md`, `analyzer-spec.md`, `follow-up-issue.md` (spec examples and spec-bug forms, not output questions), `spec-author.md` step 2's "before/after C#" for spec `Example:` (spec format, not an output question), `CLAUDE.md`'s note that C# blocks render in chat (still true).

## Production diff size
None: `git diff --shortstat origin/main...HEAD -- src` is empty. Markdown only; no new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/lane-check.sh tooling --head worktree` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --project architecture --filter "FullyQualifiedName~MarkdownLinkTests"` → `Passed! - Failed: 0, Passed: 12`
- `scripts/test.sh --project architecture` → `Passed! - Failed: 0, Passed: 295`

## Disputed tests or scope
- `sdd/README.md` changed though the issue does not name it: it repeated "as C#" for output questions, and leaving it would keep a C#-only statement beside the new one. One line, text path.
- The issue's "for example a plain-text or table description" was taken as a proposal (agent-filed); I used it, adding `shell`/`text` blocks for command lines and verbatim messages, since a CLI message is text the user sees exactly.
- The examples are illustrative: the CLI example's option A (exit code 2 for an undecodable file in `--check`) differs from CLI spec today; it is labelled as a question, like the existing RH3202 example, not a statement of intent.

## Architecture findings
_None._

## Follow-up candidates
_None._ (The one candidate, `sdd/templates/follow-up-issue.md`, was taken in as decision 2; see below.)

## Adjacent fix: follow-up-issue template (decision 2)
Commit: f5364e4a1b69bc639206f06e35ad727d856d808e

- `sdd/templates/follow-up-issue.md`: the intro of *Spec bug* and of *Clarification* each gains one sentence: the `csharp` blocks are for code; for a surface that is not code (CLI option, exit code, or message; Playground control or display state) the input and outputs take the shape *Surfaces that are not code* in `sdd/asking-the-maintainer.md` gives, linked by anchor. The skeletons themselves are unchanged. `sdd/README.md` kept as changed (decision 1).
- `scripts/lane-check.sh tooling --head worktree` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --project architecture` → `Passed! - Failed: 0, Passed: 295`
