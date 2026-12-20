Role: spec author
Commit: 12b7695 (statements derived from this; the spec edits are in the commit that carries this handover)
Verdict: spec written

My prompt contained no intended fix, suspected cause, or hoped-for verdict for me to ignore. It named the clarification that `00-lead.md` decision 3 routes to me. No change doc: this is a clarification in the bug-fix lane. The cause stated is the one the existing requirements already rely on (the output parses, FMT-PIPE-021 / SHARED-FIX-003), and no new output is added.

## Changed requirements

- FMT-BREAK-031 — A join writes the minimal separator, and the phase writes no other space — clarified.
  - The cause is now "would not read back as the same two tokens without an error of the lexer". It adds the case of a pair that reads back as itself but carries a lexer error, with `..` `..` (`....`, CS8635) as the example.
  - The Why gains the reason (FMT-PIPE-021) and the visible case: `a[1 ..⏎..2]` gives `a[1 .. ..2]` when the phase runs alone, and `a[1.. ..2]` after FMT-SPACE-040.
  - `Uses` gains FMT-SPACE-040.
- RH3002-008 — The fix removes the parentheses and keeps the code around them — clarified.
  - The space condition is stated by the same cause: read as one token, as another pair of tokens, or as the same pair with a lexer error. The spread `..` plus the range `..` is the example.
  - The Why adds that `[..(..5)]` would become `[....5]`, which does not parse (SHARED-FIX-003).
  - `Uses` gains SHARED-FIX-003.
- FMT-SPACE-040 — No space on either side of a range operator — clarified, wording only. "three dots in a row, which the lexer reads as one token" becomes "... for which the lexer reports an error".
  - The old wording contradicted the new statement. `....` lexes as two `..` tokens with CS8635, not as one token.
  - Its own Why already said "a sequence the lexer rejects (CS8635)".

## Examples for the tests

- FMT-BREAK-031: `a[1 ..⏎..2]` gives `a[1 .. ..2]` when the phase runs alone, and `a[1.. ..2]` in the whole pipeline. The skeptic's items 1–3 are the rest of the matrix.
- RH3002-008: `[..(..5)]` → `[.. ..5]`, using the `Range` `GetEnumerator` extension from `01-skeptic.md`. The skeptic's items 4–5 add Fix All and the `.5` neighbour.

## Examples checked

- FMT-BREAK-031, input `a[1 ..⏎..2]` (fixture `/tmp/sa-rdj`):
  - `scripts/compile-fixture.sh`: parses, but is parsed only, with CS0029 (Range to Index). The shape cannot compile.
  - `scripts/format.sh` today gives `a[1....2]`, the bug: not built yet.
- FMT-BREAK-031, expected output `a[1.. ..2]`:
  - `compile-fixture.sh`: parsed only, CS0029 alone.
  - `format.sh` twice: the line stays unchanged.
- Claim "`....` lexes as two `..` with CS8635":
  - `compile-fixture.sh` on `a[1....2]` reports CS8635 at the first dot.
  - It reports CS0029 at the third dot, which is a second `..` token starting a range.
  - `a[1...5]` also gives CS8635, which supports the FMT-SPACE-040 wording.
- RH3002-008, input `[..(..5)]`:
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh --diagnostics-only RH3002`: reports `(..5)` under LF and CRLF.
  - `apply-fix.sh RH3002` today: `invalid-result` `[....5]`, the bug: not built yet.
- RH3002-008, expected result `[.. ..5]`:
  - `compile-fixture.sh`: compiles.
  - `--diagnostics-only`: no diagnostic.
- `scripts/test.sh --project architecture`: 331 passed.

## Output questions

_None._ Every output named here follows from unchanged requirements, as `01-skeptic.md` states.

## Internal choices

- Placement: I put the cause into the normative sentence of both requirements and the visible case into the Why, so the example lives in prose. I added no new before/after block. Alternative: a separate example block in FMT-BREAK-031. Not chosen, because its input cannot compile and the skeptic's list already seeds the tests.
- RH3002-008 now states the full cause, "one token or another pair of tokens", and not only the lexer-error case.
  - The shared predicate already decides "another pair", so this describes existing behavior.
  - Alternative: add only the lexer-error clause. That keeps the cause partial, against step 6 of my role.
- FMT-SPACE-040 wording fixed, as above. Alternative: leave it. Not chosen, because it would contradict the clarified FMT-BREAK-031 about how `....` lexes.
- Not touched:
  - FMT-STRUCT-026 ("would otherwise read as one token"): its left token is one the transform creates, never `..`.
  - FMT-BREAK-050 (prefix operators): `..` is not in its operator list.
  - Neither one contradicts the clarification.
- The rule page `documentation/rules/RH3002.md` is left alone. What is reported and how to fix it are unchanged in the normal case.

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.

## Amendment — wording correction after the implementer

Commit: b38237b

Correction requested by the lead. The implementer probed Roslyn 5.13's `SyntaxFactory.ParseTokens` (`04-implementer.md`, *Why a dot-kind check, not a lexer-error check*):
- `..` lexes as two `DotToken`s and `....` as four.
- No token carries a diagnostic.
- The parser composes touching dots and reports CS8635.

So my wording "an error of the lexer" named the wrong component. I did not repeat the probe. `scripts/compile-fixture.sh` shows the CS8635 but not which stage reports it. Corrected statements:

- **FMT-BREAK-031:** the cause is now "would not parse back as the same two tokens". Its explanation lists one token, another pair, the start of a comment, or "a dot that ends the first touches a dot that starts the second, and the parser composes dots across the gap". The example `....` → CS8635 stays. The Why sentence now reads "Touching dots need the space for the same reason, because the parser composes them across the gap …".
- **RH3002-008:** the same cause and the same dot explanation; `....` "parses with the error CS8635".
- **FMT-SPACE-040:**
  - The normative text "for which the lexer reports an error" becomes "which the parser rejects".
  - In its Why, the older "a sequence the lexer rejects (CS8635 …)" becomes "the parser rejects". This is the same statement and the same inaccuracy, so I fixed it too.

No output, requirement ID, `Uses` row, or example changes. Not touched: the "lexer" in the FMT-SPACE unary-operator Why and in RH6018, RH6019, and RH6020. Those cases, `--a`, `++a`, and `&&a`, really are lexed as one token.

The test comments the implementer names ("read back only with a lexer error") are outside my role. The test implementer or cleaner should align them.
