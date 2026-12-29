Role: spec author
Commit: 47f283b
Verdict: change doc written

Amendment by decisions 2, 3, 4, 5, and 8 of `00-lead.md`. Change doc: `sdd/changes/2026-12/rh5204-line-starts.md` (now `Accepted`). Spec: `sdd/specs/analyzer/RH5204.md`. `02-spec-author.md` holds for everything not named here. No requirement ID is new, and code owners, ledger, and index are unchanged.

## Changed requirements

- RH5204-001 — A misindented line is reported, whatever token it starts with — changed: the parts that stand at a scope level are those FMT-INDENT-034 names, plus what it does not name (the construct itself, and the file's attribute lists); a type is a member declaration, so its attribute lists count (decisions 2 and 4). It now says that a token of a lambda's or anonymous method's block body, braces included, has no scope level, since FMT-INDENT-034 alone would include those braces.
- RH5204-002 — A misindented comment line is reported — changed: the token behind the comment decides, not whether that token's line is judged (decision 3)
- Change doc: the attribute lists of a type in `What`, in case 1 (eleven lines instead of nine), and in `Decisions`; one sentence on the later lines of a literal in case 6 (decision 5); the status (decision 8)

## Examples for the tests

RH5204-001, RH5204-002, RH5204-004, RH5204-006, and the six cases of the change doc. New blocks: the attribute lists of a type (RH5204-001); a comment that ends on the token's line, a comment above a tab-indented line, a comment above the block body of a lambda (RH5204-002). Changed: case 1 of the change doc.

## Examples checked

"Prototype" is the throwaway analyzer an earlier stage left in `/tmp/proto`, which I extended by the comment at the end of the file and without the skip of literal lines. All 33 blocks of the spec and all 12 of the change doc, each in its own file, LF and CRLF:

- RH5204-001 to RH5204-006: `scripts/apply-fix.sh --diagnostics-only RH5204` with the prototype reports exactly the marked start positions in every block; the change doc's counts match the text (case 1: 11).
- RH5204-002, the three new shapes: the unchanged code gives the same result as the prototype — the comment that ends on the token's line and the one above the tab line are reported, the ones above the wrapped argument and the lambda body are not. The amended sentence keeps `main`'s output.
- RH5204-006 and the change doc, every before/after pair: `scripts/apply-fix.sh RH5204` with the prototype writes exactly the second block (compared under LF). Case 1 has 11 diagnostics and RH5204-001's second example has 14, more than the default of 10 iterations, so they need `--max-iterations 20`.
- Case 6, the sentence on literals: the prototype moves `var s = """` from column 10 to 8 and leaves the raw string's later lines in column 18.
- `scripts/compile-fixture.sh`: 43 of 45 compile. Parsed only: the top-level statement (CS8805) and the extern alias (CS0430), as before.
- `scripts/format.sh --force`, twice: the second run changes nothing, and the prototype reports nothing on the result, except for RH5204-002's comment that ends on the token's line. The formatter refuses that file (exit code 2, code behind the closing line of a multi-line comment), so its diagnostic stays (SHARED-DIAG-010).
- `scripts/test.sh --project architecture`: 368 passed.

Not repeated: the corpus comparison with the formatter in `02-spec-author.md`. I did not verify that the prototype found in `/tmp/proto` is the exact state used there.

## Output questions

_None._

## Internal choices

- The statement on the block body of a lambda stands in RH5204-001 with a reference to RH5204-004, because RH5204-002 now asks for the token's level and no longer for a judged line. Alternative: name it only in RH5204-002.
- The sentence on literal lines is in the change doc only; RH5204-006 already demands it by its wording and gets no raw-string example. Alternative: an example there.

## Follow-up candidates

_None._
