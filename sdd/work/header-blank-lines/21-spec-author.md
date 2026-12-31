Role: spec author
Commit: 1ba862a2
Verdict: spec written

Repair round 1, decision 17. Wording only; no new ID, no code work. The worklist carried no intended fix.

## Changed requirements

FMT-BLANK-011, FMT-BLANK-026, and the change doc now name the same gaps for the blank line above a comment: every gap in front of a member, a header element, or a switch section that holds text the parser skips, and not the gap between two using directives.

- FMT-BLANK-011 — clarified: its last sentence names the exception.
- FMT-BLANK-026 — clarified: the paragraph on skipped text says that the comment's blank line is also withheld where no requirement asks for a separating blank line, as between two file attribute lists or two extern alias directives. The *Why* gives the reason for the exception. Two new examples.
- Change doc: *What*, visible output change 15, and the decision "A gap with text the parser skips is left as written" say the same.

SHARED-HEADER-006 is about the gap behind the last element of a block and stays. The rule pages stay.

## Examples for the tests

FMT-BLANK-026, both new examples: between two file attribute lists (unchanged), and between two using directives (blank line above the comment). The implementer reports that no test pins the gap between two using directives (`20-implementer.md`).

## Examples checked

`scripts/compile-fixture.sh`, and `scripts/format.sh` twice, on `1ba862a2`; the formatter also on the base `27e63c0`:

- FMT-BLANK-026, two file attribute lists: compiles; matches; stable. The base writes a blank line above the comment. Two extern alias directives behave the same on both (compiler error CS0430 only, the missing reference).
- FMT-BLANK-026, two using directives: compiles; matches; stable. The base gives the same output, as for the seven other inputs with skipped text between two using directives that compile and were run on both.
- `scripts/test.sh --project architecture`: passes (375).

## Output questions

_None._

## Internal choices

- The gap between two file attribute lists or two extern alias directives is named as part of the refusal, because the code withholds the comment's blank line there and decision 17 excepts only the gap between two using directives. The alternative is to except those two gaps as well, which needs code.

## Follow-up candidates

- FMT-BLANK-011 between two using directives, a comment above the skipped text: `using System;` / `// c` / `#pragma foo` / `)` / `using System.Text;` gets no blank line above `// c`, although FMT-BLANK-011 asks for one; below the skipped text the comment gets it. `main` does the same (run). Readings: write it, or leave the comment as written. Recommendation: leave it as written. No user code is damaged; no corpus hit. Mark: `register`, with the statement-gap entry of `18-spec-author.md`.
