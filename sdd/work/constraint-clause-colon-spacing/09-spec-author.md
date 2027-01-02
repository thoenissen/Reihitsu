Role: spec author
Commit: 3c7ff4c2dfd6e9fa6e6d6712f9568073edfc7b0f — the tree the changes were written on; they are in the commit of this handover
Verdict: change doc written

Repair round 1, finding 1 of `08-auditor.md`, by answer 5A. The prompt carried no intended fix, suspected cause, or hoped-for verdict. No code is changed.

## Changed requirements

- RH6028-002 — One space on a side, a line break, a comment, the end of the file, or a colon that is not written is not reported — changed: the side behind the colon does not count when no code follows the colon in the file; two examples
- RH6021-002 — One space on a side, a line break, a comment, or the end of the file is not reported — changed: the same sentence and examples
- RH6028-004, RH6021-004 — The fix puts one space on each reported side — statement unchanged; the fix writes only reported sides, so nothing behind the colon; one example each

Change doc: RH6021-002 and RH6021-004 are added to *Affected requirements*, *What* and *Why* name RH6021, *Visible output changes* has the entry "No code behind the colon", *Decisions* has answer 5A, and *Alternatives considered* has the option of only withholding the fix. It stays `Accepted`: 5A covers every listed change. The rule pages are unchanged: they ask for a space only "where the neighbouring code is on the same line".

## Examples for the tests

RH6028-002, RH6028-004, RH6021-002, RH6021-004: `class C<T> where T :` and `class D :` are not reported; `class C<T> where T:` and `class D:` are reported and fixed to these. The source must end directly behind the colon: with a line break there, the examples hold before the repair as well and prove nothing. The fixes' results must hold no trailing whitespace.

## Examples checked

- All four inputs, each a file without a final line break — parsed only: `scripts/compile-fixture.sh` prints CS1031, CS1513, and CS1514 for each, so the tests need the compiler diagnostics turned off. `scripts/apply-fix.sh` refuses such a file. The specified results are not built yet; today's are in the finding table of `08-auditor.md`.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The exception is a sentence of the "not reported" requirements (-002), not a new requirement. Alternative: RH6028-006 and RH6021-006.

## Follow-up candidates

_None._
