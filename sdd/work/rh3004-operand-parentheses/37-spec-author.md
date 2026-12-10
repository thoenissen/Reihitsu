Role: spec author
Commit: 5d96973
Verdict: text written

This pass carries out Decision 24 of `00-lead.md` (finding #9 of `36-auditor.md`, a documentation finding). My prompt carried no intended fix or hoped-for verdict. Only Markdown prose changed: no test, no code, no rule page, and no code block that a test copies.

## Changed requirements

- **RH3004-013 — The fix is withheld where the lambda changes what the code binds to — clarified.** No ID added or removed.
  - **Normative text.** Every by-category claim is gone: "In a variable's initializer, for example, …" and "in an argument, a cast operand, or the value of `+=`, … still converts". The class is stated once, by the compiler's result for the code at hand, "not a list of errors or of positions". The withheld side names only the variable initializers of the spec's own examples (CS0103, CS0246, CS1660), and the CS8917 and natural-type cases as concrete code (`object e = delegate (int value) { return null; };` / `{ return value; }`). The kept side names only "the argument example below" (`N(delegate () { Foo(); })` with `void N(Action a)`, tested by `SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix`). The cast operand and `+=` are no longer named.
  - **`Why:`.** "a list of errors would miss members, as the same error takes the conversion away in one position and leaves it in another" now reads "a list of errors or of positions would miss members, as the same error takes the conversion away in one piece of code and leaves it in another".
  - **Example lead-ins.** "here in variable initializers" → "in these variable initializers"; "In an argument, the same error leaves…" → "In this argument, …"; "withheld too in variable initializers where…" → "withheld too in these variable initializers, where…". The code blocks are unchanged.
- **Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`.** Status stays `Accepted`.
  - Entry 9, closing paragraph: the position sentence and the `+=` and cast claims are replaced by "the compiler's result for the code at hand, not a property of the error or of the kind of position", with the argument `N(delegate () { Foo(); })` as the one concrete example, fixed as before with the same error.
  - Decision paragraph: "which errors take it away depends on the position — … an argument, a cast operand, or the value of `+=` …" is replaced by "the same error can leave the conversion in place in other code, as in the argument of entry 9"; the class is "stated by the compiler's result rather than by a list of its errors or of positions".
  - No visible output change is added or removed. The cast operand result with a body error is entry 1's change applied to code with an error; the change doc no longer names it separately.
- **Rule page.** Unchanged.

## Text-only proof

`scripts/verify-text-only.sh --base 1e4a202 --head worktree` (before this handover was written):

`TEXT-ONLY PROOF: PASS — base=1e4a202 head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`

## Examples for the tests

None new. The examples of RH3004-013 are unchanged in code; their tests stand.

## Examples checked

- CS8917, `/tmp/sa32/obj` (`object e = delegate (int value) { return null; };`): `scripts/apply-fix.sh RH3004`, LF and CRLF: no-fix-offered.
- Natural type, `/tmp/sa32/objnat`: fixed, LF and CRLF.
- Argument, `/tmp/sa32/arg`: fixed, LF and CRLF, as in `32-spec-author.md`.
- The other blocks are unchanged in code.
- `scripts/test.sh --project architecture` not run: no requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

- **Kept the CS8917 and natural-type cases as concrete code** rather than dropping them: they are statements about one written input each, not a category, and the auditor closed #8 with them. Alternative: drop them, leaving only the tested examples.
- **Dropped the cast operand and `+=` from both texts** rather than tying them to exact code, per Decision 24 (keep only the tested argument example).

## Follow-up candidates

_None._
