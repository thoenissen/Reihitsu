Role: test implementer
Commit: see the commit that adds this file ("Repair-round 2 tests: a delimited comment that ends its line keeps it in front of a removed semicolon")
Verdict: tests written

Repair round 2, test side of audit finding #4 (`17-auditor.md`), under FMT-STRUCT-031 as of 0f3372a (`18-spec-author.md`) and the maintainer's answer 12 (`00-lead.md`). The prompt named the finding and the spec commit. It held no intended fix, suspected cause, or hoped-for verdict. No production code was touched.

Expected values come from the FMT-STRUCT-031 examples and bullets. For cells that no example shows, the value is the requirement's oracle: the same code without the `;`. I formatted that oracle with `scripts/format.sh` on head; the code without a `;` does not reach the changed branch. One more cell: a blank line between the comment and the `;` goes with the `;`, as the *What goes with it* bullet and `18-spec-author.md` state. This intentionally differs from the oracle, which keeps that blank line. The fixtures are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/t19/`: `semi/` holds the inputs, `nosemi/` the oracle inputs, `*_out/` the formatted outputs, and `o2/` the oracle for the other-side rows.

## Tests

All tests are in `tests/Reihitsu.Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.cs`. Every test uses `AssertRuleResult`, which checks LF and CRLF, a second pass, phase stability, and the FMT-PIPE-021 round trip.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective`: class `E` now expects `}⏎⏎/* g */⏎class E`, and the summary is restated | FMT-STRUCT-031 | `AssertRuleResult` | fail (head: `}⏎/* g */ class E`) |
| `SpecificationExampleOfBothSidesOfADelimitedCommentThatEndsItsLine` (new block example, verbatim) | FMT-STRUCT-031 | same | fail (head: `b */ class B`, `/** c */ class C`, `/* e */ // f`) |
| `SpecificationExampleOfEmptyTypeBehindADelimitedCommentThatEndsItsLine` (the answer-10 shape, at top level and in a namespace, verbatim) | FMT-STRUCT-031 | same | fail (head: `class A;⏎/* g */ class B;`, `/* h */ class D;`) |
| `DelimitedCommentThatEndsItsLineKeepsOneLineBreakInFrontOfTheSemicolon`, 10 rows: `/* g */⏎; // h`; a blank line in front of the `;`; a blank line behind the `;`'s line; whitespace behind the `;`; `/* a */ /* b */⏎;`; `// a⏎/* b */⏎;`; `} /* d */⏎; // f`; a file-scoped namespace; the end of the file without and with a final line break | FMT-STRUCT-031 | same | the first 6 rows and the file-scoped row fail on the join; the blank-line-behind, whitespace, and both end-of-file rows pass |
| `DelimitedCommentThatEndsOnTheSemicolonsLineKeepsWhatFollowsTheSemicolonOnItsLine`, 2 rows (other side): `/* a⏎   b */ ; class D` gives `   b */ class D`; `/* g */ ; // h` gives `⏎/* g */ // h` | FMT-STRUCT-031 | same | pass |
| `ClassBehindTheSemicolonFollowsADelimitedDocumentationCommentOnItsOwnLineOnTheNextLine` (`/** c */⏎; class D`, None / Parse / Diagnose) | FMT-STRUCT-031 | `AssertRuleResult` with parse options | fail in all 3 modes |
| `ClassBehindTheSemicolonFollowsADelimitedCommentOnTheNextLineInsideANamespace` | FMT-STRUCT-031 | same | fail (head: `    /* g */ class D`) |

Results on this tree:
- formatter, `DeclarationClosingBraceSemicolonRemovalTests`: 13 failed, 75 passed.
- Every failure is the #4 join: code or a `//` comment lands on the delimited comment's line, and the blank line that FMT-BLANK-011 gives an own-line comment is missing.
- Under LF, no failure is a round-trip or stability error. The CRLF variants run after LF inside the same call.
- architecture: 282/282 passed.

Auditor's failing members, and where each is now covered:
- `/* g */⏎; class E`: spec example, class `E`.
- `/* g */⏎; // h`: row 1.
- the multi-line comment: spec example, class `B`.
- `/** g */`: spec example, class `C`, plus the test over the three documentation modes.
- the answer-10 shape and the namespace version: the empty-type spec example.

The auditor's holding members are already covered:
- `} /* g */⏎; class E`: spec example, class `D`.
- `/* c */ ;`: spec example, class `F`.
- an own-line block comment with nothing behind the `;`: `BlockCommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes`.
- `//`, directives, and disabled text: the round-1 tests.

## Scenarios (bug fix)

Not a bug-fix reproduction. This is a repair round for a changed requirement.

## Not covered, and why

- **Existing tests that assert the old output.** I ran `rg -U '\*/[ \t]*\r?\n[ \t]*;[ \t]*\S' tests` and `rg '\*/\\n;' tests`. Outside this class, the only hit is a Core predicate row for a declaration without braces, which has nothing behind the `;`. No other test pins `/* */ class` behind a removed `;`.
- **Code-fix and node-level surfaces.** Every target with a comment between its own `}` and `;` is withheld (RH5110-005, RH5404-004). A semicolon inside a formatted node goes through the same transform branch as the whole document. `ReihitsuFormatterNodeClosingBraceSemicolonTests` stands from round 1. This round changes no condition on those surfaces.
- **Directives, `//`, `///`, and disabled text.** The round-1 tests pin them unchanged, and the spec did not change their outputs.
- **The remaining catalog entries** stand as `04-`, `07-`, and `13-test-implementer.md` give them. This round adds the cells of #4, each under LF and CRLF with a second pass.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
