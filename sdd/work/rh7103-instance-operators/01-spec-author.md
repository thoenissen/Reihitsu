Role: spec author
Commit: 6667f3d
Verdict: change doc written

This handover replaces my shape-question handover (b448023). It is written on the maintainer's answers recorded in `00-lead.md`: 1B and 2B1. An operator or conversion operator is an instance member exactly when it has no `static` modifier, and that includes the CS0558 input.

The prompt carried no intended fix and no hoped-for verdict.

Files:
- Change doc `sdd/changes/2026-12/rh7103-instance-operators.md`, `Status: Draft`, with both answers under `Decisions`.
- Spec `sdd/specs/analyzer/RH7103.md`.

## Changed requirements

- RH7103-002 — Only members of the same kind are compared — changed. "Operators and conversion operators are always static" is replaced: a member of every kind, operators and conversion operators included, is static exactly when it carries `static`. CS0558 code is covered in the `Why:`. New examples:
  - a class, where both a static `+` and a static `++` follow an instance `+=`;
  - a struct with an instance `++`;
  - an interface with a `static abstract` operator;
  - an explicit interface implementation;
  - the CS0558 input;
  - one negative block for the other side.
- RH7103-006 — The fix moves the member in front of the first matching instance member — changed: only an operator example is added.
- RH7103-008 — Fix All keeps the written order of the moved members — changed: only a `checked` operator Fix All example is added.
- RH7103-010 — The members of an extension block are compared with each other — changed: only an extension-block operator example (before and after) is added.

No requirement ID was added or retired, so `requirement-ids.txt`, `Uses`, and the code owners are unchanged.

Rule page `documentation/rules/RH7103.md`: unchanged. It names no member kinds, and "static members before instance members of the same kind" now holds for operators without an exception.

## Examples for the tests

RH7103-002, RH7103-006, RH7103-008, RH7103-010: the operator examples added to each. Tests for the CS0558 example have to accept the compiler error CS0558 in the input and in the fixed output.

## Examples checked

I extracted every `csharp` block of the spec that contains `operator` into `/tmp/rh7103/spec/in` and `/tmp/rh7103/spec/out`, with the reported markup removed. The explicit-interface-implementation block was compiled together with the interface `I<T>` shown in the block above it.

- `scripts/compile-fixture.sh /tmp/rh7103/spec`: 11 of 12 compile. The CS0558 input fails with "error CS0558: User-defined operator 'C.operator -(C, C)' must be declared static and public", as intended. That block is parsed only, with this error.
- The fixed output of the CS0558 example was compiled earlier, in `/tmp/rh7103/after/09-noncompiling.cs`. It fails with the same CS0558 error and nothing else.
- `scripts/apply-fix.sh --diagnostics-only RH7103 /tmp/rh7103/spec` on today's code: `no-diagnostic` on all 24 arms (LF and CRLF). That is correct for the negative block and for the fixed outputs. The reported inputs are not reported yet, because the change is not built.
- The fix results are written by hand from RH7103-006/008 and were not run, for the same reason.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Both questions are answered (1B, 2B1), and the change doc's `Visible output changes` lists only the cases those answers cover.

## Internal choices

- RH7103-002 is changed in place instead of being retired and replaced. The decision is still "which members count as static and how kinds group". The alternative was a new requirement for operators.
- The CS0558 case is stated in RH7103-002's `Why:` and example, not in a requirement of its own, because it follows from the same "the modifier decides" rule. The alternative was a separate requirement.
- The rule page stays unchanged. The alternative was a sentence on operators, but the page names no member kind.
- Fix examples go into RH7103-006, RH7103-008, and RH7103-010, and RH7103-002 keeps only report blocks, as the analyzer spec format asks. The alternative was before/after blocks inside RH7103-002.

## Follow-up candidates

_None._ The other callers of `OrderingDeclarationUtilities.IsStatic` are the initializer and layout-field checks of the shared move guard. Neither changes outcome for an operator, because an operator has no initializer and no backing field.
