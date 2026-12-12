Role: spec author
Commit: 7bd2cc1
Verdict: spec written

Amendment for decision 8 (`00-lead.md`), from the skeptic's internal choices 1 and 2 (`03-skeptic.md`), under the maintainer's answer Q1-A. My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. The change doc keeps `Status: Draft`, because escalation 10 is still open.

## Files

- Spec `sdd/specs/analyzer/RH5107.md`:
  - `Uses` gains FMT-BREAK-016, FMT-BREAK-061, and FMT-BREAK-062.
  - RH5107-003 names the joins inside a part as RH5109-003 does: type and name, the gaps around a default value's `=`, a member access in a default value, and a parameter's attribute list.
  - RH5107-003 gains RH5109-003's *A part that cannot keep its lines* sentence.
  - RH5107-003 gains two examples: joins, and the column-4 boundary.
- Change doc `sdd/changes/2026-12/rh5107-fix-through-formatter.md`:
  - Item 7 is widened. Its title, inputs, and before/after now cover the attribute list (`M`), the default value's `=` (`P`), and the member access (`Q`) next to the type and name (`N`).
  - New item **8b**: a part that cannot keep its lines, with both sides of the boundary. It is numbered 8b, not 9, so the item numbers that `00-lead.md` decisions 4 to 6 cite stay valid.
  - *Why* gains one sentence for decision 10. The fix result is not whole-document formatting: parameters keep their code, a `(` that starts a line stays, and code outside the list is not formatted. What holds is that formatting the fixed document changes the list's layout no further.
  - *Decisions* now also counts 8b among the changes that follow from Q1-A.
- No new requirement IDs. The rule page and `sdd/specs/README.md` are unchanged. The rule page states nothing about these corner cases (role file, step 4).

## Changed requirements

- RH5107-003 — The fix lays out the parameter list — changed again: the joins inside a part are named, the cannot-keep clause is added, and there are two new examples.

## Examples for the tests

The two new RH5107-003 examples:
- **Joins:** `M` attribute list, `N` default `=`, `O` member access. There is one reported comma in each list.
- **Boundary:**
  - `K`: `2` lands exactly in `void`'s column (4) and keeps its code.
  - `L`: `2` is one column further left and gets the formatter's layout, `int b = 1⏎                   + 2`.
  - This is the FC-003 two-sided pair, one column apart.

Earlier examples are unchanged; see `02-spec-author.md`. The skeptic's list of 8 existing tests that flip still applies.

## Examples checked

The fixtures are in `/tmp/rh5107/v4`: `in`, `out`, `proxy`, and `fmt`.

- `scripts/compile-fixture.sh` on `in` and on `out`: 2 of 2 compile in each.
- `scripts/apply-fix.sh --diagnostics-only RH5107 /tmp/rh5107/v4/in`: every comma marked `{|RH5107:,|}` is reported (5), and nothing else, under LF and CRLF.
- `scripts/apply-fix.sh RH5107 /tmp/rh5107/v4/in` is today's fix, which gives the `before` of items 7 and 8b. It matches the change doc: 4 fixed, LF and CRLF.
- The new fix is not built. I used the RH5109 fix as a proxy: `scripts/apply-fix.sh RH5109 /tmp/rh5107/v4/proxy`, on the same lists with `int x, ` in front, so the target and parts are the same. It gives the `after` layout of every list in both examples (`[A] int a`, `int b = 1`, `int b = C.K`; `K` keeps `2` in column 4; `L` gives `1⏎                   + 2`). 4 fixed, LF and CRLF.
- `scripts/format.sh`, run twice on a copy of `in`; the second run formatted 0 files. Compared with `out`:
  - The joins example is identical inside the lists. The formatter also writes `class AAttribute : Attribute;`, which is outside the list, so the fix leaves it (SHARED-FIX-006). RH5109-003's example shows the same class the same way.
  - `L` is identical.
  - `K` differs as expected: whole-document formatting gives `L`'s layout, while the fix keeps the part's code (SHARED-FIX-013). The spec states this below the example.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Decision 8 routes both gaps under Q1-A. Escalation 10 stays open with the lead.

## Internal choices

- Item **8b** keeps the change doc's numbering stable. The alternative was to renumber 9 to 15 and update the references in `00-lead.md`.
- The boundary pair is one column apart (`2` in column 10 against column 9, with `int b` moving six columns). RH5109-003 instead shows the boundary as an exact-column case and a far-left case. One column apart is the tighter FC-003 pair. Alternative: copy RH5109's shape.
- The member-access join (FMT-BREAK-061) is named and exemplified as well. The skeptic recommended the `Uses` entry, and RH5109-003 names the join. Alternative: list it in `Uses` only.
- The modifier join (`ref⏎int a`) is not exemplified. The general *Joins inside a part* reference covers it, and RH5109 pins it.

## Follow-up candidates

_None_ new. The RH5108, RH5105, and RH5106 candidate in `00-lead.md` is unchanged.

Status follow-up: the change doc is set to `Status: Accepted`. The lead accepted it, and the maintainer answered escalation 10 with A.
