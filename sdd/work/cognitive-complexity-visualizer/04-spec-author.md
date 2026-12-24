Role: spec author
Commit: eb57f1f
Verdict: spec written

The change doc is amended and `Accepted`; the spec and one sentence in `documentation/cognitive-complexity.md` follow it. Both batches of answers and the lead's decisions 1 to 6 are carried. No intended fix or suspected cause was handed to me.

## Changed requirements

All are new in this run; "changed" means against `02-spec-author.md`. Two IDs have a new title.

- PLAY-016 — A checkbox shows the cognitive complexity — changed: only the first download delays the notes
- PLAY-017 — The notes stand left of the output's code — changed: width, cut notes, scrolling, order by token (answers 2, 3)
- PLAY-018 — One note per counted structure names its increment — changed: the note stands at the token the increment is for (answer 2)
- PLAY-019 — Every scored member shows its total — changed: the name by its cause (answer 4)
- PLAY-020 — A total above the limit says whether RH2009 reports it — changed: by nesting points; `only lambdas nest` (answer 5)
- PLAY-021 — Code has notes exactly where RH2009 judges it — changed: `[GeneratedCode]` follows RH2009 (answers 7, 8)
- PLAY-022 — The totals are those RH2009 computes for the code alone — changed: implicit usings; no unconditional equality; defines *unknown* (answer 1)
- PLAY-023 — The .NET types are downloaded when they are first needed — changed: when no line is shown; the line stays until the notes appear (answers 7, 9)
- PLAY-024 — A line says that a total can differ — changed: by its cause, new text (answer 6)
- PLAY-025 — The lines about the complexity stand below the button — changed: message box first; cut notes readable by assistive technology (answers 3, 7)
- Non-goal "Analyzer diagnostics" — changed: it no longer says that the page runs no analyzer, because how the page learns what RH2009 judges is the implementer's choice.

## Examples for the tests

PLAY-016 to PLAY-025, every example. PLAY-017's width, scrolling, and showing of a cut note depend on the browser's layout; a test without a browser can cover only the markup.

## Examples checked

Outside the repository. `count`: the linked sources of `CognitiveComplexityWalker` and `MemberBodyUtilities` against the .NET 11.0.1 reference assemblies, with and without the seven implicit usings. `compile`: `scripts/compile-fixture.sh`. `format`: one pass of `scripts/format.sh`; it removed only the final line break. Examples not listed are unchanged since `02-spec-author.md`. Line and text of the notes are derived by hand from the requirements and add up to the counts.

- PLAY-018 `Node` — count 0, 1, 3, 1, 2, 2, 1; compiles; format unchanged.
- PLAY-018 `M` — code and count unchanged; the two `+1 ?:` moved to the lines of their `?`.
- PLAY-019 names — count 0 for all twelve; compiles; format unchanged.
- PLAY-019 `IAdd<C>` — count 0; compiles; format unchanged.
- PLAY-020 `Load`, `Mark` — count 17 and 17, both not nested; compiles; format unchanged.
- PLAY-021 `A`, `M`, `L`, `B` — count 1, 0, 1, 1; compiles; format unchanged. Which are judged: `scripts/apply-fix.sh --diagnostics-only --config <limit 1> RH2009` on the same shapes with nested `if` statements reports `A` and `L`, not `B`, under LF and CRLF.
- PLAY-022 `Framework` without `using` — count 1 with the implicit usings, 0 without; format unchanged.
- PLAY-022 `Tick` — count 0 with them, 1 without; format unchanged; parsed only with them: CS0104 on `Timer`, intended.
- PLAY-024, line shown — count 0, 0, 0, 0, 2; format unchanged; parsed only: CS0246 on `Order` and `Entity`, CS1061 on `IsSorted`, CS0103 on `IsPaid`, intended.
- PLAY-024, line not shown — count 0, 0, 1, 0, 1, 0; format unchanged; parsed only: CS0246 on `Order`, CS1503 on `Text("a")`, intended.
- PLAY-024 `Get` in a partial type — not run here; the counts are those of `03-skeptic.md`.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, for PLAY-016 to PLAY-025 only, until their tests exist. `SHARED-DIAG-001` left the `Uses` row, because PLAY-021 follows RH2009 and no longer references it.

## Output questions

_None._ Cases the answers do not name, each decided by the reason of the answer it follows:

| Case | Output | Follows |
|---|---|---|
| Several calls of the member in one expression, `Parent.Walk(1).Walk(steps)` | the note at the call whose name comes first | batch 1, 2A ("its first such call"), with answer 2 (position of the name) |
| A cut note while it is shown in full | the margin does not get wider | answer 3 (at most 40 %) |
| `explicit operator checked byte`; `static C IAdd<C>.operator +` | `operator checked byte`; `IAdd<C>.+` | answer 4 (as the code next to it names it) |
| Points in a lambda, but no structure with nesting points there, above the limit | `nothing is nested` | answer 5 (agrees with the notes on the screen) |
| `&` with a member of an undeclared base class, or with an undeclared extension method | the line | answer 6 (a total can change) |
| `(a & b) & order.IsPaid`, 1 either way; `_order.Load(id, true)` in the one-parameter `Load(int id)` | no line | answer 6 (no total can change) |
| Code that `#if NET` excludes on the page | no line | answer 6, the `partial` row (the page cannot see that anything is missing) |

## Internal choices

- PLAY-022 defines *unknown* once, as a name the compiler finds no declaration for or cannot choose between; PLAY-024 uses it. This separates a missing declaration from a wrong argument (`Text("a")`). Alternative: a list of compiler errors.
- PLAY-019 to PLAY-021 demand that the page takes the judged members, the limit, and the report from RH2009, in the wording PLAY-015 uses for the formatter's definition (decision 3). The spec names no type or project.
- PLAY-021 states that marked code can be judged all the same, although SHARED-DIAG-001 says that it is not analyzed. It says only what the page shows and does not declare RH2009's behavior right; the follow-up candidate in `00-lead.md` stands. If RH2009 is brought to SHARED-DIAG-001 later, the example of `A` and `L` changes with it.
- The guide gains one sentence: the page does not know the types of other files or packages and says so where it matters. The rule page and `README.MD` are left alone.
- `Code owners` and `sdd/specs/README.md` are unchanged until the new types exist; the implementer adds them.

## Follow-up candidates

_None_ beyond the one in `00-lead.md`.
