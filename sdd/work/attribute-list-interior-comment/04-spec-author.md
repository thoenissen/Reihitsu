Role: spec author
Commit: 67e997e
Verdict: spec written

This is an amendment pass after the skeptic. It carries out decision row 8 of `00-lead.md` and sets the change doc to `Status: Accepted` (row 9). The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond those rows. I worked from `00-lead.md`, `02-spec-author.md`, `03-skeptic.md`, and the specs.

To check the *after* outputs, I used the scratch copy at `/tmp/a2063`, as 02 and 03 did. It differs from the branch only in the two removed `InteriorContainsCommentOrDirective(attributeList)` skips. I treated it as a probe of what the spec requires, not as the fix. No code on the branch was touched.

Files changed:
- `sdd/changes/2026-12/attribute-list-interior-comment.md`. Status is now Accepted. *What* names the file-level case and the field/event-field refusal. *Visible output changes* qualifies "the placement rules report nothing" for a field or event field with a comment, and adds a new section 5 for file attribute lists. A new decision, *File attribute lists, fields, and the boundaries*, is added.
- `sdd/specs/formatter/line-breaks-attributes-accessors.md`, FMT-BREAK-069:
  - It names the compilation unit's file list behind such a list, pointing to FMT-BREAK-064.
  - It names the position around the target's `:`, with `[return: /* c */ A]`.
  - It states that FMT-UNSUP-004 refuses a field or event field with a comment between its brackets, while a directive-only field list is placed.
  - The first example now says it is parsed without `DEBUG`, and that FMT-UNSUP-009 would refuse it with `DEBUG` defined.
  - It has a new third example for the file attribute lists.
  - `Uses` gains FMT-UNSUP-004 and FMT-UNSUP-009.
- `sdd/specs/shared/attribute-targets.md`, SHARED-ATTR-029:
  - It names the position around the target's `:`.
  - It restores the statement that trivia in front of the `[`, such as a documentation comment, withholds nothing. The retired SHARED-ATTR-011 example with a documentation comment in front of the list is restored here.
  - It states that the fix is offered for a field or event field even though the formatter refuses it.
  - `Uses` gains FMT-UNSUP-004.

No requirement ID was added or retired. `requirement-ids.txt` is unchanged. Rule pages are unchanged (role step 4: corner case).

## Changed requirements

- FMT-BREAK-069 — A comment or directive between an attribute list's brackets does not change its placement — changed (file lists, target colon, field refusal, DEBUG note, example added)
- SHARED-ATTR-029 — A comment or directive inside the list does not withhold the placement fix — changed (target colon, trivia in front of `[`, field note, example added)
- The retirements of RH5501-004 and RH5503-004 stand, as row 8 accepts.

## Examples for the tests

- FMT-BREAK-069, new third example (file attribute lists). This is the formatter test row 8 asks for (skeptic finding 1).
- FMT-BREAK-069 inline cases, each worth a formatter test:
  - `[return: /* c */ A] int M()`
  - `[A /* c */] int _a;` refused (FMT-UNSUP-004)
  - `[A⏎#if DEBUG⏎, B⏎#endif⏎] int _b;` placed
- SHARED-ATTR-029, the new documentation-comment example (RH5513). Retag `RH5513…VerifyDiagnosticAndCodeFixWithDocumentationCommentInFrontOfList` (around line 793) to SHARED-ATTR-029.
- Skeptic finding 2 (type-parameter wrap behind a joined list, `03-skeptic.md`) gets a test by row 8. No spec text was needed: FMT-BREAK-069 and the unchanged collapse guard already decide it.
- Everything else as listed in `02-spec-author.md`.

## Examples checked

Fixtures are in `/tmp/f04/`. "Patched" means `/tmp/a2063`. "Today" means the branch at 67e997e.
- FMT-BREAK-069, file-list example (`asm/Asm.cs`):
  - `compile-fixture.sh`: compiles.
  - Today, `format.sh` leaves the input as written, and `apply-fix.sh --diagnostics-only RH5501` reports `Asm.cs(3,1)-(3,22)`.
  - Patched, `format.sh` gives the example's output, which is stable on a second pass.
  - Patched, `--diagnostics-only` RH5501 and RH5503 report nothing on that output.
  - Patched, `apply-fix.sh` RH5501 and RH5503 each give `fixed (1 action(s), 1 iteration(s))` under LF and CRLF, each splitting its own line.
  - Pre-existing behavior, unchanged by this run: both today's and the patched output drop the final newline.
- FMT-BREAK-069 / SHARED-ATTR-029 target colon (`rc/Rc.cs`): compiles. Patched `format.sh` gives `[return: /* c */ A]⏎int M()`.
- Field/event field with a comment (`fld/F.cs`): compiles.
  - Patched `format.sh` reports `unsupported syntax: a comment between a variable declaration's own tokens` and leaves the file unchanged.
  - Patched `apply-fix.sh` RH5517 and RH5519 give `fixed` under LF and CRLF, placing the list on its own line.
- Field with a directive only (`fd/F.cs`): compiles. Patched `format.sh` gives `]⏎int _b;`. The `]` is re-indented by one column, as in FMT-BREAK-069's `O`.
- SHARED-ATTR-029, documentation-comment example (`doc/D.cs`): `apply-fix.sh RH5513` today gives `fixed` with exactly the example's output, under LF and CRLF. It parses only: `compile-fixture.sh` gives CS0246 for `A`, as the spec's other examples do.
- `scripts/test.sh --project architecture`: 300 passed and 2 failed. These are the same two failures 02 reported and expects until the tests are written:
  - 20 tags name retired IDs.
  - FMT-BREAK-069 and SHARED-ATTR-029 have no covering test.

## Output questions

_None._ Every output in this pass follows from FMT-BREAK-064 (unchanged), FMT-UNSUP-004 (unchanged), or answer A.

## Internal choices

- File lists: FMT-BREAK-069 names the case and points to FMT-BREAK-064, rather than leaving it to FMT-BREAK-064 alone (row 8).
- Target colon: named in the position list with an example, rather than covered only by the cause sentence (row 8).
- The field refusal is stated in both FMT-BREAK-069 and SHARED-ATTR-029, and the change doc's "report nothing" claim is qualified, rather than stated in the change doc alone.
- The `#if DEBUG` examples are kept, with a note that they are parsed without `DEBUG` and that FMT-UNSUP-009 refuses them with `DEBUG` defined. The alternative was `#if false` (row 8 keeps DEBUG).
- The documentation-comment example is restored under SHARED-ATTR-029, so the existing test keeps a requirement to tag. The alternative was retagging it to RH5513-004 alone.

## Follow-up candidates

_None new._ The two candidates already in `00-lead.md` stand.
