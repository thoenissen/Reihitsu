Role: spec author
Commit: 2c88b6f
Verdict: spec written

Repair round 2, second pass: carries out the maintainer's answer to escalation 10 (row 22, "A yes, unsupported") and supersedes what `18-spec-author.md` (f63399b) wrote for a `ref` type that is no declaration's type. The prompt named the change to make; I took the behavior from the recorded answer in `00-lead.md` (*Maintainer answers*, last entry), finding 1 of `16-auditor.md`, and row 23.

## thoenissen/Reihitsu#2117

### Changed requirements
- FMT-UNSUP-024 — Comments and directives inside a declaration's type or a `ref` type are unsupported — changed (widened; title gains "or a `ref` type"). New list member: a `ref` or `scoped` type wherever it stands, also where it is none of the declaration's types and no part of one (type argument, `typeof`, `default`, `sizeof`, cast, `as`, `stackalloc`, using alias, base type, constraint, nameless `catch`). *These types only* gains the exception with both sides (`typeof(ref // c⏎int)` and `typeof(ref List<int /* c */>)` refused; `typeof(List<int /* c */>)` and `typeof(/* c */ ref int)` not). Node-level: a `ref` or `scoped` type is the node its shape belongs to. Reason and location unchanged. `Why:` records the answer. New example: refusal in a using alias, a `typeof` with a conditional group, a one-line `/* */`, and a type argument; location (1,15).
- FMT-BREAK-066 — changed: f63399b's two-condition block (declaration's type refused / any other type kept across trivia by FMT-BREAK-001) is replaced by one paragraph: trivia inside a `ref` or `scoped` type refuses the input wherever the type stands (FMT-UNSUP-024), on one line as well, so the join never meets one; without trivia the gap is joined (`typeof(ref⏎int)`). `Why:` reworded the same way. The example "a `ref` type that is no declaration's type" now shows only joins (using alias, `typeof(ref⏎int)`, `typeof(ref readonly⏎int)`, type argument) and states trivia refuses.
- FMT-INDENT-034 — clarified: f63399b's exception for a `ref` type that is no declaration's type is removed; FMT-UNSUP-024 joins the list of refusing requirements. `Uses` unchanged (already holds FMT-UNSUP-024).
- Change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md` (status stays Accepted): *Affected requirements* gains FMT-UNSUP-024 (widened); *What* drops "keeps its line break, as on `main`" and states the widened refusal with its reason; *Visible output changes* 9 rewritten: joins without trivia (before/after, measured), and refusal with trivia (before: formatted, measured on `main`; after: unchanged, `error: <path>(1,15): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.`, exit 2), plus RH5302 withheld over `typeof(ref // c⏎int) == null && …` (traced, not run, as the auditor traced it); *Special cases*, *Deleted*: the `WouldJoinAcrossUnjoinableTrivia` check in the `JoinedGap.RefTypeKeyword` arm (row 21's guard) is not needed; *Checked and kept*: f63399b's "same check, now also in the `RefTypeKeyword` arm" bullet removed, `ListElementInteriorJoinRewriter`'s type-argument guard added as kept; *Decisions*: f63399b's "keeps its line break across a comment or directive (lead, rare shape)" replaced by "Declare a comment or directive inside a `ref` type that is no declaration's type (maintainer, answer A)" with the answer quoted, plus "A `ref` type that is no declaration's type joins like any other (lead, rare shape)" for row 23; *Alternatives considered* gains the rejected keep-and-skip option.
- `requirement-ids.txt`: unchanged (no new ID).

### Examples for the tests
- FMT-UNSUP-024, new example (refusal of a `ref` type that is no declaration's type; reason `a comment or directive inside a declaration's type`, location line 1, column 15), and the inline sides in *These types only* (`typeof(ref List<int /* c */>)` refused; `typeof(/* c */ ref int)` not) and the node-level sentence (an input holding only the `int` of `ref // c⏎int` does not hold the shape).
- FMT-BREAK-066, rewritten example (joins of a `ref` type that is no declaration's type, whole-document, stable on a second pass).
- Superseded and no longer the spec: the "kept as written" outputs of f63399b for `typeof(ref // c⏎int)`, `using R = ref⏎#if X⏎#endif⏎int;`, `N<ref // c⏎int>()`, `#pragma` — the regression test d716460 (and any test of 18's examples) now has to expect refusal instead.

### Examples checked
- FMT-BREAK-066 example: `scripts/format.sh --force` twice on HEAD 2c88b6f: output as in the spec, second pass unchanged. Same input through `origin/main`'s `scripts/format.sh`: using alias and both `typeof`s kept on two lines, the type argument joined (`N<ref int>();`), which the change doc's section 9 *Before* shows. Parsed only: CS9130 (alias) and CS1073 (each `ref`), the class itself.
- FMT-UNSUP-024 new example and change-doc section 9's refused input: not built yet, so the refusal is not measured; `scripts/compile-fixture.sh` shows parsed only with CS9130 at (1,11) and CS1073 at (8,24), (13,24), (14,11), no syntax error, so the precheck sees it. Location (1,15) counted by hand (`using R = ref ` is 14 characters). *Before* measured with `origin/main`'s `scripts/format.sh`: formatted, comments and directives keep their lines, a blank line added in front of `N<ref // c`, `int>();` re-indented.
- `scripts/test.sh --project architecture` on a clean worktree of HEAD with these `sdd/` files: 302 passed. In the shared checkout the build fails on the test implementer's in-progress `RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs(1382,18)` (RH8105), not on spec files.

### Output questions
_None._ The reason text for the widened shape keeps FMT-UNSUP-024's `a comment or directive inside a declaration's type`: the answer widens that requirement's refusal, and the requirement defines "a declaration's type" by its list, which now holds every `ref` type, so the answered pattern gives one reason. If the lead reads it otherwise, a separate reason is a rare-shape choice (only non-compiling code), the lead's; I recommend keeping the reason.

### Internal choices
- Scope of the widening: the whole `ref` or `scoped` type node, nested types included, as FMT-UNSUP-024 counts a declaration's type ("inside a `ref` type"); alternative: only the gaps behind `ref`, `readonly`, `scoped`. The whole node is the answer's wording and lets the implementer reuse `FindTriviaBetweenTokensOfType` on every `RefTypeSyntax`/`ScopedTypeSyntax`.
- Node-level: a `ref` or `scoped` type holds its shape on its own, also as a declaration's type. This differs from the declaration's-type locality only for an input whose root is a declaration's bare `ref` type, which no caller passes (decision 18, `03-skeptic.md`, 16 call sites); it lets the precheck check every `ref` type without asking whether it is a declaration's type. Alternative: owner = declaration for a declaration's `ref` type, the `ref` type otherwise.
- Row 23 widened by its own reason to `using R = ref⏎int;` → `using R = ref int;` (also kept on two lines by `main`) and `typeof(ref readonly⏎int)`; listed in section 9 and the new rare-shape decision. The lead may want to add them to row 23.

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
