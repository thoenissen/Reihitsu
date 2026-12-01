Role: spec author
Commit: 3a835ef
Verdict: spec written

Repair round 1, spec side of audit findings #1 and #3 (`11-auditor.md`; `00-lead.md` decisions 12–13). The prompt held no intended fix, suspected cause, or hoped-for verdict beyond naming the two findings; the auditor's suggestions were treated as suggestions, and the change was re-derived from what the code does today and from the unchanged FMT-CLEAN-005/-006/-007 and FMT-PIPE-003.

Files:
- `sdd/specs/formatter/structural-transforms.md`: FMT-STRUCT-031 reworded; `Uses` + FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007.
- `sdd/changes/2026-12/type-semicolon-removal.md`: the FMT-STRUCT-031 bullet of *What* follows the new wording. No *Visible output changes* example changed: none of them shows a file's final line break (code blocks cannot), and every other output is the same.

## Changed requirements

- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — clarified:
  - *What goes with it*: no longer says the line break ending a `//` comment's or directive's line goes with the semicolon (finding #3: read literally, it joined the code or comment behind the `;` onto that line, which changes the code). It now names code among what follows.
  - new *A line that ends at a line break*: when a `//`/`///` comment or a directive is nearest in front of the `;`, exactly one line break stays behind it; what stood behind the `;` on its line follows on the next line; with nothing behind the `;`, that line break ends the line as the `;`'s did. Other side: a `/* */` comment ends at `*/`, and what stood behind follows on its line.
  - new *The end of the file*: the file's final line break is not this requirement's; FMT-CLEAN-005 and FMT-CLEAN-007 decide it, as for the file without the `;`. A `;` that ends the file gives the same output with or without a line break behind it (finding #1).
  - `Why:` gains the reason for each of the two.
  - Two examples added: the both-sides block example, and the end-of-file example in prose, since code blocks cannot show a final line break.
  This writes no new visible output against what the maintainer was shown. The outputs for the line-ending case are what the code does today. The end-of-file output is what the unchanged FMT-CLEAN-007 already demands, and it equals answer 10's "output of the same code without the `;`".

## Examples for the tests

FMT-STRUCT-031, the two new examples:
- Block example. `// c⏎; class B` → `⏎// c⏎class B`. `// d⏎; /* e */ class C` → `⏎// d⏎/* e */ class C`. `#pragma warning disable CS0169⏎; // f` → `#pragma …⏎// f`. `/* g */⏎; class E` → `/* g */ class E`. These are the auditor's three requested cells plus the `/* */` other side.
- End-of-file example:
  - `…}⏎#if X⏎#endif⏎;` gives `…#endif⏎` with no final line break in the input, and also with one.
  - `…}⏎// c⏎;` gives `…}⏎⏎// c` with no final line break, with or without one in the input.
  - The three tests named in finding #1 expect the directive's final line break: `EmptyTypeDeclarationTrailingSemicolonTests.DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`, `…DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`, and `DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` (class `D`).
- Further cells that follow from the same text:
  - `// c⏎⏎;⏎class D` gives `⏎// c⏎class D` (the blank line in front of the `;` goes).
  - `#if X⏎#endif⏎⏎;⏎class D` gives `#endif⏎class D`.
  - `// c⏎;   ⏎⏎class D` gives `⏎// c⏎⏎class D` (the blank line behind stays).
  - `#warning w⏎; class D` gives `#warning w⏎class D`.
  - `/// c⏎; class D` gives `⏎/// c⏎class D`.

## Examples checked

Fixtures in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/r12/` (`in/` k1–k12, `ex/in` ex1–ex4, `eof/`).
- FMT-STRUCT-031 block example (`ex/in/ex1.cs`): two `scripts/format.sh` passes on head give exactly the shown output; the second pass changes nothing. `scripts/compile-fixture.sh` compiles the input and the output.
- FMT-STRUCT-031 end-of-file example:
  - `ex2.cs` (`#endif⏎;` with no final line break) gives `#endif` with no line break on head. This is the defect of finding #1; the spec's `#endif⏎` is not built yet.
  - `ex3.cs` (with a final line break) and `ex4.cs` (the same file without the `;`) give `#endif⏎`, which is the spec's output.
  - `k6.cs` and `eof/a.cs` (`// c⏎;`, without and with a final line break) both give `}⏎⏎// c` with no final line break, which matches.
  - All four compile.
- The further cells k1, k7, k8, k10, k11 match the stated outputs on head.

`scripts/test.sh --project architecture`: 282/282 passed.

## Output questions

_None._ The line-ending rule writes down what the code does today. FMT-PIPE-003 forbids the literal old reading. The end-of-file output is what the unchanged FMT-CLEAN-007 demands, and it equals the output without the `;` (answer 10). Decision 12 records that nothing reaches the maintainer.

## Internal choices

- The line-ending rule is stated by its cause: a `//`/`///` comment and a directive run to the line break that ends their line. It is not stated as a list of what can follow. Alternative: list code, `/* */`, and `//` behind the `;` as the cases.
- Disabled text is not named in *A line that ends at a line break*. A directive always follows disabled text, so disabled text is never the nearest trivia in front of a `;` token.
- The end-of-file rule defers to FMT-CLEAN-005/-007 and does not restate them. It is a separate bullet so the test implementer has a named cell. Alternative: a sentence in *What goes with it*.
- No change to RH5110/RH5404 specs for finding #2: RH5110-005 already states the closing-brace condition (decision 13). That repair is the test implementer's and implementer's.

## Follow-up candidates

_None._
