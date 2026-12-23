Role: spec author
Commit: 22ac333
Verdict: change doc written (one for both issues, `sdd/changes/2026-12/comment-anchor-and-construct-delimiters.md`, `Status: Draft`); spec written; one output question open (#1097, the rule page of RH5049), which blocks no test

"The prototype" below is the change applied to a throwaway clone outside the repository, analyzer and formatter. "After" was checked on it, "before" on this branch. No code or test in the repository was changed.

## thoenissen/Reihitsu#1097

### Changed requirements

- SHARED-COMMENT-009 — Inside a region, a comment before an anchored link of a chain stays valid — changed (title too)
- SHARED-COMMENT-007 — What counts as a binary operator — changed
- SHARED-COMMENT-004, SHARED-COMMENT-008 — text unchanged; their reach changes with the two above
- RH5049-001 — A comment after a binary operator, `is`, or `as` is reported — changed (title too)
- FMT-UNSUP-011 — clarified: names `is` and `as` itself; the refused inputs do not change

### Visible output changes decided by the issue

| Change | Change doc | Decided by |
|---|---|---|
| No longer reported: `a.B() /*c*/ .Next`, `a.Next /*c*/ .B()`, `a.B() /*c*/ !?.B()`, `a.B().Q++ /*c*/ .ToString()` | section 1 | #1097: any link anchors; `++` is no link |
| New report: before `?[0]`, before `++`, `a?[0] /*c*/ ?.B()` | section 1 | #1097: an element access and `++` are no links |
| New report: `a.B()! /*c*/ ?.B()` | section 1 | #1097 exempts a comment directly before a link; this one is inside the operator, like the one between `!` and `.`, which is reported today |
| New report: before `is string`, `is Color.Red`, `as string` | section 2 | #1097, Q3 |
| New RH5049 report: behind `is` in front of `null`, `{ }`, and `not null` | section 3 | #1097, Q3 |

### Visible output changes still open

One: the rule page of RH5049, under *Output questions*.

### Examples for the tests

SHARED-COMMENT-007, SHARED-COMMENT-009 (two examples), RH5049-001. FMT-UNSUP-011 keeps its examples. `VerifyCommentBeforeNullForgivingConditionalLinkInArgumentIsReported` and `VerifyNoDiagnosticForCommentBeforeConditionalElementAccessInArgument` flip.

### Examples checked

- SHARED-COMMENT-007, SHARED-COMMENT-009 first example, RH5049-001: `apply-fix.sh --diagnostics-only` with RH5038, RH5039, RH5049 on the prototype gives exactly the marked spans, LF and CRLF; `compile-fixture.sh` compiles them.
- SHARED-COMMENT-009 second example (`->`), and the change doc's block with `->`: diagnostics match; parsed only, because `compile-fixture.sh` has no `/unsafe` switch: `CS9401: Unsafe or safe declaration modifiers may only appear if compiling with /unsafe`, no other error.
- Change doc sections 1 to 3: the *before* blocks match this branch, the *after* blocks the prototype; all others compile.
- The examples of RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, RH5047, and RH5048 give the same diagnostics for the eight changed rules on both, so none is stale.

### Output questions

**1 · Rule page · RH5049 · Comments must not be placed after a binary operator — naming `is` and `as`**

Input: the first sentence of the page's *Description*. RH5049 already reports a comment behind `is string` and `as string` today, and with the issue behind every `is`, `o is /* c */ null` included.

Before (`main`):

```text
This rule reports a comment placed directly after a binary operator, between the operator and its right operand.
```

After, A (recommended):

```text
This rule reports a comment placed directly after a binary operator, between the operator and its right operand, or directly after `is` or `as`.
```

After, B: unchanged.

In both options, the rule's title and message stay `Comments must not be placed after a binary operator`.

Why A: a reader who gets the diagnostic on `o is /* c */ null` finds that case on the page.

The draft holds A. If the answer is B, revert `documentation/rules/RH5049.md` and drop section 7 of the change doc.

### Internal choices

- SHARED-COMMENT-009 states its own links, root, and operators instead of using SHARED-CHAIN-001, as the issue decides. Alternative: extend SHARED-CHAIN-001 with `->`, which would change the chain layout rules.
- `is` and `as` are named in RH5049-001 rather than kept in SHARED-COMMENT-007 with an exception. Alternative: two notions of a binary operator in the shared spec.
- The issue's sentence that RH5048 and the region rules never report the same comment is in neither the spec nor the change doc (decision 1 in `00-lead.md`).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Changed requirements

- SHARED-COMMENT-006 — A comment between the delimiters of a nested construct belongs to that construct — changed (title too)
- SHARED-COMMENT-004 — text unchanged; it reaches further with SHARED-COMMENT-006
- FMT-BREAK-015 — Wraps inside a list element are joined — changed

FMT-INDENT-013 is unchanged (decision 2 in `00-lead.md`).

### Visible output changes decided by the issue or a recorded answer

| Change | Change doc | Decided by |
|---|---|---|
| New report: before `new`, before the `{` of an anonymous object, an initializer, or a property pattern, before `switch`, between `switch` and `{`, inside the switched-on expression, before a pattern's type | section 4 | #1098 |
| New report: before a lambda's or an anonymous method's block, a list pattern, a parenthesized pattern, a positional pattern, and a pattern's name behind `}` | section 4 | 3A |
| No change: anything between the delimiters; the clauses of a query behind the first `from` | section 4 | 1A, 2A |
| Joined: a break in front of `switch`, a one-line `{ … }`, a construct behind an argument's name | section 5 | 4A |

### Visible output changes that follow an answered pattern

No question or issue names these inputs; the reason of an answer, or an unchanged requirement, gives each exactly one output. The lead records them next to the answer, or asks.

| Input | Output | Follows |
|---|---|---|
| `Use(q is Point (1, 2) /*c*/ { X: 1 })` | reported | 3A: outside the delimiters of either clause |
| `Use(checked⏎(a) switch { … })`, `Use(typeof⏎(int) switch { … })` | joined | 4A: the break splits one argument without structuring it; without the `switch`, `checked⏎(a)` in an argument is joined today |
| Results of the code fixes that format such code | joined as by the formatter | the fixes lay out through the formatter; section 6 names the 30 that were run |
| RH5401 and RH5419 on a member that only such a break kept on several lines | fix offered, today withheld | RH5401-004 and RH5419-004, unchanged: withheld only when the formatted member still spans several lines |

### Visible output changes still open

None.

### Examples for the tests

SHARED-COMMENT-006 (two examples), FMT-BREAK-015 (two new examples; the first is a before/after pair, the second an output that stays). Sections 5 and 6 of the change doc for the formatter and for RH5111, RH5401, and RH5419.

### Examples checked

- SHARED-COMMENT-005, SHARED-COMMENT-006: `apply-fix.sh --diagnostics-only RH5038` on the prototype gives exactly the marked spans; both compile.
- FMT-BREAK-015, new examples: `format.sh` on the prototype gives the shown output, a second run changes nothing, and the second example is also today's output; all compile. The requirement's older example is unchanged and parsed only (`CS0103` for `Foo`, `Bar`, `a`, `b`, `c`).
- Change doc sections 4 to 6: *before* matches this branch, *after* the prototype; all compile.
- `format.sh` over every C# block of `sdd/specs/` and `documentation/` on both: only the new FMT-BREAK-015 input differs, so no other formatter example is stale.
- `apply-fix.sh` for 38 rules whose fix formats its result, each on its own spec's and rule page's examples: identical on both, RH5401 and RH5419 included, so no fix example is stale.
- `scripts/test.sh --project architecture`: the first full run failed only on the `Uses` row of `line-breaks-lists-expressions.md`; with SHARED-COMMENT-006 added there, the spec and documentation tests pass (107). The full project was not run again.

### Output questions

_None._

### Internal choices

- SHARED-COMMENT-006 states the boundary once, by the tokens on both sides of the comment, and FMT-BREAK-015 refers to it. Alternative: state it in both specs.
- The property clause and the positional clause of one pattern are two constructs, so the gap between them is outside both. Alternative: one construct from the first delimiter to the last, which would keep a comment there valid against 3A's reason.
- A joined opening brace is named by its cause, "no other requirement places it on a line of its own", with the owners listed. Alternative: name the two joined kinds only.
- The rule pages of the region rules stay as they are: they describe the region, not these positions.

### Notes for the later roles

- `ListElementInteriorUtilities.LiesInListElement` asks the shared table with no token. A node-level root in front of a construct's delimiter, such as a switched-on expression inside an argument, therefore still counts as owned in the prototype. Not tested; FMT-BREAK-015 asks for the same join there as in the document.
- `LineStartOwners` (FMT-INDENT-013) kept today's table in the prototype.

### Follow-up candidates

_None._
