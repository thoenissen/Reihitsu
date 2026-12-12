Role: spec author
Commit: 0148c29
Verdict: spec written

This is repair round 1, for the auditor's finding #1 (`10-auditor.md`). The output it gives follows decision 4 of `00-lead.md` (the answered pattern of answer 4). My prompt named the repair and the decision, and no suspected cause or hoped-for verdict beyond them. I checked the output against the code and the maintainer's answer 4 myself.

## Changed requirements

- FMT-BREAK-065 — Every enum member starts its own line — clarified (`sdd/specs/formatter/line-breaks-declarations.md`). The output does not change.
  - **2nd paragraph.** The sentence "a member behind the `*/` of a comment that starts on an earlier line gets a line break" is replaced, and the boundary is now stated by its cause.
    - A multi-line comment that starts on the line of the comma in front of the member trails that comma. The gap then holds no line break outside comment text, so the member gets a line break behind the comment: `A, /* x⏎y */ B` becomes `A, /* x⏎y */⏎B`.
    - A multi-line comment that starts its own line stands behind the line break that ends the comma's line. The member behind its `*/` keeps its line: `A,⏎/* x⏎y */ B` stays.
  - **3rd paragraph.** It now says "a single-line or multi-line comment that starts the line" and cites `/* x⏎y */ B` next to `/* c */ B`.
  - **The multi-line example.** It gains member `D` behind a multi-line comment that starts its own line. `D` is the "keep" side.
- Change doc `sdd/changes/2026-12/enum-members-per-line.md`. It stays `Accepted`.
  - *What*, 3rd bullet: narrowed in the same way, with the keep side ("as it does today").
  - *The maintainer's answers*: records the answered-pattern case under answer 4, with its C# block, before and after unchanged.
  - *Line breaks counted as SHARED-BLANK-008 counts them*: narrowed in the same way.
  - *Alternatives considered*, last bullet: narrowed to a comment that starts on the comma's line.
  - *Visible output changes*: not changed. The case equals `main`, so it is no visible change.

## Examples for the tests

FMT-BREAK-065: the extended multi-line-comment example, with members `B` (break) and `D` (keep). The auditor's minimal case `A,⏎/* x⏎y */ B` stays as written. The test implementer pins the keep side.

## Examples checked

Fixtures are in `/tmp/sa11`: `in/e1.cs` is the extended example, and `in/e2.cs` is the auditor's case. I copied them to `run/` and ran `scripts/format.sh` twice. Each result equals the expected output in `out/o1.cs` and `out/o2.cs`, apart from the missing final newline. `scripts/compile-fixture.sh /tmp/sa11` reported 6 of 6 compiled.

## Output questions

_None._ Decision 4 covers the case as an answered pattern of answer 4, and the output equals `main`.

## Internal choices

- The boundary is stated in terms of where the comment starts relative to the comma's line: trailing trivia of the comma, or behind the line break that ends the comma's line. The alternative was a list of comment positions.
- I did not run `scripts/test.sh --project architecture`. No requirement-ID reference, `Uses` row, or code owner was added or removed.

## Follow-up candidates

_None new._
