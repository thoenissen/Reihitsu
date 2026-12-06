Role: spec author
Commit: 7b3b9a2
Verdict: spec written

The amendment carries out rows 6, 7, 9, and 10 of the lead's decisions on `03-skeptic.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The change doc keeps `Status: Draft`. Fixtures were under `/tmp/sa04/` (outside the repository).

## thoenissen/Reihitsu#1889

### Changed requirements

- FMT-BREAK-058 — An indexer's parameter list is joined onto one line — changed (draft amended):
  - **Row 6.** A parameter spans lines when it does on the parameter as the line-break phase leaves it. Every line break the phase joins inside it does not count, not only the joins of FMT-BREAK-015/016; examples are a member-access link (`byte⏎.MaxValue`, FMT-BREAK-019) and the break behind a parameter's attribute lists (`[A]⏎ushort a`, FMT-BREAK-027). Every line break the phase keeps does count: a binary wrap (FMT-BREAK-017), a multi-line raw string, and a tuple type or attribute list kept over several lines. The requirement now states that the list is decided in one pass (FMT-PIPE-004). A new example shows both sides of the condition (FC-002).
  - **Row 9.** The statement now names its scope by syntax-tree cause: every `BracketedParameterListSyntax`, whose parent is always an indexer declaration, whatever the container or modifiers. The list of forms is given only as explanation and now includes the extension block and both parts of a partial indexer. A new example (C# 15) covers both.
  - **Row 7.** The `Why` no longer says that the formatter, RH5419, and its fix "agree on which lists can be joined". It now says they agree only on what a comment, a directive, or disabled text keeps from being joined, and that RH5419's fix joins a list that only a spanning parameter keeps split (RH5419-003).
  - `Uses` gains RH5419-003.
- SHARED-DIAG-010 — changed (draft amended, row 7). The statement no longer says "its fix is withheld there" for every list the formatter keeps. The fix is withheld for a comment, a directive, or disabled text (RH5419-004), and it is offered and joins the list, parameter included, where only a spanning parameter keeps the list split (RH5419-003). The `Why` was corrected the same way. `Uses` gains RH5419-003.
- RH5419-003 — clarified (`Why` only, row 7). The fix joins the list itself, with the same comment/directive guard the formatter uses. It joins more than the formatter does: `int this[int a,⏎int b = 1 +⏎2] => a;` becomes `int this[int a, int b = 1 + 2] => a;`. The normative sentence is unchanged, and RH5419's behavior does not change.
- Change doc `sdd/changes/2026-12/indexer-parameter-list-join.md`:
  - *What*: corrected the spanning bullet (row 6), added the extension-block and partial indexers (row 9), and added a sentence saying the fix keeps joining more than the formatter (row 7).
  - *Visible output changes*: two new sections, "a line break inside a parameter that the phase joins…" (input, before, after) and "indexers of an extension block and partial indexers".
  - *A parameter that spans lines*: a new paragraph on the one-pass judgment.
  - *The guard covers the whole list*: corrected (row 7).
  - *RH5419 keeps reporting…*: corrected (row 7). It now states the adjusted #1889 goal: the exception narrows (row 10).
  - *Alternatives considered*: a new entry for option 7(b), withholding RH5419's join for spanning-parameter lists. It is not taken in this run and is left to a follow-up.
- Row 10: SHARED-DIAG-010 keeps the narrowed RH5419 exception (comment, directive, or disabled-text lists and spanning-parameter lists). Nothing in the spec says that the exception goes away.

### Examples for the tests

FMT-BREAK-058 has four examples: the two existing ones plus the two new ones (one-pass spanning judgment; extension-block and partial indexers). Seeds for RH5419 against the formatter are in the SHARED-DIAG-010 and RH5419-003 text.

### Examples checked

- FMT-BREAK-058, new example "line break inside a parameter that the phase joins" (input/output in `/tmp/sa04/span-in`, `/tmp/sa04/span-after`):
  - `scripts/compile-fixture.sh` (default and `--lang-version 14`): both compile.
  - `scripts/format.sh` run twice on copies. The output is unchanged by today's formatter, and so is a second pass.
  - The input, under today's formatter, gives exactly the change doc's *Before*. It differs from the output only in the four joined lists. The last three lists (`1 +⏎2`, the tuple type, `[A,⏎B]`) match today's output.
  - The example uses `class A : Attribute;` because today's formatter rewrites an empty `{ }` body to `;`.
- FMT-BREAK-058, new example "extension block and partial indexers" (`/tmp/sa04/ext-in`, `/tmp/sa04/ext-after`):
  - `scripts/compile-fixture.sh --lang-version 15`: both compile. With `14` they fail with CS9327 (extension indexers need C# 15), which is why the example is marked C# 15.
  - `scripts/format.sh` run twice: today's formatter leaves the input unchanged (the lists stay split), and it leaves the output unchanged too.
  - The implementing part is written `=> a;`, because today's formatter turns `{ get => a; }` into `=> a`.
- RH5419-003 `Why` / SHARED-DIAG-010 claim: `scripts/apply-fix.sh RH5419 /tmp/sa04/fix` on `int this[int a,⏎int b = 1 +⏎2] => a;` reports `2 fixed` (LF and CRLF), with result `int this[int a, int b = 1 + 2] => a;`.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, reporting "FMT-BREAK-058: no test covers it". That is expected until the test implementer tags tests. No `Uses` or code-owner failure.

### Output questions

_None._ The one-pass judgment (row 6) is the only output that FMT-PIPE-004 and answer 1A allow. Rows 7, 9, and 10 change no output beyond the cases the maintainer already answered.

### Internal choices

- Row 6 wording: the spanning condition is stated by its cause, "every line break inside it that a requirement of this phase joins", with FMT-BREAK-015/016/019/027 given as examples rather than as a closed list. The alternative was an enumerated list of owners, which would miss members (role file, Job step 6).
- FMT-BREAK-012's own spanning sentence ("judged once the wraps … FMT-BREAK-015 joins, and … FMT-BREAK-016 joins") is left unchanged. For lists other than an indexer's, it causes no second-pass change, because a list already split stays split. Aligning it with the code is part of the FMT-BREAK-014 wording follow-up the lead already holds.
- Row 9 scope is stated by node kind (`BracketedParameterListSyntax`) rather than by an extended container list. The alternative was to add "extension block, partial" to the closed list.

### Follow-up candidates

_None new._ The two candidates in `00-lead.md` still stand: delegating RH5419's join to the formatter (7(b)), and the wording of FMT-BREAK-014's spanning judgment. The change doc's new *Alternatives considered* entry points at the first.

## thoenissen/Reihitsu#2123

### Changed requirements

Same as #1889 (one requirement, FMT-BREAK-058). The extension-block and partial-indexer example also covers a partial indexer's declaring part with an accessor list (`{ get; }`).

### Examples for the tests

FMT-BREAK-058 (see #1889).

### Examples checked

See #1889.

### Output questions

_None._

### Internal choices

_None_ beyond #1889.

### Follow-up candidates

_None._
