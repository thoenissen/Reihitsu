Role: spec author
Commit: 51d96b7
Verdict: #1446: spec written; #1959: spec written

The draft follows the maintainer's answers recorded in `00-lead.md`: question 1 = A and question 2 = A, worded as in `01-spec-author.md`. It also follows lead decision 1, which drops #1446's formatter goal. I wrote:
- the change doc `sdd/changes/2026-12/rh5404-brace-line-and-trailing-semicolon.md` (`Status: Draft`, covering both issues, which share the rule, the spec, and the cause area);
- the spec diff in `sdd/specs/analyzer/RH5404.md`;
- two new ledger lines in `sdd/specs/requirement-ids.txt`;
- the rule page `documentation/rules/RH5404.md` (Description only).

## thoenissen/Reihitsu#1446

### Changed requirements
- RH5404-005 — A brace that shares its line with the body's code is reported — added
- RH5404-001 — A type body on one line is reported — changed. Its clause "a declaration whose braces are on different lines MUST NOT be reported" now reads "is reported only as RH5404-005 states".
- RH5404-003 — The fix lays out the declaration — clarified (an example of the fix on the RH5404-005 shapes is added; the normative text is unchanged)
- Non-goal: the line that named #1446 is replaced by the two decided exclusions:
  - members sharing a line with each other between braces that share no line with a member;
  - an opening brace on the header's line with nothing behind it.
- Spec summary line: updated.

The boundary is stated by its cause, in syntax-tree terms. A declaration is reported when the first token behind `{` starts on `{`'s line, or the last token in front of `}` ends on `}`'s line. The tokens between the braces are the members' tokens plus an enum's commas. A comment is trivia, so `class P { // c⏎    int _a;⏎}` is not reported. Both sides of the boundary are in the examples (FC-002).

### Examples for the tests
- RH5404-005: the reported block, which has J (opening side), K (closing side), L (`{` on its own line with a member behind it), enum E (opening side), enum F (closing side), and an extension block (opening side, on `extension`); and the not-reported block, which has M, N, P, Q (empty, braces on two lines), and enum G.
- RH5404-003: the new before/after example for J, K, and F.

### Rule page
The Description now says that members must not share a line with the opening or the closing brace, also when the braces are on different lines. This is what is reported in the normal case, so the page changes. The sentence that claimed "each member must appear on its own line" in the Description was dropped, because members sharing a line between braces on their own lines are not reported (non-goal). The Violation and Correction example is unchanged, so `RuleDocumentationExampleTests` is unaffected. The page does not mention the formatter.

### Output questions
_None._ Question 1 is answered.

### Internal choices
- The new shape is its own requirement (RH5404-005) instead of an extended RH5404-001, because it has its own reason. The alternative was to widen RH5404-001's sentence.
- RH5404-005 and RH5404-006 are placed after RH5404-001 in the file, grouped by topic (what is reported). IDs are not in file order; FMT-BREAK-047 already does the same.

## thoenissen/Reihitsu#1959

### Changed requirements
- RH5404-006 — A semicolon behind the closing brace does not change the report — added
- RH5404-004 — No fix where a comment, a directive, or disabled text stands in front of the declaration's own semicolon — changed:
  - Its last sentence, which said only enums are reported with a semicolon, now says the condition holds for every kind (RH5404-006).
  - The two examples that showed an extension block with `};` as not reported are replaced by one example: `class C { int _x; } /* c */;` and an extension block with `} /* c */;`, both reported with no fix offered.
  - In the nested example, `I` now carries `{|RH5404:I|}`, and the text says `I`'s own fix is withheld and `H`'s fix lays out `I`. The output is unchanged.
- RH5404-001 — the "also when a semicolon follows the closing brace (RH5404-006)" pointer is added (same edit as above).

### Examples for the tests
- RH5404-006: the reported block (C with members, D empty, G with the opening side plus `};`, an extension block with `};`) plus the not-reported `class E;` and `record struct P(int X);` in the same block; and the fix example `class C { int _x; };` / `class D { };` → `class C⏎{⏎    int _x;⏎}` / `class D;`.
- RH5404-004: the new class and extension-block example (reported, no fix offered); the nested `H`/`I` example with its changed markup.
- Each fix example is expected under LF and CRLF (the issue's "Done when").

### Output questions
_None._ Question 2 is answered.

### Internal choices
- RH5404-006 states the boundary as "has a brace body", not "has a semicolon token". Roslyn gives `class C;` and `class C { };` the same `SemicolonToken`. The alternative was to keep the token check and add an exception.

## Whole run

### Examples checked
The fixtures are in `/tmp/sb/in`, one file per example block. The formatted copies are in `/tmp/sb/f1` (first run) and `/tmp/sb/f2` (second run).
- `scripts/compile-fixture.sh /tmp/sb/in`: 8 of 8 compile, so every example compiles as written.
- `scripts/format.sh` ran twice, on `/tmp/sb/f1` and then on a copy of it in `/tmp/sb/f2`, and the two outputs are identical (idempotent). It matches every fix output written:
  - RH5404-003 J/K/F: `r003_fix`.
  - RH5404-006 C/D: `r006_fix`.
  - The extension block of RH5404-006: `r006_reported`.
  - The H/I output of RH5404-004: `r004_nested`.
  - The formatter also writes `class Q;` for the RH5404-005 negative block. That block shows no output, because it only states what is not reported.
- `scripts/apply-fix.sh RH5404 /tmp/sb/in` on `main`, where the change is not built yet:
  - There are no `parse-error` results.
  - Every fixture of a new shape (`r003_fix`, `r004_class`, `r004_ext`, `r005_reported`, `r006_fix`, `r006_reported`) gives `no-diagnostic`, as expected before the change, and `r005_not` gives `no-diagnostic` as RH5404-005 requires.
  - `r004_nested` is fixed today on `H` to exactly the spec's output, under both LF and CRLF.
- `scripts/test.sh --project architecture`: 281 passed and 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH5404-005 and RH5404-006 ("no test covers it"). This is expected until the test implementer tags the tests for them. The spec-structure, consistency, and rule-documentation tests pass.

### Notes for later roles (facts only)
- The formatter's output changes nowhere. No FMT spec changes, and no other spec's example shows RH5404 on these shapes (checked with `rg RH5404 sdd/specs`). Step 7 of the role (code fixes that format an affected node) does not apply.
- RH5412 to RH5416 and RH5418 already report `class D { };` today (`scripts/apply-fix.sh RH5412`: fixed to `class D;`), so after the change that input carries two diagnostics. Today `class D { }` carries the same two.
- The package README row for RH5404 (`src/Reihitsu.Analyzer.Package/README.MD`) repeats only the title, which is unchanged.

### Follow-up candidates
_None proposed._ The shapes M and N are decided non-goals of RH5404 and recorded as such. Whether they deserve rules of their own is a new-rule question that no issue raises. I am not filing it.
