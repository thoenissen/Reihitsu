Role: spec author
Commit: 9ebfa8c
Verdict: text written

Worklist: audit findings 1 and 2, and row 6 of *Decisions taken*. Markdown only; no requirement, example, or visible output changes. The prompt carried no intended fix beyond the auditor's suggestions, which it marks as such; the texts are derived from the specs.

Files: `sdd/specs/analyzer/RH6028.md`, `sdd/specs/analyzer/RH6002.md`, `documentation/rules/RH5129.md`, `documentation/rules/RH5127.md`.

## Changed requirements

_None._ Non-goals only:

- RH6028: the bullet is split. Where a clause starts stays with RH5110; a line break inside a clause names RH5128, RH5129, and RH5130 with what each reports, and the formatter (FMT-BREAK-037) for every other one.
- RH6002: RH5130 stands next to RH5107 and RH5125.

Rule pages, *How to fix it*: one sentence each on the case in which the fix keeps the construct on one line (RH5129-004, RH5127-004).

## Examples for the tests

_None._

## Examples checked

No example changed. The new sentences were run on fixtures outside the repository that compile (`scripts/compile-fixture.sh`), with `scripts/apply-fix.sh`, LF and CRLF:

- RH5129: a line break behind `<` or in front of `>` as the clause's only one — the clause ends on one line; with a further line break between two constraints — one constraint per line.
- RH5127: a line break behind or in front of the `=` of a named argument, or in front of `.MaxValue`, as the list's only one — the list ends on one line; with a further line break between two arguments — one argument per line.

Further checks:

- `scripts/test.sh --project architecture`: 375 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: passed.
- `scripts/verify-text-only.sh --base b7d55bbc01af6c808df2c7d429c27e9f9e91c1f1 --head worktree`: `TEXT-ONLY PROOF: PASS`, run before this handover was written.

## Output questions

_None._

## Internal choices

- The sentence on the two pages says "When the only line breaks are inside constraints (arguments) and are ones that formatting removes". The RH5102 page says "When the only line breaks inside the arguments are ones that formatting removes", which also covers a list with a line break between two arguments; there the RH5129 and RH5127 fixes write one element per line (run, above). Alternative: the RH5102 wording unchanged.
- Siblings searched: the non-goals of every analyzer spec that name a comma, a constraint clause, or RH5107, RH5110, RH5125 to RH5130, and every rule page that says its fix puts each element on its own line. Nothing else is stale. The pages of RH5102 and RH5109 already name the exception and were left as they are; their looser condition (first bullet) is pre-existing and outside the worklist.

## Follow-up candidates

_None._
