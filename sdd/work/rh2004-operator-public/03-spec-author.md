Role: spec author
Commit: d4b220a
Verdict: spec written

Follow-up pass on the maintainer's batch-1 answers ("as recommended": 1A, 2A, 3A, 4A, `00-lead.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond those recorded answers.

## Changed requirements

- RH2004-007 — The fix adds `public` to an operator or conversion operator — changed (from the draft of 01):
  - scope: "wherever it is declared", naming the containers and adding "directly in a namespace or at file level" (answer 3A); the condition is the syntax kind, not the operator nor the declaring node;
  - new paragraph: the fix is also offered and writes `public` when the signature (parameter, return type, a type argument of either, the extension block's receiver) names a type less accessible than the operator becomes with `public`; stated as an exception to SHARED-FIX-003's first condition for this requirement only (answer 2A);
  - `Why:` no longer claims `public` always compiles; it says `public` is the one accessibility the language allows, explains the less-accessible case and why it is not withheld, and the namespace/file-level case;
  - two new examples: extension-block operator with an `internal` receiver in a `public static class` (with the boundary sentence: `internal static class` compiles), and an operator directly in a namespace.
- RH2004 header `Uses`: SHARED-FIX-003 added (now referenced outside the header).
- Change doc `sdd/changes/2026-12/rh2004-operator-public.md`: `Status: Accepted`; `What`/`Why` extended; visible output changes 4 (less accessible type) and 5 (operator in a namespace) added, plus the sentence that the code-fix title stays; `Decisions` records all four answers as "The maintainer chose ..."; alternatives for 2B/2C, 3B, 4B added as rejected by the maintainer.
- Code-fix title (answer 4A): no resource text changes.
- Rule page `documentation/rules/RH2004.md`: unchanged, as in 01 (reported operators never compile; the normal-case advice stays true).

## Examples for the tests

RH2004-007: five examples — the three of 01, plus the less-accessible-type example (fix offered, `public`) and the namespace example (`public`, not `internal`). The skeptic's candidate table in `02-skeptic.md` lists further inputs (union, class nested in interface, no modifiers, `readonly` instance `++`, file-level operator, type-argument `List<P>`); its row 16 is now decided: `public`. `VerifyFixAddsPrivateToOperator` asserts the old output and must be updated.

## Examples checked

Fixtures under `/tmp/sa03` (outside the repository). The three examples of 01 are unchanged and were checked there.

- RH2004-007 less-accessible example: `compile-fixture.sh` input — CS0558 only; output — CS0056 x1, CS0057 x2 (as the spec states); boundary with `internal static class Extensions` — compiles. `apply-fix.sh --diagnostics-only RH2004` — span (9,27)-(9,28), the `-`, matching the markup, LF and CRLF. `apply-fix.sh RH2004` today — `fixed` with `private`; only the keyword differs from the example's output. Parsed only for the output by design (the errors are the point of the example).
- RH2004-007 namespace example: input — CS0116, CS0558, CS0562; output — CS0116, CS0562 (no new error), as the spec's sentence states. Span (3,25), matches. Fix today writes `internal`; only the keyword differs. Parsed only (CS0116/CS0562 remain).
- File-level form `static int operator -(int a) => a;` (not a spec example, named in the text): input CS9348, CS0558, CS0562; reported at (1,21); fix today writes `internal`.
- `scripts/test.sh --project architecture`: 281 pass, 1 fail — `RequirementCoverageTests`, "RH2004-007: no test covers it", the same expected failure as in 01; the `Uses` check passes with SHARED-FIX-003 added.

## Output questions

_None._ All four batch-1 questions are answered and recorded.

## Internal choices

- The SHARED-FIX-003 exception is stated in RH2004-007 only, not as a carve-out in `shared/code-fixes.md`. Alternative: add a sentence to SHARED-FIX-003 naming RH2004-007; rejected because no other rule needs it and the shared spec has no precedent of listing per-rule exceptions.
- The less-accessible qualifier is stated by cause ("less accessible than the operator becomes with `public`") with the signature positions as explanation; its other side is the `internal static class` boundary sentence under the example. Alternative: a separate boundary example block.
- The namespace example shows CS0562 too, because `int` is not the containing type there; an example without it is not writable outside a type.

## Follow-up candidates

_None._
