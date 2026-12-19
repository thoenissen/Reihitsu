Role: spec author
Commit: 9d4aa6b
Verdict: #1557: spec written; #1131: spec written (no change in this round)

This is an amendment round. It writes in the lead's decisions 2 and 4 and weighs the skeptic's wording suggestions (decision 5). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decisions, which are the maintainer-facing outcome this round writes down.

## thoenissen/Reihitsu#1557

### Changed requirements

- FMT-BREAK-027 — Attribute lists of declarations start their own line — clarified. All changes are in `sdd/specs/formatter/line-breaks-attributes-accessors.md`.
  - Normative text (decision 5, skeptic's per-gap wording; it also carries decision 2):
    - On an owner other than a parameter, type parameter, or parenthesized lambda, each gap behind one of the owner's attribute lists is decided by the list in front of the gap.
    - Behind a `param:`/`typevar:` list, the phase MUST remove the line break, whatever token follows. That token can be the owner's first token, another such list, or a list of another target, which then does not start its own line.
    - Behind a list of another target, the phase MUST write one.
    - This replaces "A list of another target in front of such a list starts its own line, as the first sentence states", which did not follow once the list was exempt from that sentence.
  - The token enumeration now reads "whatever that token is, such as a modifier, a keyword, a type, a name, or a finalizer's `~`" (decision 5, which covers `~`).
  - New inline cases: `[param: A]⏎~C()` → `[param: A] ~C()` and `[param: A]⏎[B]⏎void U()` → `[param: A] [B]⏎void U()`.
  - Decision 4: a line break between two attributes of such a list MUST be kept, as in a parameter's list. The gap behind the list is decided as above. In an accessor list over several lines, `[param: A,⏎B]⏎set => _v = value;` → `[param: A,⏎B] set => _v = value;`. The column of `B` is left to the indentation phase. Where lists of one target are merged, the merge decides which line breaks it keeps (FMT-STRUCT-029, FMT-BREAK-032).
  - The coverage clause for the mixed case is removed. Only the clause on a list with a comment or directive between its brackets remains.
  - `Why:` gains:
    - each gap is decided by the list in front of it, with no look-ahead, as the rules compare each list with the token behind it (SHARED-ATTR-004);
    - the between-attribute line break is kept because the list keeps the parameter shape and is not split (FMT-STRUCT-029);
    - no attribute rule reports either form.
  - Example 1 (the `param:`/`typevar:` example): its intro is updated and it gains:
    - attribute class `F`;
    - finalizer `[param: A]⏎~C()`;
    - `S` (`[param: A] [B] void S()`);
    - `U` (`[param: A]⏎[B]⏎void U()`);
    - `T` (setter with `[param: A] [B, F]`; `[B, F]` is split by FMT-BREAK-032).
    - These are the Q1 cases of 01-spec-author.md, with `C` replaced by `F` because `C` is the class.
  - New Example 2: a line break between two attributes of a `typevar:` list on a class, of a `param:` list on a method, and of one on a setter in a multi-line accessor list. It also shows a merge (`[param: A,⏎B] [param: F]⏎void N()` → `[param: A, B, F] void N()`), which keeps no line break between attributes (FMT-STRUCT-029).
- FMT-BREAK-068 — clarified (text only). The sentence on line breaks between two attributes now also names this case: "…and in a `param:` or `typevar:` list on any other owner, which is not split (FMT-STRUCT-029), they are kept as well (FMT-BREAK-027)". This was the skeptic's gap: no requirement decided the line break *inside* such a list.

There are no new IDs, no ledger change, no change of code owner, and no `Uses` change (FMT-STRUCT-029 and SHARED-ATTR-004 were already listed). No change doc: this is a clarification of existing behavior in the tests lane. The rule page is unchanged.

### Examples for the tests

- FMT-BREAK-027 Example 1 (extended): new cells are `~C`, `S`, `U`, and `T`; existing cells `R`/`Q` cover the issue's accessor ask with a second pass.
- FMT-BREAK-027 Example 2 (new): `G`, `M`, `N`, and `P`.
- FMT-BREAK-027 inline cases: `[param: A]⏎~C()`, `[param: A]⏎[B]⏎void U()`, and `[param: A,⏎B]⏎set => _v = value;` in a multi-line accessor list.
- The mixed case is no longer withheld; tests may derive from it now.

### Examples checked

- I extracted both FMT-BREAK-027 `param:` examples from the spec text into `/tmp/sa4/in0`, `out0`, `in1`, and `out1`.
  - `scripts/compile-fixture.sh` on each of the four directories: all compile.
  - `scripts/format.sh` on a copy of each input, run twice. First pass: "Formatted 1 of 1"; second pass: "Formatted 0 of 1". The result equals the example output byte for byte, apart from the final newline that the cleanup phase removes.
- `scripts/apply-fix.sh --diagnostics-only` with RH5513, RH5514, RH5523, RH5524, and RH5529 on both outputs: 0 diagnostics each, LF and CRLF. The formatter and the rules agree.
- Inline cases: covered by the same fixtures (`~C`, `U`, `P`). An earlier fixture, `/tmp/sa3`, holds the same cases.
- `scripts/test.sh --project architecture`: 302 passed, 0 failed (recorded in timing.log).

### Output questions

_None._ Q1 is decided (lead row 2, reading A), and so is the skeptic's question on a line break between attributes (lead row 4, reading A). Both are written in.

### Internal choices

- I took the skeptic's per-gap wording. The alternative, keeping the old sentence and adding a Q1 clause, gives the same output. I rejected it because "as the first sentence states" was not true for the gap behind `[B]` once the `param:` list was exempt.
- I took the `~` suggestion as "whatever that token is, such as …", so the list is an explanation, not a boundary (role file, job 6).
- The between-attribute rule is written into FMT-BREAK-027, not FMT-BREAK-062. FMT-BREAK-062 is about parameter lists not wrapping, and FMT-BREAK-027 is where these lists' placement lives. FMT-BREAK-068 points to it.
- Skeptic's test-reuse suggestion (lead row 6): tagging `AttributedAccessorListInsideJoinTests` with FMT-BREAK-027 and fixing the stale summary of `ParamAndTypevarListsOnOtherOwnersKeepTheirOutput`. That is the test implementer's job and is not touched here.

### Follow-up candidates

_None new._ The RH5523/RH5524 spec gap is already in the lead's register.

## thoenissen/Reihitsu#1131

No change in this round. The `Uses` rows and `Why:` references of 01-spec-author.md stand. The new `Why:` sentence cites SHARED-ATTR-004, which is already in the `Uses` row.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- Files changed: `sdd/specs/formatter/line-breaks-attributes-accessors.md` and this handover; `timing.log` gained one line, and it is gitignored.
- Fixtures are outside the repository: `/tmp/sa3`, `/tmp/sa4`.
