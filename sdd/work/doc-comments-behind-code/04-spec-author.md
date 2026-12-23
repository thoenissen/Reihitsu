Role: spec author
Commit: 2ca50d4 (parent of the commit that carries this handover)
Verdict: spec written

Change doc: `sdd/changes/2026-12/documentation-comments-behind-code.md`, now `Accepted`. It and the specs carry both answer batches and A1 to A8, except the part of A8 about `sdd/formatter-architecture.md` (*Whole run*, *For the implementer*). No new output question.

The expected outputs are in the specs and the change doc; 01 to 03 are not needed for them. Terms used below:

- **Documents nothing**: SHARED-COMMENT-001, read on the code the structural transforms leave (FMT-DOC-001).
- **Twin**: the same input with an ordinary comment of the same length, `/*= x */` for `/** x */` and `//= x` for `/// x`. The output of a comment that documents nothing is the twin's output with the delimiters written back, apart from the cases listed under *Not like the twin*.

## thoenissen/Reihitsu#962

### Changed requirements

- `FMT-DOC-015` — No rewrite turns a comment that documents nothing into documentation — added (A5).
- `FMT-DOC-014` — added in the previous draft, changed: spaces, end of the file (A7), accessor blocks; its reason for keeping an accessor block is now `FMT-STRUCT-012`.
- `FMT-DOC-001` — changed: read after the structural transforms (A4). `FMT-DOC-003` — changed: the same, the column of later `///` lines (answer 5A), why a run is one comment (A6). `FMT-DOC-004`, `FMT-DOC-013` — changed: they cover a comment that sorting puts on its own line.
- `FMT-USING-006` — changed (answer 1C). `FMT-USING-005`, `FMT-USING-010` — changed to agree with it.
- `SHARED-USING-008`, `SHARED-USING-011`, `RH7207-001`, `RH7207-002` — changed (A2).
- `RH8302-002` — changed: `///` and `/** */` (answer 2A, A1).
- `FMT-SPACE-014` — changed (answer 6B). `FMT-SPACE-042`, `FMT-SPACE-045` — wording (A8).
- `FMT-BREAK-038` — changed: enum members excepted (A3).
- `FMT-PIPE-029` — clarified (A8, the split field). `FMT-PIPE-030` — clarified: a comment behind the last directive belongs to the block.
- Unchanged since the previous draft: `FMT-BLANK-007`, `-010`, `-012`, `-018`, `FMT-BREAK-003`, `-006`, `-012`, `-033`, `-034`, `-035`, `-044`, `-073`, `FMT-INDENT-006`, `FMT-PIPE-026`, `FMT-PIPE-037`, `FMT-STRUCT-026`, `FMT-SWITCH-007`, `RH8301-002`, `RH8303-001`, `RH8304-002`, `RH8305-002`, `RH8307-002`.

### Examples for the tests

Every example of the requirements above, and the change doc's entries 1 to 7 and 10 to 18. By answer:

| Case | Expected output |
|---|---|
| Comment behind a using directive that sorting makes the last one, in front of a type | `FMT-USING-006`, example with `text`; entry 13 |
| The same with `/* c */` between directive and comment, across groups; with `// About Text` above the directive; with `// note` and a `<summary>` on the type; in front of a namespace | `FMT-USING-006`, the examples behind it |
| The same with `///<summary>a</summary>` | whole document: `FMT-DOC-004`; the fixes: text as written |
| RH7201 to RH7207 fixes on these inputs | the same placement, blank line included; nothing outside the block changes |
| RH7207 with a comment behind a directive | `RH7207-001`, `RH7207-002`, `SHARED-USING-008`; entry 16 |
| RH8302 behind a kept `///` and `/** */` comment | `RH8302-002`; entry 11 |
| `/* c */ /// d` in front of a statement and of a declaration | `FMT-DOC-002`, `FMT-DOC-014`; entry 7 |
| Property and accessor with the comment in front of the closing brace | `FMT-DOC-014` (`P`, `Q`), `FMT-DOC-015` (`A`, `B`) |
| Later `///` lines | `FMT-DOC-003`; entry 15 |
| Spaces in front of `/** */` | `FMT-SPACE-014`; entry 14 |
| Comma at a line start in an enum | `FMT-BREAK-038`, last example (as on `main`) |
| `} /** x */ ;` in front of a type | `FMT-DOC-001`, example with `A` and `E` (as on `main`) |
| `} /// x` at the end of the file | `FMT-DOC-014`; entry 18 |

*Not like the twin*, complete as far as known:

- a comment behind a using directive that becomes the last one in front of a type (`FMT-USING-006`);
- a get-only property, or an accessor block, with the comment in front of its closing brace (`FMT-STRUCT-015`, `FMT-STRUCT-012`);
- later lines of a `///` run (`FMT-DOC-003`);
- `if` and `else` bodies in an interpolation before C# 11 (`FMT-BREAK-044`).

Existing tests that pin outputs this change replaces: `UsingDirectiveOrderingTests`, `UsingDirectiveOrderingRewriterTests`, and `OrderByClauseLayoutTests` were named by the skeptic; I did not search for more.

### Examples checked

- `scripts/compile-fixture.sh` on all 142 `csharp` blocks that the change adds or changes in specs and change doc: 142 compiled, 0 with errors.
- `scripts/format.sh` on `main`, input to output: the *Before* outputs of entries 13, 14, 15, and 17, and the outputs of `FMT-DOC-015`, of the enum example of `FMT-BREAK-038`, and of the semicolon example of `FMT-DOC-001` match.
- Twin run, input to output, matches: the *After* outputs of entries 5, 6, 7, 14, and 17; `FMT-USING-005`; `FMT-USING-006` (`// note`, the namespace with `/// s`); `FMT-SPACE-014`; `FMT-SPACE-045`; `FMT-BLANK-012`; `FMT-BREAK-075`; `FMT-DOC-014` (starts a new line, blank lines, spaces, and `P` with `Q`); `SHARED-USING-008`. Stable on a second run.
- Written by hand, since no twin gives them: the outputs of answer 1C (`main` leaves those of the examples with `text`, `/* c */`, and `// About Text` and of `FMT-DOC-004` unchanged) and the later line of answer 5A.
- Diagnostics on `main`: entry 11 reports what the entry says, both RH8302 runs included. RH7207 reports the shapes entry 16 gives as *Before*; the twins give its *After*.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, because `FMT-DOC-014` and `FMT-DOC-015` have no test yet.

### Output questions

_None._ These cases are not shown in an answer and are decided as follows:

- RH7207 now reports a blank line behind such a comment between two directives of one group. Answer 1 of the first batch lays the comment out like `//`, and `SHARED-USING-008` allows no blank line there.
- `a++;    /** e */` at the end of a line keeps its spaces: answer 6B says "as with `/* */`", and `/* e */` keeps them.
- An ordinary comment behind the using directive of answer 1C stays there: `FMT-USING-006` keeps every ordinary trailing comment on its directive's line, and the answer moves only the documentation comment.

### Internal choices

- The cause of A5 is a requirement of its own (`FMT-DOC-015`); alternative: a paragraph in `FMT-DOC-014`. The placement has its own reason and its own tests.
- The using phase writes the blank line of answer 1C, because the RH7201 to RH7207 fixes run that phase alone and the question showed the output for both.
- After a fix, the text of a `///` comment on its new line stays as written, as on `main`; alternative: the fix normalizes it too. Whole-document formatting normalizes it in the same run, since a second run would do so.
- No rule page changes: the changed reports of RH7207 and RH8302 are corner cases.

### Follow-up candidates

- A `/// x` comment on its own line at the end of a file keeps the final line break on `main`; with `// x` it goes. This contradicts the unchanged `FMT-CLEAN-005`, damages no code, and has no corpus hit. It is probably the same code as entry 18: check it with that fix, otherwise deferred register.

## thoenissen/Reihitsu#1533

### Changed requirements

- `FMT-DOC-001`, `FMT-DOC-002`, `FMT-DOC-012`, as in the previous draft; the addition to `FMT-DOC-001` is listed above.

### Examples for the tests

- `FMT-DOC-001`: `class C { /** doc */` with the member below, `class D { /** d */ int A; /** e */ int B; }`, the enum member, and the unchanged namespace example.
- `FMT-DOC-002`: the comment pairs in front of members, and the unchanged `/* banner */ /// license` example.
- `FMT-BREAK-003`, `FMT-BLANK-007`, `FMT-BLANK-010`, `FMT-INDENT-006`; change doc entries 8 and 9.
- Existing tests that pin the old outputs, as the skeptic named them: `DelimitedDocumentationRelocationTests`, `DelimitedDocumentationRelocationPhaseTests`, `CommentBehindOpeningBraceTests`, `InlineDocumentationCommentIndentationTests`.

### Examples checked

- All compile. `main` leaves the outputs of entries 8 and 9 unchanged.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2111

### Changed requirements

- `FMT-DOC-003`, `FMT-DOC-014`, `FMT-BREAK-075`, as in the previous draft.

### Examples for the tests

- `FMT-DOC-014`, method `Q` of the first example; `FMT-BREAK-075`, both `orderby` inputs.

### Examples checked

- `FMT-BREAK-075`: twin run matches; compiles.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

**For the implementer** (open part of A8): `sdd/formatter-architecture.md` names guards this change replaces. Update with the code:

- the row of `DocumentationCommentFormattingPhase` (`DocumentsFollowingCode`, `IsMovableDelimitedDocumentation`, `HasOwningLeadingSourceOnSameLine`);
- the row of `UsingDirectiveOrderingPhase`: it now gives a comment its own line with a blank line above it (`FMT-USING-006`);
- the row of `BlankLinePhase` (`IsInlineDocumentation`), and any other row whose guard changes.

`FMT-DOC-004` needs care: the using phase runs behind the documentation-comment phase, so a `///` comment that sorting puts on its own line has to be normalized in the same run without either phase predicting the other (`FMT-PIPE-001`).

**Amendments**: A1 `RH8302-002`; A2 `SHARED-USING-008`, `SHARED-USING-011`, `RH7207-001`, `RH7207-002`, entries 12, 16, and 17; A3 `FMT-BREAK-038`; A4 `FMT-DOC-001`, `FMT-DOC-003`; A5 `FMT-DOC-015`, `FMT-DOC-014`; A6 `FMT-DOC-003`; A7 `FMT-DOC-014`, entry 18; A8 `FMT-SPACE-045`, `FMT-PIPE-029`.

`sdd/specs/README.md` needs no change: no spec and no code owner is added.
