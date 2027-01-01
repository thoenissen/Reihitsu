Role: spec author
Commit: ce30355
Verdict: spec written

Repair round 2: finding 2 of `14-auditor.md` and its hint are repaired. Only wording changes; no normative outcome, example, requirement ID, `Uses` row, or code owner changes. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

- Finding 2 (FMT-INDENT-040, last sentence of the first paragraph): the sentence no longer lists what keeps a semicolon on the brace's line. It covers every semicolon FMT-STRUCT-031 keeps there, in either of that requirement's two cases, and gives the two former members as examples only. `};` of an extension block below a conditional directive is thereby covered.
- Hint (FMT-STRUCT-031, `Why:`): the passage about pairing braces names its subject, "the declaration's closing brace", and stands directly behind the example of a conditional group that opens inside the declaration, which it explains. The reasons for the extension block follow it. "These gaps" in the sentence that now follows them reads "the gaps between the brace and the semicolon", because that reference had lost its subject the same way.

Searched for the same staleness: every mention of a semicolon in `sdd/specs/` together with FMT-STRUCT-031, FMT-INDENT-040, another build, a conditional directive, or an extension block. No further place is stale. The other specs refer to FMT-STRUCT-031 or its *Another build* without a list (FMT-STRUCT-017, FMT-STRUCT-018, RH5404-003, RH5404-004, RH5110-003), name the extension block already (RH3108-003), or concern only empty types, which an extension block is not (SHARED-EMPTY-004, SHARED-EMPTY-007).

## Changed requirements

- FMT-INDENT-040 — A semicolon kept behind a declaration's closing brace starts its line in the brace's column — clarified
- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — clarified (`Why:` only)

## Examples for the tests

_None._ No example changes.

## Examples checked

_None._ No example changes, and the prompt excludes builds and tests while the implementer works in the tree. The architecture tests were not run; no requirement-ID reference, `Uses` row, or code owner is added or removed.

## Output questions

_None._

## Internal choices

- The sentence of FMT-INDENT-040 refers to FMT-STRUCT-031 instead of naming the third case; the alternative is a longer list that goes stale with the next condition.
- The change doc stays as it is, since no intended behavior changes.

## Follow-up candidates

_None._
