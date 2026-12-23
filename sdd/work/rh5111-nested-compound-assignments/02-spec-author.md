Role: spec author
Commit: 1bdd4408
Verdict: change doc written

Both issues share one cause, which assignments RH5111 judges, and one change doc: `sdd/changes/2026-12/rh5111-nested-compound-assignments.md` (`Draft`; every visible output change it lists has an answer: 1A, 2A, 3A).

How the examples were checked, for both issues: the code on this branch does not report the new cases yet, so the runs marked *scratch* used a throwaway clone at `/tmp/wt` whose analyzer reports every `AssignmentExpressionSyntax` with one of the 13 operators; nothing of it is in this branch. Every `csharp` block of `RH5111.md` and of the change doc was extracted without its markup (58 files) and run there:

- `scripts/compile-fixture.sh`: 58 compiled, 0 with errors.
- `scripts/apply-fix.sh --diagnostics-only RH5111`: reported spans equal to the markup in every marked block, LF and CRLF; the "is not reported" blocks give `no-diagnostic`.
- `scripts/apply-fix.sh --max-iterations 40 RH5111`: every result shown equals the fix's output, LF and CRLF; every "no code fix is offered" block gives `no-fix-offered`.

## thoenissen/Reihitsu#1155

### Changed requirements

- RH5111-001 — An operator below its target is reported — changed: every assignment expression, wherever it stands (new title; was "An `=` below its target is reported").
- RH5111-002 — A value below its operator is reported — changed likewise (new title).
- RH5111-003 — The diagnostic is on the whole construct — clarified: an assignment inside another reported construct gets its own diagnostic; example `var c⏎= x⏎= 4;`.
- RH5111-004 — The fix lays out the construct — changed: the declaration or property around a reported assignment stays as written; example added.
- RH5111-005 — A comment or directive around the operator keeps the report and withholds the fix — changed (new title); examples `var b = y // c⏎= 1;` (no fix) and `int /* t */ c = y⏎= 1;` (fix offered) added.
- RH5111-006 — changed: names every operator; example `var b = a?.B⏎.C =⏎5;` added.
- FMT-BREAK-016 — `Why:` only: what RH5111 reports. No formatter output changes.

### Examples for the tests

RH5111-001, RH5111-002, RH5111-003, RH5111-004, RH5111-005, RH5111-006.

### Examples checked

- RH5111-001 to RH5111-006: every block, as stated at the top — matches and compiles (*scratch*).

### Output questions

_None._

### Internal choices

- The changed requirements keep their IDs; the alternative, new requirements for nested and compound assignments, would state one decision twice.
- RH5111-001 names the positions only as explanation, not as the reach of the requirement (decision 2 in `00-lead.md`).

### Follow-up candidates

_None beyond the one in 01-spec-author.md._

## thoenissen/Reihitsu#1649

### Changed requirements

- RH5111-001, RH5111-002, RH5111-004, RH5111-005, RH5111-006 — changed: the twelve compound operators, with examples.
- The non-goal *Compound assignments* is removed. Two non-goals are added: the `=` of an anonymous-object member, a `let` clause, a using alias, and an attribute's named argument; and a wrapped binary operator.
- SHARED-DIAG-010 — changed: the RH5111 exception names the assignment operator, compound ones included.
- FMT-UNSUP-020 — `Why:` only, one sentence about RH5111.

Texts:

- `src/Reihitsu.Analyzer/AnalyzerResources.resx`, `RH5111MessageFormat`: "assignment operator" instead of "equals operator". The rule title and the code-fix title are unchanged.
- `documentation/rules/RH5111.md`: "assignment operator" wording, compound and nested assignments named, `total⏎    += 1;` added to the example.

### Examples for the tests

RH5111-001, RH5111-002, RH5111-004, RH5111-005, RH5111-006.

### Examples checked

- RH5111-001 to RH5111-006: every block, as stated at the top — matches and compiles (*scratch*).
- Further inputs, not in the spec (*scratch*): compound assignments in a `for` incrementor, a tuple, an argument, a `return`, a lambda body, a conditional's branch, on an element access, and behind `?.`, a `ref` assignment, and a deconstruction are reported, and the fix joins them; in the `for` header, the tuple, and the argument, the line breaks inside the value are joined as RH5111-004 states.
- A compound assignment as a member of an object initializer (`new C { P += 1 }`) is a compile error (CS0747) with C# 15, so no requirement mentions it.
- Rule page: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation|FullyQualifiedName~RH5111"` in the *scratch* clone, with the page and the message: 314 passed. On this branch, the example test of the page is expected to fail until the change is built, because the compound assignment in its violation is not reported yet (not run).

### Output questions

_None._

### Internal choices

- The non-goal about the `=` of other constructs is written because the answered question 2 states it as the boundary; it leaves a rule of its own open (P11). The using alias was not in the question's list; FMT-BREAK-016 already states that no rule reports it, and it is not reported today.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 367 passed. No requirement ID, `Uses` row, or code owner changed, so `requirement-ids.txt` and `specs/README.md` stay as they are.
- `timing.log` holds one entry (the analyzer run) that was made in the scratch clone, not in this tree.
- No existing test quotes the old message text (`rg "equals operator must"` over `tests/`).
- `squad/deferred/rh5111-nested-simple-assignment.md` still holds the shape of thoenissen/Reihitsu#1155; it was not touched.
