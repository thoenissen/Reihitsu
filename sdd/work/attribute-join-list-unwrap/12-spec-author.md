Role: spec author
Commit: f230b31
Verdict: spec written

Repair round 1: the spec checker's finding 1 (11-spec-checker.md). My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-STRUCT-029 — The lists of one target on a parameter are merged — clarified. It now states that the merged list's `]` directly follows its last attribute: whitespace, a line break, or a blank line in front of the first list's `]` does not stay in front of it, on every owner, so the merge's output reads `[A, B]` and one pass gives the final layout (FMT-PIPE-004). A comment, directive, or disabled text there already blocks the merge. The `Why:` gives the cause: the merged attributes lose their trailing trivia, so the `]` no longer starts a line, and its old indentation would be spaces inside the brackets that the spacing phase removes only in a second pass. It also covers the indexer parameter case (FMT-BREAK-058). The second example gains `U` (`[A⏎    ] [B]`) and `V` (blank line in front of `]`, decision 17). A new third example covers a type parameter and an indexer parameter. `FMT-BREAK-058` is added to the spec's Uses row.
- Change doc `sdd/changes/2026-12/attribute-join-list-unwrap.md`: *What* names the new sentence. A new *Visible output changes* subsection, "whitespace and line breaks in front of the first merged list's `]`", shows `main`'s first-pass output, its stable later output, and the one-pass output after the change. A new decision, "The merge writes the merged list's `]` behind its last attribute", covers decision 17's blank-line case as following answer 2A.

## Examples for the tests

- FMT-STRUCT-029: second example `U`, `V`; third example (type parameter, indexer). `U` and the third example are already covered by `LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine` and `...OfAnIndexerParameterOrTypeParameterIsJoined`. Nothing pins `V`: decision 14/17 says no test.

## Examples checked

- FMT-STRUCT-029 second example (P, Q, S, U, V) and third example: `scripts/format.sh` on the branch (f230b31). Pass 1 matches the example output (it differs only in the final newline), and pass 2 gives "Formatted 0 of 1". `scripts/compile-fixture.sh` gives parsed only, with CS0246 for the undeclared `A`/`B`/`C` and CS0616 (`C` used as an attribute in `S`). These match the existing examples' fragment style.
- Change doc's new subsection: the input with declarations ran through `scripts/format.sh` from a `main` worktree (c4d23ac), once and twice (a third pass gives no change), and through the branch once and twice. All three quoted outputs match, again differing only in the final newline. `main`'s indexer stays wrapped (`int this[[A, B] int i,⏎int j]`) and `V` stays `[A, B⏎    ] int x,⏎int y`. The branch gives one line for both.
- `scripts/test.sh --project architecture`: Passed 282, Failed 0.

## Output questions

_None._ Two final layouts change beyond the pass count. The indexer `int this[[A⏎ ] [B] int i, int j]` goes from wrapped to one line, and `V` goes from wrapped with `]` on its own line to one line. The change doc names both. On `main` both outputs contradicted FMT-BREAK-058 and FMT-STRUCT-029 as they stood: the moved line break is in the gap FMT-BREAK-027 joins, and the merge must hold it behind the merged list. The answer 2A pattern also covers them (decisions 16, 17). The lead should confirm that the indexer's final-layout change counts as covered, since decision 16 recorded only the two-pass issue.

## Internal choices

- I stated the cleanup as a MUST in FMT-STRUCT-029, not as a note in its `Why:`. The alternative was a `Why:`-only note. A MUST makes the three tagged tests derive from a normative sentence.
- I did not specify the single, unmerged list `[A⏎    ] int a` (08-spec-author.md's note). It is outside finding 1.

## Follow-up candidates

_None_ beyond those in 00-lead.md.
