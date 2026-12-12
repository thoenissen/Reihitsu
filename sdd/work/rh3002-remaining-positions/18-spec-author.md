Role: spec author
Commit: 708b02c4d0c6c55cd9ce9e4a3346cf8838d1a0d8
Verdict: spec written

This handover carries out decision 17, an architecture finding from audit 17, findings 3 and 4. It is not a repair round. My prompt named the change, and I took it from decision 17, not from the auditor's suggested text. The wording is derived again here.

- Spec: `sdd/specs/analyzer/RH3002.md`.
- Change doc: `sdd/changes/2026-12/rh3002-remaining-positions.md`. It stays `Accepted`.
- No requirement ID was added or retired.
- The rule page is unchanged. Only a corner case changes: statements nested too deeply to read again.

## Changed requirements

- **RH3002-013 — clarified.**
  - Decision 12/15's stack-depth paragraph ("whatever its content") is removed, together with its "unless the next paragraph applies".
  - A new sentence says that the keep condition and the "any other content is decided by the pair's position" rule hold however deeply the code is nested. Examples: `(a)` in `[(a).ToString()]` and in `[(a) + b]` is reported under RH3002-002.
  - In `Why:`, the sentence about the re-parse fallback is replaced. The new text says the condition is read from the content's first tokens, so it gives the same answer at any depth. It also says that keeping every pair at the start of an element would hide pairs that RH3002-002 reports.
- **RH3002-014 — clarified.**
  - The stack-depth paragraph is removed in the same way.
  - The sentence "Other content in front of `into` MUST be reported under RH3002-001" now reads: "Any other content is decided by the requirement of the pair's position — as a whole expression, it MUST be reported under RH3002-001 …, and a receiver or an operand is decided by RH3002-002".
  - Finding 4 reached this sentence. The old wording, read literally, covered operand pairs directly in front of `into`, such as `(p + b)` in `select a * (p + b) into g`, which RH3002-002 keeps. The new wording matches today's code, which does not report that pair (checked below).
  - A new sentence says both rules hold at any depth: `select (p + 1) into g` is reported under RH3002-001, and `(p)` in `select a + (p) into g` under RH3002-002.
  - `Why:` is reworded like RH3002-013's, in terms of the content's right edge.
- **RH3002-002 — unchanged.** Once the "whatever its content" paragraphs are gone, finding 4's contradiction is gone too. RH3002-014 applies only to content where a query ends at the last token, and RH3002-002 never reports such content. RH3002-013 was already in RH3002-002's exception list.

Change doc:
- **`with (` element section (Visible output changes):** I added one paragraph stating the only depth-dependent difference from `main`. In a statement of 100 000 terms, `main` reports these pairs, and this change keeps them:
  - the receiver `(with(5))` in `[(with(5)).ToString()]`;
  - the operand in `[(with(5)) + 1]`;
  - the outer pair of `[((with(5))).ToString()]`.

  Removing them changes the meaning or breaks the parse. Decision 17 calls this a safety rail that `main` violates.
- ***A `using` resource that starts like a declaration*:** I narrowed the claim, as finding 4 asked. On `main`, the pair whose `(` is the first token of a resource is not reported, but `(b)` in `using (a * (b))` is reported, both on `main` and here.
- ***A statement too deep to read again*:** rewritten. It states that the two requirements' own syntactic conditions decide, and it lists the outputs against `main` in three groups:
  - pairs `main` reports stay reported;
  - pairs in positions that are new in this change are reported at every depth, `select a..(p) into g` included;
  - kept pairs equal `main`, except the `with (` receivers and operands.
- **Alternatives considered:** two entries added — keeping every pair in the two positions when the re-parse is refused (decisions 12/15), and keeping every pair everywhere when it is refused.

## Examples for the tests

These are seeds for test implementer 19. The deep tests replace the "WhateverItsContent" expectations.

- **RH3002-013, at 100 000 terms:**
  - Reported: `(a)` in `[(a).ToString()]`; `(a)` in `[(a) + b]`; the inner pair of `[((with(5))).ToString()]`.
  - Kept: `[(with(5)).ToString()]`; `[(with(5)) + 1]`; the outer pair of `[((with(5))).ToString()]`; `[(..a)]`; `[(with(5))]`.
  - Also reported: `[(a)]`, a whole element whose content is not `..` or `with (` (RH3002-001).
- **RH3002-014, at 100 000 terms:**
  - Reported: `(p)` in `select a + (p) into g`, `select -(p) into g`, and `join … equals b + (q) into g`; the outer pair of `a * ((p)) into`; `select (p + 1) into g`; `(p)` in `select a..(p) into g`.
  - Kept: `select (from q in xs select q) into g`, together with the right-edge members already pinned (`+`, `?:` false branch, assignment, lambda body).
  - Not reported: `(p + b)` in `select a * (p + b) into g` (RH3002-002, non-primary content).
- Each deep case should agree with the same case at 2 terms. That is the boundary test, as in the existing shallow test.

## Examples checked

Fixtures are under `/tmp/sa18` and were left in place. `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, LF and CRLF, which gave identical results. `main` is a temporary worktree of `origin/main` 268afcf, now removed.

- **Deep and shallow probe** (`/tmp/sa18/shallow/S.cs`, 2 terms; `/tmp/sa18/deep/D.cs`, 100 000 terms; generator `/tmp/sa18/gen/gen.py`). The statement holds:
  - `[(with(5)).ToString(), (with(5)) + 1, ((with(5))).ToString(), (..a), (with(5)), (a).ToString(), (a) + b]`;
  - `select (from q …) into g`;
  - `select a + (from q …) into g`;
  - `select a + (p) into g`.

  Results:
  - `main`, shallow: 4 diagnostics — the inner pair of `((with(5)))`, `(a)` receiver, `(a)` operand, `(p)`.
  - `main`, deep: 7 diagnostics — the same 4, plus `(with(5))` receiver, `(with(5))` operand, and the outer pair of `((with(5)))`. This is the basis for the change doc's "`main` reports them in a deep statement".
  - Head 708b02c (decision 12's code), shallow: the same 4 as `main`. That is the target output at every depth under decision 17.
  - Head 708b02c, deep: 1 diagnostic. This is the defect from finding 3.
  - The fixture parsed (no `parse-error`). It is parsed only: it was not compiled, because it uses queries over `int[]` without `System.Linq`. RH3002 is a syntax-tree action.
- **RH3002-014 reworded sentence** (`/tmp/sa18/q/Q.cs`): `select a * (p + b) into g` and `select a + (p) into g`.
  - `diag` at head: only `(p)` is reported.
  - `compile-fixture.sh`: compiles.
- **`using` claim** (`/tmp/sa18/u/U.cs`): `using ((a) * b)`, `using ((a * b))`, `using ((a + b))`, `using (a * (b))`, `using ((d))`, with user-defined `*` and `+`.
  - `diag` on `main`: only `(b)` in `using (a * (b))` is reported.
- **Other claims:** the change doc's `-(p) into`, `equals b + (q) into`, `a * ((p)) into`, and `[(a) + b]` rows on `main` at both depths come from the auditor's probe table in `17-auditor.md`. I did not run them again.
- **Architecture tests:** `scripts/test.sh --project architecture` gave 282 passed, 0 failed.

## Output questions

_None._ Decision 17 decides the depth case by RH3002-013 and RH3002-014's accepted conditions.
- Every output equals `main`, or equals the shallow output that the accepted change already lists.
- The one exception is the `with (` receivers and operands at an element start in a deep statement. Decision 17 classifies them as a safety rail that `main` violates. The change doc now lists them under *Visible output changes*.

## Internal choices

- **No stack-depth paragraph at all.** The two requirements now say that their conditions hold at any depth, and they no longer name the analyzer's re-parse or its refusal.
  - Alternative: a paragraph stating what the fallback does. Rejected, because that is implementation, and a position-based paragraph is what created findings 3 and 4.
- **The depth sentences name only RH3002-013 and RH3002-014.** They do not claim that every requirement holds at depth.
  - On `main`, a refused re-parse is read as "parses as written", and other requirements may also depend on that re-parse. Decision 17 keeps that decision unchanged ("otherwise keep today's guard decision").
  - I did not probe the other requirements at depth. That is outside this run's positions, and it is a rare input class (decision 14's reasoning).
- **RH3002-014's "Other content … MUST be reported under RH3002-001" is reworded by position**, as RH3002-013 already is, so it no longer reads as requiring operand pairs in front of `into` that RH3002-002 keeps. Alternative: leave it as it was. Rejected: that is the same class of contradiction as finding 4.

## Follow-up candidates

_None._
