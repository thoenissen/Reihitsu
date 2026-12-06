Role: spec author
Commit: 5b2cfa7
Verdict: #2115: spec written; #2119: spec written (unchanged in this follow-up)

The amendment follows the maintainer's answer to batch 2 as `00-lead.md` records it ("a": the `var` of a `var` pattern gets one space in front of an `@` identifier). The prompt carried no intended fix, suspected cause, or hoped-for verdict. Change doc `sdd/changes/2026-12/keyword-spacing-where-checked.md` is now `Status: Accepted`, as the lead asked.

## thoenissen/Reihitsu#2115

### A correction of the skeptic's fact

`03-skeptic.md` states that `var` "is an `IdentifierToken` in the tree". That holds for the `var` of a declaration, but not for the `var` of a `var` pattern. A Roslyn 5.12.0 parse (`/tmp/sa4/probe`) of `o is var@v`, `{ P: var@w }`, `var@u => 1`, and `case var@t:` gives `SyntaxKind.VarKeyword` with parent `VarPattern`, and `SyntaxFacts.IsKeywordKind` is true. `var@z = 1;` and `var (x, y) = …` give `IdentifierToken` with parent `IdentifierName`. So FMT-SPACE-031, stated by token kind, already covers the answer: the maintainer's option A and the token-kind reading give the same output. The skeptic's internal choice (`SyntaxFacts.IsKeywordKind(token.Kind())` versus `ContextualKind()`) is therefore no choice for the `var` pattern: a check on `token.Kind()` covers it.

### Changed requirements

- FMT-SPACE-031 — clarified: the opening sentence names the `var` of a `var` pattern among the contextual keywords the parser gives a keyword kind. The *A keyword token on the left* condition now says that the `var` pattern's `var` gets the space, and that the `var` of a declaration (`var@z = 1;`) is an identifier token whose space is FMT-SPACE-021's. This replaces the false sentence "`var@v` gets its space as a type … (FMT-SPACE-021)". `Why:` records the maintainer's decision. A new example covers the four pattern positions, a joined `var⏎@j`, and the declaration `var@z`.
- FMT-SPACE-021 — clarified: the bullet about a `var` pattern's designation, among the gaps outside the requirement, no longer says that "two identifiers always keep a whitespace run". It now says that the pattern's `var` is a keyword token, that FMT-SPACE-031 decides the gap in front of an `@` identifier, and that FMT-SPACE-002 keeps one space otherwise.
- FMT-BREAK-056 — clarified, text only: after a join, the space between a `var` pattern's `var` and an `@` identifier is FMT-SPACE-031's. FMT-SPACE-031 was added to `Uses` of `line-breaks.md`.
- Change doc: the *What* bullet for FMT-SPACE-031 now includes the `var` pattern. There is a new visible output section, "the `var` of a `var` pattern", with input, before, and after. The *Rule scope stated by token kind* decision was corrected with the verified token kinds. There is a new decision, "The `var` of a `var` pattern is spaced", and a rejected alternative ("leave it tight"). `Affected requirements` gains FMT-SPACE-021. `Status: Accepted`.

### Examples for the tests

FMT-SPACE-031: the new `var` pattern example (in addition to the three from `02-spec-author.md`). It covers the skeptic's row 14 and pins the declaration `var@z` → `var @z` as unchanged.

### Examples checked

All checks ran at 5b2cfa7. Fixtures were under `/tmp/sa4/ex` (in/out).
- FMT-SPACE-031, `var` pattern example: `scripts/compile-fixture.sh /tmp/sa4/ex`: both files compile. `scripts/format.sh` on a copy: in the input, only `var@z = 1;` → `var @z = 1;` changes (FMT-SPACE-021). The patterns stay tight, and the joined `var⏎@j` becomes `var@j`. This matches the change doc's "Before" block. The output is a fixed point. A second pass changes nothing.

### Output questions

_None._

### Internal choices

- I also named FMT-BREAK-056 because its sentence "The space between the type and the name is then FMT-SPACE-021's" also governs the `var` pattern, whose `var` is no type. The alternative was to leave that requirement untouched, since FMT-SPACE-021 already excludes the pattern.

### Follow-up candidates

_None_ new.

## thoenissen/Reihitsu#2119

No change in this follow-up. FMT-SPACE-032 and its part of the change doc stand as in `02-spec-author.md`.

## Whole run

- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-SPACE-031 and FMT-SPACE-032, which have no covering test yet. The test implementer resolves it. `UsesListsExactlyTheReferencedRequirements` passes after FMT-SPACE-031 was added to `line-breaks.md`'s `Uses`.
- No rule page changes.
- Files: `sdd/changes/2026-12/keyword-spacing-where-checked.md`, `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/formatter/line-breaks.md`, this handover.
