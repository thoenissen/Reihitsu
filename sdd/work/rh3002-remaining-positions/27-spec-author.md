Role: spec author
Commit: db878786a1ce90918ab084b58c7d4cd91a1ee676
Verdict: spec written

This handover carries out decision 20. I re-derived the wording from the case and from the implemented check described in `26-implementer.md`. I did not copy the implementer's suggested text. My prompt carried no suspected cause or hoped-for verdict beyond naming decision 20.

## Changed requirements

- **RH3002-014 — clarified.**
  - Normative sentence: the pair is kept when a query expression ends at the content's last token, or at a token reached from it by reading past the `)` of a parenthesized expression the content ends with, one such `)` after another. "The content is a query expression" now adds "whatever its own last token is".
  - "Any other content" now means content where no query ends at any of these tokens, for example when an argument list's `)`, a `]`, or a `}` closes the query inside it. The old parenthetical, "one whose last token is a `)` that closes an argument list", also matched `select (from b in ys select f(b)) into g`, which is kept.
  - `Why:` gains one sentence. It explains why the condition checks every token it reaches, starting with the content's own last token, and it uses `select (from b in ys select (b + 1)) into g` as the example.
  - Example: the reported block gains `q10`, `select (from b in ys select {|RH3002:(b + 1)|}) into g select g.Count()`. Its fix result is `select (from b in ys select b + 1) into g`. The block's lead-in now says "the query's own trailing pair included".
- Change doc `sdd/changes/2026-12/rh3002-remaining-positions.md`:
  - The *What* bullet and the RH3002-014 *Decisions* paragraph had the same read-past-then-compare wording. I restated both the same way.
  - The *Decisions* paragraph names the case. `(b + 1)` is reported as a `select` expression, a position `main` does not report, so neither pair is reported on `main`.
  - The paragraph on statements too deep to read again now says "the tokens from its last token past the pairs it ends with".
  - No *Visible output changes* entry was added, and the status stays `Accepted`.
- No requirement ID was added or retired. The rule page is unchanged, because this is a corner case.

## Examples for the tests

- RH3002-014 `q10`: `select (from b in ys select (b + 1)) into g`. Only `(b + 1)` is reported; the outer pair is kept. The fix gives `select (from b in ys select b + 1) into g`. Test it at 2 and at 100 000 terms, paired with its shallow twin as `…DeepStatementTests` does.

## Examples checked

Fixtures are in `/tmp/sa27`. The RH3002-014 reported block's input is `/tmp/sa27/in/E.cs`, and its fix result, extracted from the spec, is `/tmp/sa27/out/E.cs`.

- `scripts/compile-fixture.sh`: both files compile.
- `scripts/apply-fix.sh RH3002` on head 8dad785, LF and CRLF:
  - fixed, 0 parse-error, 0 invalid-result;
  - the result is identical to the spec's After block, `q10` included.
- `--diagnostics-only` on head: 7 diagnostics, one per spec span. For `q10`, only `(b + 1)` at (10,60)-(10,67) is reported.
- `--diagnostics-only` on `origin/main`, in a temporary worktree that I removed afterwards: only q4 and q9 inner are reported. The `select` positions r1–r4 and `(b + 1)` are new positions in this run. The change doc's "a position `main` does not report" is based on this run.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._ Decision 20 settles the output, and head already produces it.

## Internal choices

- **Change doc edited even though the case was not stated there.** Its *What* bullet and *Decisions* paragraph restated the same read-past-then-compare rule, and that rule is what contradicts the case. I aligned those sentences and added the case to the *Decisions* paragraph. The alternative was to leave the change doc untouched, but then it would contradict the spec.
- **The query is a query that ends at the token.** The wording does not say "a query whose last token is …". This matches the code, which walks up from the token while each node ends at it. The alternative was the implementer's "at the last token or at any token reached by reading past a trailing pair's `)`". That is the same meaning; I chose "one such `)` after another" to make the repetition explicit.

## Follow-up candidates

_None._
