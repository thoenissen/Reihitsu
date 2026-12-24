Role: spec author
Commit: 5835355
Verdict: change doc written

Change doc: `sdd/changes/2026-12/static-constructor-private-group.md` (`Draft`); the spec diff is written with it.

## Changed requirements

- SHARED-DOC-002 — Private and non-private groups — changed: a constructor declaration whose modifiers include `static` is always in the private group; the exception for the static constructor of an interface is removed.
- RH8017-001 — Undocumented non-private constructors are reported — changed: never a static constructor; clarified: constructors in a union body are covered.
- RH8018-001 — Undocumented private constructors are reported — changed: every static constructor, that of an interface included; clarified: constructors in a union body are covered.

## Examples for the tests

SHARED-DOC-002 (the RH8018 and RH8020 example), RH8017-001, RH8018-001, and visible output changes 1 and 2 of the change doc. The union clarification has no example of its own; its behavior today is under *Examples checked*.

## Examples checked

All with `scripts/compile-fixture.sh` and `scripts/apply-fix.sh --diagnostics-only` for RH8017, RH8018, and RH8020, under LF and CRLF. The change is not built, so the changed lines show the old rule.

- SHARED-DOC-002, new example — compiles; today RH8017 on `I` (changes to RH8018), RH8020 on `Run` (matches).
- RH8017-001 — compiles; every marked span matches; today also RH8017 on `I` (changes to not reported).
- RH8018-001 — compiles; every marked span but `I` matches; today `I` is RH8017 (changes to RH8018).
- Change doc, change 1 — compiles; today RH8017 on `I`, as its "before" shows.
- Change doc, change 2 — parsed only, by design: `error CS0515: 'C.C()': access modifiers are not allowed on static constructors`; today RH8017 on `C`, as its "before" shows. The same error appears for `private static I()` in an interface, which RH8018 reports today.
- Union clarification — a fixture union with `static Shape()`, `public Shape(int, long)`, and `private Shape(long)` compiles; today RH8018, RH8017, and RH8018, as the requirements say.
- `scripts/test.sh --project architecture` — 367 passed, 0 failed.

## Output questions

Two for the lead to ask, both with their input, before, and after in the change doc. The basis the issue cites is a comment with the agent footer, so no maintainer answer covers them.

1. **RH8017 · Non-private constructors must be documented / RH8018 · Private constructors must be documented — the static constructor of an interface.** Today: RH8017. A (recommended): RH8018. B: RH8017, as today. Why A: no code can call a static constructor, and it is one construct checked by one rule. Boundary for the batch: `static void Run()` without an access modifier in the same interface stays with the non-private rule (RH8020) under both options. Consequence of A to show: a project with RH8018 turned off no longer gets a report there, and one with only RH8017 turned off gets one.
2. **The same rules — a static constructor with a rejected access modifier, `public static C()` in a class (CS0515).** Today: RH8017. A (recommended): RH8018. B: RH8017, as today. Why A: "always private" then needs no exception.

## Internal choices

- The group is decided by the `static` modifier of a constructor declaration alone, not by the containing type. Alternative: add interfaces as a named case, which would be a list instead of the cause.
- The rule pages RH8017 and RH8018 stay unchanged: their sentences are about a class, struct, or record and stay true, and the static constructor of an interface is a corner case. Alternative: a sentence saying that a static constructor is always private. In doubt, left alone as the role file asks.
- SHARED-ORDACC-003 (no accessibility group for ordering rules) stays as it is; the change doc says why both hold.
- Union bodies are named in RH8017-001 and RH8018-001 as a clarification of existing behavior, since SHARED-DOC-001 already covers unions. Alternative: leave the lists as they were, which contradicts "whichever type declares it".

## Follow-up candidates

_None._
