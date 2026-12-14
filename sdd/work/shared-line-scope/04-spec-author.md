Role: spec author
Commit: 82ee0f2
Verdict: #1773: spec written; #1443: change doc written

This is the amendment pass. It carries out `00-lead.md`, *Decisions taken*, rows 5–8; row 6 replaces the column part of row 3. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. The change doc stays `Status: Draft`.

## thoenissen/Reihitsu#1773

### Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed (row 5).
  - The first sub-bullet of *Shared line*, *A fix that lays out the member*, is replaced by *The fixes it applies to*. That sub-bullet is a normative, complete list: the fixes of RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3209, RH3210, RH5110, RH5113, RH5401, RH5404, RH5408, RH5412 to RH5419, and the RH5111 fix where the code it changes is a property declaration.
  - It applies to no other fix. Under every other fix, the members on the changed member's lines and the closing brace behind it MUST stay. The exception is a rule spec that states its own handling (SHARED-ATTR-026, RH7101-004).
  - The keep-side examples are explanation only: RH6023/RH6024 (gap), RH4106 (rename), RH5111 on a field declarator or an enum member, RH5105/RH5106/RH5107/RH5109 (parameter list), RH7105 (modifier order). RH3208 lays out a local function, which is no member.
  - The cause is now only in the `Why`, with the reason the list is normative: a cause text cannot tell a constraint-clause fix from a parameter-list or modifier fix.
  - The intro sentence now points at the first sub-bullet for the scope.
- I checked the list against `rg FormatMemberOnLinesOfItsOwnAsync src` and the subclasses of its three base classes. It matches.

Change doc `sdd/changes/2026-12/shared-line-scope.md`:
- *What* and *Why* state the list as normative and complete, and say why a description by cause was rejected.
- *Decisions* says the list is the normative part.
- *Alternatives* gains "the list of fixes described by its cause".

### Examples for the tests

SHARED-FIX-007: the RH6024 and RH5111 examples are unchanged. Row 9 asks for one test per keep-side mechanism under LF and CRLF. Those mechanisms are the ones the sub-bullet lists as explanation, and the skeptic's measurements in `03-skeptic.md` give the input for each.

### Examples checked

Nothing changed in the examples of this issue. They were checked in `02-spec-author.md`.

### Output questions

_None._

### Internal choices

- The sub-bullet is renamed to *The fixes it applies to*, because it now names the fixes rather than describing them. The alternative was to keep the old title over the list.
- The RH5111 property case is stated as "where the code it changes is a property declaration", not as a separate rule ID entry.

### Follow-up candidates

_None_ beyond the thoenissen/Reihitsu#1394 note already in `00-lead.md`.

## thoenissen/Reihitsu#1443

### Changed requirements

- SHARED-FIX-007, sub-bullet *The closing brace of the list*, changed:
  - **Column (row 6).** Each moved brace starts with the whitespace at the start of the line on which the declaration that owns it starts. The owner is the type, the extension block, or the namespace. The declaration starts on the line of its first token, which is the `[` of its first attribute list where it has attributes. The rule states explicitly that this is not the whitespace of *Where the separated code starts*, and not that of the opening brace's line.
  - **Untouched line (row 7).** The brace moves whether or not the fix edits its line, as a member does. The sub-bullet names the RH5110 namespace case.
  - **Multi-line comment (row 8).** Across a gap whose only line break lies inside a multi-line comment, the brace does not share the line and MUST stay. This is today's output.
- SHARED-FIX-007 `Why`: the column sentence now uses the owner's starting line, where formatting the document and the RH5404 fix put the brace. A wrapped head line is a continuation's column, which RH5204 reports. The `Why` also gains the reason for the untouched-line case and the reason for the multi-line comment case.
- SHARED-FIX-007 examples:
  - The column wording is corrected in the two existing explanations.
  - New: the K&R head over two lines (`class C : System.Exception,⏎    System.IDisposable {`) with RH5417. The brace goes to column 0.
  - New: the RH5110 namespace example, a brace on a line the fix does not edit.
  - New, on the other side: the multi-line comment gap with RH5417.
- RH5417-003: the column wording is changed to "the line on which the declaration that owns it starts".
- Change doc:
  - *What* states the owner column, the untouched-line case, and the multi-line comment case.
  - *Why* corrects the column reason.
  - *Visible output changes* adds three examples: the K&R two-line head (RH5417), RH5113 (where the fix brings the brace onto the member's line today), and RH5110 (a namespace brace on a line the fix does not edit). The *Unchanged* list adds the multi-line comment case.
  - *Decisions*: the row-3 column bullet is replaced by row 6, and rows 7 and 8 are added.
  - *Alternatives* adds two rejected options: the opening brace's line as the column, and moving the brace only where the fix edits its line.
- `documentation/rules/RH5417.md` is still left alone. This is a rare corner shape.

### Examples for the tests

- SHARED-FIX-007: the K&R two-line head (RH5417), the RH5110 namespace brace, and the multi-line comment "other side" (RH5417), plus the earlier brace examples.
- The change doc's RH5113 example (`int _b⏎        ; }` → `int _b;⏎}`), which has no spec example.
- RH5417-003, unchanged example.

### Examples checked

The fixtures are in `/tmp/sa4/`, outside the repository. I extracted the spec and change-doc blocks mechanically, removed the markup, and diffed them against the fixtures. Every pair was identical.

- **K&R two-line head (RH5417):** `scripts/apply-fix.sh RH5417` today gives `    } }`, fixed in 1 iteration, LF and CRLF. The unchanged lines match the example's output.
  - `scripts/format.sh` on the after-output puts the brace in column 0 too. It changes only the head, which the fix does not change: it moves `{` to its own line and aligns `System.IDisposable`.
  - `--diagnostics-only` RH5204 and RH5404 on the after-output: no diagnostic.
- **RH5110, namespace:** `scripts/apply-fix.sh RH5110` today gives `    class D<T>⏎        where T : class⏎    {⏎        T _x;⏎    } }`, LF and CRLF.
  - `format.sh` on the after-output changes nothing except the final newline.
  - RH5204 and RH5404 report nothing.
  - I added the member `T _x;` because `format.sh` turns an empty `D` into `class D<T> where T : class;`, which is noise outside the case.
- **RH5113 (change doc):** today gives `    int _b; }`, LF and CRLF. `format.sh` on the after-output changes nothing except the final newline. RH5204 and RH5404 report nothing.
- **Multi-line comment gap (RH5417):** today gives `    } /* a⏎    b */ }`, LF and CRLF. This equals the example's output in full.
- `scripts/compile-fixture.sh` on all inputs, outputs, and today's outputs: 11 fixtures, 0 with errors.
- `scripts/test.sh --project architecture`: passed, 302 of 302.

### Output questions

_None._ Rows 6–8 are the lead's rare-shape decisions. The PR's `Review notes` should show them as Before/After, as the worklist says. The change-doc examples for the K&R two-line head and for RH5110 are those Before/After pairs.

### Internal choices

- **Where the owner starts.** The line of its first token, with the `[` of the first attribute list counting as that token, which is the same definition *The line begins with a member* uses. The alternative was the line of the keyword (`class`, `namespace`). The two differ only for an attribute list on its own line at another indentation, which is a rare shape.
- **The RH5110 example has a member in `D`.** This keeps the formatter's empty-type rewrite out of the example. The alternative was the skeptic's empty `D`.

### Follow-up candidates

_None._

## Whole run

- Files changed: `sdd/specs/shared/code-fixes.md`, `sdd/specs/analyzer/RH5417.md`, `sdd/changes/2026-12/shared-line-scope.md`, and this handover.
- No requirement ID was added or retired, no `Uses` row or code owner changed, and `requirement-ids.txt` and `sdd/specs/README.md` are unchanged.
