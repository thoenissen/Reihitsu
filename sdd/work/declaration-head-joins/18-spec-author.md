Role: spec author
Commit: 377b50844782d38f703d926c7d6126a649f7907b
Verdict: spec written

Repair round 2, the spec side of `00-lead.md` row 21 (auditor finding 1 of `16-auditor.md`). The prompt carried an intended fix (restore the `WouldJoinAcrossUnjoinableTrivia` guard on the `ref`/`scoped` type gap); I took the behavior from row 21, FMT-BREAK-001, and `main`'s measured output, not from the prompt.

## thoenissen/Reihitsu#2117

### Changed requirements
- FMT-BREAK-066 — The keywords of a type, a namespace, and a using declaration, and of a `ref` or `scoped` type, join the token behind them — clarified. The claim "so does one inside a `ref` or `scoped` type (FMT-UNSUP-024), so the join never meets one" is replaced by two conditions, stated by the type's owner: inside a declaration's type (FMT-UNSUP-024's owners) the trivia refuses the input; in a `ref` type that is no declaration's type (type argument, `typeof`, `default`, `sizeof`, cast, `as`, `stackalloc`, using alias, base type, constraint, nameless `catch`) the input is formatted and the join is refused across a comment, directive, or disabled text (FMT-BREAK-001), while the gap without one is joined. The `Why:` sentence about the inside of a `ref` type is qualified the same way. New example: a `ref` type that is no declaration's type, both sides.
- FMT-INDENT-034 — clarified: its statement that a comment or directive in a FMT-BREAK-066 gap is refused gains the exception above. `Uses` gains FMT-UNSUP-024 (already referenced by the clarification).
- Change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md` (status stays Accepted): *What* states the join applies wherever the `ref` type stands and the trivia case keeps its line break as on `main`, and qualifies "a comment inside a `ref` or `scoped` type was already refused" to a declaration's type; new visible output change *9. A `ref` type that is no declaration's type*; *Special cases*, *Deleted*, states the `ref`-type gaps are not declared and the precheck does not cover every such gap; *Checked and kept* gains "the same check, now also in the `JoinedGap.RefTypeKeyword` arm"; new decision "A `ref` type that is no declaration's type keeps its line break across a comment or directive (lead, rare shape)".
- `requirement-ids.txt`: unchanged (no new ID).

### Examples for the tests
- FMT-BREAK-066, the new example "a `ref` type that is no declaration's type": `using R = ref // c⏎int;`, `typeof(ref // c⏎int)`, `typeof(ref readonly⏎#if X⏎bogus⏎#endif⏎int)`, `N<ref // c⏎int>()` kept; `typeof(ref⏎int)` joined. Whole-document output, stable on a second pass.

### Examples checked
- FMT-BREAK-066 new example: `scripts/format.sh --force` twice on a scratch worktree of HEAD with the `RefTypeKeyword` arm moved into the `WouldJoinAcrossUnjoinableTrivia` arm (the fix row 21 describes; worktree removed afterwards): output as in the spec, second pass unchanged. Same input through `origin/main`'s `scripts/format.sh`: identical except `var d = typeof(ref⏎int);`, which `main` keeps on two lines. Parsed only: `scripts/compile-fixture.sh` reports CS9130 (using alias) and CS1073 (each `ref` in `typeof` and the type argument) for input and output, the class itself being code the compiler rejects.
- `scripts/test.sh --project architecture`: 302 passed.

### Output questions
_None_ to the maintainer. One rare-shape output for the lead (`maintainer.md`, rare shape): change-doc section 9 lists `typeof(ref⏎int)` → `typeof(ref int)`, a change against `main` that the branch already made (FMT-BREAK-066's "wherever the type stands") but the change doc did not list. Only non-compiling code holds it; it damages no code; no corpus hit. Recommendation: keep the join (one rule wherever the type stands).

### Internal choices
- The boundary is stated by the type's owner (a declaration's type as FMT-UNSUP-024 names it versus any other), with the position list as explanation only; alternative: a list of positions as the condition.
- Row 22 (widening FMT-UNSUP-024 to every `ref` type) is pending with the maintainer; if answered yes, FMT-BREAK-066's second condition, FMT-INDENT-034's exception, and change-doc section 9 and the new decision must be rewritten.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2118

No change in this round.

### Changed requirements
_None._
### Examples for the tests
_None._
### Examples checked
_None._
### Output questions
_None._
### Internal choices
_None._
### Follow-up candidates
_None._
