Role: spec author
Commit: HEAD ("Record the plan for the second merge of main into #1077"), with the open merge of 738d9ca
Verdict: spec written

The document conflicts are resolved, keeping what both sides decided. The prompt carried no suspected cause and no hoped-for verdict. Nothing is committed; `src/` and `tests/` are untouched.

## Changed requirements

- FMT-DOC-003 — conflict (clarified): this change's text; FMT-DOC-016 to FMT-DOC-020 join the requirements that do not apply to a comment that documents nothing, on a line of its own or behind code. New example: a comment in front of a local function.
- FMT-DOC-004 — conflict (clarified): main's range of requirements, without main's sentence that a comment FMT-USING-006 moves is normalized (batch 1, answer 3).
- `documentation-comments.md` — header and introduction: both sides.
- RH8304, RH8305 — conflict in `Uses` only: both sides.
- RH8307-001, RH8307-002 — conflict (clarified): neither an inline element at the top level (main) nor an element of a comment that documents nothing (this change) is reported. Main's wording for a start tag that spans lines stays.

Change doc `comment-that-documents-nothing.md`, still `Accepted`:

- it depends on `documentation-element-tags-and-inline-elements.md`;
- entry 3: *Before* follows the new `main` (`<remarks>` on a line of its own behind `</summary>`);
- entry 6: new RH5205 case with a local function;
- *Decisions*: new paragraph *The element layout holds for documentation only*.

Read and left as merged: `pipeline.md` (FMT-PIPE-032, FMT-PIPE-037), SHARED-DIAG-010, FMT-DOC-005 to FMT-DOC-020 apart from the above, RH8305-004, RH8307-004. Every example main added there documents a field or a method. No requirement ID clashes; against `main` the ledger gains only SHARED-COMMENT-013.

## Examples for the tests

For the test implementer:

- **RH5205, `FixLaysOutTheDocumentationElementsInsideTheLambda`** (main, merged without a conflict) fails under both line endings. Its comments stand in front of local functions, so they document nothing (SHARED-COMMENT-001) and keep their text (FMT-DOC-003): `/// Second line.</remarks>` stays, and no `/// </remarks>` line is added. The expectation is wrong, not the code. The `Requirement` attributes FMT-DOC-016 and FMT-DOC-017 no longer fit it. A lambda cannot hold a declaration that takes documentation, so a code-fix test for these two needs a fix whose formatted node holds members.
- FMT-DOC-003: the new local-function example, and change doc, entry 6 (RH5205).
- FMT-DOC-003 next to FMT-DOC-016 to FMT-DOC-020: the same elements in front of a member are laid out.
- RH8305 and RH8307 analyzer tests, RH8307 formatter tests: the tests on both sides of each conflict are valid; keep all of them.

For the implementer:

- Both conflicts in `src/` are in documentation comments. The code around them merged without a conflict and gave the specified output in my copy, with main's side of both comments. The final comments have to say that a comment that documents nothing keeps its text wherever it stands, not only behind code.
- FMT-DOC-003: the new line in front of an element (FMT-DOC-020) is not written in such a comment either. No extra condition was needed.
- RH8307-002: inline elements and comments that document nothing are two separate exclusions.
- FMT-DOC-004, FMT-USING-006: a comment sorting moves above its directive keeps its text, new layout included.

## Examples checked

Run in copies outside the repository, since deleted: `main` at 738d9ca, and the merged tree with a provisional resolution of `src/` and `tests/` that is not handed on.

- `documentation-comments.md`, all blocks, `scripts/format.sh`: each input gives the output shown, except the end-tag-only block of FMT-DOC-008, whose output is the block in front of it. One block is refused as unsupported (a comment in front of `;`), on `main` too. A second run changes nothing.
- FMT-DOC-003, new example: unchanged by the formatter, and it compiles.
- Change doc, entry 3: `main` gives *Before*, the merged copy *After*; the reports of RH8301, RH8304, RH8305, and RH8307 are the ones named.
- Change doc, entry 6, RH5205: `scripts/apply-fix.sh`, LF and CRLF, gives *Before* on `main` and *After* in the merged copy. The blocks of entries 3 and 6 (RH5205) compile. The code-fix examples of the other entries were not run again.
- RH8304, RH8305, RH8307, all blocks: the reported positions match the markers, LF and CRLF, and each fix whose result a block shows gives that block. The remaining fixed blocks (one in RH8304, two in RH8305, four in RH8307) belong to requirements about what is reported, which show no fixed block.
- Examples of main's change doc through the formatter: only the two blocks of its entry 9 were seen to change with this merge. The blocks that match no other block of the document on either side were not compared with each other.
- `scripts/test.sh` in the merged copy: core 1195 passed; formatter 14524 passed; analyzer 21228 passed, 2 failed (the RH5205 test above). Architecture, with the final documents: 367 passed, 1 failed, `EveryTrackedShellScriptIsExecutable`; the copy tracks no files, which I take as the reason, so it has to pass in the real tree.
- Not run: the CLI tests, and anything in the repository itself, which does not build yet.

## Deferred register

Entries main changed, against this change's documents:

- `rh8304-fix-drops-indentation.md`, `rh8305-summary-with-wrapped-start-tag.md`, `rh8307-content-behind-wrapped-start-tag.md`, `rh8307-end-tag-behind-last-content-line.md` (new): not affected. Each input documents a member, and the formatter's output is the same with this change.
- `rh8307-misaligned-element-predicate-copy.md` (deleted): no document of this change names it.

Not changed by main, but partly out of date with this change: `doc-comments-separated-by-blank-line-at-end-of-file.md`. At the end of a file and above the first using directive, the two `///` comments document nothing, so the blank line between them stays and the element is not laid out in any run. The enum input it shows still behaves as described.

## Output questions

_None._ The one input for which the two sides give different outputs is a comment in front of a local function. Batch 1, answer 3 covers it: it holds for every position in which the comment documents nothing, and SHARED-COMMENT-001 names the local function.

## Internal choices

- **Local function: this change's output stands.** Main's accepted change doc shows the other output in its entry 9, as an illustration of what a code fix does with such comments. It was written while the formatter still laid out every `///` comment on its own line. The alternative, an exception for local functions, contradicts SHARED-COMMENT-001 and answer 3. Because the maintainer has seen both, name the case in the PR's `Review notes`.
- **Main's change doc is not edited**; it is merged history (`sdd/README.md`). This change's doc says what no longer holds.
- **SHARED-DIAG-010 is left as merged.** It says that RH8304 judges every two top-level documentation elements. RH8304-001 and RH8304-002 limit that to comments that document a declaration.

## Follow-up candidates

_None._
