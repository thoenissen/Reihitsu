Role: spec author
Commit: 0145004
Verdict: spec written

Follow-up to the full draft: the answers of batch 2 (A and A), the skeptic's internal choices 1 to 3, and `Status: Accepted` in the change doc. `01-spec-author.md` stays valid for everything not named here.

## Changed requirements

- RH5103-001 — A statement that starts on the last line of its predecessor is reported — changed: states the answer on empty statements, and that a `;` which is the statement of a label or an embedded body is no empty statement of the list; example added for the latter.
- RH5103-004 — Anything but whitespace in front of the statement withholds the fix — clarified: `Why:` names what RH3102 does with the `;`; examples added for a spanning predecessor, a switch section, and top-level statements.
- RH5103-005 — No fix in a block whose opening brace is on the line — clarified: `Why:` only. It states why the line of the brace decides and not the predecessor's last line, and limits the claim about RH5417 and RH5403 to blocks on one line.
- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — changed: names RH5103 as an exception.
- SHARED-STMT-007 — A moved statement takes the column one level below the line its list opens on — clarified: one clause of `Why:`.

The change doc has two new decisions (empty statement, rule-page description), the limited claim about RH5103-005, two rejected alternatives, and the updated list of affected requirements. No new or retired ID. The rule page already holds the accepted text.

## Examples for the tests

RH5103-001, RH5103-003, RH5103-004, RH5103-005, FMT-BREAK-006 (top-level example).

## Examples checked

The claims, on this branch, `scripts/apply-fix.sh --diagnostics-only` unless named otherwise:

- RH5401 to RH5419: none reports the block of `() => { M(1,⏎2); M(3, 15); }`, of the same `delegate`, local function, method, and accessor, or of a bare block in that shape. RH5402 reports only the `if` form. On one line, RH5417 reports the accessor, lambda, anonymous method, local function, and method, and RH5403 the `if`; neither reports a one-line block nested in a block, in a switch section, or of a `try`. The `Why:` therefore says "often" and names SHARED-BLOCK-001.
- `break; case 2: M();` and `case 6: break; case 7:`: reported by neither RH5103 nor RH5401 to RH5419. RH5402 reports the `{` of `case 5: if (x > 1) {`, but not that of a lambda, an anonymous method, a local function, or a bare block behind a `case` label. The old clause was therefore wrong for `{` too, not only for labels, and the new one covers both. `scripts/format.sh` puts each of these sections on a line of its own.
- RH3102 reports the `;` in a block, a switch section, and at top level; `scripts/apply-fix.sh RH3102` removes it in the first two and offers no fix at top level.

The examples:

- All 18 `csharp` blocks of `RH5103.md`, `--diagnostics-only RH5103`, LF and CRLF, in a disposable copy with a minimal version of the changed analyzer (nothing of it is in the branch): the reported positions are the marked ones. The only difference is RH5103-006's first block, which shows the C# 10 result.
- RH5103-001, `;` that ends the statement in front: reported and fixed on this branch already.
- RH5103-004, the block and switch-section example: no fix offered in the copy. The top-level example: positions checked; the copy's code fix was not changed for top level, so its "no fix offered" proves nothing there. The withheld fix follows from the gap that RH5103-004 names; `01-spec-author.md` checked the same two shapes with a changed fix.
- `scripts/compile-fixture.sh`: 14 blocks compile; the 4 with top-level statements are parsed only, each with the single error CS8805.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- RH5103-005 keeps "the line on which the preceding statement starts" (the skeptic's internal choice 4); the `Why:` now gives the reason. Alternative: the line on which it ends, which would offer the fix in a lambda's block at the column the maintainer rejected.
- The statement on `;` behind a label or an embedded body stands in RH5103-001, not in a requirement of its own, because it only delimits "empty statement" there.

## Follow-up candidates

_None._ The skeptic's candidate is recorded in `00-lead.md`.
