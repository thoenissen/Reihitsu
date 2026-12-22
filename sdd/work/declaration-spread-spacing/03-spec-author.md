Role: spec author
Commit: 52548bd4
Verdict: spec written

Amendment for decisions 3, 6, 7, and 8 of `00-lead.md`. Everything else in `01-spec-author.md` still holds. The prompt carried no intended fix or hoped-for verdict.

## thoenissen/Reihitsu#2357

### Changed requirements

- FMT-SPACE-043 — No space in front of the opening bracket of a type, a declaration, or an attribute — changed: the parameter list of a type declaration, whatever its keyword, is a bullet of its own, stated by its cause; an interface's list is named in it (decision 3).

Change doc `sdd/changes/2026-12/opening-bracket-spacing.md`: `Status: Accepted`; new decision *An interface's parameter list*, following the maintainer's answer on structs and unions.

### Examples for the tests

FMT-SPACE-043, as in `01-spec-author.md`, and the inline case `interface I (int a)` to `interface I(int a)`.

### Examples checked

- FMT-SPACE-043, `interface I (int a)`: `scripts/compile-fixture.sh` gives CS9122 for the spaced and the tight form and no other error, so parsed only. `scripts/format.sh --force` on this branch keeps the gap of each form. It also writes an empty body `{ }` as `;`, today's behavior, so a test input with an empty body changes there too.

### Output questions

_None._

### Internal choices

- The interface case is a sentence in the bullet and not a further example block, since it does not compile. Alternative: an example block of its own.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

### Changed requirements

- FMT-SPACE-044 — One space behind the `..` of a spread element or a slice pattern — changed: "in a list pattern" dropped from the normative sentence; the condition *Something behind it* limits its statement about `,` and `]` to a list pattern (decision 6).
- FMT-SPACE-040 — No space on either side of a range operator — clarified: its general sentence no longer assigns a gap next to a dot to FMT-SPACE-002; only the gap of two ranges and the gap in front of a literal are, and FMT-SPACE-044 alone decides a spread's (decision 7). No output changes.

Change doc `sdd/changes/2026-12/spread-slice-spacing.md`: `Status: Accepted`, otherwise unchanged.

### Examples for the tests

As in `01-spec-author.md`; no example changed.

### Examples checked

- FMT-SPACE-044, a slice outside a list pattern, `a is .. var x` and `a is not (.. var y)`: `scripts/compile-fixture.sh` gives CS8980 only, so parsed only. `scripts/format.sh --force` on this branch keeps the one space. The spec has no example of it.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 330 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-SPACE-043 and FMT-SPACE-044 only, until their tests exist.
