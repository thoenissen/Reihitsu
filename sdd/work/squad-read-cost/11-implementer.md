Role: implementer
Commit: 6ea0b00
Verdict: tests pass

Repair round 2. Worklist: auditor findings #1, #2, #3 (classifier and `scripts/README.md` table), #6, #7, #8, #10, #11, #12, #13 (`00-lead.md` decisions 11, 12, 14). My prompt pointed at the auditor's suggested changes. I treated them as suggestions and re-derived each one below; where I took a different route, the row says so. My prompt carried no intended fix or hoped-for verdict beyond that. No test assertion, input, or expected value changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/LaneClassifier.cs` | New `_toolingInstructionFiles` (`sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`), checked in `ClassifyPath` after the change-doc prefix and before the text prefixes, ordinal and case-insensitive like every other list. The `_textPrefixes` summary now names what precedes it | #3, decision 12 |
| `scripts/README.md` (lane-check table) | Text row: "the rest of `sdd/**` apart from the three agent-instruction files below". Tooling row: names the three files as "the agent instructions under `sdd/`" | #3, decision 12 |
| `AGENTS.md` (*Reads tied to conditions*), `squad/roles/{implementer,spec-author,skeptic,test-implementer}.md` | The condition to read `sdd/formatter-architecture.md` is now any code fix, not "a code fix that calls the formatter". The auditor's role file already said "a code fix" and is unchanged. The spec-author wording is now "a formatter spec or the spec of a code fix" | #1, #6 |
| `sdd/formatter-architecture.md` | The five non-formatter assembly bullets are removed. Their one home is `AGENTS.md` *High-level architecture*. The section is now `## The formatting pipeline` and holds only the long `Reihitsu.Formatter` bullet. The intro says that `AGENTS.md` describes the other assemblies. No link used the old `#assemblies` anchor (`git grep`) | #2, decision 11 |
| `CLAUDE.md:5` | `AGENTS.md` "holds the repository instructions for every agent and names the files that hold the rest", which replaces "the single source of repository instructions" | #7 |
| `squad/notes/README.md:10` | The homes a note can be folded into now include a process file under `squad/` or `sdd/`, with examples (a squad part such as `findings.md`, `failure-classes.md`, `sdd/README.md`, `sdd/policy.md`) | #8 |
| `squad/failure-classes.md` *Matrices for every change* | The paragraph "A rare class that comes back is refused" stated its own trigger. It is now a pointer with no trigger: a class whose next cell turns up in the same run is decided under *Refuse the class first* and *A repeated class* in `findings.md` | #10, decision 11 |
| `squad/roles/spec-author.md` step 8, bullet 1 | "must at least compile" becomes "must at least parse, and is named parsed only when it was not compiled (next bullet)", which matches bullet 2 and decision 8 | #11 |
| `squad/failure-classes.md` (picked-element matrix), `squad/roles/test-implementer.md` | "at least three elements" now exempts the one- and two-element boundary cells | #12 |
| `squad/lead.md` section 5, *Neighbours in the same batch* | Names the consumer of the skeptic's `shape` marker: such a question is asked with its neighbours in the next batch. I kept the marker rather than dropping it, because decision 9 created it and the skeptic runs after the spec author's first batch | #13 |

Re-derivation notes:
- **#1.** The auditor offered two routes: widen the read condition, or put the bullet back into `AGENTS.md`. I widened the condition. Keeping the bullet in `AGENTS.md` would load 699 characters in every session, and the bullet's own text belongs to the architecture doc (FMT-PIPE-009, the phases). A code fix that does not call the formatter yet is the reader the rule exists for, so the condition now covers every code fix. The cost is that code-fix work reads the 16k-character architecture doc. That work needs FMT-PIPE-009 anyway.
- **#2.** The auditor offered "keep only the formatter bullet" or "point to `AGENTS.md` for the rest". I did both: one bullet, and one sentence in the intro.
- **#3.** I added an exact-file list rather than prefixes. The test implementer's rows require that `sdd/specs/policy.md`, `sdd/policy-draft.md`, `sdd/formatter-architecture.txt`, and the same names outside `sdd/` stay text. They pass.

## Policy owners
- Lane categories: `git grep -n "rest of .sdd\|AGENTS.md\`, \`CLAUDE.md\`"` outside `sdd/work`, `sdd/changes`, and dated notes. Owners: `LaneClassifier` and the `scripts/README.md` table only. `squad/lanes.md` names no path list.
- Read condition for `sdd/formatter-architecture.md`: `git grep -n formatter-architecture`. Owners: `AGENTS.md:49` and the five role files (auditor, implementer, skeptic, spec author, test implementer). All five now include every code fix. `skeptic.md:39`, question 10, still says "a code fix that calls one". That is the scope of the question about entry points, not a read condition, so I left it.
- Assembly descriptions: `AGENTS.md` *High-level architecture* only. `sdd/formatter-architecture.md` keeps only the formatter bullet.
- Refusing a class that comes back: `squad/findings.md` only. `failure-classes.md` now points there.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` gives `1 file changed, 13 insertions(+), 1 deletion(-)`. All of it is this round (`LaneClassifier.cs`). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh src/Reihitsu.Tooling/LaneClassifier.cs` gave `Formatted 0 of 1 file(s).`
- Before the change, on ce2e3e4, `10-test-implementer.md` records 9 red rows of `ClassifyPathTreatsTheAgentInstructionsUnderSddAsTooling`.
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~LaneClassifier"` gave `Passed!  - Failed: 0, Passed: 134`.
- `scripts/test.sh --configuration Debug --project tooling` gave `Passed!  - Failed: 0, Passed: 260`.
- `scripts/test.sh --configuration Debug --project architecture` gave `Passed!  - Failed: 0, Passed: 278`. This covers `MarkdownLinkTests`, so every link and anchor in the edited Markdown resolves.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
