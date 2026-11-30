Role: spec author
Commit: 7d93ecc
Verdict: #2023: spec written (change doc updated to the maintainer's answers, `Status: Accepted`); #2025: spec written (no spec change required)

The prompt carried the maintainer's answers to output batch 2 ("1a 2b 3a 4a") and the lead's decisions 11 and 13. It carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## thoenissen/Reihitsu#2023

### Changed requirements

- FMT-BREAK-016 — Assignments keep target, operator, and value together — changed:
  - Its list of what an assigned initializer may hold now names the dictionary initializer, `Headers = { ["a"] = "b" }` (entries through an index), next to `Headers = { { "a", "b" } }` (answer 1A; decision 11, internal choice 4 of `04-skeptic.md`).
  - *Why* states the answers: the line of the brace does not depend on what the initializer holds or on its target; the two dictionary forms share one layout; a brace written below the `=` is joined (answer 3A), and RH5111 reports it below the `=` (answer 2B).
  - The example "an empty initializer, an initializer that sets members, …" gains `Headers = { ["a"] = "b" }` in its input and its output.
- FMT-BREAK-021 — Object initializers are always laid out over several lines — changed (wording): it names the initializer that sets entries (`Headers = { ["a"] = … }`) next to the ones that set members.
- RH5111-002 — A value below its `=` is reported — changed (answer 2B):
  - The exception for a nested object initializer is gone. An initializer assigned inside an object initializer (FMT-BREAK-016) is reported when its opening brace stands below the `=`, whatever it holds (elements, members, entries through an index, nothing) and whether its target is a member or an index.
  - Both sides of the qualifier: such an initializer whose brace stands on the `=` line is not reported for its value's position, also when its elements and closing brace are on later lines. A new negative example shows it.
  - *Why* is rewritten; the brace's own line is no longer given as a reason.
  - The example's `Inner =⏎{` gets the diagnostic. New lines in the example: `D =⏎{ ["a"] = 1 }` and `[0] =⏎{ }` behind `Map = {`.
- RH5111-004 — The fix lays out the construct — example added. `Inner =⏎{ P = 1 }` gives `Inner = {` with `P` one level deeper than the brace and `}` under it. The object creation around it stays as written (SHARED-FIX-006).
- RH5111 `Uses` gains FMT-INDENT-023, which the new example cites.
- `documentation/rules/RH5111.md`: the `## Exceptions` section is removed (answer 2B). Nothing else on the page changes: its Description and How-to-fix already say that the value starts on the `=` line.
- `sdd/changes/2026-11/assigned-initializer-brace-joins.md`:
  - `Status: Accepted` (decision 13).
  - *Affected requirements* adds RH5111-002 and RH5111-004.
  - *What* and *Why* name the dictionary initializer and RH5111.
  - Formatter input gains `g` (`Headers = { ["a"] = "b" }`, changed) and `h` (`Headers = { { "a", "b" } }`, unchanged boundary).
  - *Diagnostics and rule pages* became two sections. *Diagnostics* has the RH5111 input, the before (not reported), the after with the four diagnostics marked, and the Fix All result. *Rule pages* has the removed Exceptions text.
  - *Decisions* records the five maintainer answers and the internal single-owner decision. *Alternatives considered* lists each rejected option.

No requirement ID was added; the ledger is unchanged. FMT-INDENT-023 and RH5304 needed no further change: their wording covers every assigned initializer (`Child = { … }`, `[0] = { … }`), and RH5304's non-goal (`Inner = { X = 1 }` not reported by RH5304) still holds.

### Examples for the tests

- FMT-BREAK-016: the extended example (now with `Headers = { ["a"] = "b" }`).
- RH5111-002: the changed positive example (`Inner`, `D`, `[0]` newly reported) and the new negative example (brace on the `=` line, not reported).
- RH5111-004: the new example (`Inner =⏎{` joined by the fix).
- The change doc's formatter input `a`–`h` (second-pass check on `e`, `f`), its RH5111 diagnostics block (four diagnostics; Fix All result), and its four code-fix results.

### Examples checked

Fixtures were in the session scratchpad, outside the repository.

- **FMT-BREAK-016, extended example:**
  - `scripts/compile-fixture.sh`: input and output compile.
  - `scripts/format.sh` on the input gives the example's output except exactly at the five assigned-initializer braces, which today go below the `=` (`Items`, both `Inner`, `[0]`, `Headers`). The `Next = new D` creation and `Map = {` match today.
- **RH5111-002, positive example:**
  - Compiles.
  - `scripts/apply-fix.sh RH5111`, LF and CRLF: fixed. Today it reports `A`, `s`, `arr`, `P`, and `L`, as the example marks them. `Inner`, `D`, and `[0]` are not reported yet: that is the change, not built yet.
- **RH5111-002, negative example:** compiles; `apply-fix.sh RH5111` gives `no-diagnostic` under LF and CRLF.
- **RH5111-004, new example:**
  - Input and output compile.
  - `apply-fix.sh RH5111` gives `no-diagnostic` on both today, because the change is not built.
  - The output was derived from today's RH5111 fix of the collection-initializer counterpart (`L =⏎{⏎1⏎}` becomes `L = {` / `1` at brace + 4 / `}` under the brace, with the object creation's braces left in place). It uses the same columns.
- **Change doc formatter blocks:**
  - The input compiles.
  - *Before* equals `scripts/format.sh` first run, byte for byte, apart from the final newline.
  - *After* compiles. `scripts/format.sh` on it differs only at the changed braces of `a`–`g`; `h` is unchanged.
- **Change doc RH5111 block:**
  - Input and Fix All result compile.
  - `apply-fix.sh` for RH5111, RH5301, RH5303, and RH5304 gives `no-diagnostic` on both today, under LF and CRLF. For RH5111 that is the before; the after is the change, not built yet.
- **Tests:**
  - `scripts/test.sh --project architecture`: 281 passed. A first run found two `Uses` gaps, both fixed: RH5111 now lists FMT-INDENT-023, and line-breaks.md no longer cites RH5111-002 by ID.
  - `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed.
- **Lane:** `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

### Output questions

_None._ The four answers cover every case the run's spec names. Two neighbours are not new questions:
- A comment between the `=` and `{` keeps RH5111's report and withholds the fix, as RH5111-005 states for every value.
- The assignment inside a collection initializer (`new L { 1, X = { 2 } }`, CS0747) is left out by decision 11.

### Internal choices

- The RH5111 rule page loses only its Exceptions section. No violation example for a nested initializer was added. Alternative: add `Inner =⏎{ … }` to Violation/Correction. The answer names only the removal, and the existing Description already covers it.
- FMT-BREAK-016 cites RH5111 by name, not by RH5111-002, so the formatter spec's `Uses` row stays free of analyzer requirements. Alternative: add RH5111-002 to line-breaks.md `Uses`.
- The RH5111-004 example shows the object creation's braces left where the author wrote them (`new C⏎{` at the statement's indentation), as today's RH5111 fix leaves them for `L =⏎{`. This is not a new decision: SHARED-FIX-006 states it.

### Follow-up candidates

Unchanged from `03-spec-author.md`, as extended by `04-skeptic.md`: no rule reports a *misaligned* empty, member-setting, or dictionary initializer assigned inside an object initializer whose brace is already on the `=` line (`Items = {⏎  }`, `Inner = {⏎X = 1⏎   }`). RH5111 now reports only the brace below the `=`, not the alignment inside.

### Notes for the test implementer

- The summary of `RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyNoDiagnosticsForNestedInitializerMemberValue` becomes false, and so does the test itself: RH5111-002 now reports that shape.
- The expected `A =`/`{` block of `AttachedPartLineStartTests` changes, as `04-skeptic.md` lists.
- The analyzer comment above `skipValuePlacementCheck` in `RH5111AssignmentsMustHaveProperLineBreaksAnalyzer` goes with the exemption.

## thoenissen/Reihitsu#2025

No spec change; the answers of batch 2 do not touch FMT-BREAK-022's constructs. Earlier result: `01-spec-author.md`, confirmed in `03-spec-author.md` and `04-skeptic.md`.

## Whole run

Files changed in this stage:
- `sdd/specs/formatter/line-breaks.md`
- `sdd/specs/analyzer/RH5111.md`
- `documentation/rules/RH5111.md`
- `sdd/changes/2026-11/assigned-initializer-brace-joins.md`
- this handover
