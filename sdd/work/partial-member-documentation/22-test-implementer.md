Role: test implementer
Commit: 7a66cc66 (production code unchanged); the tests are in the commit that adds this file
Verdict: tests written

Repair round 2. `RH8203-004` is on all 13 methods of `PartialMemberInheritdocTests`; the two that had tags keep them. 13 new methods with 92 rows cover the new examples and the classes of decisions 16, 18, and 19. No row fails on this head, so nothing goes to the implementer. No existing expected value changed. The prompt carried no intended fix or hoped-for verdict.

Every matrix test holds the same comments on a declaration in one part and on both parts, with a partner of the opposite verdict or, for a constructor, several partners. For documentation the specs leave open, the expected value is the verdict of a declaration in one part: taken from SHARED-DOC-020's examples, the change doc, or, for the other forms, from `scripts/apply-fix.sh --diagnostics-only` with declarations in one part on `main` (LF and CRLF), never from the head.

## Tests
All in `tests/Reihitsu.Analyzer.Test/Documentation/`, helper `VerifyRule` (LF and CRLF). Names without the leading `Verify`. "On `main`" is a run of the same tests in a worktree of `origin/main`, which shows that the tests can fail.

`PartialMemberOpenDocumentationTests` (new):

| Test | Requirement / failure class | Rows | Expected now | On `main` |
|---|---|---|---|---|
| `SpecificationExampleMalformedXmlIsJudgedAsInOnePart` | SHARED-DOC-020 | 3 | passes | 3 fail |
| `SpecificationExampleOtherFormsOfNameAndTagAreJudgedAsInOnePart` | SHARED-DOC-020 | 1 | passes | 1 fails |
| `ElementsOfLaterCommentNextToMalformedXmlDoNotCountForEitherPart`: 6 kinds of malformed XML in the first comment and one in the last; RH8101, RH8105, RH8108, RH8020 | SHARED-DOC-020 | 28 | passes | 28 fail |
| `ElementsOfFirstCommentNextToMalformedXmlCountForTheirOwnPart`: RH8105, RH8020 | SHARED-DOC-020 | 6 | passes | passes: the other side of the condition |
| `NameAttributeInOtherFormDoesNotCountForEitherPart`: white space, `@`, `\u` escape, `Name`; RH8101, RH8108 | SHARED-DOC-020 | 8 | passes | 8 fail |
| `NameAttributeWithCharacterReferenceCountsForItsOwnPart`: RH8101, RH8108 | SHARED-DOC-020 | 2 | passes | 2 fail |
| `TagNameInOtherFormCountsForItsOwnPart`: letter case, prefix, XML namespace; RH8101, RH8105, RH8108, RH8020 | SHARED-DOC-020 | 12 | passes | 12 fail |
| `ElementsOfMalformedIncludedFileDoNotCountForEitherPart`: the same four rules | SHARED-DOC-020 | 4 | passes | 4 fail |
| `MalformedXmlWithoutSummaryIsReportedOnItsOwnPartOfEachMemberKind`: RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029 | SHARED-DOC-020 | 10 | passes | 8 fail; RH8017 and RH8018 pass, as a constructor does not change |

`PartialMemberInheritdocTests`, RH8203:

| Test | Requirement / failure class | Rows | Expected now | On `main` |
|---|---|---|---|---|
| the 13 existing methods | as `21-spec-author.md` lists them, each with RH8203-004 | 82 | passes | not a subject of this round |
| `SpecificationExamplePartsOfMethodsAreJudgedAsInOnePart` | RH8203-004 | 1 | passes | 1 fails |
| `SpecificationExampleImplementingPartOfConstructorIsJudgedAsInOnePart` | RH8203-004 | 1 | passes | 1 fails |
| `ImplementingPartOfConstructorIsJudgedAsInOnePart`: several `<inheritdoc>`, malformed XML, a separator | RH8203-004 | 10 | passes | 5 fail |
| `InheritdocOfLaterCommentIsReportedOnNameOfImplementingPartOfConstructor` | RH8203-004 | 3 | passes | passes: the other side of the condition |
| `InheritdocWithTagNameInOtherFormIsReportedOnEitherPart` | RH8203-004 | 3 | passes | passes: the requirement covers the form, the run does not change it |

## Not covered, and why
- **RH8101, RH8105, and RH8108 on malformed XML or other forms for properties, indexers, events, and constructors**: every rule reads the documentation through `XmlDocumentationExpander.GetExpandedDocumentation`, whose one condition does not depend on the member kind. The kinds are pinned by the summary rules above and by `VerifyIndexerPartsAreJudgedByTheirOwnParameterDocumentation`.
- **Every separator on a constructor for RH8203**: the analyzer has one path for all kinds; one separator is pinned here, all of them on methods by the existing tests.
- **`[GeneratedCode]` and generated files for RH8203**: not run. The rule sets no generated-code handling of its own, and this round does not change it; the shared behavior is pinned for the rules of SHARED-DOC-020 in `PartialMemberDocumentationTests`.
- **Rewrite, formatter, and code-fix classes**: none of these rules has a code fix that this run changes.

RH2111: the largest class file has 2673 lines (`PartialMemberDocumentationTests`, unchanged); `PartialMemberInheritdocTests` has 1175, the new one 468.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMemberOpenDocumentationTests|FullyQualifiedName~PartialMemberInheritdocTests"
scripts/test.sh --project architecture
```

Focused run: 174 passed, 0 failed (92 new rows, 82 existing). Architecture: 367 passed, 0 failed; the failure for RH8203-004 that `21-spec-author.md` reports is gone.

`PartialMemberDocumentationTests` was not run: neither it, nor the base class, nor the production code changed.

## Follow-up candidates
_None._
