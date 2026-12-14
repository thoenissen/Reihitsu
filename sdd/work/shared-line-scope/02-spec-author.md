Role: spec author
Commit: a54f8ca
Verdict: #1773: spec written; #1443: change doc written

No intended fix, suspected cause, or hoped-for verdict was in my prompt. The draft is written on `00-lead.md`, *Decisions taken*, rows 1–4.

## thoenissen/Reihitsu#1773

### Changed requirements

- SHARED-FIX-007 — The changed code is laid out as the formatter lays it out — changed: the *Shared line* intro now applies its conditions to "every fix that lays out the changed member", and a new first sub-bullet *A fix that lays out the member* states the boundary by its cause: the construct the diagnostic is about is the member declaration itself, and the fix formats it, moves a token of it onto another line, or replaces it with a declaration it creates. A fix that changes only a gap's whitespace, only a token's text, or a node nested in the declaration / formatted within a larger node lays out no member; the members and the closing brace on its lines stay. The list of fixes (RH2001, RH3202, RH3203, RH3205–RH3207, RH3209, RH3210, RH5110, RH5111 for a property, RH5113, RH5401, RH5404, RH5408, RH5412–RH5419) is given as explanation only. The intro also names RH7101-004 next to SHARED-ATTR-026 as a spec that states its own handling (`Uses` gains RH7101-004). The `Why` gains the reason. No output changes on `main` (clarification inside the change doc of #1443).
- SHARED-FIX-006 — *Shared line* bullet — wording: names the closing brace of the list next to the member.

Change doc: `sdd/changes/2026-12/shared-line-scope.md` (one doc for both issues, row 4); for #1773 it states "none" under *Visible output changes* and records row 1 under *Decisions* with before/after.

### Examples for the tests

SHARED-FIX-007: "a fix that changes only a gap lays out no member, for RH6024" (member behind, and the closing brace behind, both kept) and "a fix that lays out a variable declarator lays out no member, and one that lays out a property does, for RH5111". The issue's *Done when* asks for each affected fix's test under LF and CRLF.

### Examples checked

All fixtures in `/tmp/sa2/` (outside the repository); the spec's example blocks were extracted mechanically with the markup removed (`/tmp/sa2/spec/NN-in.cs`, `NN-out.cs`) and diffed against the measured fixtures — every pair identical.

- SHARED-FIX-007, RH6024 example (`spec/00`): `scripts/apply-fix.sh RH6024` → `fixed (1 action(s), 2 iteration(s))`, LF and CRLF, output equals the example's; `scripts/compile-fixture.sh` compiles.
- SHARED-FIX-007, RH5111 example (`spec/01`): `scripts/apply-fix.sh RH5111` → `fixed (1 action(s), 2 iteration(s))`, LF and CRLF, output equals the example's (`_a` kept behind `_b`, `_c` separated from `P`); compiles.
- `scripts/format.sh` on the outputs: formatting the document separates the kept members (`_b`, `_a`), code the fix does not change — as the decision states.

### Output questions

_None._ Row 1 of `00-lead.md` decided the shape question as a rare shape.

### Internal choices

- The boundary is stated by its cause (what the diagnostic's construct is, and whether the fix formats, moves a token of, or replaces the member declaration), with the list of fixes only as explanation, as `squad/roles/spec-author.md` item 6 asks. Alternative: the list alone as the rule.
- No new requirement: the change stays inside SHARED-FIX-007 (*Shared line*), as the issue's *Done when* names it, and existing tests already tag SHARED-FIX-007. Alternative: a new SHARED-FIX requirement for the scope.
- RH5111, RH6023, and RH6024 specs unchanged: SHARED-FIX-007 names their cases with an example, and RH5111-004 already keeps a declarator's / enum member's first token in place. Alternative: a sentence in RH5111-004.
- Correction to the earlier handover's claim that the helper's callers are the complete list of fixes that separate: RH7101 separates members too (`scripts/apply-fix.sh RH7101` on `int _x; int _a, _b; int _c; }` → `int _x;⏎    int _a;⏎    int _b;⏎    int _c; }`), through its own spec, RH7101-004 ("The fields share no line with another member"), unconditionally. It is now named next to SHARED-ATTR-026 as a spec that states its own handling; its output, the closing brace kept, is unchanged.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Changed requirements

- SHARED-FIX-007 — changed: new sub-bullet *The closing brace of the list* (after *A comment in the gap*): for the fixes the rule applies to, the closing brace of the type, extension block, or namespace directly behind the changed member's last token, across a gap on one line, gets a line of its own under every condition (line where the chain starts begins with a member; break placed as *A comment in the gap*); a closing brace directly behind a moved brace moves too, outward; each moved brace starts with the whitespace of the line on which its own list's opening brace stands, as written; what stands behind the last moved brace stays; a brace behind another member than the changed one stays. `Why` extended. Six new examples (RH5417).
- RH5417-003 — changed: the shared-line paragraph adds the closing brace (with its column), the `Why` adds the reason, one new example (the issue's own case).

Change doc `sdd/changes/2026-12/shared-line-scope.md`, `Status: Draft`, lists the visible changes (RH5417, RH3202, RH5404, several braces, K&R head line, comment in the gap, comment behind the brace, member behind a nested type's brace) with before (`main` e9b2395, measured) and after, and records rows 2–3 under *Decisions* as lead decisions on rare shapes. *What* names every fix whose result changes (step 7): the fixes of RH2001, RH3202, RH3203, RH3205–RH3207, RH3209, RH3210, RH5110, RH5111 (property), RH5113, RH5401, RH5404, RH5408, RH5412–RH5419.

Rule page `documentation/rules/RH5417.md` left alone: the brace case is a rare corner shape and the page does not describe shared-line handling (step 4).

### Examples for the tests

SHARED-FIX-007 (the five RH5417 brace examples and their "other side" block) and RH5417-003 ("the closing brace of the type stands behind the member on its line").

### Examples checked

`scripts/apply-fix.sh RH5417` on every input (today's output; LF and CRLF each `fixed (1 action(s), 1 iteration(s))`): today leaves the brace behind (`    } }`, `        } } }`, `    } /* c */ }`, `        } } int _x; }`); the unchanged parts of each example (the member's laid-out lines) match today's output exactly. The "other side" pair (`spec/07`, `spec/08`) equals today's output in full. The after-outputs of the change (not built yet) were checked by `scripts/format.sh` on a copy: the changed code is stable; formatting changes only code outside it (the K&R `{` of `class C {`, `int _x; }` behind `D`'s brace, the final newline). `scripts/compile-fixture.sh` on every input and output: all compile (`/tmp/sa2/in`, `/tmp/sa2/in2`, `/tmp/sa2/exp`, `/tmp/sa2/spec`: 15 + 3 + 10 + 20 fixtures, 0 with errors).

Also measured for the change doc: RH3202 on `int M() => 1; }` → `} }`; RH5404 on `class D { int _x; } }` in a namespace → `} }`; RH5417 on `void M() { } } // c` → `} } // c`; and unchanged: RH5511 (attribute placement) on `int _x; [Obsolete] C() { } }` → `[Obsolete]⏎    C() { } }` (brace stays: SHARED-ATTR-026 states its own handling, which separates members only).

### Output questions

_None._ Rows 2 and 3 of `00-lead.md` decided them as rare shapes; facts for the PR's `Review notes`: no damage under either reading, no corpus hit (search recorded in the earlier handover).

### Internal choices

- The attribute-placement fixes (SHARED-ATTR-026) and RH7101 do not move the brace: their specs state their own handling, and row 2 limits the brace to the fixes row 1 puts under the rule. Their output does not change. Alternative: extend SHARED-ATTR-026 to the brace (a visible change; not proposed).
- The column of a moved brace is the opening brace's line, not the chain-start line (row 3), stated in the sub-bullet as a contrast to *Where the separated code starts*.

### Follow-up candidates

_None._

## Whole run

- Files: `sdd/specs/shared/code-fixes.md`, `sdd/specs/analyzer/RH5417.md`, `sdd/changes/2026-12/shared-line-scope.md`. No requirement ID added or retired; `requirement-ids.txt` and `sdd/specs/README.md` unchanged.
- `scripts/test.sh --project architecture`: passed, 302 of 302 (after the `Uses` change).
