Role: test implementer
Commit: 839139e
Verdict: tests written

Repair round 1, findings 1 and 2 of `17-auditor.md`. No production code changed. The prompt carried no intended fix or hoped-for verdict. Finding 1's suggested change was not used to derive an expected value.

Focused run: 207 tests, 180 green, 27 red (8 for finding 1, 19 for finding 2). Architecture tests: 368 green.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `IncludedDocumentationReadCountTests.DocumentationWithTextIsNotReadAgain` (new class), 8 rows: RH8030 with one top-level `<include>`, with one for each tag, and with one inside `<summary>`; RH8031 with one top-level and with one inside `<summary>`; RH8104, RH8106, RH8111 with one inside the description | FC-046 | own, `InMemoryXmlReferenceResolver.ReadCount` (new) | red, all 8 |
| `DocumentationTextTests.VerifyVerbatimPrefixWithoutIdentifierCountsAsText` (new), 31 contents, written, RH8030 | SHARED-DOC-010 | `VerifyRule`, LF and CRLF, mode `Parse` | 14 red, 17 green |
| `DocumentationTextTests.VerifyEveryRuleJudgesVerbatimPrefixAlike` (new), the same contents written, five rules | SHARED-DOC-010, SHARED-DOC-014 | the same | red, all 5: 22 reports instead of 8 |
| `DocumentationTextTests.VerifyIncludedVerbatimPrefixIsJudgedAsWrittenOne` (new), the same contents brought in inside the element, five rules | SHARED-DOC-010, SHARED-DOC-014 | the same | green |
| `DocumentationTextTests.VerifyIncludedSummaryWithVerbatimPrefixIsJudgedAsWrittenOne` (new), the whole summary brought in, RH8030 and RH8031 | SHARED-DOC-010, RH8030-003, RH8031-002 | the same | green |

The contents of finding 2:

- With text, red when written: `<see cref="...">` with `@`, `@@`, `@ @`, ` @ `, `&#x200B;@`, `@&#xAD;`, and `&#x7F;@@&#x200B;`; `<see cref="@"></see>`; `<para><see cref="@"/></para>`; `cref="@"` on `<seealso>`, `<a>`, `<paramref>` (also with white space between its tags), and `<typeparamref>`.
- With text, green: `cref` with `&#64;`, `!:@`, `T:@`, `@string`, `@Unknown`, `@.`, and `@&#x3164;`; `langword="@"`; `<paramref name="@"/>`.
- Without text, green: `<see cref="@">` with white space or `<c></c>` between its tags; `cref="&#x200B;"` and `cref="T:&#x200B;"`; `cref="@"` on `<c>`, `<SEE>`, `<x:see>`, and `<see xmlns="urn:x">`.

`VerifyRule` runs LF first and stops at the first failure, so the red ones have not run under CRLF.

## The cost test

It counts the reads of the included file and measures no time. The lead asked for a test over growing sizes. Such a test cannot separate the code before and after the repair:

- The compiler reads the whole file once for each symbol, so every rule that reads the expanded documentation grows with the square of the declarations, on `main` too.
- Measured with a scratch program (removed), one `<include>` and one file entry per method, no build running, three runs, best of four samples each, milliseconds:

| Methods | RH8105 alone, which only reads the expansion the symbol keeps | RH8030 alone | Both |
|---|---|---|---|
| 100 | 109, 191, 178 | 121, 174, 118 | 209, 336, 149 |
| 250 | 234, 298, 249 | 345, 268, 245 | 419, 537, 472 |
| 800 | 1812, 1648, 1822 | 1929, 1851, 1797 | 3743, 3555, 3772 |
| 2000 | 11687, 12398, not run | 11892, 12766, not run | 23821, 24759, not run |

From 100 to 800 methods, both rules alone stay below the bound of 20 of `AnalysisCostVerifier` (8.6 to 16.6). From 250 to 2000, both exceed it (34.5 to 49.9). What the finding adds is the second read: both rules together take 2.0 to 2.2 times as long as RH8105 alone, at 800 and at 2000.

The test therefore analyzes 20 declarations, with an included file of one entry for each, by all documentation rules except the five that ask for text, and then by those and one of the five. The second run may not read the file more often than the first. The counts are exact and do not depend on the load, so the test needs no margin and runs in the default run, not in the `Cost` category. The 21 reads are one per declaration and one of the compiler. Four runs gave the same counts:

| Row | Reads without the rule | With it | Ratio, bound 1 |
|---|---|---|---|
| RH8030, RH8031: one top-level `<include>` | 21 | 41 | 1.95 |
| RH8030: one top-level `<include>` for each tag | 21 | 101 | 4.81 |
| RH8030: inside `<summary>`, the other three tags by top-level ones | 21 | 101 | 4.81 |
| RH8031: inside `<summary>`, the other two tags by top-level ones | 21 | 81 | 3.86 |
| RH8104, RH8106, RH8111: inside the description | 21 | 41 | 1.95 |

## Not covered, and why

- The reads for a declaration that has an element without text: finding 1 accepts that its `<include>` elements are expanded on their own. The verdicts there are pinned by `SummaryWithoutTextTests`, `ExtensionDeclarationDocumentationTests`, and `DocumentationTextTests`.
- The reads for merged extension declarations and for a partial member with a comment on both parts: the finding does not name them, and the rules already expand such comments on their own (`GetOwnDocumentation`). Not measured.
- The time of the rules when no other documentation rule runs: one read per declaration is needed to judge an `<include>`.
- The mode `Diagnose` for `cref="@"`: the input does not compile there (CS1646).
- Finding 3: no code and no test.
- Code-fix and formatter classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~IncludedDocumentationReadCountTests|FullyQualifiedName~DocumentationTextTests"
scripts/test.sh --project architecture
```

The cost class `DocumentationTextAnalysisCostTests` is unchanged and was not run. The first line of this role in `timing.log` for 2026-12-28 is a failed build of a scratch file.

## Follow-up candidates
_None._
