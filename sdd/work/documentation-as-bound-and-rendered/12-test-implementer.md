Role: test implementer
Commit: cebbb51
Verdict: tests written

No production code changed. The prompt carried no intended fix or hoped-for verdict. The two test classes: 173 tests, 153 green, 20 red, each red one because reports of decisions 13 and 15 (`00-lead.md`) are missing and for no other reason.

## Tests

W = written, I = in an included file. The contents are entries of `_contentsWithoutText` and `_contentsWithText` in `DocumentationTextTests`; W runs in `VerifySummaryWithoutTextIsReported` or `VerifySummaryWithTextIsNotReported` (SHARED-DOC-010) and, for RH8030, RH8031, RH8104, RH8106, and RH8111, in `VerifyEveryRuleJudgesTextAlike` (SHARED-DOC-010, SHARED-DOC-014); I runs in `VerifyIncludedSummaryIsJudgedAsWrittenOne` for RH8030 and RH8031 (SHARED-DOC-010, RH8030-003, RH8031-002). Helper: `VerifyRule`, LF and CRLF.

| Content without text (reported) | W now | I now |
|---|---|---|
| `<see cref=""/>` (existed for W; the filter that left it out of I is removed) | green | red |
| `<see cref=" "/>`, `<paramref cref=""/>` | green | red |
| `<see cref="!:"/>`, `<see cref="T:"/>`, `<see cref="T:"></see>`, `<see cref="T: "/>`, `<see cref="T:&#x200B;"/>`, `<see cref="X:"/>`, `<see cref="&#84;:"/>`, `<seealso cref="T:"/>`, `<paramref cref="T:"/>`, `<a cref="T:"/>` | red | red |
| `<see xmlns=""/>`, `<see xmlns="urn:x"/>` | green | green |

| Content with text (not reported) | W now | I now |
|---|---|---|
| `<see cref="!:Unknown"/>`, `<see cref="T:Unknown"/>`, `<see cref=":"/>`, `<see cref="::"/>`, `<see cref="T:" langword="null"/>`, `<see langword="T:"/>`, `<see xmlns:x="urn:x"/>`, `<see xmlns="" cref="string"/>`, `<paramref cref="string"/>` | green | green |

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationTextTests.VerifySpecificationExampleSummariesWithoutText` (extended by `AF` to `AI`) | SHARED-DOC-010 | `VerifyRule` | red: `AG` missing |
| `DocumentationTextTests.VerifySpecificationExampleSummariesWithText` (extended by `AJ`, `AK`) | SHARED-DOC-010 | `VerifyRule` | green |
| `DocumentationTextTests.VerifySpecificationExampleIncludeCountsByWhatItBringsIn` (extended by `G`, `H`, `I`) | SHARED-DOC-010, SHARED-DOC-024 | `VerifyRule` | red: `G` missing |
| `DocumentationTextTests.VerifyEveryRuleJudgesTextAlike`, five rules | SHARED-DOC-010, SHARED-DOC-014 | `VerifyRule` | red: 10 of 77 reports missing for each rule |
| `DocumentationTextTests.VerifyIncludedSummaryIsJudgedAsWrittenOne`, two rules | SHARED-DOC-010, RH8030-003, RH8031-002 | `VerifyRule` | red: 13 of 77 reports missing for each rule |
| `DocumentationTextTests.VerifySummaryWithoutTextIsReported`, the 10 contents marked red for W | SHARED-DOC-010 | `VerifyRule` | red: report missing |
| `ExtensionDeclarationDocumentationTests.VerifySpecificationExampleIncludedSummariesWithoutTextAreReported` (extended by `extension(decimal)`) | RH8031-001, RH8031-002, RH8031-003 | `VerifyRule` | green |
| `ExtensionDeclarationDocumentationTests.VerifySummaryWithContentButWithoutTextThatAnotherElementBringsIn` (new), RH8030 | RH8030-003, SHARED-DOC-010, RH8031-001 | `VerifyRule` | green |
| the same, RH8031: `<Include>` that brings in `&#x200B;`, `<see cref=""/>`, `<para/>` with an undocumented and with a documented merged block, and `<see cref="Nope"/>` | the same | `VerifyRule` | red: only the block with `<see cref=""/>` missing |

That is 2 + 5 + 2 + 10 + 1 = 20 red. For RH8030 in the included form, the missing contents were read from the reported positions: exactly the 13 marked red for I. For the other aggregated tests only the counts were compared.

`VerifyRule` runs LF first and stops at the first failure, so the red tests have not run under CRLF yet.

## Not covered, and why

- `<see cref="Nope"/>` as an entry of the content list: `<see cref="Unknown"/>` pins it, W and I.
- `CREF="T:"` or `x:cref="T:"`: no requirement states how the name of an attribute is compared.
- `<seealso>`, `<a>`, `<paramref>`, and `<typeparamref>` with `xmlns:x`, and `<typeparamref cref="T:"/>`: `DocumentationText` reads the attributes of every element at one place for each form (`HasTextValue` in `CountsAsText`, `HasTextCharacter(attribute.Value)` in `HasText`) before it looks at the tag name; the other tags in the list guard that.
- FC-046 (cost): `DocumentationTextAnalysisCostTests` is unchanged; no new input shape grows with the source.
- Code-fix and formatter classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~DocumentationTextTests|FullyQualifiedName~ExtensionDeclarationDocumentationTests"
scripts/test.sh --project architecture
```

Architecture: 368 passed, 0 failed, run before the last edit, which added one `[Requirement("SHARED-DOC-010")]` line.

## Follow-up candidates
_None._
