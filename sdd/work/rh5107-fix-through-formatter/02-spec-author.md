Role: spec author
Commit: 0adf698
Verdict: change doc written

My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. It relayed the maintainer's answers to Q1 and Q2, which `00-lead.md` records under `Maintainer answers`. I wrote the draft on those answers.

## Files

- Change doc: `sdd/changes/2026-12/rh5107-fix-through-formatter.md`, `Status: Draft`. It lists 14 visible output changes.
- Spec: `sdd/specs/analyzer/RH5107.md`. The intro, `Uses`, non-goals, RH5107-003, and RH5107-004 changed.
- Rule page: `documentation/rules/RH5107.md`. Only *How to fix it* changed: the old text described the removed line and the alignment rule, and both are now wrong. The example is unchanged, and the new fix gives the same result for it.
- No new requirement IDs. `requirement-ids.txt` and `sdd/specs/README.md` are unchanged.

## Changed requirements

- RH5107-003 — The fix lays out the parameter list — changed. The construct is the parameter list and its parts are its parameters (SHARED-FIX-013, FMT-PIPE-035), as in RH5109-003:
  - the first parameter stands directly behind `(`, wherever `(` stands;
  - every comma ends its parameter's line;
  - every further parameter is aligned one column right of `(`;
  - `)` stands on the last parameter's line;
  - one application corrects every comma of the list;
  - a blank line in front of a comma goes away, and one behind it stays.

  The requirement also states why the one-line branch of RH5109-003 cannot be reached: the line break in front of a reported comma lies between two parts.
- RH5107-004 — A comment or directive in the parameter list withholds the fix — changed, and widened from "a comment behind the comma on its line". The boundary is stated by trivia ownership: from the leading trivia of `(` through the leading trivia of `)`.
  - A comment behind `)` does not withhold the fix, because it is the trailing trivia of `)`.
  - A comment on the line of the token in front of `(` does not withhold it either, because it is that token's trailing trivia.
- RH5107-001 and RH5107-002 are unchanged.

## Examples for the tests

- RH5107-003, six examples:
  - basic (`M`, `N`, results unchanged);
  - whole list (`A`, `B`, `D`, `E`, `F`);
  - every comma in one application: one fix on either comma, without Fix All, gives the final result;
  - code kept (`M` spacing kept, `N` type and name joined, `O` moved as one piece);
  - blank lines (`M` removed, `N` kept);
  - `(` that starts a line.
- RH5107-004, three examples:
  - withheld behind the comma (`P`, `Q`, `R`, `S`, `U`, `T`, `V`). `T` and `V` flip from offered to withheld: existing tests that expect their old fix output must change;
  - withheld elsewhere (`W`, `X`, `Y`, `Z`, `O`);
  - offered (`M` comment behind `)`, `N` comment in front of `(` on the name's line).
- Change doc items 12 (tab, SHARED-FIX-013) and 13 (syntax error, SHARED-FIX-011) hold through the shared requirements. They have no RH5107 example of their own, and each is worth one test.

## Examples checked

Every example's input is a file in `/tmp/rh5107/v2/in`, every new output a file in `/tmp/rh5107/v2/out`, and the extra cases are in `/tmp/rh5107/v2/extra`.

- `scripts/compile-fixture.sh /tmp/rh5107/v2/in`: 9 of 9 compile.
- `scripts/compile-fixture.sh /tmp/rh5107/v2/out`: 7 of 7 compile.
- `scripts/apply-fix.sh --diagnostics-only RH5107 /tmp/rh5107/v2/in`: every comma marked `{|RH5107:,|}` in the spec is reported, and nothing else.
- `scripts/apply-fix.sh RH5107 /tmp/rh5107/v2/in` (today's fix, the "before" of the change doc, log in `/tmp/rh5107/v2/today.log`): 16 fixed and 2 no-fix-offered. The no-fix-offered arms are `ex004_withheld`: the runner stops at the first diagnostic without a fix, `P`.
- `scripts/apply-fix.sh RH5107 /tmp/rh5107/v2/tv` (`T` and `V` alone): fixed today with the old RH5107-004 output, which is change doc item 10's `before`. The output must be withheld under the new RH5107-004.
- The `before` of change doc items 1 to 9 and 11 matches `today.log`.
- `scripts/format.sh` on a copy of `in`, run twice; the second run formatted 0 files. Compared with `out`:
  - `ex003_basic`, `ex003_whole`, `ex003_every`, `ex003_blank`, and `ex004_offered` are identical.
  - `ex003_code` differs only where the formatter changes code inside a parameter (`int  a`, and `1 +⏎2` becomes `1⏎+ 2`). Each part keeps its code (SHARED-FIX-013), so the spec's output keeps both. The spec states this below the example.
  - `ex003_paren` differs only where the formatter joins `(` onto `M` (FMT-BREAK-011). A fix keeps the leading trivia of its target (SHARED-FIX-006, FMT-PIPE-017). I checked this with the RH5109 fix, which already formats through the formatter: `scripts/apply-fix.sh RH5109 /tmp/rh5107/p9` on `void M⏎    (int a, int b,⏎     int c)` keeps `(` on its own line and aligns the parameters under it.
- The new RH5107 fix is not built. The `after` outputs are the formatter's layout as checked above, not a run of the fix.
- `/tmp/rh5107/v2/extra/tab.cs` (change doc item 12): today's fix result is fixed, and the tab line stays in place.
- `/tmp/rh5107/v2/extra/syntax.cs` (item 13): `apply-fix.sh` refuses it as `parse-error`, so no fix run was possible. The `before` comes from reading the current provider, which does not format through the formatter and so is not subject to SHARED-FIX-011.
- `scripts/test.sh --project architecture`: 282 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 of 7 passed. This includes `RuleDocumentationExampleTests`, which checks the page example against the shipped fix; the example is unchanged.

## Output questions

_None._ Q1 and Q2 are answered. The lead should still check whether these change-doc items count as covered by those answers. Each follows from the construct and parts of Q1, or from the guard of Q2, but none was shown to the maintainer as an input:
- item 6: one application corrects every comma;
- item 7: the type and name join inside a parameter;
- item 8: a multi-line parameter moves as one piece;
- item 9: a blank line in front of a comma is removed;
- item 10: `T` and `V`, a comment that starts the line behind the comma's line, which the old RH5107-004 explicitly kept offered;
- item 11: the `(` own-line comment `O`;
- item 12: tab withholding;
- item 13: syntax-error withholding.

My recommendation is to treat them as covered, because each is what RH5109's fix already does for the same list. They are listed in the change doc so the lead can decide.

## Internal choices

- RH5107-003 and RH5107-004 are changed in place, not retired and renumbered. They keep their subject, and the tests of unchanged cases stay tied to them. Alternative: retire both and add RH5107-005 and RH5107-006.
- The `Uses` row adds the IDs the new text references: FMT-BREAK-013, FMT-BREAK-015, FMT-INDENT-012, FMT-PIPE-035, RH5109-003, RH5109-004, and SHARED-FIX-013. SHARED-FIX-010 and SHARED-FIX-011 are not added. They apply to every formatter-delegating fix, and RH5109 does not list them either. Alternative: list them.
- The rule page's *How to fix it* is updated, while decision 2 in `00-lead.md` expected it to stay. The old text states the old output ("aligned under the first parameter … the now-empty line is removed"), which is now wrong for the normal case of a removed comma line. Alternative: leave the page. I recommend against that, because it would describe a fix that no longer exists.
- Non-goals added:
  - reporting the shapes of RH5108, RH5106, and RH5109 (the fix only lays them out inside a reported list);
  - the code inside a parameter.

## Follow-up candidates

- Carried over from `01`: the RH5105, RH5106, and RH5108 fixes are hand-written text edits on the same parameter list, and their layout decision duplicates the formatter's. Whether their results diverge from the formatter is not checked.
