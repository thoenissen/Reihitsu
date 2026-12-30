Role: spec author
Commit: e37dd0246a8a1d1cce0d012057eb8e31af2d6e85
Verdict: change doc written

Change doc: `sdd/changes/2026-12/brace-embedded-statements.md` (`Draft`), with the full spec diff. No rule page changes: no diagnostic and no fix description changes (4A).

## Changed requirements

- FMT-STRUCT-001 — Unbraced bodies are braced (title and scope widened from `if` and `else` to all nine owners) — changed
- FMT-STRUCT-002 — Comments of a braced body stay with it — changed (header comment, comment above the `while` of a `do`)
- FMT-STRUCT-003 — A body with directives is not braced — changed (every body)
- FMT-STRUCT-026 — clarified (the `while` of a `do` behind an inserted `}`)
- FMT-BREAK-036 — changed (`fixed` and `do` named, inserted braces included; braced input behaves so today)
- FMT-BREAK-044 — changed (the interpolations in which no body is braced, for every body)
- FMT-BREAK-073, FMT-BREAK-074 — changed (narrowed to bodies left without braces; new examples)
- FMT-SWITCH-003 — changed (counts the braces of a loop body; example moved here from FMT-BREAK-073)
- FMT-INDENT-004 — examples and `Why:` only; normative sentence unchanged
- FMT-PIPE-013, RH5403-003, SHARED-BRACE-001 — clarified
- FMT-PIPE-026, the `/** */` example of `documentation-comments.md` (FMT-DOC-014 family) — stale examples updated
- Non-goal of `structural-transforms.md` on these bodies — removed; two added (statement behind a label, removing braces)

No new requirement ID, so the ledger does not change.

## Examples for the tests

FMT-STRUCT-001, FMT-STRUCT-002, FMT-STRUCT-003, FMT-BREAK-036, FMT-BREAK-044 (C# 10), FMT-BREAK-073, FMT-BREAK-074, FMT-INDENT-004, FMT-SWITCH-003, FMT-PIPE-026, and the `/** g */` example in `documentation-comments.md`. The code fixes in item 8 of the change doc need expected values for a loop body in a lambda. Existing tests that expect the unbraced layout, first those tagged FMT-BREAK-073 and FMT-BREAK-074, change with the spec; their new expected values follow answers 1A to 3A.

## Examples checked

Fixtures outside the repository, each input and each output its own file. An output of the change cannot be observed yet, so it was obtained by formatting the same input with the braces written by hand: `scripts/format.sh --force`, then `--check` reports nothing to format.

- FMT-STRUCT-001 (five new examples), FMT-STRUCT-002, FMT-STRUCT-003 (loops), FMT-SWITCH-003, FMT-BREAK-036, FMT-INDENT-004, FMT-BREAK-073, FMT-BREAK-074: outputs obtained that way. The unbraced bodies of FMT-STRUCT-003, FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 are today's real output of the input as written.
- `scripts/compile-fixture.sh`: all compile, except that the examples with `fixed` (FMT-STRUCT-001 first new example, FMT-BREAK-036 second example) give CS9401 only, because the command compiles without `/unsafe`; parsed only.
- FMT-BREAK-036 first example and the FMT-PIPE-026 example: `Foo`, `Bar`, and `A` are undeclared (CS0103), as before this change; parsed only.
- FMT-BREAK-044, C# 10: input compiles with `--lang-version 10`. The output is **derived**, not produced: `if (b) return 1;` at the same place becomes `if (b) {return 1; }return 2;` today, and the `while` is written alike. The result compiles, and a second format run changes only the final line break. The test implementer should treat it as the one example no run has shown.
- Change doc, *before* blocks: `scripts/format.sh` on the input on this commit. Item 8: `scripts/apply-fix.sh RH5205` on the unbraced and on the hand-braced input.
- Code fixes in item 8: `scripts/apply-fix.sh` for each listed ID on a lambda holding `while (a) a = false; if (a) a = false;`. A fix is listed when it braced the `if` body and only broke the line of the `while` body. RH5102, RH5110, RH5113, RH5403, RH5404, RH5405, and RH5417 left both as written. RH5401 and RH5419 offered no fix on that fixture, so they are neither listed nor excluded. Item 8 names the fixes found by reading every caller of the formatter in `Reihitsu.Analyzer.CodeFixes`; RH5406 and RH5407 were not run, they share the fix of RH5405.
- `scripts/test.sh --project architecture`: 368 passed (run before one last wording edit in RH5403-003 that adds and removes no ID).

## Output questions

_None._ Each change in the change doc follows an answer or an unchanged requirement: items 1 and 2 answers 1A and 2A; items 3 and 4 answer 3A; item 5 the blank line behind a closing brace (FMT-BLANK-005) and FMT-PIPE-041's column; item 6 answer 1A; item 7 see the first internal choice; item 8 answers 1A to 3A, applied by the fixes that already brace `if` bodies.

## Internal choices

- A body in an interpolation that cannot hold a line break (non-verbatim, before C# 11) and that holds a documentation comment stays unbraced, although 3A says "exactly two cases". 3A's reason is "the same as for `if` and `else` today", FMT-BREAK-044 keeps those unbraced there, and it forbids the line break bracing would need. Alternative: ask; the lead can add item 7 to the second batch if it reads 3A as closed.
- FMT-STRUCT-001 to FMT-STRUCT-003 are widened. Alternative: new requirements for the seven statements; rejected, every condition would be stated twice.
- FMT-BREAK-073 and FMT-BREAK-074 are narrowed, not retired: a conditional group that ends behind the body still leaves an unbraced body on its header's line.
- SHARED-BRACE-001 gains the reason why no rule reports these bodies; its normative sentence is unchanged.

Notes for the implementer: `src/Reihitsu.Cli/Abstractions/DefaultFileSystem.cs` holds the one unbraced body of a listed statement in `src/` that a text search found (a nested `using`), so it needs formatting once the change is built. The token behind an inserted `}` (FMT-STRUCT-026) can now be the `while` of a `do`, and the inserted braces of loops and `if`s nest in each other.

## Follow-up candidates

_None._
