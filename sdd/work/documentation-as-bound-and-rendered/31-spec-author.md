Role: spec author
Commit: e2eb326
Verdict: spec written

Repair round 1, the answers of batch 5. The prompt carried the answers to carry out; it carried no suspected cause and no hoped-for verdict. The change doc stays `Accepted`: entry 8 gains the answered outputs.

## Changed requirements
- SHARED-DOC-026 — A partial type has one documentation and one report — changed: the sentence that limited a part inside a marked declaration to RH8001 to RH8010 and RH8108, and left every other rule unspecified, is gone. The requirement now holds for RH8035, RH8036, and every other rule that uses it; new example with unions.
- RH8030-001 — A summary without text is reported — clarified: it names SHARED-DOC-026 as what tells a part in generated code from a hand-written one; new example with the attribute on the part itself and around it.

Read and left alone: RH8035-002 and RH8036-002, which take the reported part from SHARED-DOC-026 and hold as written; RH8030-003, which takes its conditions from RH8030-001; RH8101-001, whose limit concerns an element in any generated part and is not part of these answers. No requirement, `Uses` row, or code owner was added or removed. No rule page changed: these are corner cases.

Change doc: one bullet in *What*, entry 8 (two inputs with their tables), one decision, one rejected alternative. `Affected requirements` already held both changed requirements.

## Examples for the tests
SHARED-DOC-026 (the union example), RH8030-001 (the example of partial types in generated code), and entry 8 of the change doc.

## Examples checked
Nothing was built or run, because this part of the round may not build. Not run: `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, and `scripts/test.sh --project architecture`. A test has to compile each of these examples:

- SHARED-DOC-026, the union example: not compiled. After: needs code that is not written yet.
- RH8030-001, the new example: not compiled. The report on `Service` is read from the code as today's output; the one on `Nested` needs code that is not written yet.
- Entry 8, both new inputs: not compiled. *Before* is the output recorded in `29-spec-author.md`, read from the code, and has to be checked on `main`.

## Output questions
_None._

## Internal choices
- The change doc names the rules the statement reaches, although it is stated by its cause, so the maintainer sees the full list. Alternative: the cause alone.
- The union example also shows RH8108 and malformed XML on a union. Both follow from the general statement: batch 4 decided RH8108 without a limit by kind of type, and batch 5 holds batch 4 for unions as for classes. Alternative: only the two answered unions.

## Follow-up candidates
_None._
