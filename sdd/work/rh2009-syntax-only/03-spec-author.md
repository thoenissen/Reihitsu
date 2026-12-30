Role: spec author
Commit: a10934d
Verdict: change doc written (Status: Accepted; no open output question)

Continues `01-spec-author.md`; what is not named here stands as there. Maintainer answers 5 and 6 and the skeptic's S1 to S4 are carried out.

## Changed requirements

- RH2009-003 — Cognitive complexity of a body — changed: the receiver is the expression directly in front of the name; parentheses, `!`, and `?.` make no difference, a conversion of `this` makes another receiver (answer 5, S3); the own name is the name the identifier stands for (S4)
- RH2009-008 — The complexity follows from the member's own source — added in the draft; "the preprocessor symbols in effect" instead of the build's (S4)
- PLAY-021 — Code has notes exactly where RH2009 judges it — clarified: no notes on a member on which the compiler drops every RH2009 diagnostic, with the accessors of a marked property, indexer, or event and the local functions in them named (S1, a defect the change fixes)
- PLAY-022 — The totals are those RH2009 computes — changed: symbols stated from both sides, "in three places" dropped, RH2009 switched off by the project named (S4); the `partial` shape stated by its cause, the matching of the parts by their parameter types (answer 6, S2)

Change doc `sdd/changes/2026-12/rh2009-syntax-only.md`: sections 2, 5, and 6, four decisions' texts, two alternatives, `Status: Accepted`. Guide `documentation/cognitive-complexity.md`: the `#if` sentence, and the receiver in *Recursion*. The rule page is not changed again: answer 5 is a corner case.

## Examples for the tests

New or changed in this step: RH2009-003 (the block with `IStore`: `Parens`, `Bang`, `Access`, `Whole`, `@Verbatim`, `Next`, `Cast`, `As`), PLAY-021 (the block with `Half`; also without `Half`, which shows the line), PLAY-022 (the symbols block and the `partial` block; also the indexer with `get` and `set`). The rest as in `01-spec-author.md`.

## Examples checked

All run against the code of `main`, which this branch's `src/` equals. Fixtures lay outside the repository.

- Every changed C# block of RH2009-003, PLAY-021, PLAY-022, and the change doc: `scripts/compile-fixture.sh` — all compile. The Playground and change-doc blocks: `scripts/format.sh --check` — none needs formatting, so each is the code the output shows. A `get`-only accessor list with a single `return` does not stay: the formatter turns it into `=>`, whose member had no notes already on `main`.
- RH2009-003: `scripts/apply-fix.sh --diagnostics-only RH2009`, limit 3, LF and CRLF. `Parens`, `Bang`, `Access`, `Whole`, and `@Verbatim` are reported today, as the example wants; `Next`, `Cast`, and `As` are reported today and must not be after the change. `((Bare))(n)` compiles and is reported today; it follows the same sentence. `(Zero)()` does not parse.
- PLAY-021 and change doc section 5, first block: `PlaygroundComplexityCounter.CountAsync` of the existing Release build, called from a throwaway program with the .NET reference assemblies, gives the *Before* column; the notes to disappear are those on `Block`, `this`, `Done`, and `Split`, and `set: total 0` of `Half` stays. With each complexity raised to 3 and the mark on `get` of `Half` removed, limit 1, RH2009 reports `get` of `Half` alone.
- PLAY-022, `partial` block: with the .NET types, no notes; with a stand-in that declares only the attribute and the keyword types, exactly the notes the example shows. The indexer with `get` and `set` whose parts write the parameter differently: its accessors' notes in both arms.
- PLAY-022, symbols block: the notes on the page are those the example states. That a project with `NET` counts the `if` follows from the block, not run.
- Not run, because the change is not built: the *After* side of S1 and of `Next`, `Cast`, and `As`.
- `scripts/test.sh --project architecture`: 366 passed, 2 failed, both expected until the tests follow (RH2009-008 without a test; tests tagged with the retired PLAY-023 and PLAY-024).

## Output questions

_None._ One output that answer 6 does not name, and that its reason decides:

- A `partial` **indexer with `get` and `set` accessors**, marked only on the part without a body, whose parts write the parameter's .NET type in two ways. `main` shows the notes of its accessors (the defect S1). After the fix, a page without the .NET types still cannot see the mark, so the notes stay, while a page with the types would show none. The output does not change; only the download would buy the difference, which answer 6 rejects for this shape. The change doc lists it as a row of section 5 and in the decision on the download. For the lead: record it as an answered pattern.

## Internal choices

- S1 is written into PLAY-021 as a clarification with an example, not as a new requirement: the decision and its reason are unchanged. Alternative: a requirement of its own.
- The list in PLAY-022 names switching RH2009 off, not suppressing it: a suppression can also stand in the pasted code, and no requirement decides what the page shows for that. Alternative: name both.

## Follow-up candidates

_None_ beyond `01-spec-author.md`.
