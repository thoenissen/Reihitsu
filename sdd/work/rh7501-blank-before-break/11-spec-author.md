Role: spec author
Commit: 8ceb9c0
Verdict: spec written

Repair round 2, lead decisions 11 and 13 of `00-lead.md` (findings #1, #3 and the hint of `10-auditor.md`). Decision 12 is internal; no spec statement depends on it, so no text changed for it. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond those recorded decisions.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed:
  - New fourth condition: no `///` comment (text starting with exactly three slashes) stands behind the token in front of the `break` on that token's line, on a line that moves with the `break`, on the `break`'s own line, or inside the `break` statement. It holds in every documentation mode and whichever token's trivia holds the comment; the sentence names the cause that a parsed `///` behind `break;` is the leading trivia of the closing brace yet still stands on the `break`'s line. A `///` on a line that stays in the block does not withhold.
  - Third condition: the `///` line-end sentence and "two or more `///` lines in a row are one comment that spans several lines" are removed (decisions 7/8 superseded by 11).
  - Normative first sentence: "a `///` documentation comment included" removed; no `///` ever moves with the `break` now (decision 2 superseded).
  - `Why:` gains the reason for the `///` withholding (rare: RH8401 reports a `///` without XML; placement and grouping depend on the documentation mode, so the fix does not model them).
  - Examples: the old positive `///` example (`case 1`, `case 2` moving `/// leave the section`) is replaced by a positive example where `/// about A` and a two-line `/* */` stay in the block above a blank line. The old negative multi-line example loses its two-`///` case. A new negative example has four `///` cases: above the `break`, behind `A();` on its line, inside `break /// … ;`, behind `break;` — "whatever the documentation mode of the parse".
- Change doc `sdd/changes/2026-12/rh7501-blank-before-break.md`:
  - *What*: the `///` alignment bullet replaced by the `///` withholding bullet.
  - *Why*: decision 13 — the answers were given in the session chat, not on #1437. The two maintainer-answer decisions no longer cite #1437 as the place of the answer.
  - *Visible output changes*: the `///` pair's *After* is now "no code fix is offered"; a new pair for `break; /// done` (Before: `/// done` at column 0 in the block, `break;         }` joined with the switch's brace). The multi-line sentence drops the `///` lines.
  - *Decisions*: "A `break` behind a `///` comment lines up with the closing brace" removed; new "A `///` comment at the `break` withholds the fix"; the multi-line decision drops the consecutive-`///` sentence.
  - *Alternatives*: new rejected alternative "move a single `///` line, withhold only for two or more".
- Rule page unchanged: a withheld fix in a corner case (role file, Job 4). `Uses` and requirement IDs unchanged.

## Examples for the tests

RH7501-004: the new positive example (`/// about A` and `/* about A */` staying, `case 1`–`2`) and the new `///` negative example (`case 1`–`4`), each negative case under both `DocumentationMode.Parse` and `DocumentationMode.None`. The single-`///` fix tests named in `10-auditor.md` #3 become no-fix tests.

## Examples checked

- RH7501-004 positive staying example: `scripts/apply-fix.sh RH7501 /tmp/sa11/pos` — fixed under LF and CRLF, output equals the spec's after block exactly; `scripts/compile-fixture.sh /tmp/sa11/out` compiles input and output.
- RH7501-004 multi-line negative (two cases): `apply-fix.sh` — no-fix-offered under LF and CRLF; 2 diagnostics; compiles.
- RH7501-004 `///` negative (four cases): `apply-fix.sh --diagnostics-only` — 4 diagnostics under LF and CRLF; compiles. The fix is still offered on the current head (Parse mode), as the withholding is not built yet.
- Change doc, `break; /// done` *Before*: `scripts/apply-fix.sh RH7501 /tmp/sa11/cd` on the head reproduces it exactly (LF and CRLF).
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Decision 11 records the withholding as a rare input class with no output in question.

## Internal choices

- **The `///` withholding also covers a `///` behind the token in front of the `break` on its line (`A(); /// about A` / `break;`)**, which decision 11 does not name. Probe `/tmp/sa11/probe/p1.cs` on the head, Parse mode: the fix gives `A();                 }`, then `/// note` at column 0, then `break;` — the parsed `///` is the `break`'s leading trivia, so it violates "a comment on the token in front's line stays with that token" and joins `}` to `A();`'s line. Same cause as finding #1 (a parsed `///` behind code is the next token's leading trivia), one check. Alternative: let it stay with `A();` as the spec says for other comments, which needs the fix to handle the parsed placement. Recommend withholding; the lead can narrow it.
- A `///` comment is defined by its text, "exactly three slashes", as `DocumentationAnalysisUtilities.IsDocumentationLine` and RH8401's non-goals read it; `////` is an ordinary comment.

## Follow-up candidates

_None._
