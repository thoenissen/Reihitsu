Role: spec author
Commit: 0b1721f
Verdict: #1773: spec written (no change in this pass); #1443: spec written

This pass carries out `00-lead.md`, *Decisions taken*, row 11: a refusal after the audit, not a repair round. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict beyond row 11 itself. I touched no test file and no production file.

## thoenissen/Reihitsu#1773

### Changed requirements

_None._ Row 11 concerns only the closing brace (#1443).

### Examples for the tests

_None new._

### Examples checked

_None new._

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed, in *The closing brace of the list*:
  - A brace moves only where the line on which its owner (the type, extension block, or namespace) starts begins with a member of the list that holds the owner. This uses the condition *The line begins with a member*, with the owner in the place of the changed member: the line's first token starts the line, and it is the first token of the owner or of a member in front of it in the same list.
  - That line is not followed back through a chain.
  - Otherwise the brace stays where it is, and every brace behind it on its line stays with it. Braces in front of it that the bullet already moved keep their lines.
  - The cause kinds are listed as explanation only.
  - The `Why` now states that the owner's line gives the declaration's column only where it begins with a member. It states why the line is checked as it stands and not followed back (no second column rule, *Special cases do not grow the source*).
  - New example block, *the line on which the owner of a moved brace starts*, with four RH5417 cases:
    - `int _x; class D` moves.
    - The continuation of a wrapped initializer stays.
    - `class C { class D` stays.
    - `namespace N { class C` with a nested `D`: `D`'s brace moves, and `C`'s and `N`'s braces stay behind it.
- RH5417-003 — clarified: its column sentence now carries the condition and the "otherwise stays" side, and points to SHARED-FIX-007.
- Change doc `sdd/changes/2026-12/shared-line-scope.md` (Status stays Accepted):
  - *What*: the column sentence carries the condition.
  - *Unchanged*: the refused class with the continuation input, its output (the same on `main`), the other cause kinds, and the mixed inner-moves/outer-stays case.
  - *Decisions*: new subsection *A brace moves only where its owner's line begins with a member* (row 11). It includes the `    } class D` consequence (see *Internal choices*). The column bullet under *Several braces…* now points to it.
  - *Alternatives*: two rejected options, "follow the owner's line through a chain" and "the owner's line whitespace wherever that line stands".
- SHARED-EMPTY-006 and SHARED-EMPTY-009 are unchanged: they defer to SHARED-FIX-007 by reference, so they inherit the condition.
- I left the rule pages alone: this is a corner-case refusal.

### Examples for the tests

- SHARED-FIX-007, the new block *the line on which the owner of a moved brace starts*, all four cases, under LF and CRLF.
- The fourth case, `namespace N { class C` with a nested `D`, is not built: on 0b1721f all three braces move.

### Examples checked

The fixtures are in `/tmp/sa15/in` (inputs) and `/tmp/sa15/out` (the new example outputs), outside the repository.

- `scripts/apply-fix.sh RH5417 /tmp/sa15/in` was run on 0b1721f and on a worktree of `main` e9b2395, in both cases with 18 fixed, 0 invalid-result, and 0 line-ending-drift. The results:
  - `member_in_front`: the branch output equals the example (patched copy compared with `cmp`).
  - `continuation` and `one_line_header`: the `main` output equals the example (`cmp`). The branch moves both braces, to column 8/0 and column 0/0, which is the audited defect.
  - `inner_moves_outer_stays`: `main` gives `        } } } }`, and the branch moves all three braces. The example's expected output is derived from the spec and is not built yet. Its unchanged parts match.
  - Also refused under the new text, run as fixtures but not added to the spec: `statement`, `verbatim`, `comment_tail`, `sibling_brace`, and `ns_header`. `main` keeps `} }` (or `} } }`) in every one.
- `scripts/compile-fixture.sh`: all 9 inputs and all 4 outputs compile.
- `scripts/format.sh` was not run on the refused outputs: they are not formatter-stable by design, like the existing *On the other side* examples.
- `scripts/test.sh --project architecture`: 302/302 pass.

### Output questions

_None._ Row 11 is the lead's rare-shape refusal and keeps `main`'s output for the refused class.

### Internal choices

- **`    } class D` is refused.** In this case a sibling's closing brace starts the owner's line in the member column. Row 11 names the condition *The line begins with a member*, and a line that begins with a sibling's `}` does not meet it, so the brace stays. The same holds for a comment tail that happens to be indented to the member column.
  - The auditor listed both cells as *holding* on ede52ff, where the brace lands in column 4.
  - Alternative: follow the owner's line back through the chain. Row 11 rules that out ("not restructured").
  - The lead should make sure that the parallel test implementer does not pin `} class D` as a moving case.
- **Order of the check.** Each brace in the outward run is checked against its own owner's line. The first brace that is refused ends the run, and the braces behind it stay. That is how I read "a closing brace — and the braces outward from it". The fourth example shows it.

### Follow-up candidates

_None._
