Role: spec author
Commit: 11e48e1 (production code as at base c0c1e29)
Verdict: spec written

A clarification, no change doc: SHARED-FIX-003 already forbids the broken result and stays unchanged. SHARED-BLANK-011 already states the class and its check for the RH5022 fix, the formatter, and the directive-removing fixes; the RH8302 fix was missing from its list, and RH8302-004 read as if the fix were always offered. No new requirement ID, no resource text, no index change.

The issue's cause and its required output hold.

## Facts, by running inputs

60 fixtures, all of which compile, through `scripts/apply-fix.sh RH8302` under LF and CRLF:

- Every `invalid-result` has the cause SHARED-BLANK-011 names. Found with `#pragma`, `#nullable`, and `#if` (active and excluded) below the run; with an `/** */` comment in front of or behind the `/* */`; with a multi-line `/* */`; at the start of a file; in an enum; in front of a run of several blank lines or one that holds spaces.
- A `///` line between the run and the directive also gives `invalid-result`. A `//`, `/* */`, or `/** */` line there gives a result that compiles.
- The result compiles where a line break stands between the two comments, where a `/** */` comment ends the line above the run, where the `/* */` is trailing trivia of a token (behind a `;` or an opening brace), and where the declaration itself follows the run.
- With a second run below a further `///` line, both removals together give `invalid-result`. The first run is one that SHARED-BLANK-011 keeps; the blank line that stays there makes removing the second safe, so the fix stays offered for the second.
- `scripts/format.sh --force` moves the `///` comment onto a line of its own (FMT-DOC-001) and removes the blank line; all results compile and a second pass changes nothing. The diagnostic can therefore be cleared by formatting, and the formatter needs no change.

## Changed requirements

- RH8302-004 — The fix removes the blank lines — clarified: not offered for a run in which SHARED-BLANK-011 keeps a blank line; the run stays reported. Two example groups added. `Uses` gains SHARED-BLANK-011 and SHARED-FIX-003.
- SHARED-BLANK-011 — A blank line that keeps a directive valid is not removed — clarified: names the RH8302 fix among its users and says that RH8302 still reports the line. `Uses` gains RH8302-004.

## Examples for the tests

- RH8302-004: the withheld example (a comment and a directive below the run) and the other-side example (declaration below the run, line break between the comments, `/** */` ending the line above the run).
- The issue's input is a reproduction of SHARED-FIX-003 and SHARED-BLANK-011. No example shows two further cells: a run of two blank lines above a directive, which stays whole, and the two-run input described above.

## Examples checked

- RH8302-004, withheld example: `compile-fixture.sh` compiles; `apply-fix.sh --diagnostics-only RH8302` reports the two marked spans; `apply-fix.sh RH8302` gives `invalid-result` today, which is the defect to fix.
- RH8302-004, other-side example: input and output compile; the three marked spans are reported; `apply-fix.sh RH8302` gives `fixed` with exactly the shown output, LF and CRLF.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ SHARED-FIX-003 demands the withheld fix in front of a directive. Withholding it in front of a comment is a refusal for a rare class (`sdd/policy.md`, *Code-fix coverage*).

## Internal choices

- The class is SHARED-BLANK-011 as it stands, so the fix is also withheld where a comment follows the run and the result would have compiled, such as `// Ordinary comment` above `int A;`. This takes away a fix offered today and belongs under `Review notes`. Alternative: withhold only in front of a directive, or a `///` line that leads to one; that needs a second, finer check beside the shared one, for a rare shape.
- The refusal is a sentence of RH8302-004 that points at SHARED-BLANK-011, as RH5022-004 does. Alternative: a new RH8302-005, which would restate a shared rule.
- `documentation/rules/RH8302.md` is unchanged: a withheld fix is covered by `general-notes.md`.

## Follow-up candidates

1. RH8302 reports nothing below a one-line `///` comment that stands behind an ordinary comment on its line.

   ```csharp
   class C
   {
       int _a;

       /* b */ /// c

       int _x;
   }
   ```

   - Today: `scripts/apply-fix.sh --diagnostics-only RH8302` reports nothing, LF and CRLF. With a further `///` line below `/// c`, the blank line is reported.
   - Why it looks wrong: `/// c` documents `_x` (SHARED-DOC-004), and RH8302-001 requires the blank lines behind such a comment to be reported. The formatter moves the comment onto its own line (FMT-DOC-001) and removes the blank line (FMT-BLANK-010).
   - Kind: a difference between the rule and RH8302-001, not an output question. Recommendation: report the line; its fix would follow RH8302-004.
   - Filter facts: damages no user code; no corpus hit (`src/` and `thoenissen/Scruffy` at `0a4f3f0`, searched for `*/` followed by `///`). It is a rare shape for the deferred register.
