Role: spec author
Commit: f10c67d
Verdict: change doc written

Follow-up after the maintainer's answers 1A and 2A. Change doc: `sdd/changes/2026-12/static-constructor-private-group.md`, now `Accepted`.

## Changed requirements

- RH8017-001 — Undocumented non-private constructors are reported — clarified: a constructor declaration is "a constructor declared in the body of a type", without a type list; the containers are left to SHARED-DOC-001 (*Decisions taken*, row 3).
- RH8018-001 — Undocumented private constructors are reported — clarified the same way.
- SHARED-DOC-002 — unchanged since `01-spec-author.md`.

Change doc:

- both answers recorded under `Decisions`, the rejected options under `Alternatives considered`;
- change 2 covers every constructor declaration with `static` that C# rejects (row 4), with `public static C()` as its example;
- the rule pages are visible output change 3; the decision to leave them unchanged is removed.

Rule pages: `documentation/rules/RH8017.md` and `documentation/rules/RH8018.md` carry the sentences of answer 2A.

## Examples for the tests

As in `01-spec-author.md`: SHARED-DOC-002 (the RH8018 and RH8020 example), RH8017-001, RH8018-001, and visible output changes 1 and 2. No example changed.

## Examples checked

`scripts/apply-fix.sh --diagnostics-only` for RH8017, RH8018, and RH8020 under LF and CRLF, and `scripts/compile-fixture.sh`. The code is not changed yet, so 1 and 2 show their "before".

- Change 1 with `static void Run()` in the same interface — compiles; RH8017 on `I`, RH8020 on `Run`.
- Change 2 — parsed only, by design: `error CS0515: 'C.C()': access modifiers are not allowed on static constructors`; RH8017 on `C`.
- `static Shape()` in a union — compiles; RH8018.
- The other rejected declarations row 4 covers were not run again; `02-skeptic.md`, rows 11 and 14 to 16, observed them.
- `scripts/test.sh --project architecture` — 367 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"` — 7 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The sentence that a static constructor belongs to the private group stays in RH8017-001 and RH8018-001 next to SHARED-DOC-002. Alternative: only the reference; the skeptic accepts either.

## Follow-up candidates

_None._
